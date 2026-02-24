using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.FunctionalObject;
using IFS.Service.Domain.Models.IFSModels.EquipmentObjectPartyModel;
using IFS.Service.Infrastructure.Extension;

namespace IFS.Service.Infrastructure.Repositories;

public class FunctionalObjectRepository(IHttpClientFactory factory) : IFunctionalObjectRepository
{
    private readonly HttpClient _client = factory.CreateClient("IFSClient");
    private const string ServiceUri = "FunctionalObjectHandling.svc/EquipmentFunctionalSet";

    public async Task<Result<List<FunctionObjectModel>>> GetFunctionalObject(string filter)
    {
        var response = await _client.GetAsync(new Uri($"{ServiceUri}{filter}", UriKind.Relative));
        return await response.HandleResponseDefaultOrFailure<List<FunctionObjectModel>>("GetFunctionalObject");
    }

    public async Task<Result<List<EquipmentObjectPartyModel>>> GetEquipmentObjectParty(string filter)
    {
        var response = await _client.GetAsync(new Uri($"FunctionalObjectHandling.svc/EquipmentObjectPartySet{filter}", UriKind.Relative));
        return await response.HandleResponseDefaultOrFailure<List<EquipmentObjectPartyModel>>("GetEquipmentObjectParty");
    }
}
