using MediatR;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Requests.PersonnelFile;

public record GetEmpEmployedTimeRowRequest(string? Filter) : IRequest<Result<List<EmpEmployedTimeRowModel>>>;
