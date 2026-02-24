using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;
using MediatR;

namespace IFS.Service.Application.EmploymentAssignment.GetOrganizations;

public sealed class GetOrganizationsHandler(IEmploymentAssignmentRepository employmentAssignmentRepository) 
    : IRequestHandler<GetOrganizationsRequest, Result<OrganizationsModel>>
{
    private readonly IEmploymentAssignmentRepository _employmentAssignmentRepository = employmentAssignmentRepository;
    public async Task<Result<OrganizationsModel>> Handle(
        GetOrganizationsRequest request, 
        CancellationToken cancellationToken)
    {
        var organization = await _employmentAssignmentRepository.GetOrganizations(
            CompanyId.Create(request.CompanyId), 
            OrganizationCode.Create(request.OrgCode),
            QueryHelper.Build(("select", request.Select)));

        // return error
        if (organization.IsFailure)
        {
            return Result<OrganizationsModel>.Failure(organization.Error);
        }

        return Result<OrganizationsModel>.Success(organization.Value);
    }
}