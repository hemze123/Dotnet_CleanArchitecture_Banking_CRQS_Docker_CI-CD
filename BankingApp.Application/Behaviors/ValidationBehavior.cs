using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace BankingApp.Application.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
    {
        public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            // Placeholder: add FluentValidation integration here if needed.
            return next();
        }
    }
}
