using System;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using GarageGroup.Infra;
using Moq;
using Xunit;

namespace GarageGroup.Internal.Timesheet.Endpoint.Project.SearchSet.Test;

partial class ProjectSetSearchFuncTest
{
    private static readonly Guid ProjectId = new("93877469-68ca-eb11-bacc-000d3a47050c");

    private static readonly Guid LeadId = new("727621b9-e663-44c1-a879-11b53596be4d");

    private static readonly Guid SecondLeadId = new("0c3b8a52-1f0e-4a5b-9d1c-8a7e4f2b6c10");

    private static readonly Guid OpportunityId = new("cc1efd36-ceca-eb11-bacc-000d3a47050c");

    private static readonly Guid IncidentId = new("5660cb5b-e3de-465a-9c2a-5a445c1faa1a");

    // A project, two leads, an opportunity and an incident
    private static readonly DataverseSearchOut MixedDataverseOutput
        =
        new(
            totalRecordCount: 5,
            value:
            [
                BuildItem(ProjectId, "gg_project", "gg_name", "Some project"),
                BuildItem(LeadId, "lead", "subject", "Some lead"),
                BuildItem(SecondLeadId, "lead", "subject", "Second lead"),
                BuildItem(OpportunityId, "opportunity", "name", "Some opportunity"),
                BuildItem(IncidentId, "incident", "title", "Some incident")
            ]);

    private static DataverseSearchItem BuildItem(Guid id, string entityName, string fieldName, string name)
        =>
        new(
            searchScore: 1,
            objectId: id,
            entityName: entityName,
            extensionData: [new(fieldName, new(JsonSerializer.SerializeToElement(name)))]);

    [Fact]
    public static async Task InvokeAsync_FoundLeadsOpportunitiesAndIncidents_ExpectFinProjectByBusinessUnitOrSupportProject()
    {
        var mockSqlApi = BuildMockSqlApi(
            leads:
            (FlatArray<DbLeadUnit>)
            [
                new() { Id = LeadId, BusinessUnitName = "GG-MS" },
                new() { Id = SecondLeadId, BusinessUnitName = "gg-y" }
            ],
            opportunities: (FlatArray<DbOpportunityUnit>)[new() { Id = OpportunityId, BusinessUnitName = "GG-Outstaff" }],
            incidents: (FlatArray<DbIncidentProject>)[new() { Id = IncidentId, SupportProjectName = "Some support project", Number = "GCS-1" }]);

        var func = new ProjectSetSearchFunc(BuildMockDataverseApi(MixedDataverseOutput).Object, mockSqlApi.Object);

        var actual = await func.InvokeAsync(SomeSearchInput, TestContext.Current.CancellationToken);

        var expected = new ProjectSetSearchOut
        {
            Projects =
            [
                new(ProjectId, "Some project", ProjectType.Project),
                new(LeadId, "Some lead", ProjectType.Lead) { FinProjectName = "Presales (MS)" },
                new(SecondLeadId, "Second lead", ProjectType.Lead) { FinProjectName = "Presales (Yandex)" },
                new(OpportunityId, "Some opportunity", ProjectType.Opportunity) { FinProjectName = "Presales (Outstaff)" },
                new(IncidentId, "Some incident", ProjectType.Incident) { FinProjectName = "Some support project", Number = "GCS-1" }
            ]
        };

        Assert.StrictEqual(expected, actual);
    }

