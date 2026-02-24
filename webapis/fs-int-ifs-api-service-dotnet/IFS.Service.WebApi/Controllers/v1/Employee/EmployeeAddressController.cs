using IFS.Service.Application.EmployeeAddress;
using IFS.Service.Domain.Models.IFSModels.EmployeeAddressInformation;
using IFS.Service.WebApi.Controllers.v1.Common;
using IFS.Service.WebApi.DataTransferObjects.Out;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace IFS.Service.WebApi.Controllers.v1.Employee;

public class EmployeeAddressController(ISender sender, IMapper mapper) : BaseController
{
    private readonly IMapper _mapper = mapper;
    private readonly ISender _sender = sender;

    [HttpGet]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetPersAddress(
        [FromQuery(Name = "$filter")] string? filter,
        [FromQuery(Name = "$select")] string? select,
        [FromQuery(Name = "$expand")] string? expand,
        [FromQuery(Name = "$skip")] string? skip,
        [FromQuery(Name = "$count")] string? count)
    {
        var result = await _sender.Send(new GetQryPersAddressRequest(filter, select, expand, skip, count));
        return HandleControllerResult.HandleResult<List<QryPersAddressModel>, QryPersAddressDto>(result, _mapper);
    }
}
