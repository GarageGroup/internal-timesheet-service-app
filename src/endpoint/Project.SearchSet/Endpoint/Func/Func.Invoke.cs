using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GarageGroup.Infra;

namespace GarageGroup.Internal.Timesheet;

partial class ProjectSetSearchFunc
{
    public ValueTask<Result<ProjectSetSearchOut, Failure<ProjectSetSearchFailureCode>>> InvokeAsync(
        ProjectSetSearchIn input, CancellationToken cancellationToken)
        =>
        AsyncPipeline.Pipe(
            input, cancellationToken)
        .Pipe(
            static @in => new DataverseSearchIn($"*{@in.SearchText}*")
            {
                Top = @in.Top,
                Entities = EntityNames,
                Filter = IsActiveFilter,
                CallerObjectId = @in.SystemUserId
            })
        .PipeValue(
            dataverseApi.SearchAsync)
        .MapFailure(
            static failure => failure.MapFailureCode(MapFailureCode))
        .MapSuccessValue(
            (success, token) => AddFinProjectsAsync(GetProjects(success.Value).ToArray(), token));

    // The search does not return the fields the project of a lead, an opportunity or an incident depends on,
    // nor the number of an incident, so they are read for the found items. They are an addition to the search result:
    // if they cannot be read, the items are returned without them
    private async ValueTask<ProjectSetSearchOut> AddFinProjectsAsync(ProjectItem[] projects, CancellationToken cancellationToken)
    {
        var details = await Task.WhenAll(
            GetDetailsAsync<DbLeadUnit>(
                projects, ProjectType.Lead, DbLeadUnit.QueryAll, DbLeadUnit.IdFieldName,
                static item => new(item.Id, PresaleProject.FindName(item.BusinessUnitName), null), cancellationToken),
            GetDetailsAsync<DbOpportunityUnit>(
                projects, ProjectType.Opportunity, DbOpportunityUnit.QueryAll, DbOpportunityUnit.IdFieldName,
                static item => new(item.Id, PresaleProject.FindName(item.BusinessUnitName), null), cancellationToken),
            GetDetailsAsync<DbIncidentProject>(
                projects, ProjectType.Incident, DbIncidentProject.QueryAll, DbIncidentProject.IdFieldName,
                static item => new(item.Id, item.SupportProjectName, item.Number), cancellationToken)).ConfigureAwait(false);

        var detailsByProject = new Dictionary<(ProjectType, Guid), ProjectDetails>();
        foreach (var (type, detail) in details.SelectMany(static items => items))
        {
            detailsByProject[(type, detail.Id)] = detail;
        }

        return new()
        {
            Projects = projects.Select(WithDetails).ToFlatArray()
        };

        ProjectItem WithDetails(ProjectItem project)
            =>
            detailsByProject.TryGetValue((project.Type, project.Id), out var detail)
                ? project with
                {
                    FinProjectName = string.IsNullOrWhiteSpace(detail.FinProjectName) ? null : detail.FinProjectName,
                    Number = string.IsNullOrWhiteSpace(detail.Number) ? null : detail.Number
                }
                : project;
    }

    private async Task<List<(ProjectType Type, ProjectDetails Details)>> GetDetailsAsync<TDb>(
        ProjectItem[] projects,
        ProjectType type,
        DbSelectQuery query,
        string idFieldName,
        Func<TDb, ProjectDetails> map,
        CancellationToken cancellationToken)
        where TDb : IDbEntity<TDb>
    {
        var ids = projects.Where(project => project.Type == type).Select(static project => project.Id).Distinct().ToArray();
        if (ids.Length is 0)
        {
            return [];
        }

        var dbQuery = query with
        {
            Filter = new DbParameterArrayFilter(
                fieldName: idFieldName,
                @operator: DbArrayFilterOperator.In,
                fieldValues: ids.Select(static id => (object?)id).ToFlatArray(),
                parameterPrefix: "id")
        };

        var result = await sqlApi.QueryEntitySetOrFailureAsync<TDb>(dbQuery, cancellationToken).ConfigureAwait(false);
        if (result.IsFailure)
        {
            return [];
        }

        return [.. result.SuccessOrThrow().AsEnumerable().Select(item => (type, map.Invoke(item)))];
    }

    private sealed record class ProjectDetails(Guid Id, string? FinProjectName, string? Number);

    private static IEnumerable<ProjectItem> GetProjects(FlatArray<DataverseSearchItem> items)
    {
        foreach (var item in items)
        {
            var projectType = GetProjectType(item);
            if (projectType is null)
            {
                continue;
            }

            yield return new(
                id: item.ObjectId,
                name: GetProjectName(item, projectType.Value),
                type: projectType.Value);
        }
    }

    private static ProjectSetSearchFailureCode MapFailureCode(DataverseFailureCode failureCode)
        =>
        failureCode switch
        {
            DataverseFailureCode.UserNotEnabled => ProjectSetSearchFailureCode.Forbidden,
            DataverseFailureCode.PrivilegeDenied => ProjectSetSearchFailureCode.Forbidden,
            DataverseFailureCode.SearchableEntityNotFound => ProjectSetSearchFailureCode.Forbidden,
            _ => default
        };
}