using System;
using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

public sealed record class PtoRequestSetGetItem
{
    public required Guid UserId { get; init; }

    public required Guid Id { get; init; }

    public required string Type { get; init; }

    public required DateOnly StartDate { get; init; }

    public required DateOnly EndDate { get; init; }

    public required string Status { get; init; }

    public required bool IsActive { get; init; }

    [SwaggerDescription("Historical approval flag. Check current status separately.")]
    public bool? HasBeenApproved { get; init; }

    [SwaggerDescription("HalfDay, OneDay or MultipleDays.")]
    public string? DurationType { get; init; }

    [SwaggerDescription("Calculated duration of the entire request, not just the requested date range.")]
    public decimal? DurationDays { get; init; }

    public decimal? DaysIncludingWeekends { get; init; }

    public int? WeekendDays { get; init; }

    public string? TimePeriod { get; init; }

    public bool? OutOfOffice { get; init; }
}
