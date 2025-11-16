using BankingApp.Domain.Common;
using System;

namespace BankingApp.Domain.ValueObjects
{
    public sealed class Money : IEquatable<Money>
    {
        public decimal Amount { get; }
        public string Currency { get; }

        private Money(decimal amount, string currency)
        {
            Amount = amount;
            Currency = currency;
        }

        public static Money Create(decimal amount, string currency = "USD")
        {
            if (string.IsNullOrWhiteSpace(currency))
            {
                throw new DomainException("Currency is required.");
            }
            currency = currency.Trim().ToUpperInvariant();
            if (currency.Length is < 3 or > 6)
            {
                throw new DomainException("Currency code length is invalid.");
            }

            return new Money(amount, currency);
        }

        public Money Add(Money other)
        {
            EnsureSameCurrency(other);
            return new Money(Amount + other.Amount, Currency);
        }

        public Money Subtract(Money other)
        {
            EnsureSameCurrency(other);
            return new Money(Amount - other.Amount, Currency);
        }

        private void EnsureSameCurrency(Money other)
        {
            if (!string.Equals(Currency, other.Currency, StringComparison.OrdinalIgnoreCase))
            {
                throw new DomainException("Currency mismatch.");
            }
        }

        public override string ToString() => $"{Amount:0.00} {Currency}";

        public bool Equals(Money? other) => other is not null && Amount == other.Amount && string.Equals(Currency, other.Currency, StringComparison.OrdinalIgnoreCase);
        public override bool Equals(object? obj) => Equals(obj as Money);
        public override int GetHashCode() => HashCode.Combine(Amount, StringComparer.OrdinalIgnoreCase.GetHashCode(Currency));
    }
}

