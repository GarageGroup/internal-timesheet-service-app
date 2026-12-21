using System.Globalization;
using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

partial record class DbPtoRequest
{
    internal static DbCombinedFilter BuildFilter(PtoRequestByUserSetGetIn input)
        =>
        new(DbLogicalOperator.And)
        {
            Filters =
            [
                new DbRawFilter("u.isdisabled = 0 AND u.applicationid IS NULL"),
                new DbRawFilter($"u.azureactivedirectoryobjectid = '{input.UserId:D}'"),
                new DbParameterArrayFilter("r.gg_pto_type_new", DbArrayFilterOperator.In, new(Vacation, DayOff), "ptoType"),
                new DbParameterFilter("r.gg_start_date", DbFilterOperator.LessOrEqual,
                    input.DateTo.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), "dateTo"),
                new DbParameterFilter("COALESCE(r.gg_end_date, r.gg_end_date_tech, r.gg_start_date)", DbFilterOperator.GreaterOrEqual,
                    input.DateFrom.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), "dateFrom")
            ]
        };
}
