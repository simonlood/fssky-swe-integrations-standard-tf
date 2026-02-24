using IFS.Service.Application.Common.Errors;
using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.TimeRow;
using MediatR;

namespace IFS.Service.Application.TimeRow.PatchTimeRow;

public sealed class PatchTimeRowHandler(ITimeRowRepository timeRowRepository)
    : IRequestHandler<PatchTimeRowRequest, Result<TimeRowModel>>
{
    private readonly ITimeRowRepository _timeRowRepository = timeRowRepository;
    public async Task<Result<TimeRowModel>> Handle(
        PatchTimeRowRequest request,
        CancellationToken cancellationToken)
    {

        var timerows = await _timeRowRepository
            .GetTimeRows(
            request.TaskSeq,
            QueryHelper.Build(("filter", request.Filter)));

        // get error
        if (timerows.IsFailure)
        {
            return Result<TimeRowModel>.Failure(timerows.Error);
        }

        // timerow does not exist
        if (timerows.Value.Count == 0)
        {
            /* return error */
            return Result<TimeRowModel>.Failure(TimeRowErrors.TimeRowDoesNotExist);
        }

        /* Update timerow */
        var updatedTimeRow = await _timeRowRepository.PatchTimeRow(
            timerows.Value.FirstOrDefault()!.OdataEtag,
            request.TaskSeq,
            TransactionId.Create((int)timerows.Value.FirstOrDefault()!.TransactionId!),
            request.Quantity,
            request.ReportComment);

        // update error
        if (updatedTimeRow.IsFailure)
        {
            return Result<TimeRowModel>.Failure(updatedTimeRow.Error);
        }

        return Result<TimeRowModel>.Success(updatedTimeRow.Value);
    }
}
