using System;

namespace BankingApp.Domain.Events
{
    public class TransactionProcessedEvent
    {
        public Guid TransactionId { get; }
        public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
        public TransactionProcessedEvent(Guid transactionId) => TransactionId = transactionId;
    }
}
