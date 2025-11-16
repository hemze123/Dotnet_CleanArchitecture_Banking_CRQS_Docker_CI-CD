using System;
using System.Collections.Generic;
using BankingApp.Application.DTOs;
using MediatR;

namespace BankingApp.Application.Features.Loans.Queries
{
    public class GetActiveLoansQuery : IRequest<IReadOnlyList<LoanDto>>
    {
        public Guid CustomerId { get; set; }
    }
}
