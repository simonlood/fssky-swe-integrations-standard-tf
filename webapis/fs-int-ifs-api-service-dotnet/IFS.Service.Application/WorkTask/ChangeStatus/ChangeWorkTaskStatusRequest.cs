using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkTask;
using MediatR;

namespace IFS.Service.Application.WorkTask.ChangeStatus;

public record ChangeWorkTaskStatusRequest(
    int TaskSeq, 
    string Objstate) : IRequest<Result<WorkTaskModel>>;
