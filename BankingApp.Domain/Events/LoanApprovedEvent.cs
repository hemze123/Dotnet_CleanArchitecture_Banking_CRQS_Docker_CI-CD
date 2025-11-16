using System;

namespace BankingApp.Domain.Events
{
    public class LoanApprovedEvent
    {
        public Guid LoanId { get; }
        public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
        public LoanApprovedEvent(Guid loanId) => LoanId = loanId;
    }
}
