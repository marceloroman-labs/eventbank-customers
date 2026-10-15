using EventBank.BuildingBlocks.Application.Cqrs;

namespace EventBank.Customers.Application.Commands;

public sealed record RejectCustomer(Guid CustomerId, string? Reason) : ICommand<CommandResult>;
