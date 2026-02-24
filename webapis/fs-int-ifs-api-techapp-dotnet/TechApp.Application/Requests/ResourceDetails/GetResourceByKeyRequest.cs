using MediatR;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Requests.ResourceDetails;

public record GetResourceByKeyRequest(int ResourceSeq) : IRequest<Result<ResourceModel>>;
