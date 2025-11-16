using AutoMapper;
using BankingApp.Application.DTOs;
using BankingApp.Application.Interfaces;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace BankingApp.Application.Features.Customers.Commands
{
    public class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerCommand, CustomerDto>
    {
        private readonly ICustomerRepository _repo;
        private readonly BankingApp.Domain.Interfaces.IUnitOfWork _uow;
        private readonly IMapper _mapper;
        public UpdateCustomerCommandHandler(ICustomerRepository repo, BankingApp.Domain.Interfaces.IUnitOfWork uow, IMapper mapper)
        { _repo = repo; _uow = uow; _mapper = mapper; }

        public async Task<CustomerDto> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
        {
            var c = await _repo.GetByIdAsync(request.CustomerId) ?? throw new System.Exception("Customer not found");
            c.SetName(request.FirstName, request.LastName);
            c.UpdateEmail(request.Email);
            c.UpdatePhone(request.PhoneNumber);
            await _uow.CompleteAsync();
            return _mapper.Map<CustomerDto>(c);
        }
    }
}

