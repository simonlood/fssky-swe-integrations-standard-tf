using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Common.Interfaces;

public interface IPersonnelFilePersonalPrivateAddressHandlingRepository
{
    Task<Result<List<PrivateContactInfoModel>>> GetPrivateContactInfo(string? filter);
}
