using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.CompanyPerson.GetCompanyEmployeeProps;

public sealed class GetCompanyEmployeePropsHandler(IPersonnelFileRepository personnelFileRepository)
    : IRequestHandler<GetCompanyEmployeePropsRequest, Result<List<CompanyEmployeePropertiesModel>>>
{
    private readonly IPersonnelFileRepository _personnelFileRepository = personnelFileRepository;
    public async Task<Result<List<CompanyEmployeePropertiesModel>>> Handle(
        GetCompanyEmployeePropsRequest request, 
        CancellationToken cancellationToken)
    {
        var compnayEmployeeProps = await _personnelFileRepository.GetCompanyEmployeeProperties(QueryHelper.Build(
                ("filter", request.Filter),
                ("select", request.Select),
                ("expand", request.Expand),
                ("skip", request.Skip),
                ("count", request.Count),
                ("orderby", request.Orderby)));
       
        // return error
        if (compnayEmployeeProps.IsFailure)
        {
            return Result<List<CompanyEmployeePropertiesModel>>.Failure(compnayEmployeeProps.Error);
        }

        return Result<List<CompanyEmployeePropertiesModel>>.Success(compnayEmployeeProps.Value);

    }
}
