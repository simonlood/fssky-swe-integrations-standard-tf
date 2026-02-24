using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.EmployeeAddressInformation;
using IFS.Service.Infrastructure.Extension;

namespace IFS.Service.Infrastructure.Repositories.Employment;

public class EmployeeAddressInfoRepository(IHttpClientFactory factory) : IEmployeeAddressInfoRepository
{
    private readonly HttpClient _client = factory.CreateClient("IFSClient");
    private const string ServiceUri = "EmployeeAddressInformationHandling.svc/Reference_QryPersAddressOv";

    public async Task<Result<List<QryPersAddressModel>>> GetEntitiesFromQryPersAddressOv(string filter = "")
    {
        string requestUri = $"{ServiceUri}{filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<List<QryPersAddressModel>>("GetEntitiesFromQryPersAddressOv");
    }
}
