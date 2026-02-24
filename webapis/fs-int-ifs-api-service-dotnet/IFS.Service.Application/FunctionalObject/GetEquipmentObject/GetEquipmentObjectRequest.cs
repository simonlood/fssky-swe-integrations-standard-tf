using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.EquipmentObjectPartyModel;
using MediatR;

namespace IFS.Service.Application.FunctionalObject.GetEquipmentObject;

public record GetEquipmentObjectRequest(
    string? Filter,
    string? Top) : IRequest<Result<List<EquipmentObjectPartyModel>>>;
