using System;
using BankingApp.Application.DTOs;
using MediatR;

namespace BankingApp.Application.Features.Accounts.Commands
{
    public class CloseAccountCommand : IRequest<AccountDto>
    {
        public Guid AccountId { get; set; }
    }
}
