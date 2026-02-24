using TechApp.Application.Common.Extensions;
using TechApp.Application.Common.Interfaces;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Infrastructure.Repositories;

public class PersonnelFileEmployementsHandlingRepository : IPersonnelFileEmployementsHandlingRepository
{
    private readonly HttpClient _httpClient;
    private const string EmployementPeriodsHandling = "PersonnelFileEmployementPeriodsHandling.svc";

    public PersonnelFileEmployementsHandlingRepository(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("IfsClient");
    }

    public async Task<Result<List<EmpEmployedTimeRowModel>>> GetEmpEmployedTimeRows(string? filter)
    {
        var requestUri = $"{EmployementPeriodsHandling}/Reference_EmpEmployedTimeRow{filter}";
        var response = await _httpClient.GetAsync(requestUri);

        return await response.HandleResponseDefaultOrFailure<List<EmpEmployedTimeRowModel>>("GetEmpEmployedTimeRows");
    }

    public async Task<Result<CompanyPersonModel>> GetCompanyPersonByKey(string companyId, string empNo)
    {
        var requestUri = $"{EmployementPeriodsHandling}/CompanyPersonSet(CompanyId='{companyId}',EmpNo='{empNo}')";
        var response = await _httpClient.GetAsync(requestUri);

        return await response.HandleResponseDefaultOrFailure<CompanyPersonModel>("GetCompanyPersonByKey");
    }
}
