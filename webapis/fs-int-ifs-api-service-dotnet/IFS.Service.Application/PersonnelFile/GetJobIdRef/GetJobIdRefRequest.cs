using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.CompanyPerson.GetJobIdRef;

public record GetJobIdRefRequest(string EmpNo) : IRequest<Result<JobIdRefModel>>;
