using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.ServiceContract;
using MediatR;

namespace IFS.Service.Application.ServiceContract.GetServiceContract;

public sealed class GetServiceContractHandler(IServiceContractRepository serviceContractRepository)
    : IRequestHandler<GetServiceContractRequest, Result<List<ServiceContractModel>>>
{
    private readonly IServiceContractRepository _serviceContractRepository = serviceContractRepository;
    public async Task<Result<List<ServiceContractModel>>> Handle(
        GetServiceContractRequest request, 
        CancellationToken cancellationToken)
    {
        var serviceContracts = await _serviceContractRepository.GetServiceContract(
            request.FunctionalObjMchCode,
            request.FunctionObjContract,
            request.WorkTypeId);


        // return error
        if (serviceContracts.IsFailure)
        {
            return Result<List<ServiceContractModel>>.Failure(serviceContracts.Error);
        }

        return Result<List<ServiceContractModel>>.Success(serviceContracts.Value);
    }
}
