using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;
using MediatR;

namespace IFS.Service.Application.EmploymentAssignment.GetOrganizations;

public record GetOrganizationsRequest(
    string CompanyId,
    string OrgCode,
    string? Select) : IRequest<Result<OrganizationsModel>>;