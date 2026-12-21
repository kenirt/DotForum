using Microsoft.Extensions.DependencyInjection;

namespace DotForum.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.Scan(scan =>
            scan.FromAssemblies(typeof(DependencyInjection).Assembly)
                .AddClasses(classes =>
                    classes.Where(type =>
                        type.Name.EndsWith("UseCase") || type.Name.EndsWith("Service")
                    )
                )
                .AsSelfWithInterfaces()
                .WithScopedLifetime()
        );

        return services;
    }
}
