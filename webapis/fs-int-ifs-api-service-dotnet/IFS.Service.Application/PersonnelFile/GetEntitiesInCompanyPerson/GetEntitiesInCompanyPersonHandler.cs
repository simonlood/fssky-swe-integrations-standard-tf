using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.CompanyPerson.GetEntitiesInCompanyPerson;

public sealed class GetEntitiesInCompanyPersonHandler(IPersonnelFileRepository personnelFileRepository)
    : IRequestHandler<GetEntitiesInCompanyPersonRequest, Result<List<PersonnelFileModel>>>
{
    private readonly IPersonnelFileRepository _personnelFileRepository = personnelFileRepository;
    public async Task<Result<List<PersonnelFileModel>>> Handle(
        GetEntitiesInCompanyPersonRequest request, 
        CancellationToken cancellationToken)
    {

        var entities = await _personnelFileRepository.GetEntitiesInCompanyPerson(
            QueryHelper.Build(
                ("filter", request.Filter),
                ("select", request.Select),
                ("expand", request.Expand),
                ("skip", request.Skip),
                ("top", request.Top),
                ("count", request.Count),
                ("orderby", request.Orderby)));

        // return error
        if (entities.IsFailure)
        {
            return Result<List<PersonnelFileModel>>.Failure(entities.Error);
        }

        return Result<List<PersonnelFileModel>>.Success(entities.Value);
    }
}
