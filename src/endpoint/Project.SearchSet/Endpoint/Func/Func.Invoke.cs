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
    // so they are read for the found items. The names are an addition to the search result:
    // if they cannot be read, the items are returned without them
    private async ValueTask<ProjectSetSearchOut> AddFinProjectsAsync(ProjectItem[] projects, CancellationToken cancellationToken)
    {
        var names = await Task.WhenAll(
            GetNamesAsync<DbLeadUnit>(
                projects, ProjectType.Lead, DbLeadUnit.QueryAll, DbLeadUnit.IdFieldName,
                static item => new(item.Id, PresaleProject.FindName(item.BusinessUnitName)), cancellationToken),
            GetNamesAsync<DbOpportunityUnit>(
                projects, ProjectType.Opportunity, DbOpportunityUnit.QueryAll, DbOpportunityUnit.IdFieldName,
                static item => new(item.Id, PresaleProject.FindName(item.BusinessUnitName)), cancellationToken),
            GetNamesAsync<DbIncidentProject>(
                projects, ProjectType.Incident, DbIncidentProject.QueryAll, DbIncidentProject.IdFieldName,
                static item => new(item.Id, item.SupportProjectName), cancellationToken)).ConfigureAwait(false);

        var finProjectNames = new Dictionary<(ProjectType, Guid), string>();
        foreach (var (type, id, name) in names.SelectMany(static items => items))
        {
            finProjectNames[(type, id)] = name;
        }

        return new()
        {
            Projects = projects.Select(WithFinProject).ToFlatArray()
        };

        ProjectItem WithFinProject(ProjectItem project)
            =>
            finProjectNames.TryGetValue((project.Type, project.Id), out var name) ? project with { FinProjectName = name } : project;
    }

    private async Task<List<(ProjectType Type, Guid Id, string Name)>> GetNamesAsync<TDb>(
        ProjectItem[] projects,
        ProjectType type,
        DbSelectQuery query,
        string idFieldName,
        Func<TDb, KeyValuePair<Guid, string?>> map,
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

        return
        [
            .. result.SuccessOrThrow().AsEnumerable().Select(map)
                .Where(static item => string.IsNullOrWhiteSpace(item.Value) is false)
                .Select(item => (type, item.Key, item.Value!))
        ];
    }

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