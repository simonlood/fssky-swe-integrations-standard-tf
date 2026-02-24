using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;

namespace IFS.Service.Application.Common.Interfaces.Repositories;

public interface IPersonnelFileRepository
{
    public Task<Result<PersonnelFileModel>> GetCompanyPerson(EmployeeNumber empNo, string filter = "");
    public Task<Result<List<PersonnelFileModel>>> GetEntitiesInCompanyPerson(string filter = "");
    public Task<Result<PersonIdRefModel>> GetPersonIdRef(EmployeeNumber empNo, string filter = "");
    public Task<Result<JobIdRefModel>> GetJobIdRef(EmployeeNumber empNo);
    public Task<Result<CompanyWorkLocationModel>> GetCompanyWorkLocation(CompanyId companyId, CompanyOffice companyOffice);
    public Task<Result<EmployeeWorkLocationRefModel>> GetEmployeeWorkLocationRef(EmployeeNumber empNo);
    public Task<Result<EmployeeCategoryRefModel>> GetEmployeeCategoryRef(EmployeeNumber empNo);
    public Task<Result<List<CompanyEmployeePropertiesModel>>> GetCompanyEmployeeProperties(string filter = "");

}
