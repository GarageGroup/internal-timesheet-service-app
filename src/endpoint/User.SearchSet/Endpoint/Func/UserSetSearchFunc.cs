using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

internal sealed class UserSetSearchFunc(ISqlQueryEntitySetSupplier sqlApi) : IUserSetSearchFunc
{
    private static readonly DbRawFilter ActiveEmployees = new(
        "u.azureactivedirectoryobjectid IS NOT NULL AND u.applicationid IS NULL AND u.isdisabled = 0");

    public ValueTask<Result<UserSetSearchOut, Failure<Unit>>> InvokeAsync(
        UserSetSearchIn input, CancellationToken cancellationToken)
    {
        var skip = Math.Max(0, input.Skip.GetValueOrDefault());
        var top = input.Top is > 0 ? Math.Min(input.Top.Value, 50) : 20;

        // Fetch one extra row to distinguish a full last page without a separate count query.
        var limit = (int)Math.Min(int.MaxValue, (long)skip + top + 1);

        return AsyncPipeline.Pipe(
            input, cancellationToken)
        .Pipe(
            value => DbUser.QueryAll with
            {
                Top = limit,
                Filter = BuildFilter(value.SearchText),
                Orders = [new("u.fullname", DbOrderType.Ascending), new("u.systemuserid", DbOrderType.Ascending)]
            })
        .PipeValue(
            sqlApi.QueryEntitySetOrFailureAsync<DbUser>)
        .MapSuccess(
            users => new UserSetSearchOut
            {
                Users = users.AsEnumerable().Skip(skip).Take(top)
                    .Select(static user => new UserSetSearchItem(
                        user.UserId,
                        user.FullName,
                        user.Email,
                        user.TypeCode switch
                        {
                            367540000 => "Hourly",
                            367540001 => "Proportional",
                            _ => null
                        }))
                    .ToFlatArray(),
                NextSkip = users.Length - skip > top ? skip + top : null
            });
    }

    private static IDbFilter BuildFilter(string? searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return ActiveEmployees;
        }

        var pattern = "%" + searchText.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]") + "%";

        return new DbCombinedFilter(DbLogicalOperator.And)
        {
            Filters =
            [
                ActiveEmployees,
                new DbCombinedFilter(DbLogicalOperator.Or)
                {
                    Filters =
                    [
                        new DbLikeFilter("u.fullname", pattern, "name"),
                        new DbLikeFilter("u.internalemailaddress", pattern, "email")
                    ]
                }
            ]
        };
    }
}
