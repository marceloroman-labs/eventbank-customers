using EventBank.BuildingBlocks.EventSourcing.Projections;
using EventBank.BuildingBlocks.EventSourcing.Store;
using EventBank.Customers.Domain;
using EventBank.Customers.Domain.Events;
using EventBank.Customers.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EventBank.Customers.Infrastructure.Projections;

public sealed class CustomerProjection : IProjection<CustomersDbContext>
{
    public async Task Project(EventEnvelope envelope, CustomersDbContext dbContext, CancellationToken cancellationToken)
    {
        if (envelope.Event is CustomerRegistered registered)
        {
            dbContext.Customers.Add(new CustomerSummary
            {
                Id = registered.CustomerId,
                FullName = registered.FullName,
                Email = registered.Email,
                Cpf = registered.Cpf,
                BirthDate = registered.BirthDate,
                Phone = registered.Phone,
                Status = nameof(CustomerStatus.PendingReview),
                Version = envelope.StreamVersion,
                RegisteredAt = envelope.RecordedAt,
            });
            return;
        }

        if (envelope.Event is not ICustomerEvent customerEvent)
        {
            return;
        }

        var summary = await dbContext.Customers.FindAsync([customerEvent.CustomerId], cancellationToken)
            ?? throw new InvalidOperationException($"Customer {customerEvent.CustomerId} is missing.");

        summary.Version = envelope.StreamVersion;
        summary.ReviewedAt = envelope.RecordedAt;
        summary.Status = customerEvent switch
        {
            CustomerApproved => nameof(CustomerStatus.Approved),
            CustomerRejected => nameof(CustomerStatus.Rejected),
            _ => summary.Status,
        };
        summary.RejectionReason = (customerEvent as CustomerRejected)?.Reason;
    }

    public Task Reset(CustomersDbContext dbContext, CancellationToken cancellationToken) =>
        dbContext.Customers.ExecuteDeleteAsync(cancellationToken);
}
