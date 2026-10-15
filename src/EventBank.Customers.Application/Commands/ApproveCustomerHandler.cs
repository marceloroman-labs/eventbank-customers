using EventBank.BuildingBlocks.Application.Cqrs;
using EventBank.BuildingBlocks.Application.Persistence;
using EventBank.BuildingBlocks.Application.Security;
using EventBank.Customers.Domain;

namespace EventBank.Customers.Application.Commands;

public sealed class ApproveCustomerHandler(IEventSourcedRepository<Customer, CustomerId> customers, ICurrentUser currentUser)
    : ICommandHandler<ApproveCustomer, CommandResult>
{
    public async Task<CommandResult> Handle(ApproveCustomer command, CancellationToken cancellationToken)
    {
        var customer = await customers.Get(new CustomerId(command.CustomerId), cancellationToken);
        customer.Approve(currentUser.Id);
        await customers.Save(customer, cancellationToken);
        return new CommandResult(customer.Id.Value, customer.Version);
    }
}
