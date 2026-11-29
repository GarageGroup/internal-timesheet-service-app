using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace GarageGroup.Internal.Timesheet.Endpoint.Project.SetGet.Test;

partial class ProjectSetGetFuncTest
{
    [Fact]
    public static async Task InvokeAsync_LeadsOpportunitiesAndIncidents_ExpectFinProjectByBusinessUnitOrSupportProject()
    {
        FlatArray<DbIncident> incidents =
        [
            new() { ProjectId = new("5660cb5b-e3de-465a-9c2a-5a445c1faa1a"), ProjectName = "Incident with project", FinProjectName = "Some support project", Number = "GCS-1" },
            new() { ProjectId = new("0a1b2c3d-0000-4000-8000-000000000001"), ProjectName = "Incident without project", FinProjectName = " " }
        ];

        FlatArray<DbProject> projects =
        [
            new() { ProjectId = new("93877469-68ca-eb11-bacc-000d3a47050c"), ProjectName = "Some project" }
        ];

        FlatArray<DbOpportunity> opportunities =
        [
            new() { ProjectId = new("cc1efd36-ceca-eb11-bacc-000d3a47050c"), ProjectName = "Opportunity of Outstaff", BusinessUnitName = "GG-Outstaff" },
            new() { ProjectId = new("0a1b2c3d-0000-4000-8000-000000000002"), ProjectName = "Opportunity of head office", BusinessUnitName = "GG-HQ" }
        ];

        FlatArray<DbLead> leads =
        [
            new() { ProjectId = new("727621b9-e663-44c1-a879-11b53596be4d"), Subject = "Lead of MS", BusinessUnitName = "GG-MS" },
            new() { ProjectId = new("0a1b2c3d-0000-4000-8000-000000000003"), Subject = "Lead of Yandex", BusinessUnitName = "gg-y" },
            new() { ProjectId = new("0a1b2c3d-0000-4000-8000-000000000004"), Subject = "Lead without unit", BusinessUnitName = null }
        ];

        var mockSqlApi = BuildMockSqlApi(incidents, projects, opportunities, leads);
        var func = new ProjectSetGetFunc(mockSqlApi.Object, BuildTodayProvider(SomeToday));

        var actual = await func.InvokeAsync(SomeInput, TestContext.Current.CancellationToken);

        var finProjects = actual.SuccessOrThrow().Projects.AsEnumerable().ToDictionary(
            static project => project.Name, static project => project.FinProjectName);

        Assert.Equal("Some support project", finProjects["Incident with project"]);
        Assert.Null(finProjects["Incident without project"]);
        Assert.Equal("Presales (Outstaff)", finProjects["Opportunity of Outstaff"]);
        Assert.Null(finProjects["Opportunity of head office"]);
        Assert.Equal("Presales (MS)", finProjects["Lead of MS"]);
        Assert.Equal("Presales (Yandex)", finProjects["Lead of Yandex"]);
        Assert.Null(finProjects["Lead without unit"]);

        // A project is accounted for itself
        Assert.Null(finProjects["Some project"]);

        // Only an incident has a number
        var numbers = actual.SuccessOrThrow().Projects.AsEnumerable().ToDictionary(static project => project.Name, static project => project.Number);

        Assert.Equal("GCS-1", numbers["Incident with project"]);
        Assert.Null(numbers["Incident without project"]);
        Assert.Null(numbers["Lead of MS"]);
        Assert.Null(numbers["Some project"]);
    }
}
