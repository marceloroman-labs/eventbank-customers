using EventBank.BuildingBlocks.Application.Cqrs;
using Microsoft.Extensions.DependencyInjection;

namespace EventBank.Customers.Application;

public static class CustomersApplication
{
    public static IServiceCollection AddCustomersApplication(this IServiceCollection services) =>
        services.AddCqrsHandlers(typeof(CustomersApplication).Assembly);
}
