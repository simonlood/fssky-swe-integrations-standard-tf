using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.EmploymentPeriodsHandling;
using IFS.Service.Infrastructure.Extension;

namespace IFS.Service.Infrastructure.Repositories.Employment;

public class PeriodsHandlingRepository(IHttpClientFactory factory) : IPeriodsHandlingRepository
{
    private readonly HttpClient _client = factory.CreateClient("IFSClient");
    private const string ServiceUri = "EmploymentPeriodsHandling.svc/EmpEmployedTimes";

    public async Task<Result<List<EmpEmployedTimeModel>>> GetEntitiesFromEmpEmployedTimes(string filter = "")
    {
        string requestUri = $"{ServiceUri}{filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<List<EmpEmployedTimeModel>>("GetEntitiesFromEmpEmployedTimes");
    }

}
