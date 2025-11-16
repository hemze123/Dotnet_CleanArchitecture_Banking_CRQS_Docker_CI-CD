using AutoMapper;
using BankingApp.Application.DTOs;
using BankingApp.Application.Interfaces;
using BankingApp.Domain.Entities;
using BankingApp.Domain.Interfaces; // Added this line
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace BankingApp.Application.Features.Accounts.Commands
{
    public class CreateAccountCommandHandler : IRequestHandler<CreateAccountCommand, AccountDto>
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateAccountCommandHandler(IAccountRepository accountRepository, ICustomerRepository customerRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _accountRepository = accountRepository;
            _customerRepository = customerRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<AccountDto> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
        {
            var customer = await _customerRepository.GetByIdAsync(request.CustomerId);
            if (customer == null)
            {
                // In a real app, we would use a more specific exception
                throw new System.Exception("Customer not found");
            }

            var account = new Account
            {
                CustomerId = request.CustomerId,
                AccountType = request.AccountType,
                AccountNumber = "ACC" + new System.Random().Next(100000, 999999).ToString() // Placeholder
            };

            if (request.InitialDeposit > 0)
            {
                account.Deposit(request.InitialDeposit);
            }

            await _accountRepository.AddAsync(account);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<AccountDto>(account);
        }
    }
}
