using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.EmployeeAddressInformation;
using MediatR;

namespace IFS.Service.Application.EmployeeAddress;

public sealed class GetQryPersAddressHandler(IEmployeeAddressInfoRepository employeeAddressInfoRepository)
    : IRequestHandler<GetQryPersAddressRequest, Result<List<QryPersAddressModel>>>
{
    private readonly IEmployeeAddressInfoRepository _employeeAddressInfoRepository = employeeAddressInfoRepository;
    public async Task<Result<List<QryPersAddressModel>>> Handle(
        GetQryPersAddressRequest request, 
        CancellationToken cancellationToken)
    {
        var addressInfoEntites = await _employeeAddressInfoRepository.GetEntitiesFromQryPersAddressOv(QueryHelper.Build(
                ("filter", request.Filter),
                ("select", request.Select),
                ("expand", request.Expand),
                ("skip", request.Skip),
                ("count", request.Count)));

        // return error
        if (addressInfoEntites.IsFailure)
        {
            return Result<List<QryPersAddressModel>>.Failure(addressInfoEntites.Error);
        }

        return Result<List<QryPersAddressModel>>.Success(addressInfoEntites.Value);
    }
}
