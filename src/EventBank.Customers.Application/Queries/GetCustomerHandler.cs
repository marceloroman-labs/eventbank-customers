using EventBank.BuildingBlocks.Application.Cqrs;

namespace EventBank.Customers.Application.Queries;

public sealed class GetCustomerHandler(ICustomerReadStore readStore) : IQueryHandler<GetCustomer, CustomerView?>
{
    public Task<CustomerView?> Handle(GetCustomer query, CancellationToken cancellationToken) =>
        readStore.Find(query.CustomerId, cancellationToken);
}
