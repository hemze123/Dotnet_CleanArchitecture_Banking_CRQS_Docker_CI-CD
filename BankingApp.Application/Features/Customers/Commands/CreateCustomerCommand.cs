using BankingApp.Application.DTOs;
using MediatR;

namespace BankingApp.Application.Features.Customers.Commands
{
    public class CreateCustomerCommand : IRequest<CustomerDto>
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
    }
}
