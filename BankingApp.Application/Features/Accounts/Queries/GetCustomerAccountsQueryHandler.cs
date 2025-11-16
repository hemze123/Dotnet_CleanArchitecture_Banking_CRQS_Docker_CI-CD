using AutoMapper;
using BankingApp.Application.DTOs;
using BankingApp.Application.Interfaces;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BankingApp.Application.Features.Accounts.Queries
{
    public class GetCustomerAccountsQueryHandler : IRequestHandler<GetCustomerAccountsQuery, IReadOnlyList<AccountDto>>
    {
        private readonly IAccountRepository _repo;
        private readonly IMapper _mapper;
        public GetCustomerAccountsQueryHandler(IAccountRepository repo, IMapper mapper) { _repo = repo; _mapper = mapper; }

        public async Task<IReadOnlyList<AccountDto>> Handle(GetCustomerAccountsQuery request, CancellationToken cancellationToken)
        {
            var all = await _repo.ListAllAsync();
            return all.Where(a => a.CustomerId == request.CustomerId).Select(_mapper.Map<AccountDto>).ToList();
        }
    }
}

