using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.CustomerInfo;

namespace IFS.Service.Application.Common.Interfaces.Repositories;

public interface ICustomerInfoRepository
{
    Task<Result<List<CustomerInfoModel>>> GetCustomerInfo(int type, string mchCode, string contract, string customerNo);

}
