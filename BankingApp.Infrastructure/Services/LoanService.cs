using System;
using BankingApp.Application.Interfaces;

namespace BankingApp.Infrastructure.Services
{
    public class LoanService : ILoanService
    {
        // Simple amortization formula
        public decimal CalculateMonthlyPayment(decimal principal, decimal annualInterestRate, int termInMonths)
        {
            if (principal < 0) throw new ArgumentOutOfRangeException(nameof(principal));
            if (annualInterestRate < 0) throw new ArgumentOutOfRangeException(nameof(annualInterestRate));
            if (termInMonths <= 0) throw new ArgumentOutOfRangeException(nameof(termInMonths));

            if (annualInterestRate == 0)
            {
                return decimal.Round(principal / termInMonths, 2);
            }

            var monthlyRate = (double)annualInterestRate / 12.0;
            var n = termInMonths;
            var p = (double)principal;
            var payment = p * monthlyRate / (1 - Math.Pow(1 + monthlyRate, -n));
            return decimal.Round((decimal)payment, 2);
        }
    }
}
