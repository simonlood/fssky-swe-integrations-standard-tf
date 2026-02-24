using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling.Employment;
using MediatR;

namespace IFS.Service.Application.EmploymentAssignment.PatchCompanySet;

public sealed class PatchCompanyPersonSetHandler(
    IPrivateAddressHandlingRepository privateAddressHandlingRepository,
    IEmploymentAssignmentRepository employmentAssignmentRepository)
    : IRequestHandler<PatchCompanyPersonSetRequest, Result<CompanyPersonModel>>
{
    private readonly IPrivateAddressHandlingRepository _privateAddressHandlingRepository = privateAddressHandlingRepository;
    private readonly IEmploymentAssignmentRepository _employmentAssignmentRepository = employmentAssignmentRepository;
    public async Task<Result<CompanyPersonModel>> Handle(
        PatchCompanyPersonSetRequest request,
        CancellationToken cancellationToken)
    {
        // Check if employee exists
        var privateAddress = await _privateAddressHandlingRepository.GetPrivateAddress(
            EmployeeNumber.Create(request.EmpNo),
            CompanyId.Create(request.CompanyId));

        // error
        if (privateAddress.IsFailure)
        {
            return Result<CompanyPersonModel>.Failure(privateAddress.Error);
        }

        // update employeeInfo
        string payload = await JsonHelper.SerializeFromClassAsync(new
        {
            request.EmpCatName,
            request.AreaCode,
            request.EmpRemark
        });

        var updatedEmployeeInfo = await _employmentAssignmentRepository.PatchCompanyPersonSet(
            payload,
            EmployeeNumber.Create(request.EmpNo),
            CompanyId.Create(request.CompanyId),
            privateAddress.Value.Odataetag);

        // error
        if (updatedEmployeeInfo.IsFailure)
        {
            return Result<CompanyPersonModel>.Failure(updatedEmployeeInfo.Error);
        }

        return Result<CompanyPersonModel>.Success(updatedEmployeeInfo.Value);
    }
}
