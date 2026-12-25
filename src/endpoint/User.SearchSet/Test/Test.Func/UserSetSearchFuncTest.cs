using System;
using System.Linq;
using System.Threading.Tasks;
using GarageGroup.Infra;
using Moq;
using Xunit;

namespace GarageGroup.Internal.Timesheet.Endpoint.User.SearchSet.Test;

public static class UserSetSearchFuncTest
{
    [Theory]
    [InlineData(null, null, null, 21, 0, 3, null)]
    [InlineData("  ", -1, 0, 21, 0, 3, null)]
    [InlineData("", 0, 2, 3, 0, 2, 2)]
    [InlineData(null, 1, 1, 3, 1, 1, 2)]
    [InlineData(null, 2, 1, 4, 2, 1, null)]
    [InlineData(null, 4, 80, 55, 0, 0, null)]
    public static async Task InvokeAsync_ListEmployees_ExpectActivePage(
        string? text, int? skip, int? top, int limit, int first, int count, int? nextSkip)
    {
        var sql = new Mock<ISqlQueryEntitySetSupplier>(MockBehavior.Strict);
        var token = TestContext.Current.CancellationToken;
        var query = DbUser.QueryAll with
        {
            Top = limit,
            Filter = new DbRawFilter("u.azureactivedirectoryobjectid IS NOT NULL AND u.applicationid IS NULL AND u.isdisabled = 0"),
            Orders = [new("u.fullname", DbOrderType.Ascending), new("u.systemuserid", DbOrderType.Ascending)]
        };

        FlatArray<DbUser> users =
        [
            new() { UserId = Guid.NewGuid(), FullName = "A", TypeCode = 367540000 },
            new() { UserId = Guid.NewGuid(), FullName = "B", TypeCode = 367540001 },
            new() { UserId = Guid.NewGuid(), FullName = "C" }
        ];
        _ = sql.Setup(a => a.QueryEntitySetOrFailureAsync<DbUser>(query, token)).ReturnsAsync(users);

        var actual = await new UserSetSearchFunc(sql.Object).InvokeAsync(new(text, skip, top), token);

        var expected = new UserSetSearchOut
        {
            Users = users.AsEnumerable().Skip(first).Take(count)
                .Select(static user => new UserSetSearchItem(
                    user.UserId, user.FullName, null, user.FullName switch { "A" => "Hourly", "B" => "Proportional", _ => null }))
                .ToFlatArray(),
            NextSkip = nextSkip
        };

        Assert.StrictEqual(expected, actual);
    }

    [Fact]
    public static async Task InvokeAsync_SearchText_ExpectOnlyActiveEmployeesByNameOrEmail()
    {
        var sql = new Mock<ISqlQueryEntitySetSupplier>(MockBehavior.Strict);
        var token = TestContext.Current.CancellationToken;
        var id = Guid.NewGuid();
        var expected = DbUser.QueryAll with
        {
            Top = 21,
            Filter = new DbCombinedFilter(DbLogicalOperator.And)
            {
                Filters =
                [
                    new DbRawFilter("u.azureactivedirectoryobjectid IS NOT NULL AND u.applicationid IS NULL AND u.isdisabled = 0"),
                    new DbCombinedFilter(DbLogicalOperator.Or)
                    {
                        Filters =
                        [
                            new DbLikeFilter("u.fullname", "%demo%", "name"),
                            new DbLikeFilter("u.internalemailaddress", "%demo%", "email")
                        ]
                    }
                ]
            },
            Orders = [new("u.fullname", DbOrderType.Ascending), new("u.systemuserid", DbOrderType.Ascending)]
        };

        FlatArray<DbUser> users = [new() { UserId = id, FullName = "Demo", Email = "demo@example.org", TypeCode = 999 }];
        _ = sql.Setup(a => a.QueryEntitySetOrFailureAsync<DbUser>(expected, token)).ReturnsAsync(users);

        var actual = await new UserSetSearchFunc(sql.Object).InvokeAsync(new(" demo "), token);

        Assert.StrictEqual(new UserSetSearchOut { Users = [new(id, "Demo", "demo@example.org", null)] }, actual);
    }
}
