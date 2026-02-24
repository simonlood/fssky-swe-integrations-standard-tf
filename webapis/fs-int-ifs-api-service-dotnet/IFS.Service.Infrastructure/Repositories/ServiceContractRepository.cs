using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.ServiceContract;
using IFS.Service.Infrastructure.Extension;

namespace IFS.Service.Infrastructure.Repositories;

public class ServiceContractRepository(IHttpClientFactory factory) : IServiceContractRepository
{
    private readonly HttpClient _client = factory.CreateClient("IFSClient");
    private const string EssentialsUri =
        "ServiceContractsForObjectHandling.svc/EquipmentObjects(MchCode='{MchCode}',Contract='{Contract}')" +
        "/ServiceContractArray?$top=1&$select=ContractId,ContractName,LineNo,CustomerNo,Name&$filter=(ExpiryDate ge date(now())" +
        " or ExpiryDate eq null) and Objstate eq 'Active' and WorkTypeId eq '{WorkTypeId}'" +
        " and LineNo lt 2000000 {Custom}&$expand=ContractIdRef($select=CPCode,Cf_Org_Code)&$orderby=ContractIdRef/CPCode";

    private const string ServiceUri = "ServiceContractHandling.svc";

    public async Task<Result<List<ServiceContractModel>>> GetServiceContract(string functionalObjMchCode,
        string functionalObjContract, string worktypeId)
    {
        /* Need to test differentiation between Locum Ks and Norra
           which currentyl relies on hack in ifsfunctions */

        string essentialsUri = EssentialsUri
            .Replace("{MchCode}", functionalObjMchCode)
            .Replace("{Contract}", functionalObjContract)
            .Replace("{WorkTypeId}", worktypeId)
            .Replace("{Custom}", "");

        var response = await _client.GetAsync(essentialsUri);
        return await response.HandleResponseDefaultOrFailure<List<ServiceContractModel>>("GetServiceContract");
    }

    public async Task<Result<CustomerOnServiceContractModel>> GetCustomerOnServiceContract(ContractId contractId, CustomerId customerId)
    {
        var requestUri = $"{ServiceUri}/ScServiceContractSet(ContractId='{contractId.Value}')" +
            $"/ContractCustomerArray(ContractId='{contractId.Value}',CustomerId='{customerId.Value}')/CustomerIdRef";
        var response = await _client.GetAsync(requestUri);

        return await response.HandleResponseDefaultOrFailure<CustomerOnServiceContractModel>("GetCustomerOnServiceContract");
    }

    public async Task<Result<CustomerOnHeadModel>> GetCustomerOnServiceContractHead(ContractId contractId)
    {
        var requestUri = $"{ServiceUri}/ScServiceContractSet(ContractId='{contractId.Value}')?$select=CustomerId";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<CustomerOnHeadModel>("GetCustomerOnServiceContractHead");
    }

}