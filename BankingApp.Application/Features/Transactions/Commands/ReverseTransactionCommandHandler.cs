using AutoMapper;
using BankingApp.Application.DTOs;
using BankingApp.Application.Interfaces;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace BankingApp.Application.Features.Transactions.Commands
{
    public class ReverseTransactionCommandHandler : IRequestHandler<ReverseTransactionCommand, TransactionDto>
    {
        private readonly ITransactionRepository _txRepo;
        private readonly IMapper _mapper;

        public ReverseTransactionCommandHandler(ITransactionRepository txRepo, IMapper mapper)
        {
            _txRepo = txRepo; _mapper = mapper;
        }

        public async Task<TransactionDto> Handle(ReverseTransactionCommand request, CancellationToken cancellationToken)
        {
            var tx = await _txRepo.GetByIdAsync(request.TransactionId) ?? throw new Exception("Transaction not found");
            // No domain reversal support; just echo back for demo
            return _mapper.Map<TransactionDto>(tx);
        }
    }
}

