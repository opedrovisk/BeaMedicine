using BeaMedicine.Application.Interfaces;
using System.Net;
using System.Net.Mail;

namespace BeaMedicine.API.Services
{
    public class SmtpEmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public SmtpEmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendAsync(string to, string subject, string htmlBody)
        {
            var section = _configuration.GetSection("Email");

            var host = section["Host"];
            var port = int.TryParse(section["Port"], out var parsedPort) ? parsedPort : 587;
            var user = section["User"];
            var sender = section["From"] ?? user;
            var enableSsl = !bool.TryParse(section["EnableSsl"], out var parsedSsl) || parsedSsl;

            using var client = new SmtpClient(host, port)
            {
                EnableSsl = enableSsl
            };

            if (!string.IsNullOrWhiteSpace(user))
                client.Credentials = new NetworkCredential(user, section["Password"]);

            using var message = new MailMessage(sender!, to, subject, htmlBody)
            {
                IsBodyHtml = true
            };

            await client.SendMailAsync(message);
        }
    }
}