using GarageGroup.Infra;
using System;

namespace GarageGroup.Internal.Timesheet;

public sealed record class PtoRequestSetGetIn
{
    public PtoRequestSetGetIn(
        [JsonBodyIn, SwaggerDescription("First date inclusive.")] DateOnly dateFrom,
        [JsonBodyIn, SwaggerDescription("Last date inclusive.")] DateOnly dateTo)
    {
        DateFrom = dateFrom;
        DateTo = dateTo;
    }

    public DateOnly DateFrom { get; }

    public DateOnly DateTo { get; }
}
