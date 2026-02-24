using MediatR;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Requests.MaintenanceCauseCode;

public record GetMaintenanceCauseCodeRequest(
    string? Filter
    ) : IRequest<Result<List<MaintenanceCauseCodeModel>>>;
