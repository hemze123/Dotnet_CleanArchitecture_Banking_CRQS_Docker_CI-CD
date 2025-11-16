using System;
using System.Threading.Tasks;
using BankingApp.Application.DTOs;
using BankingApp.Application.Interfaces;
using BankingApp.Infrastructure.Identity;

namespace BankingApp.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly JwtTokenGenerator _jwt;

        public AuthService(JwtTokenGenerator jwt)
        {
            _jwt = jwt;
        }

        public Task<AuthResponseDto> AuthenticateAsync(string username, string password)
        {
            // Demo only: accept any credentials
            var expires = DateTime.UtcNow.AddHours(1);
            var token = _jwt.Generate(username ?? "anonymous", expires);
            return Task.FromResult(new AuthResponseDto
            {
                Token = token,
                ExpiresAtUtc = expires
            });
        }
    }
}

