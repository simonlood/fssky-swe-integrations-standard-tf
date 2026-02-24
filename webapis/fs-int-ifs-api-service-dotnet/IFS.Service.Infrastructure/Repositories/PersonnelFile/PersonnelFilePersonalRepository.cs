using IFS.Service.Application.Common.Extensions;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using IFS.Service.Infrastructure.Extension;

namespace IFS.Service.Infrastructure.Repositories.PersonFilePersonal;

public class PersonnelFilePersonalRepository(IHttpClientFactory factory) : IPersonnelFilePersonalRepository
{
    private readonly HttpClient _client = factory.CreateClient("IFSClient");
    private const string PersonalFileUri = "PersonnelFilePersonalHandling.svc";

    public async Task<Result<List<PersonnelFileModel>>> GetPersonalFile(string filter = "")
    {
        string requestUri = $"{PersonalFileUri}/CompanyPersonSet{filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<List<PersonnelFileModel>>("GetPersonalFile");
    }

    public async Task<Result<string>> PatchPersonalFile(string payload, string empNo, string companyId, string odataetag)
    {
        string requestUri = $"{PersonalFileUri}/CompanyPersonSet(CompanyId='{companyId}',EmpNo='{empNo}')";
        var response = await _client.SendAsyncWithHeaders(HttpMethod.Patch, requestUri, payload, new Dictionary<string, string>()
        {
            ["If-Match"] = odataetag
        });

        return await response.HandleStringResponseOrFailure("PatchPersonalFile");
    }
}
