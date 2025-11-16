using System;

namespace BankingApp.Application.DTOs
{
    public class AccountDto
    {
        public Guid Id { get; set; }
        public string? AccountNumber { get; set; }
        public string? AccountType { get; set; }
        public decimal Balance { get; set; }
    }
}
