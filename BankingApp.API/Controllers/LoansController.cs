using BankingApp.Application.Features.Loans.Commands;
using BankingApp.Application.Features.Loans.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace BankingApp.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class LoansController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LoansController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Apply([FromBody] ApplyForLoanCommand command)
        {
            var dto = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var dto = await _mediator.Send(new GetLoanByIdQuery { LoanId = id });
            if (dto is null) return NotFound();
            return Ok(dto);
        }

        [HttpPost("{id}/approve")]
        public async Task<IActionResult> Approve(Guid id)
        {
            var dto = await _mediator.Send(new ApproveLoanCommand { LoanId = id });
            return Ok(dto);
        }

        [HttpPost("{id}/close")]
        public async Task<IActionResult> Close(Guid id)
        {
            var dto = await _mediator.Send(new CloseLoanCommand { LoanId = id });
            return Ok(dto);
        }

        [HttpGet("customer/{customerId}/active")]
        public async Task<IActionResult> GetActiveByCustomer(Guid customerId)
        {
            var list = await _mediator.Send(new GetActiveLoansQuery { CustomerId = customerId });
            return Ok(list);
        }
    }
}
