using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;
using MediatR;

namespace IFS.Service.Application.EmploymentAssignment.PatchEmpWorkLocation;

public record PatchAssignmentEmpWorkLocationRequest(
    string EmpNo,
    string CompanyId,
    string? ValidTo,
    string? CompanyOffice,
    string? AddressId) : IRequest<Result<List<EmpWorkLocationModel>>>;