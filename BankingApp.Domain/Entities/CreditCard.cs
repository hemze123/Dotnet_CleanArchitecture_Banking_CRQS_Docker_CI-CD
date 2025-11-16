using System;
using BankingApp.Domain.Common;
using BankingApp.Domain.Enums;
using BankingApp.Domain.Interfaces;

namespace BankingApp.Domain.Entities
{
    public class CreditCard : BaseEntity, IAggregateRoot
    {
        public Guid CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public CardType CardType { get; set; }
        public string Last4 { get; set; } = string.Empty;
        public DateTime Expiry { get; set; }
    }
}
