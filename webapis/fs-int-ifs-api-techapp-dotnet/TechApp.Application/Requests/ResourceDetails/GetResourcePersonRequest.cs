using MediatR;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Requests.ResourceDetails;

public record GetResourcePersonRequest(string PersonId) : IRequest<Result<ResourcePersonModel>>;