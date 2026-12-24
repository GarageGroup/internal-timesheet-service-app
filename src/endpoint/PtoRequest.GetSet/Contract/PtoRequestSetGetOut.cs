using System;
using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

public readonly record struct PtoRequestSetGetOut
{
    [JsonBodyOut, SwaggerDescription("Employee vacation and day off requests, including pending and declined requests.")]
    public required FlatArray<PtoRequestSetGetItem> Requests { get; init; }
}
