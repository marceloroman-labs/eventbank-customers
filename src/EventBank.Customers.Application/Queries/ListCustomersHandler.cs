using EventBank.BuildingBlocks.Application.Cqrs;

namespace EventBank.Customers.Application.Queries;

public sealed class ListCustomersHandler(ICustomerReadStore readStore) : IQueryHandler<ListCustomers, IReadOnlyList<CustomerView>>
{
    public Task<IReadOnlyList<CustomerView>> Handle(ListCustomers query, CancellationToken cancellationToken) =>
        readStore.List(query.Status, cancellationToken);
}
