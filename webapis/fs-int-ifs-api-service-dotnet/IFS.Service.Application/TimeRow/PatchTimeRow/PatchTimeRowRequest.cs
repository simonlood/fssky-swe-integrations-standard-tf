using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.TimeRow;
using MediatR;

namespace IFS.Service.Application.TimeRow.PatchTimeRow;

public record PatchTimeRowRequest(
    double Quantity,
    string ReportComment,
    int TaskSeq,
    string? Filter) : IRequest<Result<TimeRowModel>>;

