using BankingApp.Application.DTOs;
using BankingApp.Domain.Enums;
using MediatR;
using System;

namespace BankingApp.Application.Features.Accounts.Commands
{
    public class CreateAccountCommand : IRequest<AccountDto>
    {
        public Guid CustomerId { get; set; }
        public AccountType AccountType { get; set; }
        public decimal InitialDeposit { get; set; }
    }
}
