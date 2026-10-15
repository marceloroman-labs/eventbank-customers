using EventBank.BuildingBlocks.Domain;

namespace EventBank.Customers.Domain;

public readonly record struct CustomerId(Guid Value) : IEntityId;
