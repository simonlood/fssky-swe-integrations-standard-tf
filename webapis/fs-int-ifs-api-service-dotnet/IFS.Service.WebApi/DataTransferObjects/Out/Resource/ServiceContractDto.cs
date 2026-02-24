using IFS.Service.Domain.Models.IFSModels.ServiceContract;

namespace IFS.Service.WebApi.DataTransferObjects.Out.Resource;

public record ServiceContractDto(
    string ContractId,
    int LineNo,
    string ContractName,
    string CustomerNo,
    string Name,
    ContractIdRef ContractIdRef);
