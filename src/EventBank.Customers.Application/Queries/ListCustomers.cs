using EventBank.BuildingBlocks.Application.Cqrs;

namespace EventBank.Customers.Application.Queries;

public sealed record ListCustomers(string? Status) : IQuery<IReadOnlyList<CustomerView>>;
