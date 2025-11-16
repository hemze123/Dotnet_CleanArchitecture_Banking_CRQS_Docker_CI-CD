using System.Threading.Tasks;
using BankingApp.Application.Interfaces;

namespace BankingApp.Infrastructure.Services
{
    public class NotificationService : INotificationService
    {
        private readonly EmailService _emailService;

        public NotificationService(EmailService emailService)
        {
            _emailService = emailService;
        }

        public Task SendAsync(string recipient, string subject, string message)
        {
            return _emailService.SendAsync(recipient, subject, message);
        }
    }
}
