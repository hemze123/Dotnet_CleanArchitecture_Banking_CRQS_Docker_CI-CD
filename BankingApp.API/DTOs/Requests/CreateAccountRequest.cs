using System;

namespace BankingApp.API.DTOs.Requests
{
    public class CreateAccountRequest
    {
        public Guid CustomerId { get; set; }
        public string AccountType { get; set; } = "Checking";
        public decimal InitialDeposit { get; set; }
    }
}
