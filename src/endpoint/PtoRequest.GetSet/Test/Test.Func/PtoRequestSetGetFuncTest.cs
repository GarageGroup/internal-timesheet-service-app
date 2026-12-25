using System;
using System.Threading.Tasks;
using GarageGroup.Infra;
using Moq;
using Xunit;

namespace GarageGroup.Internal.Timesheet.Endpoint.PtoRequest.GetSet.Test;

public static class PtoRequestSetGetFuncTest
{
    [Theory]
    [InlineData(122720001, "Vacation", 100000002, "MultipleDays")]
    [InlineData(100000001, "DayOff", 100000000, "HalfDay")]
    [InlineData(122720001, "Vacation", 100000001, "OneDay")]
    [InlineData(100000001, "DayOff", null, null)]
    public static async Task InvokeAsync_OverlappingRequest_ExpectOnlyActiveApprovedRequestsWithFullDates(
        int typeCode, string type, int? durationCode, string? duration)
    {
        var userId = Guid.NewGuid();
        var input = new PtoRequestSetGetIn(new(2026, 2, 1), new(2026, 2, 7));
        var query = DbPtoRequest.QueryAll with
        {
            JoinedTables =
            [
                new(DbJoinType.Inner, "gg_employee", "e", "r.gg_employeeid = e.gg_employeeid"),
                new(DbJoinType.Inner, "systemuser", "u", "e.gg_userid = u.systemuserid")
            ],
            Filter = new DbCombinedFilter(DbLogicalOperator.And)
            {
                Filters =
                [
                    new DbRawFilter("u.isdisabled = 0 AND u.applicationid IS NULL AND u.azureactivedirectoryobjectid IS NOT NULL"),
                    new DbParameterFilter("r.statecode", DbFilterOperator.Equal, 0, "activeState"),
                    new DbParameterFilter("r.statuscode", DbFilterOperator.Equal, 100000002, "approvedStatus"),
                    new DbParameterArrayFilter("r.gg_pto_type_new", DbArrayFilterOperator.In, new(122720001, 100000001), "ptoType"),
                    new DbParameterFilter("r.gg_start_date", DbFilterOperator.LessOrEqual, "2026-02-07", "dateTo"),
                    new DbParameterFilter("COALESCE(r.gg_end_date, r.gg_end_date_tech, r.gg_start_date)",
                        DbFilterOperator.GreaterOrEqual, "2026-02-01", "dateFrom")
                ]
            },
            Orders = [new("r.gg_start_date", DbOrderType.Ascending), new("r.gg_pto_requestid", DbOrderType.Ascending)]
        };

        var sql = new Mock<ISqlQueryEntitySetSupplier>(MockBehavior.Strict);
        var token = TestContext.Current.CancellationToken;
        var id = Guid.NewGuid();
        var multiple = durationCode is 100000002;
        FlatArray<DbPtoRequest> rows =
        [
            new()
            {
                UserId = userId,
                Id = id,
                TypeCode = typeCode,
                StartDate = multiple ? new(2026, 1, 30) : new(2026, 2, 1),
                EndDate = multiple ? new(2026, 2, 10) : null,
                DurationCode = durationCode,
                DurationDays = durationCode is 100000000 ? 0.5m : null
            }
        ];
        _ = sql.Setup(a => a.QueryEntitySetOrFailureAsync<DbPtoRequest>(query, token)).ReturnsAsync(rows);

        var actual = await new PtoRequestSetGetFunc(sql.Object).InvokeAsync(input, token);

        var expected = new PtoRequestSetGetOut
        {
            Requests =
            [
                new()
                {
                    UserId = userId,
                    Id = id,
                    Type = type,
                    StartDate = multiple ? new(2026, 1, 30) : new(2026, 2, 1),
                    EndDate = multiple ? new(2026, 2, 10) : new(2026, 2, 1),
                    DurationType = duration,
                    DurationDays = durationCode is 100000000 ? 0.5m : null
                }
            ]
        };

        Assert.StrictEqual(expected, actual);
    }
}
