using IFS.Service.Application.Common.CustomErrors;
using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.Resource;
using MediatR;

namespace IFS.Service.Application.Resource.PatchMaintPersonEmployee;

public sealed class PatchMaintPersonEmployeeHandler(IResourceRepository resourceRepository)
    : IRequestHandler<PatchMaintPersonEmployeeRequest, Result<List<ResourceModel>>>
{
    private readonly IResourceRepository _resourceRepository = resourceRepository;
    public async Task<Result<List<ResourceModel>>> Handle(
        PatchMaintPersonEmployeeRequest request, 
        CancellationToken cancellationToken)
    {
        // Check if resource exists on employee
        var resource = await _resourceRepository.GetResource(request.EmpNo);

        // error
        if (resource.IsFailure)
        {
            return Result<List<ResourceModel>>.Failure(resource.Error);
        }

        // error
        if (resource.Value.Count == 0)
        {
            return Result<List<ResourceModel>>.Failure(ResourceErrors.ResourceNotExist);
        }

        // Update payload 
        string payload = await JsonHelper.SerializeFromClassAsync(new
        {
            request.Contract,
            request.OrgCode,
            request.MobUserDb,
            request.DefaultTimeType
        });

        // update maintpersonemployee with payload
        var updatemainPersonEmployee = await _resourceRepository.PatchMaintPersonEmployee(
            payload, 
            request.EmpNo,
            resource.Value.FirstOrDefault()!.ResourceSeq);

        // error
        if (updatemainPersonEmployee.IsFailure)
        {
            return Result<List<ResourceModel>>.Failure(updatemainPersonEmployee.Error);
        }

        // get updated resource
        var updatedResource = await _resourceRepository.GetResource(request.EmpNo);

        // error
        if (updatedResource.IsFailure)
        {
            return Result<List<ResourceModel>>.Failure(updatedResource.Error);
        }

        return Result<List<ResourceModel>>.Success(updatedResource.Value);
    }
}
