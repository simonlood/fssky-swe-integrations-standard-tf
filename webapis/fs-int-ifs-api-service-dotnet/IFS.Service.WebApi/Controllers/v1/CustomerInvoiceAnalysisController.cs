using IFS.Service.Application.CustomerInvoiceAnalysis.OutgoingInvoice;
using IFS.Service.Domain.Models.IFSModels.CustomerInvoiceAnalysis;
using IFS.Service.WebApi.Controllers.v1.Common;
using IFS.Service.WebApi.DataTransferObjects.Out;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace IFS.Service.WebApi.Controllers.v1
{
    public class CustomerInvoiceAnalysisController(ISender sender, IMapper mapper) : BaseController
    {
        private readonly IMapper _mapper = mapper;
        private readonly ISender _sender = sender;

        [HttpGet("OutgoingInvoice")]
        [SwaggerOperation(
            SwaggerDescriptions.v1.SwaggerDescriptionsV1.CustomerInvoiceAnalysisController.ControllerDescription,
            SwaggerDescriptions.v1.SwaggerDescriptionsV1.CustomerInvoiceAnalysisController.GetOutgoingInvoice
            )]
        public async Task<IResult> GetOutgoingInvoice(
            [FromQuery(Name = "$filter")] string? filter)
        {
            var result = await _sender.Send(new GetOutgoingInvoiceRequest(filter));
            return HandleControllerResult.HandleResult<List<OutgoingInvoiceModel>, OutgoingInvoiceDto>(result, _mapper, true);
        }
    }
}
