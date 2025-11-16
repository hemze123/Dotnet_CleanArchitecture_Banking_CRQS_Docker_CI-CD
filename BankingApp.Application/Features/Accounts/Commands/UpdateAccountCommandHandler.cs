using AutoMapper;
using BankingApp.Application.DTOs;
using BankingApp.Application.Interfaces;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace BankingApp.Application.Features.Accounts.Commands
{
    public class UpdateAccountCommandHandler : IRequestHandler<UpdateAccountCommand, AccountDto>
    {
        private readonly IAccountRepository _repo;
        private readonly BankingApp.Domain.Interfaces.IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public UpdateAccountCommandHandler(IAccountRepository repo, BankingApp.Domain.Interfaces.IUnitOfWork uow, IMapper mapper) { _repo = repo; _uow = uow; _mapper = mapper; }
        public async Task<AccountDto> Handle(UpdateAccountCommand request, CancellationToken cancellationToken)
        {
            var a = await _repo.GetByIdAsync(request.AccountId) ?? throw new System.Exception("Account not found");
            a.AccountType = request.AccountType;
            await _uow.CompleteAsync();
            return _mapper.Map<AccountDto>(a);
        }
    }
}

