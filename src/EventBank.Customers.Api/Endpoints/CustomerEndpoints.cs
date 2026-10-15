using EventBank.BuildingBlocks.Application.Cqrs;
using EventBank.BuildingBlocks.Application.Security;
using EventBank.Customers.Application.Commands;
using EventBank.Customers.Application.Queries;
using Microsoft.AspNetCore.Http.HttpResults;

namespace EventBank.Customers.Api.Endpoints;

public static class CustomerEndpoints
{
    public static IEndpointRouteBuilder MapCustomerEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var me = endpoints.MapGroup("/customers/me").WithTags("Onboarding").RequireAuthorization(Roles.Customer);
        me.MapGet("/", GetMine);
        me.MapPost("/", Register);

        var review = endpoints.MapGroup("/customers").WithTags("Back office").RequireAuthorization(Roles.Operator);
        review.MapGet("/", List);
        review.MapGet("/{customerId:guid}", Get);
        review.MapPost("/{customerId:guid}/approve", Approve);
        review.MapPost("/{customerId:guid}/reject", Reject);

        return endpoints;
    }

    private static async Task<Results<Ok<CustomerView>, NotFound>> GetMine(
        IQueryHandler<GetMyApplication, CustomerView?> handler,
        CancellationToken cancellationToken) =>
        await handler.Handle(new GetMyApplication(), cancellationToken) is { } customer
            ? TypedResults.Ok(customer)
            : TypedResults.NotFound();

    private static async Task<Created<CommandResult>> Register(
        RegisterCustomerRequest request,
        ICommandHandler<RegisterCustomer, CommandResult> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(
            new RegisterCustomer(request.FullName, request.Cpf, request.BirthDate, request.Phone),
            cancellationToken);
        return TypedResults.Created("/customers/me", result);
    }

    private static async Task<Ok<IReadOnlyList<CustomerView>>> List(
        string? status,
        IQueryHandler<ListCustomers, IReadOnlyList<CustomerView>> handler,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await handler.Handle(new ListCustomers(status), cancellationToken));

    private static async Task<Results<Ok<CustomerView>, NotFound>> Get(
        Guid customerId,
        IQueryHandler<GetCustomer, CustomerView?> handler,
        CancellationToken cancellationToken) =>
        await handler.Handle(new GetCustomer(customerId), cancellationToken) is { } customer
            ? TypedResults.Ok(customer)
            : TypedResults.NotFound();

    private static async Task<Ok<CommandResult>> Approve(
        Guid customerId,
        ICommandHandler<ApproveCustomer, CommandResult> handler,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await handler.Handle(new ApproveCustomer(customerId), cancellationToken));

    private static async Task<Ok<CommandResult>> Reject(
        Guid customerId,
        RejectCustomerRequest request,
        ICommandHandler<RejectCustomer, CommandResult> handler,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await handler.Handle(new RejectCustomer(customerId, request.Reason), cancellationToken));
}
