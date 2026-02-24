using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Common.Interfaces;

public interface IResourceDetailsHandlingRespository
{
    Task <Result<ResourcePersonModel>> GetResourcePersonByKey(string personId);
    Task<Result<ResourceModel>> GetResourceByKey(int resourceSeq);
}
