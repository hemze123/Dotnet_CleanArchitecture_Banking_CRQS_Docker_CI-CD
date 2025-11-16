using BankingApp.Domain.Entities;
using BankingApp.Domain.Interfaces;

namespace BankingApp.Application.Interfaces
{
    public interface ICustomerRepository : IRepository<Customer>
    {
        // Add customer-specific methods here if needed
    }
}
