using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkTask;
using MediatR;

namespace IFS.Service.Application.WorkTask.GetWorkTasksOrgSysId;

public record GetWorkTaskOrgSysIdRequest(
    string OriginatingSystemId,
    string OriginatingSystem) : IRequest<Result<List<WorkTaskModel>>>;

