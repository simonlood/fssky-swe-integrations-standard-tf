using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.Resource.PatchMaintInfo;

public record PatchMaintInfoRequest(
    string EmpNo,
    string CompanyId,
    int ResourceSeq,
    string? Contract,
    string? OrgCode,
    bool MobUserDb,
    string? DefaultTimeType) : IRequest<Result<string>>;