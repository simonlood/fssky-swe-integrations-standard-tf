using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling.Employment;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;

namespace IFS.Service.Application.Common.Interfaces.Repositories;

public interface IEmploymentAssignmentRepository
{
    Task<Result<List<JobDetailsModel>>> GetJobDetails(EmployeeNumber empNo, CompanyId companyId, string filter = "");
    Task<Result<ActiveEmployeeModel>> GetActiveEmployee(EmployeeNumber empNo, CompanyId companyId, string filter = "");
    Task<Result<WorkLocationDetailsModel>> GetWorkLocationDetails(CompanyId companyId, CompanyOffice companyOffice);
    Task<Result<List<OrganizationSetModel>>> GetOrganizationSet(EmployeeNumber empNo, CompanyId companyId, string filter = "");
    Task<Result<OrganizationsModel>> GetOrganizations(CompanyId companyId, OrganizationCode orgCode, string filter = "");
    Task<Result<List<EmpWorkLocationModel>>> GetAssignmentEmployeeWorkLocation(EmployeeNumber empNo, CompanyId companyId, string filter = "");
    Task<Result<List<LovCompanyJobModel>>> GetLovCompanyJob(string filter = "");
    Task<Result<string>> PatchOrganizationSet(string payload, EmployeeNumber empNo, CompanyId companyId, string odataetag, int assignmentSeqNo);
    Task<Result<string>> PatchJobDetails(string payload, EmployeeNumber empNo, CompanyId companyId, string odataetag, string jobId, string validFrom);
    Task<Result<CompanyPersonModel>> PatchCompanyPersonSet(string payload, EmployeeNumber empNo, CompanyId companyId, string odataetag);
    Task<Result<string>> PatchAssignmentEmployeeWorkLocation(string payload, EmployeeNumber empNo, CompanyId companyId, string odataetag, int seqNo);
}