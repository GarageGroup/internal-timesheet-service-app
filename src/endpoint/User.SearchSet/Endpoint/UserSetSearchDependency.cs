using GarageGroup.Infra;
using PrimeFuncPack;
using System;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("GarageGroup.Internal.Timesheet.Endpoint.User.SearchSet.Test")]

namespace GarageGroup.Internal.Timesheet;

public static class UserSetSearchDependency
{
    public static Dependency<IUserSetSearchFunc> UseUserSetSearchFunc<TSqlApi>(
        this Dependency<TSqlApi> dependency)
        where TSqlApi : ISqlQueryEntitySetSupplier
    {
        ArgumentNullException.ThrowIfNull(dependency);

        return dependency.Map<IUserSetSearchFunc>(CreateFunc);

        static UserSetSearchFunc CreateFunc(TSqlApi sqlApi)
        {
            ArgumentNullException.ThrowIfNull(sqlApi);

            return new(sqlApi);
        }
    }

    public static Dependency<UserSetSearchEndpoint> UseUserSetSearchEndpoint<TSqlApi>(
        this Dependency<TSqlApi> dependency)
        where TSqlApi : ISqlQueryEntitySetSupplier
    {
        ArgumentNullException.ThrowIfNull(dependency);

        return dependency.UseUserSetSearchFunc().Map(UserSetSearchEndpoint.Resolve);
    }
}
