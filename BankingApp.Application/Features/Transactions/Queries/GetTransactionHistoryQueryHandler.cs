using AutoMapper;
using BankingApp.Application.DTOs;
using BankingApp.Application.Interfaces;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BankingApp.Application.Features.Transactions.Queries
{
    public class GetTransactionHistoryQueryHandler : IRequestHandler<GetTransactionHistoryQuery, IReadOnlyList<TransactionDto>>
    {
        private readonly ITransactionRepository _repo;
        private readonly IMapper _mapper;
        public GetTransactionHistoryQueryHandler(ITransactionRepository repo, IMapper mapper)
        {
            _repo = repo; _mapper = mapper;
        }

        public async Task<IReadOnlyList<TransactionDto>> Handle(GetTransactionHistoryQuery request, CancellationToken cancellationToken)
        {
            var all = await _repo.ListAllAsync();
            return all.Where(t => t.AccountId == request.AccountId).Select(_mapper.Map<TransactionDto>).ToList();
        }
    }
}

