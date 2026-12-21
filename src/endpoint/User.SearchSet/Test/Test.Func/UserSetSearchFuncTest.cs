using System;
using System.Threading.Tasks;
using GarageGroup.Infra;
using Moq;
using Xunit;

namespace GarageGroup.Internal.Timesheet.Endpoint.User.SearchSet.Test;

public static class UserSetSearchFuncTest
{
    [Fact]
    public static async Task InvokeAsync_BlankText_ExpectNoQuery()
    {
        var sql = new Mock<ISqlQueryEntitySetSupplier>(MockBehavior.Strict);
        var actual = await new UserSetSearchFunc(sql.Object).InvokeAsync(new("  "), TestContext.Current.CancellationToken);

        Assert.StrictEqual(new UserSetSearchOut { Users = [] }, actual);
    }

    [Fact]
    public static async Task InvokeAsync_SearchText_ExpectOnlyActiveEmployeesByNameOrEmail()
    {
        var sql = new Mock<ISqlQueryEntitySetSupplier>(MockBehavior.Strict);
        var token = TestContext.Current.CancellationToken;
        var id = Guid.NewGuid();
        var expected = DbUser.QueryAll with
        {
            Top = 20,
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

        FlatArray<DbUser> users = [new() { UserId = id, FullName = "Demo", Email = "demo@example.org" }];
        _ = sql.Setup(a => a.QueryEntitySetOrFailureAsync<DbUser>(expected, token)).ReturnsAsync(users);

        var actual = await new UserSetSearchFunc(sql.Object).InvokeAsync(new(" demo "), token);

        Assert.StrictEqual(new UserSetSearchOut { Users = [new(id, "Demo", "demo@example.org")] }, actual);
    }
}
