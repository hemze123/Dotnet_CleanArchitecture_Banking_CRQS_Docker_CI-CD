using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace BankingApp.Application.Behaviors
{
    public class TransactionBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
    {
        private readonly BankingApp.Domain.Interfaces.IUnitOfWork _uow;
        public TransactionBehavior(BankingApp.Domain.Interfaces.IUnitOfWork uow) { _uow = uow; }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var response = await next();
            // In real scenario, wrap in transaction scope; for now ensure changes saved
            await _uow.CompleteAsync();
            return response;
        }
    }
}
