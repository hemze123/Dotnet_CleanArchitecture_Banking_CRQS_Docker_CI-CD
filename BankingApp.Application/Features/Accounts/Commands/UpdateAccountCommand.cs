using System;
using BankingApp.Application.DTOs;
using BankingApp.Domain.Enums;
using MediatR;

namespace BankingApp.Application.Features.Accounts.Commands
{
    public class UpdateAccountCommand : IRequest<AccountDto>
    {
        public Guid AccountId { get; set; }
        public AccountType AccountType { get; set; }
    }
}
