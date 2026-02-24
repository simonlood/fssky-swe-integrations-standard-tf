using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;
using MediatR;

namespace IFS.Service.Application.EmploymentAssignment.GetWorkLocDetails;

public sealed class GetWorkLocDetailsHandler(IEmploymentAssignmentRepository employmentAssignmentRepository)
    : IRequestHandler<GetWorkLocDetailsRequest, Result<WorkLocationDetailsModel>>
{
    private readonly IEmploymentAssignmentRepository _employmentAssignmentRepository = employmentAssignmentRepository;
    public async Task<Result<WorkLocationDetailsModel>> Handle(
        GetWorkLocDetailsRequest request, 
        CancellationToken cancellationToken)
    {
        var workLocationDetails = await _employmentAssignmentRepository.GetWorkLocationDetails(
            CompanyId.Create(request.CompanyId),
            CompanyOffice.Create(request.CompanyOffice));

        // return error
        if (workLocationDetails.IsFailure)
        {
            return Result<WorkLocationDetailsModel>.Failure(workLocationDetails.Error);
        }

        return Result<WorkLocationDetailsModel>.Success(workLocationDetails.Value);
    }
}
