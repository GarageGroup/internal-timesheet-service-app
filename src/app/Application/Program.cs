using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;

namespace GarageGroup.Internal.Timesheet;

static class Program
{
    static Task Main(string[] args)
        =>
        AzureApplication.Create(args, ApplicationHost.Configure)
        .UseHealthCheck()
        .UseSwagger()
        .UseStandardSwaggerUI()
        .UseIsSuccessMiddleware()
        .UseManagerAccess()
        .UseJwtReader()
        .UseProjectSetSearchEndpoint()
        .UseProjectSetGetEndpoint()
        .UseLastProjectSetGetEndpoint()
        .UseTimesheetSetGetEndpoint()
        .UseUserSetSearchEndpoint()
        .UsePtoRequestSetGetEndpoint()
        .UseTimesheetByUsersSetGetEndpoint()
        .UseTimesheetModifyEndpointSet()
        .UseTimesheetDeleteEndpoint()
        .UseTagSetGetEndpoint()
        .UseNotificationEndpointSet()
        .UseSubscriptionSetGetEndpoint()
        .UseProfileGetEndpoint()
        .UseProfileUpdateEndpoint()
        .UseUserSignOutEndpoint()
        .UseUserSignInEndpoint()
        .UsePeriodSetGetEndpoint()
        .RunAsync();
}
