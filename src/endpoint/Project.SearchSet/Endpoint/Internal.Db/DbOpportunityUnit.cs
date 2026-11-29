using System;
using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

// The business unit of an opportunity: it defines the presale project the time of the opportunity is accounted for
[DbEntity("opportunity", AliasName)]
internal sealed partial record class DbOpportunityUnit : IDbEntity<DbOpportunityUnit>
{
    private const string All = "QueryAll";

    private const string AliasName = "o";

    internal const string IdFieldName = $"{AliasName}.opportunityid";

    [DbSelect(All, AliasName, IdFieldName)]
    public Guid Id { get; init; }

    [DbSelect(All, AliasName, $"{AliasName}.owningbusinessunitname")]
    public string? BusinessUnitName { get; init; }
}
