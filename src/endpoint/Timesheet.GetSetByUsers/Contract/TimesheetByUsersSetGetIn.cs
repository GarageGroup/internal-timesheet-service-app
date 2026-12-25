using GarageGroup.Infra;
using System;

namespace GarageGroup.Internal.Timesheet;

public sealed record class TimesheetByUsersSetGetIn
{
    public TimesheetByUsersSetGetIn(
        [JsonBodyIn, SwaggerDescription("Entra object IDs from SearchUsers, including for a single employee.")] Guid[] userIds,
        [JsonBodyIn, SwaggerDescription("First date inclusive.")] DateOnly dateFrom,
        [JsonBodyIn, SwaggerDescription("Last date inclusive.")] DateOnly dateTo)
    {
        UserIds = userIds;
        DateFrom = dateFrom;
        DateTo = dateTo;
    }

    public Guid[] UserIds { get; }

    public DateOnly DateFrom { get; }

    public DateOnly DateTo { get; }
}
