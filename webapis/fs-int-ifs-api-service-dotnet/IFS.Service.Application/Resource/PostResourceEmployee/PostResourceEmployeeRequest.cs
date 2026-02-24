using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.Resource;
using MediatR;

namespace IFS.Service.Application.Resource.PostResourceEmployee;

public record PostResourceEmployeeRequest(
    string Company,
    string ConnectionType,
    string EmployeeId,
    int ResourceConnectionSeq,
    int ResourceSeq,
    string SchedCapacity) : IRequest<Result<ResourceEmployeeModel>>;

    