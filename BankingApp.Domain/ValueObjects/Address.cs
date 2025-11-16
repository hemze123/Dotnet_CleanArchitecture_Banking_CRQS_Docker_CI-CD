using BankingApp.Domain.Common;
using System;

namespace BankingApp.Domain.ValueObjects
{
    public sealed class Address : IEquatable<Address>
    {
        public string Street { get; }
        public string City { get; }
        public string State { get; }
        public string ZipCode { get; }
        public string Country { get; }

        private Address(string street, string city, string state, string zipCode, string country)
        {
            Street = street;
            City = city;
            State = state;
            ZipCode = zipCode;
            Country = country;
        }

        public static Address Create(string street, string city, string state, string zipCode, string country)
        {
            if (string.IsNullOrWhiteSpace(street)) throw new DomainException("Street is required.");
            if (string.IsNullOrWhiteSpace(city)) throw new DomainException("City is required.");
            if (string.IsNullOrWhiteSpace(state)) throw new DomainException("State is required.");
            if (string.IsNullOrWhiteSpace(zipCode)) throw new DomainException("Zip code is required.");
            if (string.IsNullOrWhiteSpace(country)) throw new DomainException("Country is required.");

            street = street.Trim();
            city = city.Trim();
            state = state.Trim();
            zipCode = zipCode.Trim();
            country = country.Trim();

            if (street.Length > 200) throw new DomainException("Street exceeds maximum length of 200 characters.");
            if (city.Length > 100) throw new DomainException("City exceeds maximum length of 100 characters.");
            if (state.Length > 100) throw new DomainException("State exceeds maximum length of 100 characters.");
            if (zipCode.Length > 20) throw new DomainException("Zip code exceeds maximum length of 20 characters.");
            if (country.Length > 100) throw new DomainException("Country exceeds maximum length of 100 characters.");

            return new Address(street, city, state, zipCode, country);
        }

        public override string ToString() => $"{Street}, {City}, {State} {ZipCode}, {Country}";

        public bool Equals(Address? other)
        {
            if (other is null) return false;
            return string.Equals(Street, other.Street, StringComparison.OrdinalIgnoreCase)
                && string.Equals(City, other.City, StringComparison.OrdinalIgnoreCase)
                && string.Equals(State, other.State, StringComparison.OrdinalIgnoreCase)
                && string.Equals(ZipCode, other.ZipCode, StringComparison.OrdinalIgnoreCase)
                && string.Equals(Country, other.Country, StringComparison.OrdinalIgnoreCase);
        }

        public override bool Equals(object? obj) => Equals(obj as Address);
        public override int GetHashCode() => HashCode.Combine(
            StringComparer.OrdinalIgnoreCase.GetHashCode(Street),
            StringComparer.OrdinalIgnoreCase.GetHashCode(City),
            StringComparer.OrdinalIgnoreCase.GetHashCode(State),
            StringComparer.OrdinalIgnoreCase.GetHashCode(ZipCode),
            StringComparer.OrdinalIgnoreCase.GetHashCode(Country));
    }
}

