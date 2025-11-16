using System;
using BankingApp.Domain.Enums;

namespace BankingApp.Application.DTOs
{
    public class LoanDto
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public decimal Principal { get; set; }
        public decimal InterestRate { get; set; }
        public LoanStatus Status { get; set; }
        public DateTime StartDate { get; set; }
        public int TermInMonths { get; set; }
    }
}
