using System;
using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

// The business unit of a lead: it defines the presale project the time of the lead is accounted for
[DbEntity("lead", AliasName)]
internal sealed partial record class DbLeadUnit : IDbEntity<DbLeadUnit>
{
    private const string All = "QueryAll";

    private const string AliasName = "l";

    internal const string IdFieldName = $"{AliasName}.leadid";

    [DbSelect(All, AliasName, IdFieldName)]
    public Guid Id { get; init; }

    [DbSelect(All, AliasName, $"{AliasName}.owningbusinessunitname")]
    public string? BusinessUnitName { get; init; }
}
