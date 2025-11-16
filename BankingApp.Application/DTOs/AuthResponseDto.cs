using System;

namespace BankingApp.Application.DTOs
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAtUtc { get; set; }
        public string? RefreshToken { get; set; }
    }
}
