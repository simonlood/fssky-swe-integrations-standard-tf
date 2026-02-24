using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkTask;
using MediatR;

namespace IFS.Service.Application.WorkTask.GetWorkTasks;

public record GetWorkTasksWoNoRequest(
    int WoNo, string? Select) : IRequest<Result<List<WorkTaskModel>>>;
