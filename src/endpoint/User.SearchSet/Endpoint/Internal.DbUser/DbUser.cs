using System;
using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

[DbEntity("systemuser", "u")]
internal sealed partial record class DbUser : IDbEntity<DbUser>
{
    [DbSelect("QueryAll", "u", "u.azureactivedirectoryobjectid")]
    public Guid UserId { get; init; }

    [DbSelect("QueryAll", "u", "u.fullname")]
    public string? FullName { get; init; }

    [DbSelect("QueryAll", "u", "u.internalemailaddress")]
    public string? Email { get; init; }

    [DbSelect("QueryAll", "u", "u.gg_timesheet_type")]
    public int? TypeCode { get; init; }
}
