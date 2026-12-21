using GarageGroup.Infra;
using System;

namespace GarageGroup.Internal.Timesheet;

public sealed record class TimesheetByUserSetGetIn
{
    public TimesheetByUserSetGetIn(
        [JsonBodyIn, SwaggerDescription("Entra object ID from SearchUsers.")] Guid userId,
        [JsonBodyIn, SwaggerDescription("First date inclusive.")] DateOnly dateFrom,
        [JsonBodyIn, SwaggerDescription("Last date inclusive.")] DateOnly dateTo)
    {
        UserId = userId;
        DateFrom = dateFrom;
        DateTo = dateTo;
    }

    public Guid UserId { get; }

    public DateOnly DateFrom { get; }

    public DateOnly DateTo { get; }
}
