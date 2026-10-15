using EventBank.BuildingBlocks.EventSourcing.Integration;
using EventBank.BuildingBlocks.EventSourcing.Store;
using EventBank.Customers.Domain.Events;
using Messages = EventBank.Contracts;

namespace EventBank.Customers.Infrastructure.Integration;

public sealed class CustomersIntegrationEventMapper : IIntegrationEventMapper
{
    public object? Map(EventEnvelope envelope) => envelope.Event switch
    {
        CustomerRegistered registered => new Messages.CustomerRegistered(registered.CustomerId, registered.FullName, registered.Email),
        CustomerApproved approved => new Messages.CustomerApproved(approved.CustomerId, approved.FullName, approved.Email, approved.Cpf),
        CustomerRejected rejected => new Messages.CustomerRejected(rejected.CustomerId, rejected.FullName, rejected.Email, rejected.Reason),
        _ => null,
    };
}
