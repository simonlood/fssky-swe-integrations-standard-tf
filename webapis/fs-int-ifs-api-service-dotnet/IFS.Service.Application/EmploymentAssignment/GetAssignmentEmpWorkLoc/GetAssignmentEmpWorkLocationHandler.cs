using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;
using MediatR;

namespace IFS.Service.Application.EmploymentAssignment.GetEmpWorkLocation;

public sealed class GetAssignmentEmpWorkLocationHandler(IEmploymentAssignmentRepository employmentAssignmentRepository)
    : IRequestHandler<GetAssignmentEmpWorkLocationRequest, Result<List<EmpWorkLocationModel>>>
{
    private readonly IEmploymentAssignmentRepository _employmentAssignmentRepository = employmentAssignmentRepository;
    public async Task<Result<List<EmpWorkLocationModel>>> Handle(
        GetAssignmentEmpWorkLocationRequest request,
        CancellationToken cancellationToken)
    {
        var employeeWorkLocation = await _employmentAssignmentRepository.GetAssignmentEmployeeWorkLocation(
           EmployeeNumber.Create(request.EmpNo),
           CompanyId.Create(request.CompanyId),
           QueryHelper.Build(
              ("filter", request.Filter),
              ("select", request.Select),
              ("top", request.Top),
              ("skip", request.Skip),
              ("orderby", request.Orderby)));

        // return error
        if (employeeWorkLocation.IsFailure)
        {
            return Result<List<EmpWorkLocationModel>>.Failure(employeeWorkLocation.Error);
        }

        return Result<List<EmpWorkLocationModel>>.Success(employeeWorkLocation.Value);
    }
}
