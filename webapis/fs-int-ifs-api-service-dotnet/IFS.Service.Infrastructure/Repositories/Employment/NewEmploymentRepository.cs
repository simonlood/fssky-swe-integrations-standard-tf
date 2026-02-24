using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.NewEmployeeHandling;
using IFS.Service.Infrastructure.Extension;
using System.Text;

namespace IFS.Service.Infrastructure.Repositories.Employment;

public class NewEmploymentRepository(IHttpClientFactory factory) : INewEmploymentRepository
{
    private readonly HttpClient _client = factory.CreateClient("IFSClient");
    private const string ServiceUri = "NewEmploymentHandling.svc";

    public async Task<Result<NewEmploymentModel>> PostNewEmployee(string payload)
    {
        var requestUri = $"{ServiceUri}/NewEmploymentSet";
        var httpContent = new StringContent(payload, Encoding.UTF8, "application/json");
        var response = await _client.PostAsync(requestUri, httpContent);
        return await response.HandleResponseDefaultOrFailure<NewEmploymentModel>("PostNewEmployee");
    }

    public async Task<Result<VirtualAddressModel>> PostVirtualAddress(string payload)
    {
        var requestUri = $"{ServiceUri}/AddressVirtualSet";
        var httpContent = new StringContent(payload, Encoding.UTF8, "application/json");
        var response = await _client.PostAsync(requestUri, httpContent);
        return await response.HandleResponseDefaultOrFailure<VirtualAddressModel>("PostNewEmployee");
    }

    public async Task<Result<string>> PostAddressDetails(string payload)
    {
        var requestUri = $"{ServiceUri}/InsertAddressDetails";
        var httpContent = new StringContent(payload, Encoding.UTF8, "application/json");
        var response = await _client.PostAsync(requestUri, httpContent);
        return await response.HandleStringResponseOrFailure("PostAddressDetails");
    }

    public async Task<Result<WorkLocationModel>> PostWorkLocation(string payload, string Objkey)
    {
        var requestUri = $"{ServiceUri}/NewEmploymentSet(Objkey='{Objkey}')/WorkLocationArray";
        var httpContent = new StringContent(payload, Encoding.UTF8, "application/json");
        var response = await _client.PostAsync(requestUri, httpContent);
        return await response.HandleResponseDefaultOrFailure<WorkLocationModel>("PostWorkLocation");
    }

    public async Task<Result<string>> PostInsertPosition(string payload, string Objkey)
    {
        var requestUri = $"{ServiceUri}/NewEmploymentSet(Objkey='{Objkey}')/EmploymentArray";
        var httpContent = new StringContent(payload, Encoding.UTF8, "application/json");
        var response = await _client.PostAsync(requestUri, httpContent);
        return await response.HandleStringResponseOrFailure("PostWorkLocation");
    }
    public async Task<Result<string>> PostEmpAssistantFinish(string payload)
    {
        var requestUri = $"{ServiceUri}/EmployeeAssistantFinish";
        var httpContent = new StringContent(payload, Encoding.UTF8, "application/json");
        var response = await _client.PostAsync(requestUri, httpContent);
        return await response.HandleStringResponseOrFailure("PostWorkLocation");
    }

}
