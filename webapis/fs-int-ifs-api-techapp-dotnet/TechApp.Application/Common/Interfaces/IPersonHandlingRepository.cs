using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Common.Interfaces;

public interface IPersonHandlingRepository
{
    Task<Result<PersonInfoModel>> GetPersonInfoByKey(string personId);
}
