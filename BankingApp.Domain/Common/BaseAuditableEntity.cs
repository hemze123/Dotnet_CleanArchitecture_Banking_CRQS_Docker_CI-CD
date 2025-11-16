using System;

namespace BankingApp.Domain.Common
{
    public abstract class BaseAuditableEntity : BaseEntity, Interfaces.IAuditableEntity
    {
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAtUtc { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
