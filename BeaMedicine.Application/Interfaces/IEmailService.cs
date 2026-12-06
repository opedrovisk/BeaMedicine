using System.Threading.Tasks;

namespace BeaMedicine.Application.Interfaces
{
    public interface IEmailService
    {
        Task SendAsync(string to, string subject, string htmlBody);
    }
}