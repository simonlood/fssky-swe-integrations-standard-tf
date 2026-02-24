using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;

namespace IFS.Service.Application.Common.Interfaces.Repositories;

public interface IEmploymentPeriodRepository
{
    public Task<Result<List<PeriodsSetModel>>> GetEmployeePeriods(EmployeeNumber empNo, CompanyId companyId, string filter = "");
    public Task<Result<string>> PostEmployeePeriod(string payload);
    public Task<Result<PeriodsSetModel>> PatchEmployeePeriod(EmployeeNumber empNo, CompanyId companyId, int seqNo, string payload);
}
