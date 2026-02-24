using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Common.Interfaces;

public interface ICAffkodParametersHandlingRepository
{
    Task<Result<List<CAffkodParameterModel>>> GetCAffkodParameter(string? filter);
}
