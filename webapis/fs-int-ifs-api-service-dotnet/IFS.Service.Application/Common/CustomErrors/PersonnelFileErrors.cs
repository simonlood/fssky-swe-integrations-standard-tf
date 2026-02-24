using IFS.Service.Domain.Abstractions;

namespace IFS.Service.Application.Common.CustomErrors;

public class PersonnelFileErrors
{
    public static readonly Error JobDetailsEmpty =
     new("Jobdetails entities on current employee does not exist.");

    public static readonly Error OrganizationSetEmpty =
     new("OrganizationSet entities on current employee does not exist.");

    public static readonly Error WorkLocationEmpty =
     new("WorkLocationSet entities on current employee does not exist.");

    public static readonly Error EmpScheduleNotExist =
     new("EmpSchedule entities on current employee does not exist.");
}
