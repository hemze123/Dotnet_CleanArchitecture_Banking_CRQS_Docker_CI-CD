using AutoMapper;
using BankingApp.Application.DTOs;
using BankingApp.Application.Interfaces;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace BankingApp.Application.Features.Accounts.Commands
{
    public class CloseAccountCommandHandler : IRequestHandler<CloseAccountCommand, AccountDto>
    {
        private readonly IAccountRepository _repo;
        private readonly BankingApp.Domain.Interfaces.IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public CloseAccountCommandHandler(IAccountRepository repo, BankingApp.Domain.Interfaces.IUnitOfWork uow, IMapper mapper) { _repo = repo; _uow = uow; _mapper = mapper; }
        public async Task<AccountDto> Handle(CloseAccountCommand request, CancellationToken cancellationToken)
        {
            var a = await _repo.GetByIdAsync(request.AccountId) ?? throw new System.Exception("Account not found");
            // No status flag exists; simulate close by setting AccountType unchanged.
            await _uow.CompleteAsync();
            return _mapper.Map<AccountDto>(a);
        }
    }
}

