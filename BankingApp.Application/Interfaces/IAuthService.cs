using System.Threading.Tasks;
using BankingApp.Application.DTOs;

namespace BankingApp.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> AuthenticateAsync(string username, string password);
    }
}
