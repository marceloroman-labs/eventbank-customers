using EventBank.BuildingBlocks.Application.Cqrs;

namespace EventBank.Customers.Application.Commands;

public sealed record RegisterCustomer(string? FullName, string? Cpf, DateOnly BirthDate, string? Phone) : ICommand<CommandResult>;
