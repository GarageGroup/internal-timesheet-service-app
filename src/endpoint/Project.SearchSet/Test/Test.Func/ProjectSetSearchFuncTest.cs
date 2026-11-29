using System;
using System.Text.Json;
using System.Threading;
using GarageGroup.Infra;
using Moq;

namespace GarageGroup.Internal.Timesheet.Endpoint.Project.SearchSet.Test;

public static partial class ProjectSetSearchFuncTest
{
    private static readonly ProjectSetSearchIn SomeSearchInput
        =
        new(
            systemUserId: new("45b6e085-4d6e-4b2d-a26c-eb8c1c5a2e5e"),
            searchText: "Some search project name",
            top: 10);

    private static readonly DataverseSearchOut SomeDataverseOutput
        =
        new(
            totalRecordCount: 3,
            value:
            [
                new(
                    searchScore: 18.698789596557617,
                    objectId: new("cc1efd36-ceca-eb11-bacc-000d3a47050c"),
                    entityName: "opportunity",
                    extensionData: default),
                new(
                    searchScore: 19128,
                    objectId: new("727621b9-e663-44c1-a879-11b53596be4d"),
                    entityName: "lead",
                    extensionData:
                    [
                        new("subject", new(JsonSerializer.SerializeToElement("Some subject"))),
                        new("companyname", new(JsonSerializer.SerializeToElement("Some company name")))
                    ])
            ]);

    // The SQL API where no found item has a project the time is accounted for
    private static Mock<ISqlQueryEntitySetSupplier> BuildMockSqlApi()
        =>
        BuildMockSqlApi(default(FlatArray<DbLeadUnit>), default(FlatArray<DbOpportunityUnit>), default(FlatArray<DbIncidentProject>));

    private static Mock<ISqlQueryEntitySetSupplier> BuildMockSqlApi(
        in Result<FlatArray<DbLeadUnit>, Failure<Unit>> leads,
        in Result<FlatArray<DbOpportunityUnit>, Failure<Unit>> opportunities,
        in Result<FlatArray<DbIncidentProject>, Failure<Unit>> incidents)
    {
        var mock = new Mock<ISqlQueryEntitySetSupplier>();

        _ = mock
            .Setup(static a => a.QueryEntitySetOrFailureAsync<DbLeadUnit>(It.IsAny<IDbQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(leads);

        _ = mock
            .Setup(static a => a.QueryEntitySetOrFailureAsync<DbOpportunityUnit>(It.IsAny<IDbQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(opportunities);

        _ = mock
            .Setup(static a => a.QueryEntitySetOrFailureAsync<DbIncidentProject>(It.IsAny<IDbQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(incidents);

        return mock;
    }

    private static Mock<IDataverseSearchSupplier> BuildMockDataverseApi(
        in Result<DataverseSearchOut, Failure<DataverseFailureCode>> result)
    {
        var mock = new Mock<IDataverseSearchSupplier>();

        _ = mock
            .Setup(static a => a.SearchAsync(It.IsAny<DataverseSearchIn>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);

        return mock;
    }
}