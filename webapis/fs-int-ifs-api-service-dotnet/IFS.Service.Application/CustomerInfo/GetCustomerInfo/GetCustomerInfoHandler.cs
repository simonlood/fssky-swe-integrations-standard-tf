using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.CustomerInfo;
using MediatR;

namespace IFS.Service.Application.CustomerInfo.GetCustomerInfo;

public sealed class GetCustomerInfoHandler(ICustomerInfoRepository customerInfoRepository)
    : IRequestHandler<GetCustomerInfoRequest, Result<List<CustomerInfoModel>>>
{
    private readonly ICustomerInfoRepository _customerInfoRepository = customerInfoRepository;
    public async Task<Result<List<CustomerInfoModel>>> Handle(
        GetCustomerInfoRequest request, 
        CancellationToken cancellationToken)
    {
        var customerInfo = await _customerInfoRepository.GetCustomerInfo(
            request.Type,
            request.MchCode ?? "",
            request.Contract ?? "",
            request.CustomerNo ?? "");

        // return error
        if (customerInfo.IsFailure)
        {
            return Result<List<CustomerInfoModel>>.Failure(customerInfo.Error);
        }

        return Result<List<CustomerInfoModel>>.Success(customerInfo.Value);
    }
}
