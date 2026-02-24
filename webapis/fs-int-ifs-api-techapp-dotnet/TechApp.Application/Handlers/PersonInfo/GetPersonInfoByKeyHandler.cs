using MediatR;
using TechApp.Application.Common.Interfaces;
using TechApp.Application.Requests.PersonInfo;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Handlers.PersonInfo;

public sealed class GetPersonInfoByKeyHandler : IRequestHandler<GetPersonInfoByKeyRequest, Result<PersonInfoModel>>
{
    private readonly IPersonHandlingRepository _personHandlingRepository;

    public GetPersonInfoByKeyHandler(IPersonHandlingRepository personHandlingRepository)
    {
        _personHandlingRepository = personHandlingRepository;
    }

    public async Task<Result<PersonInfoModel>> Handle(GetPersonInfoByKeyRequest request, CancellationToken cancellationToken)
    {
        var personInfoResult = await _personHandlingRepository.GetPersonInfoByKey(request.PersonId);

        if (personInfoResult.IsFailure)
        {
            return Result<PersonInfoModel>.Failure(personInfoResult.Error);
        }

        return Result<PersonInfoModel>.Success(personInfoResult.Value);
    }
}
