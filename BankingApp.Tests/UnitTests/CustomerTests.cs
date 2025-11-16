using BankingApp.Domain.Common;
using BankingApp.Domain.Entities;
using System;

namespace BankingApp.Tests.UnitTests
{
    public class CustomerTests
    {
        [Fact]
        public void SetName_SetsFirstAndLast_WhenValid()
        {
            var c = new Customer();

            c.SetName("Ada", "Lovelace");

            Assert.Equal("Ada", c.FirstName);
            Assert.Equal("Lovelace", c.LastName);
        }

        [Theory]
        [InlineData(null, "Doe", "First name is required.")]
        [InlineData("", "Doe", "First name is required.")]
        [InlineData("John", null, "Last name is required.")]
        [InlineData("John", "", "Last name is required.")]
        public void SetName_Throws_WhenMissingParts(string? first, string? last, string expected)
        {
            var c = new Customer();

            var ex = Assert.Throws<DomainException>(() => c.SetName(first!, last!));
            Assert.Equal(expected, ex.Message);
        }

        [Fact]
        public void UpdateEmail_SetsEmail_WhenValid()
        {
            var c = new Customer();

            c.UpdateEmail("user@example.com");

            Assert.Equal("user@example.com", c.Email);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("invalid-email")]
        [InlineData("user@nodomain")]
        public void UpdateEmail_Throws_WhenInvalid(string? email)
        {
            var c = new Customer();
            Assert.Throws<DomainException>(() => c.UpdateEmail(email!));
        }

        [Fact]
        public void UpdatePhone_SetsPhone_WhenValid()
        {
            var c = new Customer();
            c.UpdatePhone("+1 (555) 123-4567");

            Assert.Equal("+1 (555) 123-4567", c.PhoneNumber);
        }

        [Fact]
        public void UpdatePhone_AllowsNullOrEmpty_ClearsPhone()
        {
            var c = new Customer();
            c.UpdatePhone(null);
            Assert.Null(c.PhoneNumber);
            c.UpdatePhone("");
            Assert.Null(c.PhoneNumber);
        }

        [Theory]
        [InlineData("123")] // too short
        public void UpdatePhone_Throws_WhenInvalid(string phone)
        {
            var c = new Customer();
            Assert.Throws<DomainException>(() => c.UpdatePhone(phone));
        }

        [Fact]
        public void AddAndRemoveAccount_ManagesAssociation()
        {
            var customer = new Customer();
            var account = new Account { AccountType = BankingApp.Domain.Enums.AccountType.Checking };

            customer.AddAccount(account);

            Assert.Contains(account, customer.Accounts);
            Assert.Equal(customer.Id, account.CustomerId);
            Assert.Equal(customer, account.Customer);

            customer.RemoveAccount(account.Id);
            Assert.DoesNotContain(account, customer.Accounts);
            Assert.Null(account.Customer);
        }
    }
}
