using IFS.Service.Application.Common.CustomErrors;
using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;
using MediatR;

namespace IFS.Service.Application.EmploymentAssignment.PatchEmpWorkLocation;

public sealed class PatchAssignmentEmpWorkLocationHandler(IEmploymentAssignmentRepository employmentAssignmentRepository )
    : IRequestHandler<PatchAssignmentEmpWorkLocationRequest, Result<List<EmpWorkLocationModel>>>
{
    private readonly IEmploymentAssignmentRepository _employmentAssignmentRepository = employmentAssignmentRepository;
    public async Task<Result<List<EmpWorkLocationModel>>> Handle(
        PatchAssignmentEmpWorkLocationRequest request,
        CancellationToken cancellationToken)
    {
        // Check if employee exists
        var workLocation = await _employmentAssignmentRepository.GetAssignmentEmployeeWorkLocation(
            EmployeeNumber.Create(request.EmpNo),
            CompanyId.Create(request.CompanyId));

        // get latest workLocation 
        var latestWorkLocation = workLocation.Value.OrderBy(x => x.ValidFrom).Last();

        // error
        if (workLocation.IsFailure)
        {
            return Result<List<EmpWorkLocationModel>>.Failure(workLocation.Error);
        }

        /* Check not empty array */
        if (workLocation.Value.Count == 0)
        {
            return Result<List<EmpWorkLocationModel>>.Failure(PersonnelFileErrors.WorkLocationEmpty);
        }

        // Update payload 
        string payload = await JsonHelper.SerializeFromClassAsync(new
        {
            request.ValidTo,
            request.CompanyOffice,
            request.AddressId,
        });

        // update workLocation
        var updateLocation = await _employmentAssignmentRepository.PatchAssignmentEmployeeWorkLocation(
            payload,
            EmployeeNumber.Create(request.EmpNo),
            CompanyId.Create(request.CompanyId),
            latestWorkLocation.Odataetag,
            latestWorkLocation.SeqNo);

        // error
        if (updateLocation.IsFailure)
        {
            return Result<List<EmpWorkLocationModel>>.Failure(updateLocation.Error);
        }

        // Get and return updated worklocation 
        var updatedWorkLocation = await _employmentAssignmentRepository.GetAssignmentEmployeeWorkLocation(
            EmployeeNumber.Create(request.EmpNo),
            CompanyId.Create(request.CompanyId));

        // error
        if (updatedWorkLocation.IsFailure)
        {
            return Result<List<EmpWorkLocationModel>>.Failure(updatedWorkLocation.Error);
        }

        return Result<List<EmpWorkLocationModel>>.Success(updatedWorkLocation.Value);
    }
}
