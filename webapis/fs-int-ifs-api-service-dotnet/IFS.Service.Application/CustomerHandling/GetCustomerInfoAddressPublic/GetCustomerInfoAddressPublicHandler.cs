using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.CustomerHandling;
using IFS.Service.Domain.Models.IFSModels.CustomerInfo;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IFS.Service.Application.CustomerHandling.GetCustomerInfoAddressPublic
{
    public record GetCustomerInfoAddressPublicRequest(string CustomerId, string AddressId, string? filter) : IRequest<Result<CustomerInfoAddressPublicModel>>;

    public sealed class GetCustomerInfoAddressPublicHandler(ICustomerHandlingRepository customerHandlingRepository) 
        : IRequestHandler<GetCustomerInfoAddressPublicRequest, Result<CustomerInfoAddressPublicModel>>
    {
        private readonly ICustomerHandlingRepository _customerHandlingRepository = customerHandlingRepository;

        public async Task<Result<CustomerInfoAddressPublicModel>> Handle(
            GetCustomerInfoAddressPublicRequest request, 
            CancellationToken cancellationToken)
        {
            var customerInfoAddressPublicResult = await _customerHandlingRepository.GetCustomerInfoAddressPublicByKey(
                CustomerId.Create(request.CustomerId),
                request.AddressId,
                QueryHelper.Build(
                    ("filter", request.filter)));

            // return error
            if (customerInfoAddressPublicResult.IsFailure)
            {
                return Result<CustomerInfoAddressPublicModel>.Failure(customerInfoAddressPublicResult.Error);
            }

            return Result<CustomerInfoAddressPublicModel>.Success(customerInfoAddressPublicResult.Value);
        }
    }
}