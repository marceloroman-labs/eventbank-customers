using EventBank.BuildingBlocks.Application.Cqrs;
using EventBank.BuildingBlocks.Application.Security;

namespace EventBank.Customers.Application.Queries;

public sealed class GetMyApplicationHandler(ICustomerReadStore readStore, ICurrentUser currentUser)
    : IQueryHandler<GetMyApplication, CustomerView?>
{
    public Task<CustomerView?> Handle(GetMyApplication query, CancellationToken cancellationToken) =>
        readStore.Find(currentUser.Id, cancellationToken);
}
