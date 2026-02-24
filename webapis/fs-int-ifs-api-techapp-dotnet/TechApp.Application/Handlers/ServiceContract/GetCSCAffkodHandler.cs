using MediatR;
using TechApp.Application.Common.Helpers;
using TechApp.Application.Common.Interfaces;
using TechApp.Application.Requests.ServiceContract;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Handlers.ServiceContract;

public sealed class GetCSCAffkodHandler : IRequestHandler<GetCSCAffkodRequest, Result<List<CSCAffkodModel>>>
{
    private readonly IServiceContractHandlingRepository _serviceContractHandlingRepository;

    public GetCSCAffkodHandler(IServiceContractHandlingRepository serviceContractHandlingRepository)
    {
        _serviceContractHandlingRepository = serviceContractHandlingRepository;
    }

    public async Task<Result<List<CSCAffkodModel>>> Handle(GetCSCAffkodRequest request, CancellationToken cancellationToken)
    {
        var csCAffkodsResult = await _serviceContractHandlingRepository.GetCSCAffkod(QueryHelper.Build(("filter", request.Filter)));

        if (csCAffkodsResult.IsFailure)
        {
            return Result<List<CSCAffkodModel>>.Failure(csCAffkodsResult.Error);
        }

        return Result<List<CSCAffkodModel>>.Success(csCAffkodsResult.Value);
    }
}
