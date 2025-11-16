using MediatR;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace BankingApp.Application.Behaviors
{
    public class PerformanceBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var sw = Stopwatch.StartNew();
            var response = await next();
            sw.Stop();
            if (sw.ElapsedMilliseconds > 500)
            {
                System.Console.WriteLine($"Slow request {typeof(TRequest).Name}: {sw.ElapsedMilliseconds}ms");
            }
            return response;
        }
    }
}
