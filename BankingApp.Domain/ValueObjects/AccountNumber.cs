using BankingApp.Domain.Common;
using System;
using System.Linq;

namespace BankingApp.Domain.ValueObjects
{
    public sealed class AccountNumber : IEquatable<AccountNumber>
    {
        public string Value { get; }

        private AccountNumber(string value)
        {
            Value = value;
        }

        public static AccountNumber Create(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                throw new DomainException("Account number is required.");
            }

            var normalized = new string(input.Where(char.IsLetterOrDigit).ToArray());
            if (normalized.Length < 8 || normalized.Length > 20)
            {
                throw new DomainException("Account number length must be between 8 and 20 characters.");
            }

            return new AccountNumber(normalized);
        }

        public static AccountNumber GenerateRandom(int length = 12)
        {
            if (length < 8 || length > 20) throw new DomainException("Generated account number length must be between 8 and 20.");
            var rng = new Random();
            var chars = Enumerable.Range(0, length)
                .Select(_ => (char)('0' + rng.Next(0, 10)))
                .ToArray();
            return new AccountNumber(new string(chars));
        }

        public override string ToString() => Value;

        public bool Equals(AccountNumber? other) => other is not null && string.Equals(Value, other.Value, StringComparison.Ordinal);
        public override bool Equals(object? obj) => Equals(obj as AccountNumber);
        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value);

        public static implicit operator string(AccountNumber number) => number.Value;
        public static implicit operator AccountNumber(string input) => Create(input);
    }
}

