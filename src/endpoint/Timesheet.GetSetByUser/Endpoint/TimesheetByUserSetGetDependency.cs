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

        return dependency.UseTimesheetSetGetFunc(activeEmployeesOnly: true).Map<ITimesheetByUserSetGetFunc>(
            static func => new TimesheetByUserSetGetFunc(func));
    }

    public static Dependency<TimesheetByUserSetGetEndpoint> UseTimesheetByUserSetGetEndpoint<TSqlApi>(
        this Dependency<TSqlApi> dependency)
        where TSqlApi : ISqlQueryEntitySetSupplier
    {
        ArgumentNullException.ThrowIfNull(dependency);

        return dependency.UseTimesheetByUserSetGetFunc().Map(TimesheetByUserSetGetEndpoint.Resolve);
    }
}
