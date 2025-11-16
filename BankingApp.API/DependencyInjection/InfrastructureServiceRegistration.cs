using BankingApp.Application.Interfaces;
using BankingApp.Infrastructure.Configurations;
using BankingApp.Infrastructure.Identity;
using BankingApp.Infrastructure.Repositories;
using BankingApp.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BankingApp.API.DependencyInjection
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddApiInfrastructure(this IServiceCollection services)
        {
            // convenience registrations for services used directly by API
            services.AddScoped<EmailService>();
            services.AddScoped<NotificationService>();
            services.AddScoped<LoggingService>();
            services.AddScoped<JwtTokenGenerator>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ILoanService, LoanService>();
            return services;
        }
    }
}
