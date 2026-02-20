using Microsoft.EntityFrameworkCore;
using PubService.Application.Interfaces;
using PubService.Application.Services;
using PubService.Domain.Interfaces;
using PubService.Persistence.Data;
using PubService.Persistence.Repositories;

namespace PubService.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))
            .UseSnakeCaseNamingConvention());

        services.AddScoped<IPublicacionRepository, PublicacionRepository>();
        services.AddScoped<IPublicacionService, PublicacionService>();

        return services;
    }
}