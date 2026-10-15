using EventBank.BuildingBlocks.Application.Cqrs;

namespace EventBank.Customers.Application.Commands;

public sealed record ApproveCustomer(Guid CustomerId) : ICommand<CommandResult>;
