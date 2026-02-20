using ComService.Application.Interfaces;
using ComService.Application.Services;
using ComService.Domain.Interfaces;
using ComService.Persistence.Repositories;
using ComService.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace ComService.Api.Extensions
{
    public static class ServiceCollectionsExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<ICommentRepository, CommentRepository>();

            services.AddScoped<ICommentService, CommentService>();

            return services;
        }
    }
}