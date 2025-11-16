using System;

namespace BankingApp.API.DTOs.Requests
{
    public class ProcessTransactionRequest
    {
        public Guid AccountId { get; set; }
        public string TransactionType { get; set; } = "Deposit";
        public decimal Amount { get; set; }
        public string? Description { get; set; }
    }
}
