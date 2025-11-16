using AutoMapper;
using BankingApp.Application.DTOs;
using BankingApp.Application.Interfaces;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace BankingApp.Application.Features.Transactions.Queries
{
    public class GetTransactionByIdQueryHandler : IRequestHandler<GetTransactionByIdQuery, TransactionDto?>
    {
        private readonly ITransactionRepository _repo;
        private readonly IMapper _mapper;
        public GetTransactionByIdQueryHandler(ITransactionRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<TransactionDto?> Handle(GetTransactionByIdQuery request, CancellationToken cancellationToken)
        {
            var tx = await _repo.GetByIdAsync(request.TransactionId);
            return tx is null ? null : _mapper.Map<TransactionDto>(tx);
        }
    }
}

