using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.PersonnelFile.GetCompWorkLoc;

public record GetCompWorkLocationRequest(
    string CompanyId,
    string CompanyOffice) : IRequest<Result<CompanyWorkLocationModel>>;
