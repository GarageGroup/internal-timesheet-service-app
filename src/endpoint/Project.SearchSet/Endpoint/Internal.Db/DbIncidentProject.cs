using System;
using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

// The support project of an incident: the time of the incident is accounted for it
[DbEntity("incident", AliasName)]
internal sealed partial record class DbIncidentProject : IDbEntity<DbIncidentProject>
{
    private const string All = "QueryAll";

    private const string AliasName = "i";

    internal const string IdFieldName = $"{AliasName}.incidentid";

    [DbSelect(All, AliasName, IdFieldName)]
    public Guid Id { get; init; }

    [DbSelect(All, AliasName, $"{AliasName}.gg_supportprojectidname")]
    public string? SupportProjectName { get; init; }
}
