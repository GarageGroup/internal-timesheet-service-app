using System;
using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

public readonly record struct PtoRequestSetGetOut
{
    [JsonBodyOut, SwaggerDescription("Active, approved vacation and day off requests only.")]
    public required FlatArray<PtoRequestSetGetItem> Requests { get; init; }
}
