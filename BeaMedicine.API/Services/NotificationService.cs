using BeaMedicine.Application.Interfaces;
using BeaMedicine.Domain.Entities;
using BeaMedicine.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace BeaMedicine.API.Services
{
    /// <summary>Grava notificações no sistema e, quando há e-mail, tenta enviar uma cópia.</summary>
    public class NotificationService
    {
        private readonly AppDbContext _context;
        private readonly IEmailService _email;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(AppDbContext context, IEmailService email, ILogger<NotificationService> logger)
        {
            _context = context;
            _email = email;
            _logger = logger;
        }

        public async Task NotifyAsync(Guid userId, string title, string message, string? email = null)
        {
            _context.Notifications.Add(new Notification(userId, title, message));
            await _context.SaveChangesAsync();

            await TrySendEmailAsync(email, title, message);
        }

        public async Task NotifyReceptionAsync(string title, string message)
        {
            var ids = await _context.Recepcionists.Select(r => r.Id).ToListAsync();
            if (ids.Count == 0)
                return;

            foreach (var id in ids)
                _context.Notifications.Add(new Notification(id, title, message));

            await _context.SaveChangesAsync();
        }

        private async Task TrySendEmailAsync(string? email, string title, string message)
        {
            if (string.IsNullOrWhiteSpace(email))
                return;

            try
            {
                var body = $"<div style=\"font-family:Arial,sans-serif\"><h2>BeaMedicine</h2><h3>{WebUtility.HtmlEncode(title)}</h3><p>{WebUtility.HtmlEncode(message)}</p></div>";
                await _email.SendAsync(email, title + " - BeaMedicine", body);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Falha ao enviar e-mail de notificação para {Email}", email);
            }
        }
    }
}
