using BeaMedicine.Domain.Enums;
using BeaMedicine.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BeaMedicine.API.Services
{
    /// <summary>
    /// Cancela solicitações que ficaram sem resposta até o horário passar
    /// (em análise, aguardando a médica ou com reagendamento pendente).
    /// </summary>
    public class StaleAppointmentCleaner : BackgroundService
    {
        private static readonly TimeSpan Interval = TimeSpan.FromMinutes(15);
        private const string ExpiredReason = "Solicitação expirada: o horário passou sem resposta.";

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<StaleAppointmentCleaner> _logger;

        public StaleAppointmentCleaner(IServiceScopeFactory scopeFactory, ILogger<StaleAppointmentCleaner> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // pequena espera para a aplicação (e as migrations) subirem antes da primeira varredura
            await Task.Delay(TimeSpan.FromSeconds(20), stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CleanAsync(stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Falha ao expirar solicitações antigas");
                }

                await Task.Delay(Interval, stoppingToken);
            }
        }

        private async Task CleanAsync(CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var notifier = scope.ServiceProvider.GetRequiredService<AppointmentNotifier>();

            var now = DateTime.UtcNow;

            var stale = await context.Appointments
                .Where(a => a.AppointmentDate < now
                    && (a.Status == AppointmentStatus.PendingRecepcionistReview
                        || a.Status == AppointmentStatus.PendingDoctorApproval
                        || a.Status == AppointmentStatus.RescheduleRequested))
                .ToListAsync(cancellationToken);

            if (stale.Count == 0)
                return;

            foreach (var appointment in stale)
                appointment.Cancel(ExpiredReason);

            await context.SaveChangesAsync(cancellationToken);

            foreach (var appointment in stale)
                await notifier.CancelledAsync(appointment, "System", ExpiredReason);

            _logger.LogInformation("{Count} solicitação(ões) expirada(s) e cancelada(s)", stale.Count);
        }
    }
}
