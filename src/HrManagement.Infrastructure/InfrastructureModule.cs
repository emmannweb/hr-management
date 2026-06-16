

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using HrManagement.Domain.Repositories;
using HrManagement.Domain.Services;
using HrManagement.Infrastructure.Persistence.Repositories;
using HrManagement.Infrastructure.Persistence;
using HrManagement.Infrastructure.Services;

namespace HrManagement.Infrastructure
{
    public static class InfrastructureModule
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Register infrastructure services here
            services
                .AddDatabase(configuration)
                .AddRepositories()
                .AddServices();

            services.Configure<JwtSettings>(configuration.GetSection("Jwt"));
            return services;
        }

        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            // Register persistence services here
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            return services;
        }

        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<ITokenGenerator, TokenGenerator>();
            return services;
        }

        public static IServiceCollection AddDatabase(
            this IServiceCollection services,
            IConfiguration configuration
        )
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(
                    configuration.GetConnectionString("DefaultConnection")
                )
            );

            return services;
        }
    }
}