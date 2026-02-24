using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.CompanyPerson.GetEmployeeWorkLocationRef;

public record GetEmployeeWorkLocationRefRequest(string EmpNo) 
    : IRequest<Result<EmployeeWorkLocationRefModel>>;
