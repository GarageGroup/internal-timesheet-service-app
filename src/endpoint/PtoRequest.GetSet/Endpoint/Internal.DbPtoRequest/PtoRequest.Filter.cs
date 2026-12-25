using System.Globalization;
using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

partial record class DbPtoRequest
{
    internal static DbCombinedFilter BuildFilter(PtoRequestSetGetIn input)
        =>
        new(DbLogicalOperator.And)
        {
            Filters =
            [
                new DbRawFilter("u.isdisabled = 0 AND u.applicationid IS NULL AND u.azureactivedirectoryobjectid IS NOT NULL"),
                new DbParameterFilter("r.statecode", DbFilterOperator.Equal, 0, "activeState"),
                new DbParameterFilter("r.statuscode", DbFilterOperator.Equal, Approved, "approvedStatus"),
                new DbParameterArrayFilter("r.gg_pto_type_new", DbArrayFilterOperator.In, new(Vacation, DayOff), "ptoType"),
                new DbParameterFilter("r.gg_start_date", DbFilterOperator.LessOrEqual,
                    input.DateTo.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), "dateTo"),
                new DbParameterFilter("COALESCE(r.gg_end_date, r.gg_end_date_tech, r.gg_start_date)", DbFilterOperator.GreaterOrEqual,
                    input.DateFrom.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), "dateFrom")
            ]
        };
}
