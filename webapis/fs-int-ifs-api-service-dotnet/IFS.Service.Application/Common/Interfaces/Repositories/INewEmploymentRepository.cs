using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.NewEmployeeHandling;

namespace IFS.Service.Application.Common.Interfaces.Repositories;

public interface INewEmploymentRepository
{
    public Task<Result<NewEmploymentModel>> PostNewEmployee(string payload);
    public Task<Result<VirtualAddressModel>> PostVirtualAddress(string payload);
    public Task<Result<string>> PostAddressDetails(string payload);
    public Task<Result<WorkLocationModel>> PostWorkLocation(string payload, string Objkey);
    public Task<Result<string>> PostInsertPosition(string payload, string Objkey);
    public Task<Result<string>> PostEmpAssistantFinish(string payload);

}
