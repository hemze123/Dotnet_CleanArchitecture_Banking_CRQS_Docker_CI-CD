using System;

namespace BankingApp.Infrastructure.Identity
{
    public class JwtTokenGenerator
    {
        public string Generate(string userId, DateTime expiresUtc)
        {
            // Placeholder: return a pseudo token. Replace with real JWT implementation when needed.
            var payload = $"uid:{userId};exp:{expiresUtc:o};nonce:{Guid.NewGuid()}";
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(payload));
        }
    }
}
