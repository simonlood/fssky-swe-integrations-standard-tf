using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;


namespace IFS.Service.Application.Common.Interfaces.Repositories;

public interface IJobAssignmentRepository
{
    Task<Result<JobDetailsJobId>> GetJobDetailsJobId(CompanyId companyId, JobId jobId);
}
