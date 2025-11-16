using System;

namespace BankingApp.API.DTOs.Responses
{
    public class LoanResponse
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public decimal Principal { get; set; }
        public decimal InterestRate { get; set; }
        public string? Status { get; set; }
        public DateTime StartDate { get; set; }
        public int TermInMonths { get; set; }
    }
}
