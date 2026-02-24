using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonHandling;
using MediatR;

namespace IFS.Service.Application.Person.GetPerson
{
    public record GetPersonPropsRequest(
        string? Filter,
        string? Select
        ) : IRequest<Result<List<PersonModel>>>;

}

