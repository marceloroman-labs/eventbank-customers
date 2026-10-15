using EventBank.BuildingBlocks.Application.Cqrs;

namespace EventBank.Customers.Application.Queries;

public sealed record GetCustomer(Guid CustomerId) : IQuery<CustomerView?>;
