using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.Resource.PatchMaintInfo;

public sealed class PatchMaintInfoHandler(IResourceRepository resourceRepository)
    : IRequestHandler<PatchMaintInfoRequest, Result<string>>
{
    private readonly IResourceRepository _resourceRepository = resourceRepository;
    public async Task<Result<string>> Handle(
        PatchMaintInfoRequest request, 
        CancellationToken cancellationToken)
    {
        string payload = await JsonHelper.SerializeFromClassAsync(new
        {
            request.Contract,
            request.OrgCode,
            request.MobUserDb,
            request.DefaultTimeType
        });

        var patchMaintInfo = await _resourceRepository.PatchMaintInfo(
            payload, 
            request.EmpNo, 
            request.ResourceSeq,
            request.CompanyId);

        // return error
        if (patchMaintInfo.IsFailure)
        {
            return Result<string>.Failure(patchMaintInfo.Error);
        }

        return Result<string>.Success(patchMaintInfo.Value);
    }
}
