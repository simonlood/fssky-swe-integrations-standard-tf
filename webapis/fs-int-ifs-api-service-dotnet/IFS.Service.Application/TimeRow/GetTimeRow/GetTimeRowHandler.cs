using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.TimeRow;
using MediatR;

namespace IFS.Service.Application.TimeRow.GetTimeRow;

public sealed class GetTimeRowHandler(ITimeRowRepository timeRowRepository) : 
    IRequestHandler<GetTimeRowRequest, Result<List<TimeRowModel>>>
{
    private readonly ITimeRowRepository _timeRowRepository = timeRowRepository;
    public async Task<Result<List<TimeRowModel>>> Handle(
        GetTimeRowRequest request,
        CancellationToken cancellationToken)
    {
        var timerows = await _timeRowRepository.GetTimeRows(
            request.TaskSeq,
            QueryHelper.Build(
                ("filter", request.Filter), 
                ("select", request.Select)));

        // return error
        if (timerows.IsFailure)
        {
            return Result<List<TimeRowModel>>.Failure(timerows.Error);
        }

        return Result<List<TimeRowModel>>.Success(timerows.Value);        
    }
}
