using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.PersonnelFileHandling.GetPersonnelFileHandling;

public record GetCompanyPersonRequest(
    string EmpNo,
    string? Select) : IRequest<Result<PersonnelFileModel>>;
