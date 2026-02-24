using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;
using MediatR;

namespace IFS.Service.Application.EmploymentAssignment.GetOrganizationSet;

public sealed class GetOrganizationSetHandler(IEmploymentAssignmentRepository employmentAssignmentRepository)
    : IRequestHandler<GetOrganizationSetRequest, Result<List<OrganizationSetModel>>>
{
    private readonly IEmploymentAssignmentRepository _employmentAssignmentRepository = employmentAssignmentRepository;
    public async Task<Result<List<OrganizationSetModel>>> Handle(
        GetOrganizationSetRequest request,
        CancellationToken cancellationToken)
    {
        var lovCompanyJob = await _employmentAssignmentRepository.GetOrganizationSet(
            EmployeeNumber.Create(request.EmpNo),
            CompanyId.Create(request.CompanyId),
            QueryHelper.Build(
               ("filter", request.Filter),
               ("select", request.Select),
               ("top", request.Top),
               ("skip", request.Skip),
               ("orderby", request.Orderby)));

        // return error
        if (lovCompanyJob.IsFailure)
        {
            return Result<List<OrganizationSetModel>>.Failure(lovCompanyJob.Error);
        }

        return Result<List<OrganizationSetModel>>.Success(lovCompanyJob.Value);
    }
}
