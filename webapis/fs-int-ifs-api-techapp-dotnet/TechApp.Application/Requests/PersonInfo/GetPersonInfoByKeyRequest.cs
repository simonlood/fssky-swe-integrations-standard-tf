using MediatR;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Requests.PersonInfo;

public record GetPersonInfoByKeyRequest(string PersonId) : IRequest<Result<PersonInfoModel>>;