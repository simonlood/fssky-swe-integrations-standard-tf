using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.NewEmployee.PostEmpAssistant;

public sealed class PostEmpAssistantHandler(INewEmploymentRepository newEmploymentRepository)
    : IRequestHandler<PostEmpAssistantRequest, Result<string>>
{
    private readonly INewEmploymentRepository _newEmploymentRepository = newEmploymentRepository;
    public async Task<Result<string>> Handle(
        PostEmpAssistantRequest request, 
        CancellationToken cancellationToken)
    {
        string payload = await JsonHelper.SerializeFromClassAsync(request);

        var empAssistantFinish = await _newEmploymentRepository.PostEmpAssistantFinish(payload);

        // return error
        if (empAssistantFinish.IsFailure)
        {
            return Result<string>.Failure(empAssistantFinish.Error);
        }

        return Result<string>.Success(empAssistantFinish.Value);
    }
}
