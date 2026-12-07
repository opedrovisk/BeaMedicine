using BeaMedicine.Domain.Entities;
using BeaMedicine.Domain.Enums;
using BeaMedicine.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BeaMedicine.API.Services
{
    /// <summary>
    /// Mensagens de notificação de cada ponto do fluxo da consulta.
    /// Falhas aqui nunca derrubam a requisição: a alteração principal já foi salva.
    /// </summary>
    public class AppointmentNotifier
    {
        private readonly AppDbContext _context;
        private readonly NotificationService _notifications;
        private readonly ILogger<AppointmentNotifier> _logger;

        public AppointmentNotifier(AppDbContext context, NotificationService notifications, ILogger<AppointmentNotifier> logger)
        {
            _context = context;
            _notifications = notifications;
            _logger = logger;
        }

        public Task RequestedAsync(Appointment a) => RunAsync(a, async (p, d, when) =>
        {
            await _notifications.NotifyAsync(p.Id, "Solicitação recebida",
                $"Recebemos sua solicitação de consulta com {d.Name} para {when}. Ela está em análise pela recepção.", p.Email);
            await _notifications.NotifyReceptionAsync("Nova solicitação de consulta",
                $"{p.Name} solicitou consulta com {d.Name} para {when}.");
        });

        public Task ApprovedByReceptionAsync(Appointment a) => RunAsync(a, async (p, d, when) =>
        {
            await _notifications.NotifyAsync(d.Id, "Nova consulta para aprovar",
                $"{p.Name} solicitou consulta para {when}. Aguardando sua confirmação.", d.Email);
            await _notifications.NotifyAsync(p.Id, "Solicitação encaminhada",
                $"Sua solicitação para {when} foi aprovada pela recepção e aguarda a confirmação de {d.Name}.", p.Email);
        });

        public Task ConfirmedAsync(Appointment a) => RunAsync(a, async (p, d, when) =>
        {
            await _notifications.NotifyAsync(p.Id, "Consulta confirmada",
                $"Sua consulta com {d.Name} está confirmada para {when}.", p.Email);
        });

        public Task ScheduledByReceptionAsync(Appointment a) => RunAsync(a, async (p, d, when) =>
        {
            await _notifications.NotifyAsync(p.Id, "Consulta agendada pela recepção",
                $"A recepção agendou uma consulta com {d.Name} para {when}. Aguardando confirmação da médica.", p.Email);
            await _notifications.NotifyAsync(d.Id, "Nova consulta para aprovar",
                $"A recepção agendou {p.Name} para {when}. Aguardando sua confirmação.", d.Email);
        });

        /// <param name="by">"Patient", "Doctor", "Recepcionist" ou "System" (expiração automática).</param>
        public Task CancelledAsync(Appointment a, string by, string? reason) => RunAsync(a, async (p, d, when) =>
        {
            var reasonText = string.IsNullOrWhiteSpace(reason) ? "" : $" Motivo: {reason}";

            if (by == "System")
            {
                await _notifications.NotifyAsync(p.Id, "Solicitação expirada",
                    $"Sua solicitação com {d.Name} para {when} foi cancelada porque o horário passou sem resposta. Você pode solicitar uma nova consulta.", p.Email);
                return;
            }

            if (by != "Patient")
                await _notifications.NotifyAsync(p.Id, "Consulta cancelada",
                    $"Sua consulta com {d.Name} em {when} foi cancelada.{reasonText}", p.Email);

            if (by != "Doctor")
                await _notifications.NotifyAsync(d.Id, "Consulta cancelada",
                    $"A consulta de {p.Name} em {when} foi cancelada.{reasonText}", d.Email);

            if (by != "Recepcionist")
                await _notifications.NotifyReceptionAsync("Consulta cancelada",
                    $"A consulta de {p.Name} com {d.Name} em {when} foi cancelada.{reasonText}");
        });

        public Task RescheduleRequestedAsync(Appointment a) => RunAsync(a, async (p, d, when) =>
        {
            if (a.Status == AppointmentStatus.RescheduleRequested)
            {
                await _notifications.NotifyAsync(d.Id, "Pedido de reagendamento",
                    $"{p.Name} pediu reagendamento para {when}. Aguardando sua decisão.", d.Email);
                await _notifications.NotifyReceptionAsync("Pedido de reagendamento",
                    $"{p.Name} pediu reagendamento da consulta com {d.Name} para {when}.");
                await _notifications.NotifyAsync(p.Id, "Reagendamento solicitado",
                    $"Seu pedido de reagendamento para {when} foi enviado e aguarda a decisão da médica. Até lá, vale a data original.", p.Email);
            }
            else
            {
                await _notifications.NotifyAsync(d.Id, "Data da solicitação alterada",
                    $"{p.Name} mudou a data da solicitação para {when}.", d.Email);
                await _notifications.NotifyReceptionAsync("Data da solicitação alterada",
                    $"{p.Name} mudou a data da solicitação com {d.Name} para {when}.");
                await _notifications.NotifyAsync(p.Id, "Data alterada",
                    $"A data da sua solicitação foi alterada para {when}.", p.Email);
            }
        });

        public Task KeptOriginalDateAsync(Appointment a) => RunAsync(a, async (p, d, when) =>
        {
            await _notifications.NotifyAsync(p.Id, "Reagendamento não aceito",
                $"{d.Name} não pôde aceitar a nova data. Sua consulta continua confirmada para {when}.", p.Email);
            await _notifications.NotifyReceptionAsync("Reagendamento não aceito",
                $"{d.Name} manteve a data original da consulta de {p.Name} ({when}).");
        });

        public Task CheckedInAsync(Appointment a) => RunAsync(a, async (p, d, when) =>
        {
            await _notifications.NotifyAsync(d.Id, "Paciente na clínica",
                $"{p.Name} chegou para a consulta das {when}.");
        });

        public Task NoShowAsync(Appointment a) => RunAsync(a, async (p, d, when) =>
        {
            await _notifications.NotifyAsync(p.Id, "Falta registrada",
                $"Registramos sua ausência na consulta com {d.Name} em {when}. Você pode solicitar uma nova consulta.", p.Email);
        });

        public Task CompletedAsync(Appointment a) => RunAsync(a, async (p, d, when) =>
        {
            await _notifications.NotifyReceptionAsync("Consulta finalizada",
                $"{d.Name} finalizou a consulta de {p.Name} ({when}). O relatório já pode ser liberado.");
        });

        public Task ReportReleasedAsync(Appointment a) => RunAsync(a, async (p, d, when) =>
        {
            await _notifications.NotifyAsync(p.Id, "Relatório disponível",
                $"O relatório da sua consulta com {d.Name} ({when}) já está disponível em Meus relatórios.", p.Email);
        });

        private async Task RunAsync(Appointment a, Func<Patient, Doctor, string, Task> action)
        {
            try
            {
                var patient = await _context.Patients.FirstOrDefaultAsync(x => x.Id == a.PatientId);
                var doctor = await _context.Doctors.FirstOrDefaultAsync(x => x.Id == a.DoctorId);

                if (patient is null || doctor is null)
                    return;

                await action(patient, doctor, ClinicTime.Format(a.AppointmentDate));
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Falha ao notificar sobre a consulta {AppointmentId}", a.Id);
            }
        }
    }
}
