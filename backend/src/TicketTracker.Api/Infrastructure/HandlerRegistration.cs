namespace TicketTracker.Api.Infrastructure;

public static class HandlerRegistration
{
    public static IServiceCollection AddFeatureHandlers(this IServiceCollection services)
    {
        IEnumerable<Type> handlerTypes = typeof(Program).Assembly
            .GetTypes()
            .Where(type => type.IsClass && !type.IsAbstract && type.Name.EndsWith("Handler", StringComparison.Ordinal));

        foreach (Type handlerType in handlerTypes)
        {
            services.AddScoped(handlerType);
        }

        return services;
    }
}
