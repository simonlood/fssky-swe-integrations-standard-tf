using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using IFS.Service.Infrastructure.Extension;

namespace IFS.Service.Infrastructure.Repositories.PersonnelFile;

public class PersonnelFileRepository(IHttpClientFactory factory) : IPersonnelFileRepository
{
    private readonly HttpClient _client = factory.CreateClient("IFSClient");
    private const string ServiceUri = "PersonnelFileHandling.svc/CompanyPersonSet";
    private const string AssignmentsHandlingUri = "PersonnelFileEmployementAssignmentsHandling.svc";

    public async Task<Result<PersonnelFileModel>> GetCompanyPerson(EmployeeNumber empNo, string filter = "")
    {
        string requestUri = $"{ServiceUri}(CompanyId='{10}',EmpNo='{empNo.Value}'){filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<PersonnelFileModel>("GetCompanyPerson");
    }

    public async Task<Result<List<PersonnelFileModel>>> GetEntitiesInCompanyPerson(string filter = "")
    {
        string requestUri = $"{ServiceUri}{filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<List<PersonnelFileModel>>("GetEntitiesInCompanyPerson");
    }

    public async Task<Result<PersonIdRefModel>> GetPersonIdRef(EmployeeNumber empNo, string filter = "")
    {
        string requestUri = $"{ServiceUri}(CompanyId='{10}',EmpNo='{empNo}')/PersonIdRef{filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<PersonIdRefModel>("GetPersonIdRef");
    }

    public async Task<Result<JobIdRefModel>> GetJobIdRef(EmployeeNumber empNo)
    {
        string requestUri = $"{ServiceUri}(CompanyId='{10}',EmpNo='{empNo.Value}')/JobIdRef";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<JobIdRefModel>("GetJobIdRef");
    }

    public async Task<Result<EmployeeWorkLocationRefModel>> GetEmployeeWorkLocationRef(EmployeeNumber empNo)
    {
        string requestUri = $"{ServiceUri}(CompanyId='{10}',EmpNo='{empNo.Value}')/EmployeeWorkLocationRef";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<EmployeeWorkLocationRefModel>("GetEmployeeWorkLocationRef");
    }

    public async Task<Result<EmployeeCategoryRefModel>> GetEmployeeCategoryRef(EmployeeNumber empNo)
    {
        string requestUri = $"{ServiceUri}(CompanyId='{10}',EmpNo='{empNo.Value}')/EmployeeCategoryRef";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<EmployeeCategoryRefModel>("GetEmployeeCategoryRef");
    }
    public async Task<Result<CompanyWorkLocationModel>> GetCompanyWorkLocation(CompanyId companyId, CompanyOffice companyOffice)
    {
        string requestUri = $"{AssignmentsHandlingUri}/GetWorkLocDetails(CompanyId='{companyId.Value}',CompanyOffice='{companyOffice.Value}')";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<CompanyWorkLocationModel>("GetCompanyWorkLocation");
    }

    /* Can be moved into a separate repository for PersonnelFilePropertiesHandling... */
    public async Task<Result<List<CompanyEmployeePropertiesModel>>> GetCompanyEmployeeProperties(string filter = "")
    {
        string requestUri = $"PersonnelFilePropertiesHandling.svc/CompanyEmployeeProperties";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<List<CompanyEmployeePropertiesModel>>("GetCompanyEmployeeProperties");
    }
}