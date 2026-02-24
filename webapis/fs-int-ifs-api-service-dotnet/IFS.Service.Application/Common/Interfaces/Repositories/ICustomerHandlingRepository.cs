using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.CustomerHandling;
using IFS.Service.Domain.Models.IFSModels.CustomerInfo;

namespace IFS.Service.Application.Common.Interfaces.Repositories;

public interface ICustomerHandlingRepository
{
    Task<Result<CustOrdCustomerModel>> GetCustOrdByCustomerId(CustomerId customerId, string filter);
    Task<Result<List<IdentityPayInfoModel>>> GetIdentityPayInfo(string filter);
    Task<Result<CustomerInfoModel>> GetCustomerInfoByCustomerId(CustomerId customerId, string filter);
    Task<Result<CustomerInfoAddressPublicModel>> GetCustomerInfoAddressPublicByKey(CustomerId customerId, string addressId, string filter);
}