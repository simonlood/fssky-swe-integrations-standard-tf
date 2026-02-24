using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.FunctionalObject;
using MediatR;

namespace IFS.Service.Application.FunctionalObject.GetFunctionalObject;

public record GetFunctionalObjectRequest(
    string? Filter,
    string? Top) : IRequest<Result<List<FunctionObjectModel>>>;
