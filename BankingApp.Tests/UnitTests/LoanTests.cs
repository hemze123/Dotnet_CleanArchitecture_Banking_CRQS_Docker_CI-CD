using BankingApp.Domain.Entities;
using BankingApp.Domain.Enums;
using BankingApp.Domain.Common;
using System;

namespace BankingApp.Tests.UnitTests
{
    public class LoanTests
    {
        [Fact]
        public void Loan_CanBeCreatedAndPropertiesSet()
        {
            // Arrange
            var customerId = Guid.NewGuid();
            var principal = 10000m;
            var interestRate = 0.05m;
            var term = 36;

            // Act
            var loan = new Loan
            {
                CustomerId = customerId,
                Principal = principal,
                InterestRate = interestRate,
                Status = LoanStatus.Pending,
                StartDate = DateTime.UtcNow,
                TermInMonths = term
            };

            // Assert
            Assert.Equal(customerId, loan.CustomerId);
            Assert.Equal(principal, loan.Principal);
            Assert.Equal(interestRate, loan.InterestRate);
            Assert.Equal(LoanStatus.Pending, loan.Status);
            Assert.Equal(term, loan.TermInMonths);
        }

        [Fact]
        public void Approve_ChangesStatusToApproved_WhenStatusIsPending()
        {
            // Arrange
            var loan = new Loan { Status = LoanStatus.Pending };

            // Act
            loan.Approve();

            // Assert
            Assert.Equal(LoanStatus.Approved, loan.Status);
        }

        [Theory]
        [InlineData(LoanStatus.Approved)]
        [InlineData(LoanStatus.Rejected)]
        [InlineData(LoanStatus.PaidOff)]
        public void Approve_ThrowsDomainException_WhenStatusIsNotPending(LoanStatus initialStatus)
        {
            // Arrange
            var loan = new Loan { Status = initialStatus };

            // Act & Assert
            var exception = Assert.Throws<DomainException>(() => loan.Approve());
            Assert.Equal("Only pending loans can be approved.", exception.Message);
        }

        [Fact]
        public void Reject_ChangesStatusToRejected_WhenStatusIsPending()
        {
            // Arrange
            var loan = new Loan { Status = LoanStatus.Pending };

            // Act
            loan.Reject();

            // Assert
            Assert.Equal(LoanStatus.Rejected, loan.Status);
        }

        [Theory]
        [InlineData(LoanStatus.Approved)]
        [InlineData(LoanStatus.Rejected)]
        [InlineData(LoanStatus.PaidOff)]
        public void Reject_ThrowsDomainException_WhenStatusIsNotPending(LoanStatus initialStatus)
        {
            // Arrange
            var loan = new Loan { Status = initialStatus };

            // Act & Assert
            var exception = Assert.Throws<DomainException>(() => loan.Reject());
            Assert.Equal("Only pending loans can be rejected.", exception.Message);
        }
    }
}