using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.WorkAssignment.PostWorkAssignment;

public sealed class PostWorkAssignmentHandler(IWorkAssignmentRepository workAssignmentRepository)
    : IRequestHandler<PostWorkAssignmentRequest, Result<string>>
{
    private readonly IWorkAssignmentRepository _workAssignmentRepository = workAssignmentRepository;
    public async Task<Result<string>> Handle(
        PostWorkAssignmentRequest request, 
        CancellationToken cancellationToken)
    {
        var workAssignemntPhrase = await _workAssignmentRepository.PostWorkAssignment(
            request.WoNo,
            request.ResourceSeq);

        // return error
        if (workAssignemntPhrase.IsFailure)
        {
            return Result<string>.Failure(workAssignemntPhrase.Error);
        }

        return Result<string>.Success(workAssignemntPhrase.Value);
    }
}
