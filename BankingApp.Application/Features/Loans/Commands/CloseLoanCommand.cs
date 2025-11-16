using System;
using BankingApp.Application.DTOs;
using MediatR;

namespace BankingApp.Application.Features.Loans.Commands
{
    public class CloseLoanCommand : IRequest<LoanDto>
    {
        public Guid LoanId { get; set; }
    }
}
