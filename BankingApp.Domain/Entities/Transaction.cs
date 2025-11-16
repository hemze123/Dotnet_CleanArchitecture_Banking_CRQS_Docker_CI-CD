using BankingApp.Domain.Common;
using BankingApp.Domain.Enums;
using BankingApp.Domain.Interfaces;
using System;
using System.Linq;

namespace BankingApp.Domain.Entities
{
    public class Transaction : BaseEntity, IAggregateRoot
    {
        public Guid AccountId { get; set; }
        public Account? Account { get; set; }
        public TransactionType TransactionType { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public string? Description { get; set; }

        public static Transaction Create(Guid accountId, TransactionType type, decimal amount, string? description = null, DateTime? date = null)
        {
            var tx = new Transaction
            {
                AccountId = accountId,
                TransactionType = type
            };
            tx.SetAmount(amount);
            tx.SetDescription(description);
            tx.SetDate(date);
            return tx;
        }

        public static Transaction CreateDeposit(Guid accountId, decimal amount, string? description = null, DateTime? date = null)
            => Create(accountId, TransactionType.Deposit, amount, description, date);

        public static Transaction CreateWithdrawal(Guid accountId, decimal amount, string? description = null, DateTime? date = null)
            => Create(accountId, TransactionType.Withdrawal, amount, description, date);

        public void AttachTo(Account account)
        {
            if (account == null)
            {
                throw new DomainException("Account cannot be null.");
            }
            Account = account;
            AccountId = account.Id;
        }

        public void SetAmount(decimal amount)
        {
            if (amount <= 0)
            {
                throw new DomainException("Transaction amount must be positive.");
            }
            Amount = amount;
        }

        public void SetDate(DateTime? date = null)
        {
            var d = date?.ToUniversalTime() ?? DateTime.UtcNow;
            TransactionDate = d;
        }

        public void SetDescription(string? description)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                Description = null;
                return;
            }
            var trimmed = description.Trim();
            if (trimmed.Length > 500)
            {
                throw new DomainException("Description exceeds maximum length of 500 characters.");
            }
            Description = trimmed;
        }
    }
}
