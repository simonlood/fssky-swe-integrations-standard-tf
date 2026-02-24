using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;
using MediatR;

namespace IFS.Service.Application.EmploymentAssignment.GetWorkLocDetails;

public record GetWorkLocDetailsRequest(
    string CompanyId,
    string CompanyOffice) : IRequest<Result<WorkLocationDetailsModel>>;
