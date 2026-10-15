using System.Reflection;

namespace EventBank.Customers.Architecture.Tests;

internal static class Layers
{
    public const string Root = "EventBank.Customers";

    public static readonly string[] OtherBoundedContexts = ["EventBank.Accounts", "EventBank.Transfers", "EventBank.Cards", "EventBank.Notifications"];

    public static readonly Assembly Domain = typeof(Domain.Customer).Assembly;

    public static readonly Assembly Application = typeof(Application.CustomersApplication).Assembly;

    public static readonly Assembly Infrastructure = typeof(Infrastructure.CustomersInfrastructure).Assembly;

    public static readonly Assembly Api = typeof(Api.Endpoints.CustomerEndpoints).Assembly;

    public static readonly Assembly[] All = [Domain, Application, Infrastructure, Api];
}
