using System.Threading.Tasks;

namespace BankingApp.Infrastructure.Services
{
    public class EmailService
    {
        public Task SendAsync(string to, string subject, string body)
        {
            // In real implementation, integrate an SMTP or provider.
            System.Console.WriteLine($"[Email] To:{to} Subject:{subject} Body:{body}");
            return Task.CompletedTask;
        }
    }
}
