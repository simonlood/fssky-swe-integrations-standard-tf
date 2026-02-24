using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Common.Interfaces;

public interface IMaintenanceCausesHandlingRepository
{
    Task<Result<List<MaintenanceCauseCodeModel>>> GetMaintenanceCauseCode(string? filter);
}
