using GarageGroup.Infra;
using PrimeFuncPack;
using System;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("GarageGroup.Internal.Timesheet.Endpoint.Timesheet.GetSet.Test")]
[assembly: InternalsVisibleTo("GarageGroup.Internal.Timesheet.Endpoint.Timesheet.GetSetByUsers.Endpoint")]
[assembly: InternalsVisibleTo("GarageGroup.Internal.Timesheet.Endpoint.Timesheet.GetSetByUsers.Test")]

namespace GarageGroup.Internal.Timesheet;

public static class TimesheetSetGetDependency
{
    public static Dependency<ITimesheetSetGetFunc> UseTimesheetSetGetFunc<TSqlApi>(
        this Dependency<TSqlApi> dependency, bool activeEmployeesOnly = false)
        where TSqlApi : ISqlQueryEntitySetSupplier
    {
        ArgumentNullException.ThrowIfNull(dependency);

        return dependency.Map<ITimesheetSetGetFunc>(CreateFunc);

        TimesheetSetGetFunc CreateFunc(TSqlApi sqlApi)
        {
            ArgumentNullException.ThrowIfNull(sqlApi);

            return new(sqlApi, activeEmployeesOnly);
        }
    }

    public static Dependency<TimesheetSetGetEndpoint> UseTimesheetSetGetEndpoint<TSqlApi>(
        this Dependency<TSqlApi> dependency)
        where TSqlApi : ISqlQueryEntitySetSupplier
    {
        ArgumentNullException.ThrowIfNull(dependency);

        return dependency.UseTimesheetSetGetFunc().Map(TimesheetSetGetEndpoint.Resolve);
    }
}
