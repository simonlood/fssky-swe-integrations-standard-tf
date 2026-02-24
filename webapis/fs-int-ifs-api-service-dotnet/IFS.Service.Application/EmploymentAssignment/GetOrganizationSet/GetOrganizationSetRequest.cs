using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;
using MediatR;

namespace IFS.Service.Application.EmploymentAssignment.GetOrganizationSet;

public record GetOrganizationSetRequest(
    string EmpNo,
    string CompanyId,
    string? Filter,
    string? Select,
    string? Top,
    string? Skip,
    string? Orderby) : IRequest<Result<List<OrganizationSetModel>>>;