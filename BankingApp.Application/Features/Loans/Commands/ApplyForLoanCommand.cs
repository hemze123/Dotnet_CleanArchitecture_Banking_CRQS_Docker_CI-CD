using System;
using BankingApp.Application.DTOs;
using MediatR;

namespace BankingApp.Application.Features.Loans.Commands
{
    public class ApplyForLoanCommand : IRequest<LoanDto>
    {
        public Guid CustomerId { get; set; }
        public decimal Principal { get; set; }
        public decimal InterestRate { get; set; }
        public int TermInMonths { get; set; }
    }
}
