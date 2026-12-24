using GarageGroup.Infra;
using PrimeFuncPack;
using System;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("GarageGroup.Internal.Timesheet.Endpoint.Timesheet.GetSetByUsers.Test")]

namespace GarageGroup.Internal.Timesheet;

public static class TimesheetByUsersSetGetDependency
{
    public static Dependency<ITimesheetByUsersSetGetFunc> UseTimesheetByUsersSetGetFunc<TSqlApi>(
        this Dependency<TSqlApi> dependency)
        where TSqlApi : ISqlQueryEntitySetSupplier
    {
        ArgumentNullException.ThrowIfNull(dependency);

        return dependency.Map<ITimesheetByUsersSetGetFunc>(static sqlApi => new TimesheetByUsersSetGetFunc(sqlApi));
    }

    public static Dependency<TimesheetByUsersSetGetEndpoint> UseTimesheetByUsersSetGetEndpoint<TSqlApi>(
        this Dependency<TSqlApi> dependency)
        where TSqlApi : ISqlQueryEntitySetSupplier
    {
        ArgumentNullException.ThrowIfNull(dependency);

        return dependency.UseTimesheetByUsersSetGetFunc().Map(TimesheetByUsersSetGetEndpoint.Resolve);
    }
}
