using System;
using System.Collections.Generic;

namespace GarageGroup.Internal.Timesheet;

// Time logged for a lead or an opportunity is accounted for the presale project of the business unit
// that owns the lead or the opportunity. Dataverse sets this project when a time entry is saved,
// and its rule is not stored as data, so it is repeated here to show the project before the entry is created.
// If the rule of Dataverse changes, this list must be changed too
public static class PresaleProject
{
    private static readonly Dictionary<string, string> ProjectNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["GG-MS"] = "Presales (MS)",
        ["GG-Y"] = "Presales (Yandex)",
        ["GG-Outstaff"] = "Presales (Outstaff)"
    };

    // Returns null for a business unit that has no presale project
    public static string? FindName(string? businessUnitName)
        =>
        string.IsNullOrWhiteSpace(businessUnitName) is false && ProjectNames.TryGetValue(businessUnitName.Trim(), out var projectName)
            ? projectName
            : null;
}
