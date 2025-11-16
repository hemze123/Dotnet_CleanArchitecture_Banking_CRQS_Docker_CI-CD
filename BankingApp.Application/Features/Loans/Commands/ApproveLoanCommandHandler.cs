using AutoMapper;
using BankingApp.Application.DTOs;
using BankingApp.Application.Interfaces;
using BankingApp.Domain.Common;
using BankingApp.Domain.Interfaces;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace BankingApp.Application.Features.Loans.Commands
{
    public class ApproveLoanCommandHandler : IRequestHandler<ApproveLoanCommand, LoanDto>
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ApproveLoanCommandHandler(ILoanRepository loanRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _loanRepository = loanRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<LoanDto> Handle(ApproveLoanCommand request, CancellationToken cancellationToken)
        {
            var loan = await _loanRepository.GetByIdAsync(request.LoanId);
            if (loan is null)
            {
                throw new Exception("Loan not found");
            }

            loan.Approve();
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<LoanDto>(loan);
        }
    }
}
