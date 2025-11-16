using BankingApp.Domain.Common;
using BankingApp.Domain.Enums;
using BankingApp.Domain.Interfaces;
using System;

namespace BankingApp.Domain.Entities
{
    public class Loan : BaseEntity, IAggregateRoot
    {
        public Guid CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public decimal Principal { get; set; }
        public decimal InterestRate { get; set; }
        public LoanStatus Status { get; set; }
        public DateTime StartDate { get; set; }
        public int TermInMonths { get; set; }

        public void Approve()
        {
            if (Status == LoanStatus.Pending)
            {
                Status = LoanStatus.Approved;
            }
            else
            {
                throw new DomainException("Only pending loans can be approved.");
            }
        }

        public void Reject()
        {
            if (Status == LoanStatus.Pending)
            {
                Status = LoanStatus.Rejected;
            }
            else
            {
                throw new DomainException("Only pending loans can be rejected.");
            }
        }

        public void PayOff()
        {
            if (Status == LoanStatus.Approved)
            {
                Status = LoanStatus.PaidOff;
            }
            else
            {
                throw new DomainException("Only approved loans can be paid off.");
            }
        }
    }
}
