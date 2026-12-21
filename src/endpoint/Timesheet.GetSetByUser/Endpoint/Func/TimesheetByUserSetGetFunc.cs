using System;
using System.Threading;
using System.Threading.Tasks;

namespace GarageGroup.Internal.Timesheet;

internal sealed class TimesheetByUserSetGetFunc(ITimesheetSetGetFunc timesheets) : ITimesheetByUserSetGetFunc
{
    public ValueTask<Result<TimesheetSetGetOut, Failure<Unit>>> InvokeAsync(
        TimesheetByUserSetGetIn input, CancellationToken cancellationToken)
        =>
        timesheets.InvokeAsync(new(input.UserId, input.DateFrom, input.DateTo), cancellationToken);
}