    [Fact]
    public static async Task InvokeAsync_FoundLeadsOpportunitiesAndIncidents_ExpectTheirFieldsAreRequestedOnceByIdentifiers()
    {
        var mockSqlApi = BuildMockSqlApi();
        var func = new ProjectSetSearchFunc(BuildMockDataverseApi(MixedDataverseOutput).Object, mockSqlApi.Object);

        _ = await func.InvokeAsync(SomeSearchInput, TestContext.Current.CancellationToken);

        var expectedLeadQuery = new DbSelectQuery("lead", "l")
        {
            SelectedFields = ["l.leadid AS Id", "l.owningbusinessunitname AS BusinessUnitName"],
            Filter = new DbParameterArrayFilter("l.leadid", DbArrayFilterOperator.In, new(LeadId, SecondLeadId), "id")
        };

        var expectedOpportunityQuery = new DbSelectQuery("opportunity", "o")
        {
            SelectedFields = ["o.opportunityid AS Id", "o.owningbusinessunitname AS BusinessUnitName"],
            Filter = new DbParameterArrayFilter("o.opportunityid", DbArrayFilterOperator.In, new(OpportunityId), "id")
        };

        var expectedIncidentQuery = new DbSelectQuery("incident", "i")
        {
            SelectedFields = ["i.incidentid AS Id", "i.gg_supportprojectidname AS SupportProjectName", "i.ticketnumber AS Number"],
            Filter = new DbParameterArrayFilter("i.incidentid", DbArrayFilterOperator.In, new(IncidentId), "id")
        };

        mockSqlApi.Verify(a => a.QueryEntitySetOrFailureAsync<DbLeadUnit>(expectedLeadQuery, It.IsAny<CancellationToken>()), Times.Once);
        mockSqlApi.Verify(a => a.QueryEntitySetOrFailureAsync<DbOpportunityUnit>(expectedOpportunityQuery, It.IsAny<CancellationToken>()), Times.Once);
        mockSqlApi.Verify(a => a.QueryEntitySetOrFailureAsync<DbIncidentProject>(expectedIncidentQuery, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public static async Task InvokeAsync_OnlyProjectsAreFound_ExpectSqlApiIsNotCalled()
    {
        var dataverseOutput = new DataverseSearchOut(totalRecordCount: 1, value: [BuildItem(ProjectId, "gg_project", "gg_name", "Some project")]);

        var mockSqlApi = BuildMockSqlApi();
        var func = new ProjectSetSearchFunc(BuildMockDataverseApi(dataverseOutput).Object, mockSqlApi.Object);

        var actual = await func.InvokeAsync(SomeSearchInput, TestContext.Current.CancellationToken);

        Assert.StrictEqual(new ProjectSetSearchOut { Projects = [new(ProjectId, "Some project", ProjectType.Project)] }, actual);
        mockSqlApi.VerifyNoOtherCalls();
    }

    [Fact]
    public static async Task InvokeAsync_BusinessUnitHasNoPresaleProjectOrIncidentHasNoSupportProject_ExpectNoFinProject()
    {
        var mockSqlApi = BuildMockSqlApi(
            leads:
            (FlatArray<DbLeadUnit>)
            [
                new() { Id = LeadId, BusinessUnitName = "GG-HQ" },
                new() { Id = SecondLeadId, BusinessUnitName = null }
            ],
            opportunities: default(FlatArray<DbOpportunityUnit>),
            incidents: (FlatArray<DbIncidentProject>)[new() { Id = IncidentId, SupportProjectName = "  ", Number = "GCS-2" }]);

        var func = new ProjectSetSearchFunc(BuildMockDataverseApi(MixedDataverseOutput).Object, mockSqlApi.Object);

        var actual = await func.InvokeAsync(SomeSearchInput, TestContext.Current.CancellationToken);

        Assert.True(actual.IsSuccess);
        Assert.All(actual.SuccessOrThrow().Projects.AsEnumerable(), static project => Assert.Null(project.FinProjectName));

        // The number of an incident does not depend on its project
        Assert.Equal("GCS-2", actual.SuccessOrThrow().Projects.AsEnumerable().Single(static project => project.Id == IncidentId).Number);
    }

    [Fact]
    public static async Task InvokeAsync_SqlApiFails_ExpectFoundItemsWithoutFinProject()
    {
        var failure = Failure.Create("Some SQL failure");

        var mockSqlApi = BuildMockSqlApi(
            leads: failure,
            opportunities: (FlatArray<DbOpportunityUnit>)[new() { Id = OpportunityId, BusinessUnitName = "GG-MS" }],
            incidents: failure);

        var func = new ProjectSetSearchFunc(BuildMockDataverseApi(MixedDataverseOutput).Object, mockSqlApi.Object);

        var actual = await func.InvokeAsync(SomeSearchInput, TestContext.Current.CancellationToken);

        var expected = new ProjectSetSearchOut
        {
            Projects =
            [
                new(ProjectId, "Some project", ProjectType.Project),
                new(LeadId, "Some lead", ProjectType.Lead),
                new(SecondLeadId, "Second lead", ProjectType.Lead),
                new(OpportunityId, "Some opportunity", ProjectType.Opportunity) { FinProjectName = "Presales (MS)" },
                new(IncidentId, "Some incident", ProjectType.Incident)
            ]
        };

        Assert.StrictEqual(expected, actual);
    }
}
