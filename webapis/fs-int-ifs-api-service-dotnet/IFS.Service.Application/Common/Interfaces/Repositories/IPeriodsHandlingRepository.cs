using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.EmploymentPeriodsHandling;

namespace IFS.Service.Application.Common.Interfaces.Repositories;

public interface IPeriodsHandlingRepository
{
    public Task<Result<List<EmpEmployedTimeModel>>> GetEntitiesFromEmpEmployedTimes(string filter = "");
}
