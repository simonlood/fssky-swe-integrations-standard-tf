using MediatR;
using TechApp.Application.Common.Helpers;
using TechApp.Application.Common.Interfaces;
using TechApp.Application.Requests.PersonnelFile;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Handlers.PersonnelFile;

public sealed class GetPrivateContactInfoHandler : IRequestHandler<GetPrivateContactInfoRequest, Result<List<PrivateContactInfoModel>>>
{
    private readonly IPersonnelFilePersonalPrivateAddressHandlingRepository _personnelFilePersonalPrivateAddressHandlingRepository;

    public GetPrivateContactInfoHandler(IPersonnelFilePersonalPrivateAddressHandlingRepository personnelFilePersonalPrivateAddressHandlingRepository)
    {
        _personnelFilePersonalPrivateAddressHandlingRepository = personnelFilePersonalPrivateAddressHandlingRepository;
    }

    public async Task<Result<List<PrivateContactInfoModel>>> Handle(GetPrivateContactInfoRequest request, CancellationToken cancellationToken)
    {
        var privateContactInfoResult = await _personnelFilePersonalPrivateAddressHandlingRepository.GetPrivateContactInfo(
            QueryHelper.Build(("filter", request.Filter)));

        if (privateContactInfoResult.IsFailure) 
        {
            return Result<List<PrivateContactInfoModel>>.Failure(privateContactInfoResult.Error);
        }

        return Result<List<PrivateContactInfoModel>>.Success(privateContactInfoResult.Value);
    }
}
