using System;
using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

public readonly record struct TimesheetByUserSetGetOut
{
    [JsonBodyOut, SwaggerDescription("Current employee timesheet type: Hourly or Proportional, if configured.")]
    public string? TimesheetType { get; init; }

    [JsonBodyOut, SwaggerDescription("Employee timesheets in the requested date range.")]
    public required FlatArray<TimesheetSetGetItem> Timesheets { get; init; }
}
