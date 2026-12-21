using System;
using System.Threading;
using System.Threading.Tasks;
using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

internal sealed class UserSetSearchFunc(ISqlQueryEntitySetSupplier sqlApi) : IUserSetSearchFunc
{
    public ValueTask<Result<UserSetSearchOut, Failure<Unit>>> InvokeAsync(
        UserSetSearchIn input, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(input.SearchText))
        {
            return ValueTask.FromResult<Result<UserSetSearchOut, Failure<Unit>>>(new UserSetSearchOut { Users = [] });
        }

        return AsyncPipeline.Pipe(input, cancellationToken)
            .Pipe(static value => BuildQuery(value.SearchText))
            .PipeValue(sqlApi.QueryEntitySetOrFailureAsync<DbUser>)
            .MapSuccess(static users => new UserSetSearchOut
            {
                Users = users.Map(static user => new UserSetSearchItem(user.UserId, user.FullName, user.Email))
            });
    }

    private static DbSelectQuery BuildQuery(string searchText)
    {
        var pattern = "%" + searchText.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";

        return DbUser.QueryAll with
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
                            new DbLikeFilter("u.fullname", pattern, "name"),
                            new DbLikeFilter("u.internalemailaddress", pattern, "email")
                        ]
                    }
                ]
            },
            Orders = [new("u.fullname", DbOrderType.Ascending), new("u.systemuserid", DbOrderType.Ascending)]
        };
    }
}
