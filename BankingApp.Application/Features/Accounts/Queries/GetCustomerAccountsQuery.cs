using System;
using System.Collections.Generic;
using BankingApp.Application.DTOs;
using MediatR;

namespace BankingApp.Application.Features.Accounts.Queries
{
    public class GetCustomerAccountsQuery : IRequest<IReadOnlyList<AccountDto>>
    {
        public Guid CustomerId { get; set; }
    }
}
