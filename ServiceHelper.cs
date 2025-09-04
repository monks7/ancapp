using Microsoft.Extensions.DependencyInjection;

namespace AncestralApp;

public static class ServiceHelper
{
    private static IServiceProvider? _services;
    public static void Initialize(IServiceProvider services) => _services = services;

    public static T Get<T>() where T : notnull
        => _services is null
           ? throw new InvalidOperationException("ServiceProvider no inicializado.")
           : _services.GetRequiredService<T>();
}
