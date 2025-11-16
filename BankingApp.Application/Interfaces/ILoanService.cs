namespace BankingApp.Application.Interfaces
{
    public interface ILoanService
    {
        decimal CalculateMonthlyPayment(decimal principal, decimal annualInterestRate, int termInMonths);
    }
}
