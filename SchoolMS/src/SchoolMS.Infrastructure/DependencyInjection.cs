using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SchoolMS.Application.Common.Interfaces;
using SchoolMS.Infrastructure.Persistence;
using SchoolMS.Infrastructure.Services.Auth;
using SchoolMS.Infrastructure.Services.Files;

namespace SchoolMS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<SchoolMSDbContext>(opts =>
            opts.UseSqlServer(config.GetConnectionString("Default"),
                sql => sql.MigrationsAssembly(typeof(SchoolMSDbContext).Assembly.FullName)));

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<SchoolMSDbContext>());
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IFileStorageService, LocalFileStorageService>();
        return services;
    }
}
