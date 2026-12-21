using GarageGroup.Infra;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace GarageGroup.Internal.Timesheet;

[Endpoint("GetTimesheetsByUser", EndpointMethod.Post, "/getTimesheetsByUser", Summary = "GetTimesheetsByUser",
    Description = "Read employee timesheets for inclusive dates using userId from SearchUsers.")]
[EndpointTag("Timesheet")]
public interface ITimesheetByUserSetGetFunc
{
    ValueTask<Result<TimesheetByUserSetGetOut, Failure<Unit>>> InvokeAsync(
        TimesheetByUserSetGetIn input, CancellationToken cancellationToken);
}
