using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistence;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Accounts;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions;
using Microsoft.Extensions.DependencyInjection;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Services;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services, string systemPassword)
    {
        services.AddScoped<ISessionService>(provider =>
            new SessionService(
                provider.GetRequiredService<IPersistenceContext>(),
                systemPassword));

        services.AddScoped<IAccountService, AccountService>();

        return services;
    }
}
