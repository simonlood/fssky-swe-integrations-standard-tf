namespace IFS.Service.WebApi.DataTransferObjects.In;

public record GetServiceContractDto(
    string FunctionalObjMchCode,
    string FunctionObjContract,
    string WorkTypeId);
