using System;
using BankingApp.Application.DTOs;
using MediatR;

namespace BankingApp.Application.Features.Accounts.Queries
{
    public class GetAccountByIdQuery : IRequest<AccountDto?>
    {
        public Guid AccountId { get; set; }
    }
}

