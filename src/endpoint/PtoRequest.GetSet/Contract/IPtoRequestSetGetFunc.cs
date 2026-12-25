using GarageGroup.Infra;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace GarageGroup.Internal.Timesheet;

[Endpoint("GetPtoRequests", EndpointMethod.Post, "/getPtoRequests", Summary = "GetPtoRequests",
    Description = "List only active, approved vacation and day off requests overlapping the inclusive date range for all active employees. Match userId to SearchUsers.")]
[EndpointTag("Timesheet")]
public interface IPtoRequestSetGetFunc
{
    ValueTask<Result<PtoRequestSetGetOut, Failure<Unit>>> InvokeAsync(
        PtoRequestSetGetIn input, CancellationToken cancellationToken);
}
