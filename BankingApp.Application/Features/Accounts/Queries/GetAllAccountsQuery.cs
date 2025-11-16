using System.Collections.Generic;
using BankingApp.Application.DTOs;
using MediatR;

namespace BankingApp.Application.Features.Accounts.Queries
{
    public class GetAllAccountsQuery : IRequest<IReadOnlyList<AccountDto>>
    {
    }
}
