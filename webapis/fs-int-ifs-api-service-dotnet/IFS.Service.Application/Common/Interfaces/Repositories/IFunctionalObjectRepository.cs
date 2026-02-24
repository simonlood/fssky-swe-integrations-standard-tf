using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.FunctionalObject;
using IFS.Service.Domain.Models.IFSModels.EquipmentObjectPartyModel;

namespace IFS.Service.Application.Common.Interfaces.Repositories;

public interface IFunctionalObjectRepository
{
    Task<Result<List<FunctionObjectModel>>> GetFunctionalObject(string filter);
    Task<Result<List<EquipmentObjectPartyModel>>> GetEquipmentObjectParty(string filter);
}
