using System;

namespace GarageGroup.Internal.Timesheet;

internal interface IDbProject
{
    ProjectType ProjectType { get; }

    Guid ProjectId { get; }

    string? ProjectName { get; }

    string? ProjectComment { get; }

    DateTime? UserLastTimesheetDate { get; }

    DateTime? LastTimesheetDate { get; }

    // The project the time logged for a lead, an opportunity or an incident is accounted for.
    // A project is accounted for itself, so it has no such project
    string? FinProjectName
        =>
        null;

    // The number that tells apart the items of the same name; only an incident has it
    string? Number
        =>
        null;
}