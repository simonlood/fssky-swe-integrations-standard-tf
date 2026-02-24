using TechApp.Application.Common.Extensions;
using TechApp.Application.Common.Interfaces;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Infrastructure.Repositories;

public class PersonnelFilePersonalPrivateAddressHandlingRepository : IPersonnelFilePersonalPrivateAddressHandlingRepository
{
    private readonly HttpClient _httpClient;
    private const string PersonnelFilePersonalPrivateAddressHandling = "PersonnelFilePersonalPrivateAddressHandling.svc";

    public PersonnelFilePersonalPrivateAddressHandlingRepository(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("IfsClient");
    }

    public async Task<Result<List<PrivateContactInfoModel>>> GetPrivateContactInfo(string? filter)
    {
        var requestUri = $"{PersonnelFilePersonalPrivateAddressHandling}/PrivateContactInfoSet{filter}";
        var response = await _httpClient.GetAsync(requestUri);

        return await response.HandleResponseDefaultOrFailure<List<PrivateContactInfoModel>>("GetPrivateContactInfo");
    }
}
