using MediatR;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Requests.ResourceGroup;

public record GetResourceGroupRequest(string? Filter) : IRequest<Result<List<ResourceGroupModel>>>;
