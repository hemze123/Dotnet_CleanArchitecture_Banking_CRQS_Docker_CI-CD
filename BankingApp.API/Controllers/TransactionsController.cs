using BankingApp.Application.DTOs;
using BankingApp.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BankingApp.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IAccountRepository _accountRepository;
        private readonly BankingApp.Domain.Interfaces.IUnitOfWork _unitOfWork;
        private readonly AutoMapper.IMapper _mapper;

        public TransactionsController(ITransactionRepository transactionRepository, IAccountRepository accountRepository, BankingApp.Domain.Interfaces.IUnitOfWork unitOfWork, AutoMapper.IMapper mapper)
        {
            _transactionRepository = transactionRepository;
            _accountRepository = accountRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var tx = await _transactionRepository.GetByIdAsync(id);
            if (tx is null) return NotFound();
            return Ok(_mapper.Map<TransactionDto>(tx));
        }

        [HttpGet("account/{accountId}")]
        public async Task<IActionResult> GetByAccount(Guid accountId)
        {
            var all = await _transactionRepository.ListAllAsync();
            var list = all.Where(t => t.AccountId == accountId).Select(_mapper.Map<TransactionDto>).ToList();
            return Ok(list);
        }

        public class DepositRequest { public decimal Amount { get; set; } public string? Description { get; set; } }
        public class WithdrawRequest { public decimal Amount { get; set; } public string? Description { get; set; } }
        public class TransferRequest { public Guid TargetAccountId { get; set; } public decimal Amount { get; set; } public string? Description { get; set; } }

        [HttpPost("{accountId}/deposit")]
        public async Task<IActionResult> Deposit(Guid accountId, [FromBody] DepositRequest request)
        {
            var acc = await _accountRepository.GetByIdAsync(accountId);
            if (acc is null) return NotFound("Account not found");
            acc.Deposit(request.Amount);
            await _unitOfWork.CompleteAsync();
            return Ok(_mapper.Map<AccountDto>(acc));
        }

        [HttpPost("{accountId}/withdraw")]
        public async Task<IActionResult> Withdraw(Guid accountId, [FromBody] WithdrawRequest request)
        {
            var acc = await _accountRepository.GetByIdAsync(accountId);
            if (acc is null) return NotFound("Account not found");
            acc.Withdraw(request.Amount);
            await _unitOfWork.CompleteAsync();
            return Ok(_mapper.Map<AccountDto>(acc));
        }

        [HttpPost("{accountId}/transfer")]
        public async Task<IActionResult> Transfer(Guid accountId, [FromBody] TransferRequest request)
        {
            var source = await _accountRepository.GetByIdAsync(accountId);
            if (source is null) return NotFound("Source account not found");
            var target = await _accountRepository.GetByIdAsync(request.TargetAccountId);
            if (target is null) return NotFound("Target account not found");
            source.TransferTo(target, request.Amount, request.Description);
            await _unitOfWork.CompleteAsync();
            return Ok(new { Source = _mapper.Map<AccountDto>(source), Target = _mapper.Map<AccountDto>(target) });
        }
    }
}
