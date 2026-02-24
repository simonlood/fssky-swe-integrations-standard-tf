using IFS.Service.Application.Common.Extensions;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling.Employment;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;
using IFS.Service.Infrastructure.Extension;

namespace IFS.Service.Infrastructure.Repositories.PersonFilePersonal;

public class EmploymentAssignmentRepository(IHttpClientFactory factory) : IEmploymentAssignmentRepository
{
    private readonly HttpClient _client = factory.CreateClient("IFSClient");
    private const string EmployementHandlingUri = "PersonnelFileEmployementHandling.svc";
    private const string EmployementAssignmentUri = "PersonnelFileEmployementAssignmentsHandling.svc";

    public async Task<Result<List<JobDetailsModel>>> GetJobDetails(EmployeeNumber empNo, CompanyId companyId, string filter = "")
    {
        string requestUri = $"{EmployementAssignmentUri}/CompanyPersonSet(CompanyId='{companyId.Value}',EmpNo='{empNo.Value}')/JobDetailsSet{filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<List<JobDetailsModel>>("GetJobDetails");
    }

    public async Task<Result<ActiveEmployeeModel>> GetActiveEmployee(EmployeeNumber empNo, CompanyId companyId, string filter = "")
    {
        string requestUri = $"{EmployementAssignmentUri}/ActiveEmployees(CompanyId='{companyId.Value}',EmpNo='{empNo.Value}'){filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<ActiveEmployeeModel>("GetJobDetails");
    }

    public async Task<Result<WorkLocationDetailsModel>> GetWorkLocationDetails(CompanyId companyId, CompanyOffice companyOffice)
    {
        string requestUri = $"{EmployementAssignmentUri}/GetWorkLocDetails(CompanyId='{companyId.Value}',CompanyOffice='{companyOffice.Value}')";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<WorkLocationDetailsModel>("GetWorkLocationDetails");
    }

    public async Task<Result<List<OrganizationSetModel>>> GetOrganizationSet(EmployeeNumber empNo, CompanyId companyId, string filter = "")
    {
        string requestUri = $"{EmployementAssignmentUri}/CompanyPersonSet(CompanyId='{companyId.Value}',EmpNo='{empNo.Value}')/OrganizationSet{filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<List<OrganizationSetModel>>("GetOrganizationSet");
    }

    public async Task<Result<OrganizationsModel>> GetOrganizations(CompanyId companyId, OrganizationCode orgCode, string filter = "")
    {
        string requestUri = $"{EmployementAssignmentUri}/Organizations(CompanyId='{companyId.Value}',OrgCode='{orgCode.Value}'){filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<OrganizationsModel>("GetOrganizations");
    }


    public async Task<Result<List<EmpWorkLocationModel>>> GetAssignmentEmployeeWorkLocation(EmployeeNumber empNo, CompanyId companyId, string filter = "")
    {
        string requestUri = $"{EmployementAssignmentUri}/CompanyPersonSet(CompanyId='{companyId.Value}',EmpNo='{empNo.Value}')/AssignmentEmployeeWorkLocationSet{filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<List<EmpWorkLocationModel>>("GetEmployeeWorkLocation");
    }

    public async Task<Result<List<LovCompanyJobModel>>> GetLovCompanyJob(string filter = "")
    {
        string requestUri = $"{EmployementAssignmentUri}/Reference_LovCompanyJob{filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<List<LovCompanyJobModel>>("GetLovCompanyJob");
    }

    public async Task<Result<string>> PatchAssignmentEmployeeWorkLocation(string payload, EmployeeNumber empNo, CompanyId companyId, string odataetag, int seqNo)
    {
        string requestUri = $"{EmployementAssignmentUri}/CompanyPersonSet(CompanyId='{companyId.Value}',EmpNo='{empNo.Value}')/AssignmentEmployeeWorkLocationSet(SeqNo={seqNo})";
        var response = await _client.SendAsyncWithHeaders(HttpMethod.Patch, requestUri, payload, new Dictionary<string, string>()
        {
            ["If-Match"] = odataetag
        });
        return await response.HandleStringResponseOrFailure("PatchEmployeeWorkLocation");
    }

    public async Task<Result<string>> PatchOrganizationSet(string payload, EmployeeNumber empNo, CompanyId companyId, string odataetag, int assignmentSeqNo)
    {
        string requestUri = $"{EmployementAssignmentUri}/CompanyPersonSet(CompanyId='{companyId.Value}',EmpNo='{empNo.Value}')/OrganizationSet(AssignmentSeqNo={assignmentSeqNo})";
        var response = await _client.SendAsyncWithHeaders(HttpMethod.Patch, requestUri, payload, new Dictionary<string, string>()
        {
            ["If-Match"] = odataetag
        });

        return await response.HandleStringResponseOrFailure("PatchEmployeePersonalInfo");
    }

    public async Task<Result<string>> PatchJobDetails(string payload, EmployeeNumber empNo, CompanyId companyId, string odataetag, string jobId, string validFrom)
    {
        string jobDetailUri = $"/JobDetailsSet(CompanyId='{companyId.Value}',EmpNo='{empNo.Value}',JobId='{jobId}',ValidFrom={validFrom})";
        string requestUri = $"{EmployementAssignmentUri}/CompanyPersonSet(CompanyId='{companyId.Value}',EmpNo='{empNo.Value}'){jobDetailUri}";
        var response = await _client.SendAsyncWithHeaders(HttpMethod.Patch, requestUri, payload, new Dictionary<string, string>()
        {
            ["If-Match"] = odataetag
        });

        return await response.HandleStringResponseOrFailure("PatchEmployeePersonalInfo");
    }

    public async Task<Result<CompanyPersonModel>> PatchCompanyPersonSet(string payload, EmployeeNumber empNo, CompanyId companyId, string odataetag)
    {
        string requestUri = $"{EmployementHandlingUri}/CompanyPersonSet(CompanyId='{companyId.Value}',EmpNo='{empNo.Value}')";
        var response = await _client.SendAsyncWithHeaders(HttpMethod.Patch, requestUri, payload, new Dictionary<string, string>()
        {
            ["If-Match"] = odataetag
        });

        return await response.HandleResponseDefaultOrFailure<CompanyPersonModel>("PatchEmployeePersonalInfo");
    }
}
