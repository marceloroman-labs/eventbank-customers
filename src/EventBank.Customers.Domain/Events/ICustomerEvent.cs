using EventBank.BuildingBlocks.Domain;

namespace EventBank.Customers.Domain.Events;

public interface ICustomerEvent : IDomainEvent
{
    Guid CustomerId { get; }
}
