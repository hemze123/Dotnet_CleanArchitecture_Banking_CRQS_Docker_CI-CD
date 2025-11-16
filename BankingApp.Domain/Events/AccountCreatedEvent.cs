using System;

namespace BankingApp.Domain.Events
{
    public class AccountCreatedEvent
    {
        public Guid AccountId { get; }
        public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
        public AccountCreatedEvent(Guid accountId) => AccountId = accountId;
    }
}
