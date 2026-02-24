using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.EmployeeAddressInformation;

namespace IFS.Service.Application.Common.Interfaces.Repositories;

public interface IEmployeeAddressInfoRepository
{
    public Task<Result<List<QryPersAddressModel>>> GetEntitiesFromQryPersAddressOv(string filter = "");
}
