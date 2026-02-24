using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.Resource.PatchResourceConnection;

public record PatchResourceConnectionRequest(
    int ResourceSeq,
    int ResourceConnectionSeq) : IRequest<Result<string>>; 
