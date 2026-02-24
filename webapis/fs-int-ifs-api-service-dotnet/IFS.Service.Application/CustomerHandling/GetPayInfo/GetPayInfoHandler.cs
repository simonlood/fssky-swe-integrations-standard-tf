using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.CustomerHandling;
using MediatR;

namespace IFS.Service.Application.CustomerHandling.GetPayInfo;


public record GetPayInfoRequest(string? Filter, string? Select) : IRequest<Result<List<IdentityPayInfoModel>>>;

public sealed class GetPayInfoHandler(ICustomerHandlingRepository customerHandlingRepository)
    : IRequestHandler<GetPayInfoRequest, Result<List<IdentityPayInfoModel>>>
{
    private readonly ICustomerHandlingRepository _customerHandlingRepository = customerHandlingRepository;

    public async Task<Result<List<IdentityPayInfoModel>>> Handle(
        GetPayInfoRequest request,
        CancellationToken cancellationToken)
    {
        var identityPayInfoResult = await _customerHandlingRepository.GetIdentityPayInfo(
            QueryHelper.Build(
                ("select", request.Select),
                ("filter", request.Filter)));

        // return error
        if (identityPayInfoResult.IsFailure)
        {
            return Result<List<IdentityPayInfoModel>>.Failure(identityPayInfoResult.Error);
        }

        return Result<List<IdentityPayInfoModel>>.Success(identityPayInfoResult.Value);
    }
}
