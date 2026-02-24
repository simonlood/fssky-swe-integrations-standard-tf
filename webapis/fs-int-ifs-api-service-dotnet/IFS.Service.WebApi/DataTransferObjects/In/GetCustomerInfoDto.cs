using IFS.Service.Domain.Models.IFSModels.CustomerInfo;

namespace IFS.Service.WebApi.DataTransferObjects.In;

public record GetCustomerInfoDto(
    CustomerInfoType Type,
    string MchCode,
    string Contract,
    string CustomerNo);