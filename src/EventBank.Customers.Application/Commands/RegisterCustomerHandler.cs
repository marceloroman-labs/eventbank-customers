using EventBank.BuildingBlocks.Application.Cqrs;
using EventBank.BuildingBlocks.Application.Persistence;
using EventBank.BuildingBlocks.Application.Security;
using EventBank.Customers.Application.Queries;
using EventBank.Customers.Domain;

namespace EventBank.Customers.Application.Commands;

public sealed class RegisterCustomerHandler(
    IEventSourcedRepository<Customer, CustomerId> customers,
    ICustomerReadStore readStore,
    ICurrentUser currentUser,
    TimeProvider clock) : ICommandHandler<RegisterCustomer, CommandResult>
{
    public async Task<CommandResult> Handle(RegisterCustomer command, CancellationToken cancellationToken)
    {
        var id = new CustomerId(currentUser.Id);
        if (await customers.Find(id, cancellationToken) is not null)
        {
            throw CustomerErrors.AlreadyRegistered();
        }

        var cpf = Cpf.Parse(command.Cpf);
        if (await readStore.IsCpfTaken(cpf.Digits, cancellationToken))
        {
            throw CustomerErrors.CpfInUse();
        }

        var customer = Customer.Register(
            id,
            FullName.Parse(command.FullName),
            currentUser.Email,
            cpf,
            command.BirthDate,
            PhoneNumber.Parse(command.Phone),
            DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime));
        await customers.Save(customer, cancellationToken);
        return new CommandResult(customer.Id.Value, customer.Version);
    }
}
