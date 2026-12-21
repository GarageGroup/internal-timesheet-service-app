using System;
using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

public readonly record struct PtoRequestByUserSetGetOut
{
    [JsonBodyOut, SwaggerDescription("Employee vacation and day off requests, including pending and declined requests.")]
    public required FlatArray<PtoRequestByUserSetGetItem> Requests { get; init; }
}
