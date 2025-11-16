using System;
using System.Threading.Tasks;

namespace BankingApp.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        Task<int> CompleteAsync();
    }
}
