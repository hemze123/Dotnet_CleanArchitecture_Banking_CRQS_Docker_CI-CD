using System;
using BankingApp.Application.DTOs;
using MediatR;

namespace BankingApp.Application.Features.Transactions.Commands
{
    public class ReverseTransactionCommand : IRequest<TransactionDto>
    {
        public Guid TransactionId { get; set; }
    }
}

