using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.CompanyPerson.GetEntitiesInCompanyPerson;

public record GetEntitiesInCompanyPersonRequest(
    string? Filter,
    string? Select,
    string? Expand,
    string? Top,
    string? Skip,
    string? Orderby,
    string? Count) : IRequest<Result<List<PersonnelFileModel>>>;