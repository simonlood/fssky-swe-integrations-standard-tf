using IFS.Service.Application.Common.Extensions;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using IFS.Service.Infrastructure.Extension;

namespace IFS.Service.Infrastructure.Repositories.PersonnelFile;

public class PrivateAddressHandlingRepository(IHttpClientFactory factory) : IPrivateAddressHandlingRepository
{
    private readonly HttpClient _client = factory.CreateClient("IFSClient");
    private const string PrivateAddressUri = "PersonnelFilePersonalPrivateAddressHandling.svc";

    public async Task<Result<PersonnelFileModel>> GetPrivateAddress(EmployeeNumber empNo, CompanyId companyId, string filter = "")
    {
        string requestUri = $"{PrivateAddressUri}/CompanyPersonSet(CompanyId='{companyId.Value}',EmpNo='{empNo.Value}'){filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<PersonnelFileModel>("GetPrivateAddress");
    }

    public async Task<Result<string>> PostPrivateAddress(string payload, string odataetag)
    {
        string requestUri = $"{PrivateAddressUri}/UpdateAddress";
        var response = await _client.SendAsyncWithHeaders(HttpMethod.Post, requestUri, payload, new Dictionary<string, string>()
        {
            ["If-Match"] = odataetag
        });

        return await response.HandleStringResponseOrFailure("PostPrivateAddress");
    }
}
