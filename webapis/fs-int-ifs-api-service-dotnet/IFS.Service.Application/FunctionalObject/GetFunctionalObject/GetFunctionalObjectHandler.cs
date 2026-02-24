using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.FunctionalObject;
using MediatR;

namespace IFS.Service.Application.FunctionalObject.GetFunctionalObject;

public sealed class GetFunctionalObjectHandler(IFunctionalObjectRepository functionalObjectRepository)
    : IRequestHandler<GetFunctionalObjectRequest, Result<List<FunctionObjectModel>>>
{
    private readonly IFunctionalObjectRepository _functionalObjectRepository = functionalObjectRepository;
    public async Task<Result<List<FunctionObjectModel>>> Handle(
        GetFunctionalObjectRequest request, 
        CancellationToken cancellationToken)
    {
        var functionalObjects = await _functionalObjectRepository.GetFunctionalObject(
            QueryHelper.Build(
                ("filter", request.Filter),
                ("top", request.Top)));

        // return error
        if (functionalObjects.IsFailure)
        {
            return Result<List<FunctionObjectModel>>.Failure(functionalObjects.Error);
        }

        return Result<List<FunctionObjectModel>>.Success(functionalObjects.Value);
    }
}
