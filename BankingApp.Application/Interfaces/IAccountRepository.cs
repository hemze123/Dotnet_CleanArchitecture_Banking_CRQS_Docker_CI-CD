using BankingApp.Domain.Entities;
using BankingApp.Domain.Interfaces;

namespace BankingApp.Application.Interfaces
{
    public interface IAccountRepository : IRepository<Account>
    {
        // Add account-specific methods here if needed
    }
}
