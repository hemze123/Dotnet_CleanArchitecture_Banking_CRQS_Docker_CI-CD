using AutoMapper;
using BankingApp.Application.DTOs;
using BankingApp.Application.Interfaces;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace BankingApp.Application.Features.Accounts.Queries
{
    public class GetAccountByIdQueryHandler : IRequestHandler<GetAccountByIdQuery, AccountDto?>
    {
        private readonly IAccountRepository _accountRepository;
        private readonly IMapper _mapper;

        public GetAccountByIdQueryHandler(IAccountRepository accountRepository, IMapper mapper)
        {
            _accountRepository = accountRepository;
            _mapper = mapper;
        }

        public async Task<AccountDto?> Handle(GetAccountByIdQuery request, CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByIdAsync(request.AccountId);
            return account is null ? null : _mapper.Map<AccountDto>(account);
        }
    }
}

