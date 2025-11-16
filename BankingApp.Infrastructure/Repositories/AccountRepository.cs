using BankingApp.Application.Interfaces;
using BankingApp.Domain.Entities;
using BankingApp.Infrastructure.Persistence;

namespace BankingApp.Infrastructure.Repositories
{
    public class AccountRepository : Repository<Account>, IAccountRepository
    {
        public AccountRepository(BankingDbContext context) : base(context)
        {
        }

        // Add account-specific methods here if needed
    }
}
