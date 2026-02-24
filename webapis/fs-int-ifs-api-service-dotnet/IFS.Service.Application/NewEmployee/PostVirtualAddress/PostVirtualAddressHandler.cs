using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.NewEmployeeHandling;
using MediatR;

namespace IFS.Service.Application.NewEmployee.PostVirtualAddress;

public sealed class PostVirtualAddressHandler(INewEmploymentRepository newEmploymentRepository)
    : IRequestHandler<PostVirtualAddressRequest, Result<VirtualAddressModel>>
{
    private readonly INewEmploymentRepository _newEmploymentRepository = newEmploymentRepository;
    public async Task<Result<VirtualAddressModel>> Handle(
        PostVirtualAddressRequest request, 
        CancellationToken cancellationToken)
    {
        string payload = await JsonHelper.SerializeFromClassAsync(
            request);

        var virtualAddress = await _newEmploymentRepository.PostVirtualAddress(payload);

        // return error
        if (virtualAddress.IsFailure)
        {
            return Result<VirtualAddressModel>.Failure(virtualAddress.Error);
        }

        return Result<VirtualAddressModel>.Success(virtualAddress.Value);
    }
}
