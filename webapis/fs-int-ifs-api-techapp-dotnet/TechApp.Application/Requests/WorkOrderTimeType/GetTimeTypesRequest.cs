using MediatR;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Requests.WorkOrderTimeType;

public record GetTimeTypesRequest(string? Filter) : IRequest<Result<List<TimeTypeModel>>>;
