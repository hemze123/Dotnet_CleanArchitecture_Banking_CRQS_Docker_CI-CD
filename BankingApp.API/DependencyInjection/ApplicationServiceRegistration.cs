using Microsoft.Extensions.DependencyInjection;
using BankingApp.Application;

namespace BankingApp.API.DependencyInjection
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApiApplication(this IServiceCollection services)
        {
            return services.AddApplicationServices();
        }
    }
}
