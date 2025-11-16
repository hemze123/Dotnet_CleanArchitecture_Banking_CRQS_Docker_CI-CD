using System;
using BankingApp.Application.DTOs;
using MediatR;

namespace BankingApp.Application.Features.Customers.Commands
{
    public class UpdateCustomerCommand : IRequest<CustomerDto>
    {
        public Guid CustomerId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
    }
}
