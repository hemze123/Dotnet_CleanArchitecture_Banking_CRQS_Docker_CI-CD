using BankingApp.Domain.Common;
using System;
using System.Text.RegularExpressions;

namespace BankingApp.Domain.ValueObjects
{
    public sealed class Email : IEquatable<Email>
    {
        public string Value { get; }

        private Email(string value)
        {
            Value = value;
        }

        public static Email Create(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                throw new DomainException("Email is required.");
            }

            var email = input.Trim();
            if (email.Length > 150)
            {
                throw new DomainException("Email exceeds maximum length of 150 characters.");
            }

            var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase))
            {
                throw new DomainException("Email format is invalid.");
            }

            return new Email(email);
        }

        public override string ToString() => Value;

        public override bool Equals(object? obj) => Equals(obj as Email);

        public bool Equals(Email? other) => other is not null && string.Equals(Value, other.Value, StringComparison.OrdinalIgnoreCase);

        public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Value);

        public static implicit operator string(Email email) => email.Value;

        public static implicit operator Email(string input) => Create(input);
    }
}

