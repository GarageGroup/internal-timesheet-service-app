using System;
using System.Threading;
using System.Threading.Tasks;
using GarageGroup.Infra;
using Moq;
using Xunit;

namespace GarageGroup.Internal.Timesheet.Endpoint.Timesheet.GetSetByUser.Test;

public static class TimesheetByUserSetGetFuncTest
{
    [Theory]
    [InlineData(367540000, "Hourly")]
    [InlineData(367540001, "Proportional")]
    [InlineData(null, null)]
    public static async Task InvokeAsync_NoEntries_ExpectEmployeeType(int? typeCode, string? expectedType)
    {
        var input = new TimesheetByUserSetGetIn(Guid.NewGuid(), new(2026, 1, 1), new(2026, 1, 31));
        var request = new TimesheetSetGetIn(input.UserId, input.DateFrom, input.DateTo);
        var token = TestContext.Current.CancellationToken;
        var mock = new Mock<ITimesheetSetGetFunc>(MockBehavior.Strict);
        var expected = new TimesheetSetGetOut { Timesheets = [] };
        _ = mock.Setup(f => f.InvokeAsync(request, It.Is<CancellationToken>(ct => ct.CanBeCanceled))).ReturnsAsync(expected);

        var sql = new Mock<ISqlQueryEntitySetSupplier>(MockBehavior.Strict);
        var query = DbTimesheetUser.QueryAll with
        {
            Top = 1,
            Filter = new DbRawFilter(
                $"u.azureactivedirectoryobjectid = '{input.UserId:D}' AND u.isdisabled = 0 AND u.applicationid IS NULL")
        };
        FlatArray<DbTimesheetUser> employees = [new() { TypeCode = typeCode }];
        _ = sql.Setup(a => a.QueryEntitySetOrFailureAsync<DbTimesheetUser>(query, It.Is<CancellationToken>(ct => ct.CanBeCanceled))).ReturnsAsync(employees);

        var actual = await new TimesheetByUserSetGetFunc(sql.Object, mock.Object).InvokeAsync(input, token);

        Assert.StrictEqual(new TimesheetByUserSetGetOut { TimesheetType = expectedType, Timesheets = [] }, actual);
        mock.Verify(f => f.InvokeAsync(request, It.Is<CancellationToken>(ct => ct.CanBeCanceled)), Times.Once);
    }
}
