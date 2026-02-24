using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.ServiceContract;
using MediatR;

namespace IFS.Service.Application.ServiceContract.GetCustomerOnServiceContract;

public record GetCustomerOnSCRequest(string ContractId, string CustomerId) : IRequest<Result<CustomerOnServiceContractModel>>;

public sealed class GetCustomerOnSCHandler(IServiceContractRepository serviceContractRepository) : IRequestHandler<GetCustomerOnSCRequest, Result<CustomerOnServiceContractModel>>
{
    private readonly IServiceContractRepository _serviceContractRepository = serviceContractRepository;

    public async Task<Result<CustomerOnServiceContractModel>> Handle(
        GetCustomerOnSCRequest request,
        CancellationToken cancellationToken)
    {
        var customersResult = await _serviceContractRepository.GetCustomerOnServiceContract(
            ContractId.Create(request.ContractId), CustomerId.Create(request.CustomerId));

        // return error
        if (customersResult.IsFailure)
        {
            return Result<CustomerOnServiceContractModel>.Failure(customersResult.Error);
        }

        return Result<CustomerOnServiceContractModel>.Success(customersResult.Value);
    }
}
