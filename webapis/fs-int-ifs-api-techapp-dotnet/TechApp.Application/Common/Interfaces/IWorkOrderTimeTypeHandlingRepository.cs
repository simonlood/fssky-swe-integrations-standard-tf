using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Common.Interfaces;

public interface IWorkOrderTimeTypeHandlingRepository
{
    Task<Result<List<TimeTypeModel>>> GetTimeTypes(string? filter);
    Task<Result<List<WoTimeTypeResourceModel>>> GetWoTimeTypeResources(string? filter);
}
