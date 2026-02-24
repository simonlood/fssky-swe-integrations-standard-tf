using MediatR;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Requests.AffCodeParameter;

public record GetCAffkodParameterRequest(string? Filter) : IRequest<Result<List<CAffkodParameterModel>>>;
