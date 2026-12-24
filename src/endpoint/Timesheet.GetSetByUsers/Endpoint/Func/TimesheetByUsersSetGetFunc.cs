using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

internal sealed class TimesheetByUsersSetGetFunc(ISqlQueryEntitySetSupplier sqlApi) : ITimesheetByUsersSetGetFunc
{
    public ValueTask<Result<TimesheetByUsersSetGetOut, Failure<Unit>>> InvokeAsync(
        TimesheetByUsersSetGetIn input, CancellationToken cancellationToken)
    {
        if (input.UserIds is not { Length: > 0 })
        {
            return new(new TimesheetByUsersSetGetOut { Users = [] });
        }

        // Dataverse TDS rejects a parameter here. Only format typed GUIDs as literals.
        return AsyncPipeline.Pipe(
            input.UserIds, cancellationToken)
        .Pipe(
            static ids => DbTimesheetUser.QueryAll with
            {
                Filter = new DbRawFilter(
                    $"u.azureactivedirectoryobjectid IN ({string.Join(",", ids.Distinct().Select(static id => $"'{id:D}'"))}) " +
                    "AND u.isdisabled = 0 AND u.applicationid IS NULL")
            })
        .PipeValue(
            sqlApi.QueryEntitySetOrFailureAsync<DbTimesheetUser>)
        .ForwardValue(
            (users, token) => GetTimesheetsAsync(users, input, token));
    }

    private ValueTask<Result<TimesheetByUsersSetGetOut, Failure<Unit>>> GetTimesheetsAsync(
        FlatArray<DbTimesheetUser> users, TimesheetByUsersSetGetIn input, CancellationToken cancellationToken)
    {
        if (users.Length is 0)
        {
            return new(new TimesheetByUsersSetGetOut { Users = [] });
        }

        var owners = string.Join(",", users.AsEnumerable().Select(static user => $"'{user.OwnerId:D}'"));

        return AsyncPipeline.Pipe(
            input, cancellationToken)
        .Pipe(
            value => DbTimesheet.QueryAll with
            {
                Filter = new DbCombinedFilter(DbLogicalOperator.And)
                {
                    Filters =
                    [
                        new DbRawFilter($"t.ownerid IN ({owners})"),
                        DbTimesheet.BuildDateFilter(value.DateFrom, value.DateTo),
                        DbTimesheet.AllowedProjectTypeSetFilter
                    ]
                },
                Orders = DbTimesheet.DefaultOrders
            })
        .PipeValue(
            sqlApi.QueryEntitySetOrFailureAsync<DbTimesheet>)
        .MapSuccess(
            static rows => rows.AsEnumerable().ToLookup(static row => row.OwnerId, TimesheetSetGetFunc.MapTimesheet))
        .MapSuccess(
            entries => new TimesheetByUsersSetGetOut
            {
                Users = users.Map(user => new EmployeeTimesheets(
                    user.UserId,
                    user.TypeCode switch
                    {
                        367540000 => "Hourly",
                        367540001 => "Proportional",
                        _ => null
                    },
                    entries[user.OwnerId].ToFlatArray()))
            });
    }
}
