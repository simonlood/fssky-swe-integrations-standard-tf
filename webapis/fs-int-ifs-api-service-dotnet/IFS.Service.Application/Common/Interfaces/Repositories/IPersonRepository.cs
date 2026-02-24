using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonHandling;

namespace IFS.Service.Application.Common.Interfaces.Repositories
{
    public interface IPersonRepository
    {
        Task<Result<List<PersonModel>>> GetPersonal(string filter);
    }
}
