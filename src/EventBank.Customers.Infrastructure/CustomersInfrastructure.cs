using EventBank.BuildingBlocks.EventSourcing;
using EventBank.BuildingBlocks.Messaging;
using EventBank.Customers.Application.Queries;
using EventBank.Customers.Domain;
using EventBank.Customers.Infrastructure.Integration;
using EventBank.Customers.Infrastructure.Persistence;
using EventBank.Customers.Infrastructure.Projections;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EventBank.Customers.Infrastructure;

public static class CustomersInfrastructure
{
    public static IServiceCollection AddCustomersInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Customers")
            ?? throw new InvalidOperationException("Connection string 'Customers' is missing.");

        services.AddEventSourcing<CustomersDbContext>(connectionString, typeof(Customer).Assembly);
        services.AddAggregateRepository<Customer, CustomerId>();
        services.AddProjection<CustomersDbContext, CustomerProjection>();
        services.AddProjectionSubscription<CustomersDbContext>();
        services.AddIntegrationEventPublishing<CustomersDbContext, CustomersIntegrationEventMapper>();
        services.AddScoped<ICustomerReadStore, EfCustomerReadStore>();
        services.AddRabbitMq(configuration);

        return services;
    }
}
