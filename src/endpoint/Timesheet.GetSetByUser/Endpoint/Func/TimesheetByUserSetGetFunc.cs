using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

internal sealed class TimesheetByUserSetGetFunc(
    ISqlQueryEntitySetSupplier sqlApi, ITimesheetSetGetFunc timesheets) : ITimesheetByUserSetGetFunc
{
    public ValueTask<Result<TimesheetByUserSetGetOut, Failure<Unit>>> InvokeAsync(
        TimesheetByUserSetGetIn input, CancellationToken cancellationToken)
        =>
        AsyncPipeline.Pipe(
            input, cancellationToken)
        .PipeParallelValue(
            GetUserAsync,
            GetTimesheetsAsync)
        .MapSuccess(
            static result => new TimesheetByUserSetGetOut
            {
                TimesheetType = result.Item1.AsEnumerable().FirstOrDefault()?.TypeCode switch
                {
                    367540000 => "Hourly",
                    367540001 => "Proportional",
                    _ => null
                },
                Timesheets = result.Item2.Timesheets
            });

    private ValueTask<Result<FlatArray<DbTimesheetUser>, Failure<Unit>>> GetUserAsync(
        TimesheetByUserSetGetIn input, CancellationToken cancellationToken)
        =>
        sqlApi.QueryEntitySetOrFailureAsync<DbTimesheetUser>(
            DbTimesheetUser.QueryAll with
            {
                Top = 1,
                Filter = new DbRawFilter(
                    $"u.azureactivedirectoryobjectid = '{input.UserId:D}' AND u.isdisabled = 0 AND u.applicationid IS NULL")
            },
            cancellationToken);

    private ValueTask<Result<TimesheetSetGetOut, Failure<Unit>>> GetTimesheetsAsync(
        TimesheetByUserSetGetIn input, CancellationToken cancellationToken)
        =>
        timesheets.InvokeAsync(new(input.UserId, input.DateFrom, input.DateTo), cancellationToken);
}
