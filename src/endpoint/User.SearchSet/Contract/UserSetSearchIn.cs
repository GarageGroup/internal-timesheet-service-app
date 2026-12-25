using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

public sealed record class UserSetSearchIn
{
    public UserSetSearchIn(
        [JsonBodyIn, SwaggerDescription("Name or email fragment. Omit to list all active employees.")] string? searchText = null,
        [JsonBodyIn, SwaggerDescription("Number of matching employees to skip. Defaults to zero.")] int? skip = null,
        [JsonBodyIn, SwaggerDescription("Page size. Default 20, maximum 50.")] int? top = null)
    {
        SearchText = searchText;
        Skip = skip;
        Top = top;
    }

    public string? SearchText { get; }

    public int? Skip { get; }

    public int? Top { get; }
}
