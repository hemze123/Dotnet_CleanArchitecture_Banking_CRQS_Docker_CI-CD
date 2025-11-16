using BankingApp.Domain.Common;
using BankingApp.Domain.Interfaces;

namespace BankingApp.Domain.Entities
{
    public class Branch : BaseEntity, IAggregateRoot
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
    }
}
