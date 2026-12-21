using GarageGroup.Infra;
using PrimeFuncPack;
using System;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("GarageGroup.Internal.Timesheet.Endpoint.PtoRequest.GetSetByUser.Test")]

namespace GarageGroup.Internal.Timesheet;

public static class PtoRequestByUserSetGetDependency
{
    public static Dependency<IPtoRequestByUserSetGetFunc> UsePtoRequestByUserSetGetFunc<TSqlApi>(
        this Dependency<TSqlApi> dependency)
        where TSqlApi : ISqlQueryEntitySetSupplier
    {
        ArgumentNullException.ThrowIfNull(dependency);

        return dependency.Map<IPtoRequestByUserSetGetFunc>(CreateFunc);

        static PtoRequestByUserSetGetFunc CreateFunc(TSqlApi sqlApi)
        {
            ArgumentNullException.ThrowIfNull(sqlApi);

            return new(sqlApi);
        }
    }

    public static Dependency<PtoRequestByUserSetGetEndpoint> UsePtoRequestByUserSetGetEndpoint<TSqlApi>(
        this Dependency<TSqlApi> dependency)
        where TSqlApi : ISqlQueryEntitySetSupplier
    {
        ArgumentNullException.ThrowIfNull(dependency);

        return dependency.UsePtoRequestByUserSetGetFunc().Map(PtoRequestByUserSetGetEndpoint.Resolve);
    }
}
