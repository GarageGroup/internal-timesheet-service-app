using GarageGroup.Infra;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace GarageGroup.Internal.Timesheet;

[Endpoint("SearchUsers", EndpointMethod.Post, "/searchUsers", Summary = "SearchUsers",
    Description = "Find active employees by name or email. Clarify ambiguous matches.")]
[EndpointTag("Timesheet")]
public interface IUserSetSearchFunc
{
    ValueTask<Result<UserSetSearchOut, Failure<Unit>>> InvokeAsync(
        UserSetSearchIn input, CancellationToken cancellationToken);
}
