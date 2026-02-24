using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Common.Interfaces;

public interface IServiceContractHandlingRepository
{
    Task<Result<List<CSCAffkodModel>>> GetCSCAffkod(string? filter);
}
