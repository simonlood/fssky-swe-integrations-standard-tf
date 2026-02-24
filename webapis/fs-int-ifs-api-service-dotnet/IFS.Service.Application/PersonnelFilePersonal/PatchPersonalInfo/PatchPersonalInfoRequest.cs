using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.PersonnelFilePersonal.PatchPersonalInfo;

public record PatchPersonalInfoRequest(
    string EmpNo,
    string CompanyId,
    string? FirstName,
    string? LastName,
    string? IntDisplayName,
    string? ExtDisplayName,
    int? GenderId,
    string? InsuranceId,
    string? DateOfBirth) : IRequest<Result<PersonnelFileModel>>;
