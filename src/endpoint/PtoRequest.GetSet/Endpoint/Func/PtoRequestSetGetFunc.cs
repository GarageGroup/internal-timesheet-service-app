using System;
using System.Threading;
using System.Threading.Tasks;
using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

internal sealed class PtoRequestSetGetFunc(ISqlQueryEntitySetSupplier sqlApi) : IPtoRequestSetGetFunc
{
    public ValueTask<Result<PtoRequestSetGetOut, Failure<Unit>>> InvokeAsync(
        PtoRequestSetGetIn input, CancellationToken cancellationToken)
        =>
        AsyncPipeline.Pipe(
            input, cancellationToken)
        .Pipe(
            static value => DbPtoRequest.QueryAll with
            {
                JoinedTables =
                [
                    new(DbJoinType.Inner, "gg_employee", "e", "r.gg_employeeid = e.gg_employeeid"),
                    new(DbJoinType.Inner, "systemuser", "u", "e.gg_userid = u.systemuserid")
                ],
                Filter = DbPtoRequest.BuildFilter(value),
                Orders = [new("r.gg_start_date", DbOrderType.Ascending), new("r.gg_pto_requestid", DbOrderType.Ascending)]
            })
        .PipeValue(
            sqlApi.QueryEntitySetOrFailureAsync<DbPtoRequest>)
        .MapSuccess(
            static requests => new PtoRequestSetGetOut { Requests = requests.Map(MapRequest) });

    private static PtoRequestSetGetItem MapRequest(DbPtoRequest request)
        =>
        new()
        {
            UserId = request.UserId,
            Id = request.Id,
            Type = request.TypeCode switch
            {
                DbPtoRequest.Vacation => "Vacation",
                DbPtoRequest.DayOff => "DayOff",
                _ => "Unknown"
            },
            StartDate = DateOnly.FromDateTime(request.StartDate),
            EndDate = DateOnly.FromDateTime(request.EndDate ?? request.TechnicalEndDate ?? request.StartDate),
            DurationType = request.DurationCode switch
            {
                100000000 => "HalfDay",
                100000001 => "OneDay",
                100000002 => "MultipleDays",
                _ => null
            },
            DurationDays = request.DurationDays,
            DaysIncludingWeekends = request.DaysIncludingWeekends,
            WeekendDays = request.WeekendDays,
            TimePeriod = request.TimePeriod,
            OutOfOffice = request.OutOfOffice
        };
}
