using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Common.Interfaces;

public interface IPersonnelFileEmployementsHandlingRepository
{
    Task<Result<List<EmpEmployedTimeRowModel>>> GetEmpEmployedTimeRows(string? filter);
    Task<Result<CompanyPersonModel>> GetCompanyPersonByKey(string companyId, string empNo);
}
