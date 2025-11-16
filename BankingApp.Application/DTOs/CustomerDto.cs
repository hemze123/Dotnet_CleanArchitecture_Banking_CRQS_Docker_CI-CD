using System;

namespace BankingApp.Application.DTOs
{
    public class CustomerDto
    {
        public Guid Id { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
    }
}
