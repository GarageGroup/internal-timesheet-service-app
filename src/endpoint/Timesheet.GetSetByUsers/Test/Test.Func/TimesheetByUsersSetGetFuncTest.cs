using System;
using System.Threading;
using System.Threading.Tasks;
using GarageGroup.Infra;
using Moq;
using Xunit;

namespace GarageGroup.Internal.Timesheet.Endpoint.Timesheet.GetSetByUsers.Test;

public static class TimesheetByUsersSetGetFuncTest
{
    [Theory]
    [InlineData(367540001, "Proportional")]
    [InlineData(367540000, "Hourly")]
    [InlineData(null, null)]
    public static async Task InvokeAsync_TwoEmployees_ExpectOneBatchAndEmptyGroupForSecondEmployee(int? code, string? type)
    {
        var first = new DbTimesheetUser { UserId = Guid.NewGuid(), OwnerId = Guid.NewGuid(), TypeCode = 367540000 };
        var second = new DbTimesheetUser { UserId = Guid.NewGuid(), OwnerId = Guid.NewGuid(), TypeCode = code };
        var input = new TimesheetByUsersSetGetIn([first.UserId, second.UserId, first.UserId], new(2026, 1, 1), new(2026, 1, 31));
        var token = TestContext.Current.CancellationToken;
        var sql = new Mock<ISqlQueryEntitySetSupplier>(MockBehavior.Strict);
        var query = DbTimesheetUser.QueryAll with
        {
            Filter = new DbRawFilter(
                $"u.azureactivedirectoryobjectid IN ('{first.UserId:D}','{second.UserId:D}') AND u.isdisabled = 0 AND u.applicationid IS NULL")
        };
        var entries = DbTimesheet.QueryAll with
        {
            Filter = new DbCombinedFilter(DbLogicalOperator.And)
            {
                Filters =
                [
                    new DbRawFilter($"t.ownerid IN ('{first.OwnerId:D}','{second.OwnerId:D}')"),
                    DbTimesheet.BuildDateFilter(input.DateFrom, input.DateTo),
                    DbTimesheet.AllowedProjectTypeSetFilter
                ]
            },
            Orders = DbTimesheet.DefaultOrders
        };
        FlatArray<DbTimesheetUser> employees = [first, second];
        var row = new DbTimesheet { OwnerId = first.OwnerId, Duration = 4, Date = new(2026, 1, 7) };
        FlatArray<DbTimesheet> rows = [row];
        _ = sql.Setup(a => a.QueryEntitySetOrFailureAsync<DbTimesheetUser>(query, token)).ReturnsAsync(employees);
        _ = sql.Setup(a => a.QueryEntitySetOrFailureAsync<DbTimesheet>(entries, token)).ReturnsAsync(rows);

        var actual = await new TimesheetByUsersSetGetFunc(sql.Object).InvokeAsync(input, token);

        Assert.StrictEqual(new TimesheetByUsersSetGetOut
        {
            Users = [new(first.UserId, "Hourly", [TimesheetSetGetFunc.MapTimesheet(row)]), new(second.UserId, type, [])]
        }, actual);
        sql.Verify(a => a.QueryEntitySetOrFailureAsync<DbTimesheet>(entries, token), Times.Once);
    }

    [Fact]
    public static async Task InvokeAsync_EmptyIds_ExpectNoDatabaseAccess()
    {
        var sql = new Mock<ISqlQueryEntitySetSupplier>(MockBehavior.Strict);
        var input = new TimesheetByUsersSetGetIn([], new(2026, 1, 1), new(2026, 1, 31));

        var actual = await new TimesheetByUsersSetGetFunc(sql.Object).InvokeAsync(input, TestContext.Current.CancellationToken);

        Assert.StrictEqual(new TimesheetByUsersSetGetOut { Users = [] }, actual);
    }
}
