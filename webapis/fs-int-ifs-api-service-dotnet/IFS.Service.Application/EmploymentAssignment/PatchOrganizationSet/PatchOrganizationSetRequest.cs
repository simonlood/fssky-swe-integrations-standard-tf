using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;
using MediatR;

namespace IFS.Service.Application.EmploymentAssignment.PatchOrganizationSet;

public record PatchOrganizationSetRequest(
    string EmpNo,
    string CompanyId,
    string? ValidFrom,
    string? ValidTo,
    string? OrgCode,
    string? StructId,
    string? PosCode
    ) : IRequest<Result<List<OrganizationSetModel>>>;
