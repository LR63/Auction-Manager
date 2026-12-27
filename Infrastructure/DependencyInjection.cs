using Infrastructure.Persistence;
using Infrastructure.Repositories;

using Microsoft.Extensions.DependencyInjection;

using Domain.Repositories;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<AuctionDbContext>();
        services.AddScoped<IAuctionRepository, AuctionRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        return services;
    }
}