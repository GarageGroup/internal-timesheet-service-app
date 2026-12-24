using GarageGroup.Infra;
using PrimeFuncPack;

namespace GarageGroup.Internal.Timesheet;

partial class Application
{
    [EndpointApplicationExtension]
    internal static Dependency<PtoRequestSetGetEndpoint> UsePtoRequestSetGetEndpoint()
        =>
        UseSqlApi().UsePtoRequestSetGetEndpoint();
}
