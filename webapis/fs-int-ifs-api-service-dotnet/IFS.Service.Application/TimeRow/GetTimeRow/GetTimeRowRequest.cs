using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.TimeRow;
using MediatR;

namespace IFS.Service.Application.TimeRow.GetTimeRow;

public record GetTimeRowRequest(
    int TaskSeq, 
    string? Filter,
    string? Select) : IRequest<Result<List<TimeRowModel>>>;
