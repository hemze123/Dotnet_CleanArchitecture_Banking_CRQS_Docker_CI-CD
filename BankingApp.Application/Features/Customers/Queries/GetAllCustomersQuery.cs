using System.Collections.Generic;
using BankingApp.Application.DTOs;
using MediatR;

namespace BankingApp.Application.Features.Customers.Queries
{
    public class GetAllCustomersQuery : IRequest<IReadOnlyList<CustomerDto>>
    {
    }
}
