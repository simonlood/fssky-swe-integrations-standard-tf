using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.CompanyPerson.GetCompanyEmployeeProps;

public record GetCompanyEmployeePropsRequest(
    string? Filter,
    string? Select,
    string? Expand,
    string? Skip,
    string? Count,
    string? Orderby) : IRequest<Result<List<CompanyEmployeePropertiesModel>>>;