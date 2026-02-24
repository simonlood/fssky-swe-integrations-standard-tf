using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.CompanyPerson.GetEmployeeCategoryRef;

public record GetEmployeeCategoryRefRequest(string EmpNo) 
    : IRequest<Result<EmployeeCategoryRefModel>>;
