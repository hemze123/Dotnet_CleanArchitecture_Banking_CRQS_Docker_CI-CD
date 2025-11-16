using BankingApp.Application.Interfaces;
using BankingApp.Domain.Entities;
using BankingApp.Infrastructure.Persistence;

namespace BankingApp.Infrastructure.Repositories
{
    public class TransactionRepository : Repository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(BankingDbContext context) : base(context)
        {
        }

        // Add transaction-specific methods here if needed
    }
}
