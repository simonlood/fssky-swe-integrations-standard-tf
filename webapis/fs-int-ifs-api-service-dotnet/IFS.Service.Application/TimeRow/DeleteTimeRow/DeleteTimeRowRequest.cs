using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.TimeRow.DeleteTimeRow;

public record DeleteTimeRowRequest(
    int TaskSeq,
    string? Filter) : IRequest<Result<string>>;
