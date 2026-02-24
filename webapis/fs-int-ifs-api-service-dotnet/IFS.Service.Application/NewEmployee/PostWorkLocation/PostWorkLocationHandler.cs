using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.NewEmployeeHandling;
using MediatR;

namespace IFS.Service.Application.NewEmployee.PostWorkLocation;

public sealed class PostWorkLocationHandler(INewEmploymentRepository newEmploymentRepository)
    : IRequestHandler<PostWorkLocationRequest, Result<WorkLocationModel>>
{
    private readonly INewEmploymentRepository _newEmploymentRepository = newEmploymentRepository;
    public async Task<Result<WorkLocationModel>> Handle(
        PostWorkLocationRequest request, 
        CancellationToken cancellationToken)
    {
        string payload = await JsonHelper.SerializeFromClassAsync(
           request);

        var workLocation = await _newEmploymentRepository.PostWorkLocation(payload, request.ParentObjkey);

        // return error
        if (workLocation.IsFailure)
        {
            return Result<WorkLocationModel>.Failure(workLocation.Error);
        }

        return Result<WorkLocationModel>.Success(workLocation.Value);
    }
}
