using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.NewEmployee.PostEmpAssistant;

public record PostEmpAssistantRequest(string Objkey) : IRequest<Result<string>>;

