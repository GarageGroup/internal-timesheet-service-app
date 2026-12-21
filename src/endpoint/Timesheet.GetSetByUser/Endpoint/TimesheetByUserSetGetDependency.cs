using GarageGroup.Infra;
using PrimeFuncPack;
using System;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("GarageGroup.Internal.Timesheet.Endpoint.Timesheet.GetSetByUser.Test")]

namespace GarageGroup.Internal.Timesheet;

public static class TimesheetByUserSetGetDependency
{
    public static Dependency<ITimesheetByUserSetGetFunc> UseTimesheetByUserSetGetFunc<TSqlApi>(
        this Dependency<TSqlApi> dependency)
        where TSqlApi : ISqlQueryEntitySetSupplier
    {
        ArgumentNullException.ThrowIfNull(dependency);

        return dependency
            .With(dependency.UseTimesheetSetGetFunc(activeEmployeesOnly: true))
            .Fold<ITimesheetByUserSetGetFunc>(static (sqlApi, func) => new TimesheetByUserSetGetFunc(sqlApi, func));
    }

    public static Dependency<TimesheetByUserSetGetEndpoint> UseTimesheetByUserSetGetEndpoint<TSqlApi>(
        this Dependency<TSqlApi> dependency)
        where TSqlApi : ISqlQueryEntitySetSupplier
    {
        ArgumentNullException.ThrowIfNull(dependency);

        return dependency.UseTimesheetByUserSetGetFunc().Map(TimesheetByUserSetGetEndpoint.Resolve);
    }
}
