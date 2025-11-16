using System;
using BankingApp.Application.DTOs;
using MediatR;

namespace BankingApp.Application.Features.Customers.Queries
{
    public class GetCustomerByIdQuery : IRequest<CustomerDto?>
    {
        public Guid CustomerId { get; set; }
    }
}

