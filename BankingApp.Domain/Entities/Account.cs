using BankingApp.Domain.Common;
using BankingApp.Domain.Enums;
using BankingApp.Domain.Interfaces;
using System;
using System.Collections.Generic;

namespace BankingApp.Domain.Entities
{
    public class Account : BaseEntity, IAggregateRoot
    {
        public Guid CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public string? AccountNumber { get; set; }
        public AccountType AccountType { get; set; }
        public decimal Balance { get; private set; }

        public ICollection<Transaction> Transactions { get; private set; } = new List<Transaction>();

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new DomainException("Deposit amount must be positive.");
            }
            Balance += amount;

            var tx = Transaction.CreateDeposit(Id, amount, "Deposit");
            tx.AttachTo(this);
            Transactions.Add(tx);
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new DomainException("Withdrawal amount must be positive.");
            }
            if (Balance < amount)
            {
                throw new DomainException("Insufficient funds.");
            }
            Balance -= amount;

            var tx = Transaction.CreateWithdrawal(Id, amount, "Withdrawal");
            tx.AttachTo(this);
            Transactions.Add(tx);
        }

        public void TransferTo(Account target, decimal amount, string? description = null)
        {
            if (target is null)
            {
                throw new DomainException("Target account cannot be null.");
            }
            if (target.Id == Id)
            {
                throw new DomainException("Cannot transfer to the same account.");
            }
            if (amount <= 0)
            {
                throw new DomainException("Transfer amount must be positive.");
            }
            if (Balance < amount)
            {
                throw new DomainException("Insufficient funds.");
            }

            Balance -= amount;
            target.Balance += amount;

            var outTx = Transaction.Create(Id, Domain.Enums.TransactionType.Transfer, amount, description ?? "Transfer to account");
            outTx.AttachTo(this);
            Transactions.Add(outTx);

            var inTx = Transaction.Create(target.Id, Domain.Enums.TransactionType.Transfer, amount, description ?? "Transfer from account");
            inTx.AttachTo(target);
            target.Transactions.Add(inTx);
        }
    }
}
