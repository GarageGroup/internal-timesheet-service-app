using System;
using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

[DbEntity("gg_pto_request", "r")]
[DbJoin(DbJoinType.Inner, "gg_employee", "e", "r.gg_employeeid = e.gg_employeeid")]
[DbJoin(DbJoinType.Inner, "systemuser", "u", "e.gg_userid = u.systemuserid")]
internal sealed partial record class DbPtoRequest : IDbEntity<DbPtoRequest>
{
    internal const int Vacation = 122720001;

    internal const int DayOff = 100000001;

    [DbSelect("QueryAll", "u", "u.azureactivedirectoryobjectid")]
    public Guid UserId { get; init; }

    [DbSelect("QueryAll", "r", "r.gg_pto_requestid")]
    public Guid Id { get; init; }

    [DbSelect("QueryAll", "r", "r.gg_pto_type_new")]
    public int TypeCode { get; init; }

    [DbSelect("QueryAll", "r", "r.gg_start_date")]
    public DateTime StartDate { get; init; }

    [DbSelect("QueryAll", "r", "r.gg_end_date")]
    public DateTime? EndDate { get; init; }

    [DbSelect("QueryAll", "r", "r.gg_end_date_tech")]
    public DateTime? TechnicalEndDate { get; init; }

    [DbSelect("QueryAll", "r", "r.statuscode")]
    public int StatusCode { get; init; }

    [DbSelect("QueryAll", "r", "r.statecode")]
    public int StateCode { get; init; }

    [DbSelect("QueryAll", "r", "r.gg_been_approved_is")]
    public bool? HasBeenApproved { get; init; }

    [DbSelect("QueryAll", "r", "r.gg_duration_type")]
    public int? DurationCode { get; init; }

    [DbSelect("QueryAll", "r", "r.gg_duration_calc")]
    public decimal? DurationDays { get; init; }

    [DbSelect("QueryAll", "r", "r.gg_wholeduration_tech")]
    public decimal? DaysIncludingWeekends { get; init; }

    [DbSelect("QueryAll", "r", "r.gg_weekendscounter")]
    public int? WeekendDays { get; init; }

    [DbSelect("QueryAll", "r", "r.gg_timeperiod")]
    public string? TimePeriod { get; init; }

    [DbSelect("QueryAll", "r", "r.gg_outofoffice_option")]
    public bool? OutOfOffice { get; init; }
}
