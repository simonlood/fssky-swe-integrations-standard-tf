using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.Resource.GetResourceConnSeq;

public record GetResourceConnSeqRequest(
    int ResourceSeq) : IRequest<Result<string>>;
