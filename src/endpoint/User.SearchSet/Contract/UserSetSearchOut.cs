using System;
using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

public readonly record struct UserSetSearchOut
{
    [JsonBodyOut]
    public required FlatArray<UserSetSearchItem> Users { get; init; }
}

public sealed record class UserSetSearchItem(Guid UserId, string? FullName, string? Email);
