using AutoMapper;
using BankingApp.Application.DTOs;
using BankingApp.Application.Interfaces;
using BankingApp.Domain.Entities;
using BankingApp.Domain.Enums;
using BankingApp.Domain.Interfaces;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace BankingApp.Application.Features.Loans.Commands
{
    public class ApplyForLoanCommandHandler : IRequestHandler<ApplyForLoanCommand, LoanDto>
    {
        private readonly ILoanRepository _loanRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ApplyForLoanCommandHandler(ILoanRepository loanRepository, ICustomerRepository customerRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _loanRepository = loanRepository;
            _customerRepository = customerRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<LoanDto> Handle(ApplyForLoanCommand request, CancellationToken cancellationToken)
        {
            var customer = await _customerRepository.GetByIdAsync(request.CustomerId);
            if (customer is null)
            {
                throw new Exception("Customer not found");
            }

            var loan = new Loan
            {
                CustomerId = request.CustomerId,
                Principal = request.Principal,
                InterestRate = request.InterestRate,
                Status = LoanStatus.Pending,
                StartDate = DateTime.UtcNow,
                TermInMonths = request.TermInMonths
            };

            await _loanRepository.AddAsync(loan);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<LoanDto>(loan);
        }
    }
}

