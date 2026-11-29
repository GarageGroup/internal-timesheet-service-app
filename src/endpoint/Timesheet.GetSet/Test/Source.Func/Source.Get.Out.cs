using System;
using Xunit;

namespace GarageGroup.Internal.Timesheet.Endpoint.Timesheet.GetSet.Test;

partial class TimesheetSetGetFuncSource
{
    public static TheoryData<FlatArray<DbTimesheet>, TimesheetSetGetOut> OutputGetTestData
        =>
        new()
        {
            {
                default,
                default
            },
            {
                [
                    new()
                    {
                        Duration = 1,
                        ProjectId = Guid.Parse("148e2a2e-2485-468d-9d58-90f348fd2398"),
                        ProjectTypeCode = 112,
                        ProjectName = "SomeFirstProjectName",
                        ProjectComment = "Some comment",
                        Subject = null,
                        Description = "Some description",
                        Id = Guid.Parse("c19387fa-7bbd-45ae-bc5f-8b2003c764af"),
                        TimesheetStateCode = 0,
                        Date = new(2024, 02, 01, 16, 30, 23),
                        FinProjectId = Guid.Parse("7c0e9c0a-6f5b-4f6e-9a57-0d8c2d1b9f11"),
                        FinProjectName = "Some support project"
                    },
                    new()
                    {
                        Duration = 5,
                        ProjectId = Guid.Parse("6402b74b-ab14-4332-86f1-ceeac380f7d7"),
                        ProjectTypeCode = 3,
                        ProjectName = "Some Lead",
                        Subject = "Some Lead Name",
                        Description = null,
                        Id = Guid.Parse("64aa110f-258a-4771-8a6b-21e8fb9fed5d"),
                        TimesheetStateCode = StateCode.Active,
                        Date = new(2024, 12, 21, 11, 10, 21),
                        FinProjectId = Guid.Parse("0b3f6d7e-52f1-4f0c-8a3e-6a4c9d2e1b55"),
                        FinProjectName = "\t "
                    },
                    new()
                    {
                        Duration = 2.5m,
                        ProjectId = Guid.Parse("52eb8367-f30f-4571-a6b5-333d59fbedf0"),
                        ProjectTypeCode = 10912,
                        ProjectName = "Some Second Lead",
                        Subject = "\n\r",
                        Description = string.Empty,
                        Id = Guid.Parse("a4db6d8e-a632-4f9c-ad8c-1c49261b6d85"),
                        TimesheetStateCode = StateCode.Canceled,
                        Date = new(2024, 03, 02, 12, 10, 24),
                        ProjectComment = "\t\t\t",
                        FinProjectId = Guid.Parse("52eb8367-f30f-4571-a6b5-333d59fbedf0"),
                        FinProjectName = "Some Second Lead"
                    },
                    new()
                    {
                        Duration = 7,
                        ProjectId = Guid.Parse("de1a7bf8-7991-4c2a-870d-e6153e83ee0a"),
                        ProjectTypeCode = -15,
                        ProjectName = "Third company",
                        Subject = string.Empty,
                        Description = "Some lead description",
                        Id = Guid.Parse("6f565e16-024a-4012-ad9d-150e32216125"),
                        TimesheetStateCode = StateCode.Canceled,
                        Date = new(2024, 05, 22, 0, 0, 0)
                    },
                    new()
                    {
                        Duration = 0,
                        ProjectId = Guid.Parse("db08f90b-2845-4092-ab38-05af92c8a433"),
                        ProjectTypeCode = 4,
                        Description = string.Empty,
                        Id = Guid.Parse("36d5fda9-fa30-45cb-bbb5-53df2d4e4d72"),
                        TimesheetStateCode = StateCode.Active,
                        Date = new(2024, 11, 2, 12, 20, 22)
                    }
                ],
                new()
                {
                    Timesheets =
                    [
                        new(
                            duration : 1,
                            projectId: Guid.Parse("148e2a2e-2485-468d-9d58-90f348fd2398"),
                            projectType: ProjectType.Incident,
                            projectName : "SomeFirstProjectName",
                            description : "Some description",
                            id: Guid.Parse("c19387fa-7bbd-45ae-bc5f-8b2003c764af"),
                            isActive: true,
                            date: new(2024, 02, 01))
                        {
                            ProjectComment = "Some comment",
                            FinProjectId = Guid.Parse("7c0e9c0a-6f5b-4f6e-9a57-0d8c2d1b9f11"),
                            FinProjectName = "Some support project"
                        },
                        new(
                            duration : 5,
                            projectId: Guid.Parse("6402b74b-ab14-4332-86f1-ceeac380f7d7"),
                            projectType: ProjectType.Opportunity,
                            projectName : "Some Lead Name",
                            description : string.Empty,
                            id: Guid.Parse("64aa110f-258a-4771-8a6b-21e8fb9fed5d"),
                            isActive: true,
                            date: new(2024, 12, 21))
                        {
                            // A name of white spaces is not a name
                            FinProjectId = Guid.Parse("0b3f6d7e-52f1-4f0c-8a3e-6a4c9d2e1b55")
                        },
                        new(
                            duration : 2.5m,
                            projectId: Guid.Parse("52eb8367-f30f-4571-a6b5-333d59fbedf0"),
                            projectType: ProjectType.Project,
                            projectName : "\n\r",
                            description : string.Empty,
                            id: Guid.Parse("a4db6d8e-a632-4f9c-ad8c-1c49261b6d85"),
                            isActive: false,
                            date: new(2024, 03, 02))
                        {
                            FinProjectId = Guid.Parse("52eb8367-f30f-4571-a6b5-333d59fbedf0"),
                            FinProjectName = "Some Second Lead"
                        },
                        new(
                            duration : 7,
                            projectId: Guid.Parse("de1a7bf8-7991-4c2a-870d-e6153e83ee0a"),
                            projectType: (ProjectType)(-15),
                            projectName : "Third company",
                            description : "Some lead description",
                            id: Guid.Parse("6f565e16-024a-4012-ad9d-150e32216125"),
                            isActive: false,
                            date: new(2024, 05, 22)),
                        new(
                            duration : 0,
                            projectId: Guid.Parse("db08f90b-2845-4092-ab38-05af92c8a433"),
                            projectType: ProjectType.Lead,
                            projectName : null,
                            description : string.Empty,
                            id: Guid.Parse("36d5fda9-fa30-45cb-bbb5-53df2d4e4d72"),
                            isActive: true,
                            date: new(2024, 11, 2))
                    ]
                }
            }
        };
}