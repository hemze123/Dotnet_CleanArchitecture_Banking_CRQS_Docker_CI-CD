using BankingApp.Domain.Entities;
using BankingApp.Domain.Interfaces;

namespace BankingApp.Application.Interfaces
{
    public interface ITransactionRepository : IRepository<Transaction>
    {
        // Add transaction-specific methods here if needed
    }
}
