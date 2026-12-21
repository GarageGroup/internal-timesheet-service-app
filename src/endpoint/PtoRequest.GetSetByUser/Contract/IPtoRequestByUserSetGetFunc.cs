using GarageGroup.Infra;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace GarageGroup.Internal.Timesheet;

[Endpoint("GetPtoRequestsByUser", EndpointMethod.Post, "/getPtoRequestsByUser", Summary = "GetPtoRequestsByUser",
    Description = "List vacation and day off requests overlapping the inclusive date range for an active employee from SearchUsers. Check status before reporting absences.")]
[EndpointTag("Timesheet")]
public interface IPtoRequestByUserSetGetFunc
{
    ValueTask<Result<PtoRequestByUserSetGetOut, Failure<Unit>>> InvokeAsync(
        PtoRequestByUserSetGetIn input, CancellationToken cancellationToken);
}
