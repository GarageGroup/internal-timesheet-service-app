using System;
using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

public readonly record struct UserSetSearchOut
{
    [JsonBodyOut]
    public required FlatArray<UserSetSearchItem> Users { get; init; }

    [JsonBodyOut, SwaggerDescription("Offset for the next page. Null or absent on the last page.")]
    public int? NextSkip { get; init; }
}

public sealed record class UserSetSearchItem(Guid UserId, string? FullName, string? Email, string? TimesheetType);
