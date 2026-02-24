using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling.Employment;
using MediatR;

namespace IFS.Service.Application.EmploymentAssignment.PatchCompanySet;

public record PatchCompanyPersonSetRequest(
    string EmpNo,
    string CompanyId,
    string? EmpCatName,
    string? AreaCode,
    string? EmpRemark) : IRequest<Result<CompanyPersonModel>>;