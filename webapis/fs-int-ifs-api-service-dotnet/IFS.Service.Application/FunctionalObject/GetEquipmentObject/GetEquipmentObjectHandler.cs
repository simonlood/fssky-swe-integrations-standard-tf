using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.EquipmentObjectPartyModel;
using MediatR;

namespace IFS.Service.Application.FunctionalObject.GetEquipmentObject;

public class GetEquipmentObjectHandler(IFunctionalObjectRepository functionalObjectRepository)
    : IRequestHandler<GetEquipmentObjectRequest, Result<List<EquipmentObjectPartyModel>>>
{
    private readonly IFunctionalObjectRepository _functionalObjectRepository = functionalObjectRepository;

    public async Task<Result<List<EquipmentObjectPartyModel>>> Handle(
        GetEquipmentObjectRequest request, 
        CancellationToken cancellationToken)
    {
        var equipmentObjects = await _functionalObjectRepository.GetEquipmentObjectParty(
            QueryHelper.Build(
                ("filter", request.Filter),
                ("top", request.Top)));

        // return error
        if (equipmentObjects.IsFailure)
        {
            return Result<List<EquipmentObjectPartyModel>>.Failure(equipmentObjects.Error);
        }

        return Result<List<EquipmentObjectPartyModel>>.Success(equipmentObjects.Value);
    }
}
