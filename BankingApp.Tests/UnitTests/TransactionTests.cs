using BankingApp.Domain.Entities;
using BankingApp.Domain.Enums;
using System;

namespace BankingApp.Tests.UnitTests
{
    public class TransactionTests
    {
        [Fact]
        public void Transaction_CanBeCreatedAndPropertiesSet()
        {
            // Arrange
            var accountId = Guid.NewGuid();
            var transactionType = TransactionType.Deposit;
            var amount = 150.75m;
            var transactionDate = DateTime.UtcNow;
            var description = "Test deposit";

            // Act
            var transaction = new Transaction
            {
                AccountId = accountId,
                TransactionType = transactionType,
                Amount = amount,
                TransactionDate = transactionDate,
                Description = description
            };

            // Assert
            Assert.Equal(accountId, transaction.AccountId);
            Assert.Equal(transactionType, transaction.TransactionType);
            Assert.Equal(amount, transaction.Amount);
            Assert.Equal(transactionDate, transaction.TransactionDate);
            Assert.Equal(description, transaction.Description);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void CreateDeposit_Throws_WhenAmountNotPositive(decimal amount)
        {
            var accountId = Guid.NewGuid();
            Assert.Throws<Domain.Common.DomainException>(() => Transaction.CreateDeposit(accountId, amount));
        }

        [Fact]
        public void SetDescription_Throws_WhenTooLong()
        {
            var accountId = Guid.NewGuid();
            var t = Transaction.CreateDeposit(accountId, 10m);
            var longDesc = new string('x', 501);
            Assert.Throws<Domain.Common.DomainException>(() => t.SetDescription(longDesc));
        }
    }
}
