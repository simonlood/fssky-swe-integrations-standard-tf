using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Common.Interfaces;

public interface IResourceGroupsHandlingRepository
{
    Task<Result<List<ResourceGroupModel>>> GetResourceGroup(string? filter);
}
