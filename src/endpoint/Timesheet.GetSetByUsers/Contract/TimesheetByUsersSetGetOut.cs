using System;
using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

public readonly record struct TimesheetByUsersSetGetOut
{
    [JsonBodyOut, SwaggerDescription("One group per active requested employee, including those without time entries.")]
    public required FlatArray<EmployeeTimesheets> Users { get; init; }
}

public sealed record class EmployeeTimesheets(Guid UserId, string? TimesheetType, FlatArray<TimesheetSetGetItem> Timesheets);
