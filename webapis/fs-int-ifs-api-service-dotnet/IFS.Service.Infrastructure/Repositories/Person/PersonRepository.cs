using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonHandling;
using IFS.Service.Infrastructure.Extension;

namespace IFS.Service.Infrastructure.Repositories.Person
{
    public class PersonRepository(IHttpClientFactory factory) : IPersonRepository
    {
        private readonly HttpClient _client = factory.CreateClient("IFSClient");
        private const string ServiceUri = "PersonHandling.svc/Reference_CommMethod";
        public async Task<Result<List<PersonModel>>> GetPersonal(string filter)
        {
            string requestUri = $"{ServiceUri}{filter}";
            var response = await _client.GetAsync(requestUri);
            return await response.HandleResponseDefaultOrFailure<List<PersonModel>>("GetPersonal");
        }
    }
}