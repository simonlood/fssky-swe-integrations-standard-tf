using MediatR;
using TechApp.Application.Common.Interfaces;
using TechApp.Application.Requests.WorkTask;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Handlers.WorkTask;

public sealed class PostJtTaskSalesLineHandler : IRequestHandler<PostJtTaskSalesLineRequest, Result<JtTaskSalesLineModel>>
{
    private readonly IWorkTaskHandlingRepository _workTaskHandlingRepository;

    public PostJtTaskSalesLineHandler(IWorkTaskHandlingRepository workTaskHandlingRepository)
    {
        _workTaskHandlingRepository = workTaskHandlingRepository;
    }

    public async Task<Result<JtTaskSalesLineModel>> Handle(PostJtTaskSalesLineRequest request, CancellationToken cancellationToken)
    {
        var jtTaskSalesLineResult = await _workTaskHandlingRepository.PostJtTaskSalesLine(request);

        if (jtTaskSalesLineResult.IsFailure)
        {
            return Result<JtTaskSalesLineModel>.Failure(jtTaskSalesLineResult.Error);
        }

        return Result<JtTaskSalesLineModel>.Success(jtTaskSalesLineResult.Value);
    }
}
