using System;
using System.Threading.Tasks;
using Moq;
using Xunit;

namespace GarageGroup.Internal.Timesheet.Endpoint.Timesheet.GetSetByUser.Test;

public static class TimesheetByUserSetGetFuncTest
{
    [Fact]
    public static async Task InvokeAsync_ExpectSelectedEmployeeAndDateRange()
    {
        var input = new TimesheetByUserSetGetIn(Guid.NewGuid(), new(2026, 1, 1), new(2026, 1, 31));
        var request = new TimesheetSetGetIn(input.UserId, input.DateFrom, input.DateTo);
        var token = TestContext.Current.CancellationToken;
        var mock = new Mock<ITimesheetSetGetFunc>(MockBehavior.Strict);
        var expected = new TimesheetSetGetOut { Timesheets = [] };
        _ = mock.Setup(f => f.InvokeAsync(request, token)).ReturnsAsync(expected);

        var actual = await new TimesheetByUserSetGetFunc(mock.Object).InvokeAsync(input, token);

        Assert.StrictEqual(expected, actual);
        mock.Verify(f => f.InvokeAsync(request, token), Times.Once);
    }
}
