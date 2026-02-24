using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.CustomerInfo;
using MediatR;

namespace IFS.Service.Application.CustomerHandling.GetCustomerInfo
{
    public record GetCustomerInfoRequest(string CustomerId, string? Filter): IRequest<Result<CustomerInfoModel>>;

    public sealed class GetCustomerInfoHandler(ICustomerHandlingRepository customerHandlingRepository)
        : IRequestHandler<GetCustomerInfoRequest, Result<CustomerInfoModel>>
    {
        private readonly ICustomerHandlingRepository _customerHandlingRepository = customerHandlingRepository;

        public async Task<Result<CustomerInfoModel>> Handle
            (GetCustomerInfoRequest request, 
            CancellationToken cancellationToken)
        {
            var customerInfoResult = await _customerHandlingRepository.GetCustomerInfoByCustomerId(
                CustomerId.Create(request.CustomerId),
                QueryHelper.Build(
                    ("filter", request.Filter)));
            
            // return error
            if (customerInfoResult.IsFailure)
            {
                return Result<CustomerInfoModel>.Failure(customerInfoResult.Error);
            }

            return Result<CustomerInfoModel>.Success(customerInfoResult.Value);
        }
    }
}
