using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.CompanyPerson.GetPersonIdRef;

public record GetPersonIdRefRequest(
    string EmpNo, 
    string? Filter, 
    string? Select) 
    : IRequest<Result<PersonIdRefModel>>;
 