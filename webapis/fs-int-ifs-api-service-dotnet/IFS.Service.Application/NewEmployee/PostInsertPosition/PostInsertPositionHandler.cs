using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.NewEmployee.PostInsertPosition;

public sealed class PostInsertPositionHandler(INewEmploymentRepository newEmploymentRepository)
    : IRequestHandler<PostInsertPositionRequest, Result<string>>
{
    private readonly INewEmploymentRepository _newEmploymentRepository = newEmploymentRepository;
    public async Task<Result<string>> Handle(
        PostInsertPositionRequest request, 
        CancellationToken cancellationToken)
    {
        string payload = await JsonHelper.SerializeFromClassAsync(request);

        var insertPostion = await _newEmploymentRepository.PostInsertPosition(payload, request.ParentObjkey);

        // return error
        if (insertPostion.IsFailure)
        {
            return Result<string>.Failure(insertPostion.Error);
        }

        return Result<string>.Success(insertPostion.Value);
    }
}
