using System;

namespace BankingApp.Domain.Events
{
    public class CustomerRegisteredEvent
    {
        public Guid CustomerId { get; }
        public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
        public CustomerRegisteredEvent(Guid customerId) => CustomerId = customerId;
    }
}
