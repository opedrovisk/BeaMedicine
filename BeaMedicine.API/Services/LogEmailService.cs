using BeaMedicine.Application.Interfaces;

namespace BeaMedicine.API.Services
{
    public class LogEmailService : IEmailService
    {
        private readonly ILogger<LogEmailService> _logger;

        public LogEmailService(ILogger<LogEmailService> logger)
        {
            _logger = logger;
        }

        public Task SendAsync(string to, string subject, string htmlBody)
        {
            _logger.LogWarning(
                "SMTP nao configurado, e-mail nao enviado. Para: {To} | Assunto: {Subject} | Corpo: {Body}",
                to, subject, htmlBody);

            return Task.CompletedTask;
        }
    }
}