using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.ServiceContract;

namespace IFS.Service.Application.Common.Interfaces.Repositories;

public interface IServiceContractRepository
{
    Task<Result<List<ServiceContractModel>>> GetServiceContract(string functionalObjMchCode, string functionalObjContract, string worktypeId);
    Task<Result<CustomerOnServiceContractModel>> GetCustomerOnServiceContract(ContractId contractId, CustomerId customerId);
    Task<Result<CustomerOnHeadModel>> GetCustomerOnServiceContractHead(ContractId contractId);
}
