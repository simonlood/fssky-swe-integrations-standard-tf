using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.PersonnelPersonalFile.GetPersonnelPrivateFile;

public record GetPersonnelFilePersonalRequest(
    string? Filter,
    string? Select,
    string? Expand,
    string? Skip) : IRequest<Result<List<PersonnelFileModel>>>;