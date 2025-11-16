using System;

namespace BankingApp.API.DTOs.Requests
{
    public class ApplyForLoanRequest
    {
        public Guid CustomerId { get; set; }
        public decimal Principal { get; set; }
        public decimal InterestRate { get; set; }
        public int TermInMonths { get; set; }
    }
}
