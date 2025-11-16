using BankingApp.Domain.Common;
using BankingApp.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace BankingApp.Domain.Entities
{
    public class Customer : BaseEntity, IAggregateRoot
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }

        public ICollection<Account> Accounts { get; private set; } = new List<Account>();

        public void SetName(string firstName, string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
            {
                throw new DomainException("First name is required.");
            }
            if (string.IsNullOrWhiteSpace(lastName))
            {
                throw new DomainException("Last name is required.");
            }
            if (firstName.Length > 100)
            {
                throw new DomainException("First name exceeds maximum length of 100 characters.");
            }
            if (lastName.Length > 100)
            {
                throw new DomainException("Last name exceeds maximum length of 100 characters.");
            }

            FirstName = firstName.Trim();
            LastName = lastName.Trim();
        }

        public void UpdateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new DomainException("Email is required.");
            }
            email = email.Trim();
            if (email.Length > 150)
            {
                throw new DomainException("Email exceeds maximum length of 150 characters.");
            }

            var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase))
            {
                throw new DomainException("Email format is invalid.");
            }

            Email = email;
        }

        public void UpdatePhone(string? phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                PhoneNumber = null;
                return;
            }

            var trimmed = phoneNumber.Trim();
            var normalized = new string(trimmed.Where(char.IsDigit).ToArray());
            if (normalized.Length < 7 || normalized.Length > 20)
            {
                throw new DomainException("Phone number length is invalid.");
            }

            PhoneNumber = trimmed;
        }

        public void AddAccount(Account account)
        {
            if (account == null)
            {
                throw new DomainException("Account cannot be null.");
            }
            if (Accounts.Any(a => a.Id == account.Id))
            {
                return;
            }
            account.Customer = this;
            account.CustomerId = Id;
            Accounts.Add(account);
        }

        public void RemoveAccount(Guid accountId)
        {
            var account = Accounts.FirstOrDefault(a => a.Id == accountId);
            if (account == null)
            {
                throw new DomainException("Account not found for this customer.");
            }

            Accounts.Remove(account);
            account.Customer = null;
        }
    }
}
