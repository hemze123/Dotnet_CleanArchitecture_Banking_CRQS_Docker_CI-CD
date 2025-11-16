using System;

namespace BankingApp.API.DTOs.Responses
{
    public class AccountResponse
    {
        public Guid Id { get; set; }
        public string? AccountNumber { get; set; }
        public string? AccountType { get; set; }
        public decimal Balance { get; set; }
    }
}
