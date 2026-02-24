using IFS.Service.Application.Common.CustomErrors;
using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;
using MediatR;

namespace IFS.Service.Application.EmploymentAssignment.PatchOrganizationSet;

public sealed class PatchOrganizationSetHandler(IEmploymentAssignmentRepository employmentAssignmentRepository)
    : IRequestHandler<PatchOrganizationSetRequest, Result<List<OrganizationSetModel>>>
{
    private readonly IEmploymentAssignmentRepository _employmentAssignmentRepository = employmentAssignmentRepository;
    public async Task<Result<List<OrganizationSetModel>>> Handle(
        PatchOrganizationSetRequest request,
        CancellationToken cancellationToken)
    {
        // Check if job detail exists and take most recent one
        var orgSet = await _employmentAssignmentRepository.GetOrganizationSet(
            EmployeeNumber.Create(request.EmpNo),
            CompanyId.Create(request.CompanyId),
            "?$orderby=ValidTo desc&top=1");

        // error
        if (orgSet.IsFailure)
        {
            return Result<List<OrganizationSetModel>>.Failure(orgSet.Error);
        }

        /* Check not empty array */
        if (orgSet.Value.Count == 0)
        {
            return Result<List<OrganizationSetModel>>.Failure(PersonnelFileErrors.OrganizationSetEmpty);
        }

        // Update orgset and assume values exist on current orgset
        string payload = await JsonHelper.SerializeFromClassAsync(new
        {
            request.ValidTo,
            request.ValidFrom,
            request.OrgCode,
            request.StructId,
            request.PosCode
        });

        var updateOrgSet = await _employmentAssignmentRepository.PatchOrganizationSet(
            payload,
            EmployeeNumber.Create(request.EmpNo),
            CompanyId.Create(request.CompanyId),
            orgSet.Value.FirstOrDefault()!.Odataetag,
            orgSet.Value.FirstOrDefault()!.AssignmentSeqNo);

        // error
        if (updateOrgSet.IsFailure)
        {
            return Result<List<OrganizationSetModel>>.Failure(updateOrgSet.Error);
        }

        // get update job details
        var updatedOrgSet = await _employmentAssignmentRepository.GetOrganizationSet(
            EmployeeNumber.Create(request.EmpNo),
            CompanyId.Create(request.CompanyId),
            "?$orderby=ValidTo desc&top=1");

        // error
        if (updatedOrgSet.IsFailure)
        {
            return Result<List<OrganizationSetModel>>.Failure(updatedOrgSet.Error);
        }

        return Result<List<OrganizationSetModel>>.Success(updatedOrgSet.Value);
    }
}
