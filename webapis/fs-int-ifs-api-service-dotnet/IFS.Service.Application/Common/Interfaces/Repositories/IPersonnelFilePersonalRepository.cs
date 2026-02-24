using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;

namespace IFS.Service.Application.Common.Interfaces.Repositories;

public interface IPersonnelFilePersonalRepository
{
    public Task<Result<List<PersonnelFileModel>>> GetPersonalFile(string filter = "");
    public Task<Result<string>> PatchPersonalFile(string payload, string empNo, string companyId, string odataetag);
}
