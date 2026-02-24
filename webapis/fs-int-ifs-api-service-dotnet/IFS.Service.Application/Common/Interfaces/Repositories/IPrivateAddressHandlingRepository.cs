using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;

namespace IFS.Service.Application.Common.Interfaces.Repositories;

public interface IPrivateAddressHandlingRepository
{
    public Task<Result<PersonnelFileModel>> GetPrivateAddress(EmployeeNumber empNo, CompanyId companyId, string filter = "");
    public Task<Result<string>> PostPrivateAddress(string payload, string odataetag);

}
