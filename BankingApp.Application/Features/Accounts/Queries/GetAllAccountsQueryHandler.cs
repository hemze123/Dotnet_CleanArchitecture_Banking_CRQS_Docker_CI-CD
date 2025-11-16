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
    public class GetAllAccountsQueryHandler : IRequestHandler<GetAllAccountsQuery, IReadOnlyList<AccountDto>>
    {
        private readonly IAccountRepository _repo;
        private readonly IMapper _mapper;
        public GetAllAccountsQueryHandler(IAccountRepository repo, IMapper mapper) { _repo = repo; _mapper = mapper; }
        public async Task<IReadOnlyList<AccountDto>> Handle(GetAllAccountsQuery request, CancellationToken cancellationToken)
        {
            var list = await _repo.ListAllAsync();
            return list.Select(_mapper.Map<AccountDto>).ToList();
        }
    }
}

