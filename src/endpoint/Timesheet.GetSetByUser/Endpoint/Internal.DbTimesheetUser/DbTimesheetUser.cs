using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

[DbEntity("systemuser", "u")]
internal sealed partial record class DbTimesheetUser : IDbEntity<DbTimesheetUser>
{
    [DbSelect("QueryAll", "u", "u.gg_timesheet_type")]
    public int? TypeCode { get; init; }
}
