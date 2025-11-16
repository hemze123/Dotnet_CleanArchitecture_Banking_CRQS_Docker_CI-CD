using System;

namespace BankingApp.Domain.Common
{
    public static class Guard
    {
        public static T AgainstNull<T>(T value, string name) where T : class
        {
            if (value is null) throw new DomainException($"{name} cannot be null.");
            return value;
        }

        public static string AgainstNullOrWhiteSpace(string? value, string name, int? maxLength = null)
        {
            if (string.IsNullOrWhiteSpace(value)) throw new DomainException($"{name} is required.");
            var trimmed = value.Trim();
            if (maxLength.HasValue && trimmed.Length > maxLength.Value) throw new DomainException($"{name} exceeds maximum length of {maxLength}.");
            return trimmed;
        }

        public static decimal AgainstNonPositive(decimal value, string name)
        {
            if (value <= 0) throw new DomainException($"{name} must be positive.");
            return value;
        }
    }
}
