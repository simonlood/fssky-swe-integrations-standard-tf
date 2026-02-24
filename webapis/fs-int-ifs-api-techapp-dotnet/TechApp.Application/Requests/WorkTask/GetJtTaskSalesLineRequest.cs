using MediatR;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Requests.WorkTask;

public record GetJtTaskSalesLineRequest(string? Filter) : IRequest<Result<List<JtTaskSalesLineModel>>>;
