using EventBank.BuildingBlocks.Application.Cqrs;

namespace EventBank.Customers.Application.Queries;

public sealed record GetMyApplication : IQuery<CustomerView?>;
