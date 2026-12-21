using DotForum.Domain.Abstractions;
using DotForum.Infrastructure.Data;
using DotForum.Infrastructure.InMemory;
using DotForum.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DotForum.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddDbContext<ForumDbContext>(options =>
            options.UseSqlite(
                configuration.GetConnectionString("ForumDatabase") ?? "Data Source=dotforum.db"
            )
        );

        services.AddSingleton<IUserStore, InMemoryUserStore>();
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();

        services.AddScoped<DbSeeder>();

        services.Scan(scan =>
            scan.FromAssemblies(typeof(DependencyInjection).Assembly)
                .AddClasses(classes => classes.Where(type => type.Name.EndsWith("Repository")))
                .AsSelfWithInterfaces()
                .WithScopedLifetime()
        );

        return services;
    }
}
