using BankingApp.Domain.Entities;
using BankingApp.Domain.Interfaces;

namespace BankingApp.Application.Interfaces
{
    public interface ILoanRepository : IRepository<Loan>
    {
        // Add loan-specific query methods as needed
    }
}

