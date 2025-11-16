using System;
using BankingApp.Application.DTOs;
using MediatR;

namespace BankingApp.Application.Features.Loans.Queries
{
    public class GetLoanByIdQuery : IRequest<LoanDto?>
    {
        public Guid LoanId { get; set; }
    }
}
