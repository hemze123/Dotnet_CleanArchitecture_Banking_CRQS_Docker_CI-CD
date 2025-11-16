using System;
using System.Collections.Generic;
using BankingApp.Application.DTOs;
using MediatR;

namespace BankingApp.Application.Features.Transactions.Queries
{
    public class GetTransactionHistoryQuery : IRequest<IReadOnlyList<TransactionDto>>
    {
        public Guid AccountId { get; set; }
    }
}

