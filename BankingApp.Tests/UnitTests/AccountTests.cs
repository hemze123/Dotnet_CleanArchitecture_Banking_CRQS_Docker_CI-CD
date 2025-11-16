using BankingApp.Domain.Entities;
using BankingApp.Domain.Common;
using System;

namespace BankingApp.Tests.UnitTests
{
    public class AccountTests
    {
        [Fact]
        public void Deposit_AddsToBalance_WhenAmountIsPositive()
        {
            // Arrange
            var account = new Account { AccountType = Domain.Enums.AccountType.Savings };
            var initialBalance = account.Balance;
            var depositAmount = 100.0m;

            // Act
            account.Deposit(depositAmount);

            // Assert
            Assert.Equal(initialBalance + depositAmount, account.Balance);
        }

        [Fact]
        public void Withdraw_SubtractsFromBalance_WhenFundsAreSufficient()
        {
            // Arrange
            var account = new Account { AccountType = Domain.Enums.AccountType.Savings };
            account.Deposit(200.0m);
            var initialBalance = account.Balance;
            var withdrawalAmount = 50.0m;

            // Act
            account.Withdraw(withdrawalAmount);

            // Assert
            Assert.Equal(initialBalance - withdrawalAmount, account.Balance);
        }

        [Fact]
        public void Withdraw_ThrowsDomainException_WhenInsufficientFunds()
        {
            // Arrange
            var account = new Account { AccountType = Domain.Enums.AccountType.Savings };
            account.Deposit(50.0m);
            var withdrawalAmount = 100.0m;

            // Act & Assert
            var exception = Assert.Throws<DomainException>(() => account.Withdraw(withdrawalAmount));
            Assert.Equal("Insufficient funds.", exception.Message);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void Deposit_ThrowsDomainException_WhenAmountIsNotPositive(decimal depositAmount)
        {
            // Arrange
            var account = new Account { AccountType = Domain.Enums.AccountType.Savings };

            // Act & Assert
            var exception = Assert.Throws<DomainException>(() => account.Deposit(depositAmount));
            Assert.Equal("Deposit amount must be positive.", exception.Message);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void Withdraw_ThrowsDomainException_WhenAmountIsNotPositive(decimal withdrawalAmount)
        {
            // Arrange
            var account = new Account { AccountType = Domain.Enums.AccountType.Savings };
            account.Deposit(100.0m);

            // Act & Assert
            var exception = Assert.Throws<DomainException>(() => account.Withdraw(withdrawalAmount));
            Assert.Equal("Withdrawal amount must be positive.", exception.Message);
        }

        [Fact]
        public void TransferTo_MovesFunds_AndCreatesTransferTransactions()
        {
            // Arrange
            var source = new Account { AccountType = Domain.Enums.AccountType.Checking };
            var target = new Account { AccountType = Domain.Enums.AccountType.Checking };
            source.Deposit(200m); // creates a deposit transaction on source

            // Act
            source.TransferTo(target, 75m, "Rent");

            // Assert balances
            Assert.Equal(125m, source.Balance);
            Assert.Equal(75m, target.Balance);

            // Assert transactions
            Assert.Contains(source.Transactions, t => t.TransactionType == Domain.Enums.TransactionType.Transfer && t.Amount == 75m);
            Assert.Contains(target.Transactions, t => t.TransactionType == Domain.Enums.TransactionType.Transfer && t.Amount == 75m);
        }

        [Fact]
        public void TransferTo_Throws_WhenInsufficientFunds()
        {
            var source = new Account { AccountType = Domain.Enums.AccountType.Checking };
            var target = new Account { AccountType = Domain.Enums.AccountType.Checking };

            var ex = Assert.Throws<DomainException>(() => source.TransferTo(target, 10m));
            Assert.Equal("Insufficient funds.", ex.Message);
        }
    }
}
