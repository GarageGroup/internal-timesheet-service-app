using GarageGroup.Infra;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace GarageGroup.Internal.Timesheet;

[Endpoint("GetTimesheetsByUsers", EndpointMethod.Post, "/getTimesheetsByUsers", Summary = "GetTimesheetsByUsers",
    Description = "Read employee timesheets for inclusive dates for active employees using the userIds array from SearchUsers. Includes employees without entries.")]
[EndpointTag("Timesheet")]
public interface ITimesheetByUsersSetGetFunc
{
    ValueTask<Result<TimesheetByUsersSetGetOut, Failure<Unit>>> InvokeAsync(
        TimesheetByUsersSetGetIn input, CancellationToken cancellationToken);
}
