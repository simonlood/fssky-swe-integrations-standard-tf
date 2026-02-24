using TechApp.Application.Common.Extensions;
using TechApp.Application.Common.Interfaces;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Infrastructure.Repositories;

public class PersonHandlingRepository : IPersonHandlingRepository
{
    private readonly HttpClient _httpClient;
    private const string PersonHandling = "PersonHandling.svc";

    public PersonHandlingRepository(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("IfsClient");
    }

    public async Task<Result<PersonInfoModel>> GetPersonInfoByKey(string personId)
    {
        var requestUri = $"{PersonHandling}/PersonInfoSet(PersonId='{personId}')";
        var response = await _httpClient.GetAsync(requestUri);

        return await response.HandleResponseDefaultOrFailure<PersonInfoModel>("GetPersonInfoByKey");
    }
}
