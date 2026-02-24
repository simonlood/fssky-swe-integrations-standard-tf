using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkAssignment;
using MediatR;

namespace IFS.Service.Application.WorkAssignment.GetWorkAssignment;

public record GetWorkAssignmentRequest(
    string? Filter,
    string? Select) : IRequest<Result<List<WorkAssignmentModel>>>;