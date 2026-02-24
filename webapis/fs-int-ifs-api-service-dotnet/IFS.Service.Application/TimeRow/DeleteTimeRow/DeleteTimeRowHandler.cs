using IFS.Service.Application.Common.Errors;
using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using MediatR;

namespace IFS.Service.Application.TimeRow.DeleteTimeRow;

public sealed class DeleteTimeRowHandler(ITimeRowRepository timeRowRepository)
    : IRequestHandler<DeleteTimeRowRequest, Result<string>>
{
    private readonly ITimeRowRepository _timeRowRepository = timeRowRepository;
    public async Task<Result<string>> Handle(DeleteTimeRowRequest request, CancellationToken cancellationToken)
    {

        var timerows = await _timeRowRepository
            .GetTimeRows(request.TaskSeq, QueryHelper.Build(("filter", request.Filter)));

        // return error
        if(timerows.IsFailure)
        {
            return Result<string>.Failure(timerows.Error);
        }

        // timerow does not exist
        if (timerows.Value.Count == 0)
        { 
            /* return error */
            return Result<string>.Failure(TimeRowErrors.TimeRowDoesNotExist);
        }

        var timerow = timerows.Value.FirstOrDefault();


        if (timerow is not null)
        {
            var deltedResult = await _timeRowRepository.DeleteTimeRow(
              timerow.OdataEtag,
              request.TaskSeq,
              TransactionId.Create((int)timerow.TransactionId!)); 

            if(deltedResult.IsFailure)
            {
                return Result<string>.Failure(deltedResult.Error);
            }
        }

        return Result<string>.Success("Timerow was successfully deleted.");
    }
}
