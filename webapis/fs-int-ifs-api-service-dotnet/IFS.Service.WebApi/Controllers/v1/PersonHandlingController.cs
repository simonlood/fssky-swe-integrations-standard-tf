using IFS.Service.Application.Person.GetPerson;
using IFS.Service.Domain.Models.IFSModels.PersonHandling;
using IFS.Service.WebApi.Controllers.v1.Common;
using IFS.Service.WebApi.DataTransferObjects.Out;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
namespace IFS.Service.WebApi.Controllers.v1
{
    public class PersonHandlingController(ISender sender, IMapper mapper) : BaseController
    {
        private readonly ISender _sender = sender;
        private readonly IMapper _mapper = mapper;
        [HttpGet()]
        [SwaggerOperation(
            SwaggerDescriptions.v1.SwaggerDescriptionsV1.PersonHandlingController.ControllerDescription,
            SwaggerDescriptions.v1.SwaggerDescriptionsV1.PersonHandlingController.GetPersonHandling)]
        [SwaggerResponse(StatusCodes.Status200OK)]
        [SwaggerResponse(StatusCodes.Status400BadRequest)]
        [SwaggerResponse(StatusCodes.Status500InternalServerError)]
        public async Task<IResult> GetPersonHandling(
            [FromQuery(Name = "$filter")] string? filter,
            [FromQuery(Name = "$select")] string? select)
        {
            var result = await _sender.Send(new GetPersonPropsRequest(filter, select));
            return HandleControllerResult.HandleResult<List<PersonModel>, PersonDto>(result, _mapper);
        }
    }
}