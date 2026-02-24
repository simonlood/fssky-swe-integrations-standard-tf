using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.CustomerInfo;
using MediatR;

namespace IFS.Service.Application.CustomerInfo.GetCustOrdCustomer;

public record GetCustOrdCustomerRequest(string CustomerId, string? Select) : IRequest<Result<CustOrdCustomerModel>>;

public class GetCustOrdCustomerHandler(ICustomerHandlingRepository customerHandlingRepository) : IRequestHandler<GetCustOrdCustomerRequest, Result<CustOrdCustomerModel>>
{
    private readonly ICustomerHandlingRepository _customerHandlingRepository = customerHandlingRepository;

    public async Task<Result<CustOrdCustomerModel>> Handle(
        GetCustOrdCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _customerHandlingRepository.GetCustOrdByCustomerId(
            CustomerId.Create(request.CustomerId),
            QueryHelper.Build(("select", request.Select)));

        if (result.IsFailure)
        {
            return Result<CustOrdCustomerModel>.Failure(result.Error);
        }

        return Result<CustOrdCustomerModel>.Success(result.Value);
    }
}
