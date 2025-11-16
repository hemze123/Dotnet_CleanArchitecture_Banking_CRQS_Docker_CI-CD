using System;
using BankingApp.Application.DTOs;
using MediatR;

namespace BankingApp.Application.Features.Transactions.Commands
{
    public class ProcessTransactionCommand : IRequest<TransactionDto>
    {
        public Guid AccountId { get; set; }
        public string TransactionType { get; set; } = "Deposit";
        public decimal Amount { get; set; }
        public string? Description { get; set; }
    }
}

