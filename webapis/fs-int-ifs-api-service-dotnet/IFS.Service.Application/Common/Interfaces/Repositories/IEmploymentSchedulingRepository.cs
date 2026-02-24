using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;

namespace IFS.Service.Application.Common.Interfaces.Repositories;

public interface IEmploymentSchedulingRepository
{
    Task<Result<List<EmpScheduleModel>>> GetEmpSchedule(EmployeeNumber empNo, CompanyId companyId, string filter = "");
    Task<Result<string>> PatchEmpSchedule(string payload, EmployeeNumber empNo, CompanyId companyId, string odataetag, string validFrom);
}

