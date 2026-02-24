using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.Resource;
using MediatR;

namespace IFS.Service.Application.Resource.PatchMaintPersonEmployee;

public record PatchMaintPersonEmployeeRequest(
    string EmpNo,
    string Contract,
    string OrgCode,
    bool MobUserDb,
    string DefaultTimeType) : IRequest<Result<List<ResourceModel>>>;

