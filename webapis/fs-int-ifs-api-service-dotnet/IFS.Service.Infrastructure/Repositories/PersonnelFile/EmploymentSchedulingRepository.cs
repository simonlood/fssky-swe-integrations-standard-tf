using IFS.Service.Application.Common.Extensions;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;
using IFS.Service.Infrastructure.Extension;

namespace IFS.Service.Infrastructure.Repositories.PersonnelFile;

public class EmploymentSchedulingRepository(IHttpClientFactory factory) : IEmploymentSchedulingRepository
{
    private readonly HttpClient _client = factory.CreateClient("IFSClient");
    private const string ScheduleHandlingUri = "PersonnelFileEmployementScheduleHandling.svc"; 

    public async Task<Result<List<EmpScheduleModel>>> GetEmpSchedule(EmployeeNumber empNo, CompanyId companyId, string filter = "")
    {
        string requestUri = $"{ScheduleHandlingUri}/CompanyPersonSet(CompanyId='{companyId.Value}',EmpNo='{empNo.Value}')/EmpSchedules{filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<List<EmpScheduleModel>>("GetEmpSchedule");
    }

    public async Task<Result<string>> PatchEmpSchedule(string payload, EmployeeNumber empNo, CompanyId companyId, string odataetag, string validFrom)
    {
        string requestUri = $"{ScheduleHandlingUri}/CompanyPersonSet(CompanyId='{companyId.Value}',EmpNo='{empNo.Value}')" +
            $"/EmpSchedules(CompanyId='{companyId.Value}',EmpNo='{empNo.Value}',ValidFrom={validFrom})";

        var response = await _client.SendAsyncWithHeaders(HttpMethod.Patch, requestUri, payload, new Dictionary<string, string>()
        {
            ["If-Match"] = odataetag
        });
        return await response.HandleStringResponseOrFailure("PatchEmpSchedule");
    }
}
