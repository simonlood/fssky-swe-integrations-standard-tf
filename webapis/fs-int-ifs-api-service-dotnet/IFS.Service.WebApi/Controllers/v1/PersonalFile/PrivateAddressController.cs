using IFS.Service.Application.PrivateAddress.GetPrivateAddress;
using IFS.Service.Application.PrivateAddress.PostPrivateAddress;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using IFS.Service.WebApi.Controllers.v1.Common;
using IFS.Service.WebApi.DataTransferObjects.Out;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace IFS.Service.WebApi.Controllers.v1.PersonalFile;

public class PrivateAddressController(ISender sender, IMapper mapper) : BaseController
{
    private readonly IMapper _mapper = mapper;
    private readonly ISender _sender = sender;
    
    [HttpGet("{empNo}/{companyId}")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetPrivateAddress(string empNo, string companyId)
    {
        var result = await _sender.Send(new GetPrivateAddressRequest(empNo, companyId));
        return HandleControllerResult.HandleResult<PersonnelFileModel, PersonnelFileDto>(result, _mapper);
    }

    [HttpPost()]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.PrivateAddressController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.PrivateAddressController.PostPrivateAddressController)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PatchPrivateAddress([FromBody] PostPrivateAddressRequest request)
    {
        var result = await _sender.Send(request);
        return HandleControllerResult.HandleResult<PersonnelFileModel, PersonnelFileDto>(result, _mapper);
    }
}
