using MediatR;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Requests.PersonnelFile;

public record GetCompanyPersonByKeyRequest(string CompanyId, string EmpNo) : IRequest<Result<CompanyPersonModel>>;