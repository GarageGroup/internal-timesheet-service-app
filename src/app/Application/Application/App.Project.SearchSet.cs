using GarageGroup.Infra;
using PrimeFuncPack;

namespace GarageGroup.Internal.Timesheet;

partial class Application
{
    [EndpointApplicationExtension]
    internal static Dependency<ProjectSetSearchEndpoint> UseProjectSetSearchEndpoint()
        =>
        UseDataverseApi().With(UseSqlApi()).UseProjectSetSearchEndpoint();
}