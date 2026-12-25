using GarageGroup.Infra;
using System;

namespace GarageGroup.Internal.Timesheet;

partial record class DbTimesheet
{
    [DbSelect(All, AliasName, $"{AliasName}.gg_duration")]
    public decimal Duration { get; init; }

    [DbSelect(All, AliasName, $"{AliasName}.regardingobjectid")]
    public Guid ProjectId { get; init; }

    [DbSelect(All, AliasName, $"{AliasName}.regardingobjecttypecode")]
    public int ProjectTypeCode { get; init; }

    [DbSelect(All, AliasName, $"{AliasName}.regardingobjectidname")]
    public string? ProjectName { get; init; }

    [DbSelect(All, ProjectAlias, $"{ProjectAlias}.gg_comment")]
    public string? ProjectComment { get; init; }

    [DbSelect(All, AliasName, SelectLastSubjectSql)]
    public string? Subject { get; init; }

    [DbSelect(All, AliasName, $"{AliasName}.gg_description")]
    public string? Description { get; init; }

    [DbSelect(All, AliasName, $"{AliasName}.activityid")]
    public Guid Id { get; init; }

    [DbSelect(All, AliasName, $"{AliasName}.statecode")]
    public StateCode TimesheetStateCode { get; init; }

    [DbSelect(All, AliasName, $"{AliasName}.gg_date")]
    public DateTime Date {  get; init; }

    // The project the time is accounted for. For a time entry of a project it is the project itself,
    // for a lead, an opportunity or an incident it is the project they are related to
    [DbSelect(All, AliasName, $"{AliasName}.gg_finproject_id")]
    public Guid? FinProjectId { get; init; }

    [DbSelect(All, AliasName, $"{AliasName}.gg_finproject_idname")]
    public string? FinProjectName { get; init; }

    [DbSelect(All, AliasName, $"{AliasName}.ownerid")]
    public Guid OwnerId { get; init; }
}