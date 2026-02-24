using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonHandling;
using MediatR;

namespace IFS.Service.Application.Person.GetPerson
{
    public sealed class GetPersonHandler(IPersonRepository personRepository)
        : IRequestHandler<GetPersonPropsRequest, Result<List<PersonModel>>>
    {
        private readonly IPersonRepository _personRepository = personRepository;
        public async Task<Result<List<PersonModel>>> Handle(
            GetPersonPropsRequest request,
            CancellationToken cancellationToken)
        {
            var person = await _personRepository.GetPersonal(
                QueryHelper.Build(
                    ("filter", request.Filter),
                    ("select", request.Select)));
            if (person.IsFailure)
            {
                return Result<List<PersonModel>>.Failure(person.Error);
            }
            return Result<List<PersonModel>>.Success(person.Value);
        }

    }
}