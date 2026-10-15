using EventBank.BuildingBlocks.Web;
using EventBank.Customers.Api.Endpoints;
using EventBank.Customers.Application;
using EventBank.Customers.Infrastructure;
using EventBank.Customers.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services
    .AddCustomersApplication()
    .AddCustomersInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseServiceDefaults();
app.MapCustomerEndpoints();
app.MapOperationsEndpoints<CustomersDbContext>();

await app.InitializeDatabase<CustomersDbContext>();
await app.RunAsync();
