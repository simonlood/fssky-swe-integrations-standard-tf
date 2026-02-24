using MediatR;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Requests.PersonnelFile;

public record GetPrivateContactInfoRequest(string? Filter) : IRequest<Result<List<PrivateContactInfoModel>>>;
