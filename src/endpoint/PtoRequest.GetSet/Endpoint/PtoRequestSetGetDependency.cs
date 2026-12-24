using GarageGroup.Infra;
using PrimeFuncPack;
using System;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("GarageGroup.Internal.Timesheet.Endpoint.PtoRequest.GetSet.Test")]

namespace GarageGroup.Internal.Timesheet;

public static class PtoRequestSetGetDependency
{
    public static Dependency<IPtoRequestSetGetFunc> UsePtoRequestSetGetFunc<TSqlApi>(
        this Dependency<TSqlApi> dependency)
        where TSqlApi : ISqlQueryEntitySetSupplier
    {
        ArgumentNullException.ThrowIfNull(dependency);

        return dependency.Map<IPtoRequestSetGetFunc>(CreateFunc);

        static PtoRequestSetGetFunc CreateFunc(TSqlApi sqlApi)
        {
            ArgumentNullException.ThrowIfNull(sqlApi);

            return new(sqlApi);
        }
    }

    public static Dependency<PtoRequestSetGetEndpoint> UsePtoRequestSetGetEndpoint<TSqlApi>(
        this Dependency<TSqlApi> dependency)
        where TSqlApi : ISqlQueryEntitySetSupplier
    {
        ArgumentNullException.ThrowIfNull(dependency);

        return dependency.UsePtoRequestSetGetFunc().Map(PtoRequestSetGetEndpoint.Resolve);
    }
}
