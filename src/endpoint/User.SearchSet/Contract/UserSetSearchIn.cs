using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

public sealed record class UserSetSearchIn
{
    public UserSetSearchIn([JsonBodyIn, SwaggerDescription("Employee name or email fragment.")] string searchText)
        =>
        SearchText = searchText;

    public string SearchText { get; }
}
