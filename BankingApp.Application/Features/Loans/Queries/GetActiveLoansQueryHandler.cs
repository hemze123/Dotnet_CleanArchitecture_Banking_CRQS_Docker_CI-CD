using AutoMapper;
using BankingApp.Application.DTOs;
using BankingApp.Application.Interfaces;
using BankingApp.Domain.Enums;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BankingApp.Application.Features.Loans.Queries
{
    public class GetActiveLoansQueryHandler : IRequestHandler<GetActiveLoansQuery, IReadOnlyList<LoanDto>>
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IMapper _mapper;

        public GetActiveLoansQueryHandler(ILoanRepository loanRepository, IMapper mapper)
        {
            _loanRepository = loanRepository;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<LoanDto>> Handle(GetActiveLoansQuery request, CancellationToken cancellationToken)
        {
            var all = await _loanRepository.ListAllAsync();
            var active = all.Where(l => l.CustomerId == request.CustomerId && l.Status == LoanStatus.Approved).ToList();
            return active.Select(_mapper.Map<LoanDto>).ToList();
        }
    }
}

