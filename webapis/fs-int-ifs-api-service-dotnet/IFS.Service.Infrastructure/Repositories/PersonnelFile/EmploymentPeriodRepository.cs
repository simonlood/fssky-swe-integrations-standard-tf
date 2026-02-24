using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using IFS.Service.Infrastructure.Extension;
using System.Text;

namespace IFS.Service.Infrastructure.Repositories.PersonnelFile;

public class EmploymentPeriodRepository(IHttpClientFactory factory) : IEmploymentPeriodRepository
{
    private readonly HttpClient _client = factory.CreateClient("IFSClient");
    private const string ServiceUri = "PersonnelFileEmployementPeriodsHandling.svc";

    public async Task<Result<List<PeriodsSetModel>>> GetEmployeePeriods(EmployeeNumber empNo, CompanyId companyId, string filter = "")
    {
        string requestUri = $"{ServiceUri}/CompanyPersonSet(CompanyId='{companyId.Value}',EmpNo='{empNo.Value}')/PeriodsSet{filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<List<PeriodsSetModel>>("GetEmployeePeriods");
    }

    public async Task<Result<string>> PostEmployeePeriod(string payload)
    {
        var requestUri = $"{ServiceUri}/AddPeriod";
        var httpContent = new StringContent(payload, Encoding.UTF8, "application/json");
        var response = await _client.PostAsync(requestUri, httpContent);
        return await response.HandleStringResponseOrFailure("PostEmployeePeriod");
    }

    public async Task<Result<PeriodsSetModel>> PatchEmployeePeriod(EmployeeNumber empNo, CompanyId companyId, int seqNo, string payload)
    {
        string reqPath = $"/CompanyPersonSet(CompanyId='{companyId.Value}',EmpNo='{empNo.Value}')/PeriodsSet(SeqNo={seqNo})";
        var requestUri = $"{ServiceUri}{reqPath}";
        var httpContent = new StringContent(payload, Encoding.UTF8, "application/json");
        var response = await _client.PatchAsync(requestUri, httpContent);
        return await response.HandleResponseDefaultOrFailure<PeriodsSetModel>("PatchEmployeePeriod");
    }
}