using AutoMapper;
using BankingApp.Application.DTOs;
using BankingApp.Application.Interfaces;
using BankingApp.Domain.Entities;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace BankingApp.Application.Features.Transactions.Commands
{
    public class ProcessTransactionCommandHandler : IRequestHandler<ProcessTransactionCommand, TransactionDto>
    {
        private readonly IAccountRepository _accountRepo;
        private readonly ITransactionRepository _txRepo;
        private readonly BankingApp.Domain.Interfaces.IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public ProcessTransactionCommandHandler(IAccountRepository accountRepo, ITransactionRepository txRepo, BankingApp.Domain.Interfaces.IUnitOfWork uow, IMapper mapper)
        {
            _accountRepo = accountRepo; _txRepo = txRepo; _uow = uow; _mapper = mapper;
        }

        public async Task<TransactionDto> Handle(ProcessTransactionCommand request, CancellationToken cancellationToken)
        {
            var account = await _accountRepo.GetByIdAsync(request.AccountId) ?? throw new Exception("Account not found");

            if (string.Equals(request.TransactionType, "Deposit", StringComparison.OrdinalIgnoreCase))
            {
                account.Deposit(request.Amount);
            }
            else if (string.Equals(request.TransactionType, "Withdrawal", StringComparison.OrdinalIgnoreCase))
            {
                account.Withdraw(request.Amount);
            }
            else
            {
                throw new Exception("Unsupported transaction type");
            }

            await _uow.CompleteAsync();

            // Return latest transaction on account (the one we just added)
            var tx = System.Linq.Enumerable.Last(account.Transactions);
            return _mapper.Map<TransactionDto>(tx);
        }
    }
}

