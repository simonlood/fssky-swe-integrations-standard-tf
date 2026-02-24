using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.ServiceContract;
using MediatR;

namespace IFS.Service.Application.ServiceContract.GetCustomerOnServiceContractHead;

public record GetCustomerOnSCHeadRequest(string ContractId, string CustomerId) : IRequest<Result<CustomerOnHeadModel>>;

public sealed class GetCustomerOnSCHeadHandler(IServiceContractRepository serviceContractRepository)
    : IRequestHandler<GetCustomerOnSCHeadRequest, Result<CustomerOnHeadModel>>
{
    private readonly IServiceContractRepository _serviceContractRepository = serviceContractRepository;
    public async Task<Result<CustomerOnHeadModel>> Handle(
        GetCustomerOnSCHeadRequest request,
        CancellationToken cancellationToken)
    {
        var customersResult = await _serviceContractRepository.GetCustomerOnServiceContractHead(ContractId.Create(request.ContractId));

        // return error
        if (customersResult.IsFailure)
        {
            return Result<CustomerOnHeadModel>.Failure(customersResult.Error);
        }

        return Result<CustomerOnHeadModel>.Success(customersResult.Value);
    }
}
