using System.Threading.Tasks;

namespace BankingApp.Application.Interfaces
{
    public interface INotificationService
    {
        Task SendAsync(string recipient, string subject, string message);
    }
}
