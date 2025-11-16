using System;
using BankingApp.Application.DTOs;
using MediatR;

namespace BankingApp.Application.Features.Transactions.Queries
{
    public class GetTransactionByIdQuery : IRequest<TransactionDto?>
    {
        public Guid TransactionId { get; set; }
    }
}

