using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.TimeRow;
using MediatR;

namespace IFS.Service.Application.TimeRow.PostTimeRow;

public sealed class PostTimeRowHandler(ITimeRowRepository timeRowRepository)
    : IRequestHandler<PostTimeRowRequest, Result<TimeRowModel>>
{
    private readonly ITimeRowRepository _timeRowRepository = timeRowRepository;
    public async Task<Result<TimeRowModel>> Handle(PostTimeRowRequest request, CancellationToken cancellationToken)
    {
        var postedTimerow = await _timeRowRepository.PostTimeRow(request);

        if(postedTimerow.IsFailure)
        {
            return Result<TimeRowModel>.Failure(postedTimerow.Error);
        }

        return Result<TimeRowModel>.Success(postedTimerow.Value);
    }
}
