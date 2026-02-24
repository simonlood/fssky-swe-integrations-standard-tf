using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.ServiceContract;
using MediatR;

namespace IFS.Service.Application.ServiceContract.GetServiceContract;

public record GetServiceContractRequest(
    string FunctionalObjMchCode,
    string FunctionObjContract,
    string WorkTypeId) : IRequest<Result<List<ServiceContractModel>>>;
