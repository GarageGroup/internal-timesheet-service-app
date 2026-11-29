namespace GarageGroup.Internal.Timesheet;

internal static class ProjectSetSearchMetadata
{
    public static class Func
    {
        public const string Tag = "Project";

        public const string Route = "/searchProjects";

        public const string Summary
            =
            "Search for projects, leads, opportunities and incidents";

        public const string Description
            =
            "Retrieves a list of projects, leads, opportunities, and incidents matching a specified search criteria.";
    }

    public static class In
    {
        public const string SearchTextDescription
            =
            "Keyword used to search across projects, leads, opportunities and incidents.";

        public const string SearchTextExample = "Internal Timesheet";

        public const string TopDescription
            =
            "The maximum number of search results to return.";

        public const int TopExample = 50;
    }

    public static class Out
    {
        public const string ProjectsDescription
            =
            "Array of project items.";

        public const string IdDescription
            =
            "Unique identifier in Dataverse.";

        public const string IdExample = "90ee8a59-0c50-4164-9252-9a9f38f55674";

        public const string NameDescription
            =
            "Name of the project, lead, opportunity or incident.";

        public const string NameExample = "Internal Timesheet";

        public const string TypeDescription
            =
            "Type of the project";

        public const string TypeExample = nameof(ProjectType.Project);

        public const string FinProjectNameDescription
            =
            "Name of the project the time logged for this lead, opportunity or incident is accounted for. " +
            "It is absent for a project, which is accounted for itself, and when such a project is not known.";

        public const string FinProjectNameExample = "Presales (MS)";

        public const string NumberDescription
            =
            "Number of the incident. It tells apart the incidents that have the same name. It is absent for the other types.";

        public const string NumberExample = "GCS-251702-01384";
    }

    public static class FailureCode
    {
        public const string ForbiddenMessage
            =
            "This method is forbidden for your account";
    }
}