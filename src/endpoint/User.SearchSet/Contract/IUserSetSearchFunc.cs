using GarageGroup.Infra;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace GarageGroup.Internal.Timesheet;

[Endpoint("SearchUsers", EndpointMethod.Post, "/searchUsers", Summary = "SearchUsers",
    Description = "List active employees or search by name or email. Pass nextSkip as skip to continue.")]
[EndpointTag("Timesheet")]
public interface IUserSetSearchFunc
{
    ValueTask<Result<UserSetSearchOut, Failure<Unit>>> InvokeAsync(
        UserSetSearchIn input, CancellationToken cancellationToken);
}
