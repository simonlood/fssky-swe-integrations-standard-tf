using IFS.Service.Application.WorkTaskTransaction.DeleteWorkTaskTransaction;
using IFS.Service.Application.WorkTaskTransaction.GetWorkTaskTransaction;
using IFS.Service.Application.WorkTaskTransaction.PatchWorkTaskTransaction;
using IFS.Service.Application.WorkTaskTransaction.PostWorkTaskTransaction;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkTaskTransaction;
using IFS.Service.WebApi.Controllers.v1.Common;
using IFS.Service.WebApi.DataTransferObjects.In;
using IFS.Service.WebApi.DataTransferObjects.Out;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace IFS.Service.WebApi.Controllers.v1
{
    public class WorkTaskTransactionController(ISender sender, IMapper mapper) : BaseController
    {
        private readonly ISender _sender = sender;
        private readonly IMapper _mapper = mapper;

        [HttpGet("{taskSeq}")]
        [SwaggerOperation(
            SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkTaskTransactionController.ControllerDescription,
            SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkTaskTransactionController.GetWorkTaskTransaction)]
        [SwaggerResponse(StatusCodes.Status200OK)]
        [SwaggerResponse(StatusCodes.Status400BadRequest)]
        [SwaggerResponse(StatusCodes.Status500InternalServerError)]
        public async Task<IResult> GetWorkTaskTransaction(int taskSeq,
            [FromQuery(Name = "$filter")] string? filter,
            [FromQuery(Name = "$select")] string? select)
        {
            var result = await _sender.Send(new GetWorkTaskTransactionRequest(taskSeq, filter, select));
            return HandleControllerResult.HandleResult<List<WorkTaskTransactionModel>, WorkTaskTransactionDto>(result, _mapper);
        }

        [HttpPost("{taskSeq}")]
        [SwaggerOperation(
            SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkTaskTransactionController.ControllerDescription,
            SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkTaskTransactionController.PostWorkTaskTransaction)]
        [SwaggerResponse(StatusCodes.Status200OK)]
        [SwaggerResponse(StatusCodes.Status400BadRequest)]
        [SwaggerResponse(StatusCodes.Status500InternalServerError)]
        public async Task<IResult> PostWorkTaskTransaction(
            int taskSeq,
            [FromBody] PostWorkTaskTransactionRequest request)
        {
            var result = await _sender.Send(request);
            return HandleControllerResult.HandleResult(result);
        }

        [HttpPatch("{taskSeq}/{transactionId}")]
        [SwaggerOperation(
            SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkTaskTransactionController.ControllerDescription,
            SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkTaskTransactionController.PatchWorkTaskTransaction)]
        [SwaggerResponse(StatusCodes.Status200OK)]
        [SwaggerResponse(StatusCodes.Status400BadRequest)]
        [SwaggerResponse(StatusCodes.Status500InternalServerError)]
        public async Task<IResult> PatchWorkTaskTransaction(
            int taskSeq,
            int transactionId,
            [FromBody] PatchWorkTaskTransactionDto request)
        {
            var result = await _sender.Send(new PatchWorkTaskTransactionRequest(
                request.Quantity,
                request.ReportComment,
                taskSeq,
                request.TransactionDate,
                request.ReportComment,
                request.ResourceGroupSeq,
                request.TimeTypeId,
                transactionId,
                request.Objstate,
                request.OdataEtag));
            return HandleControllerResult.HandleResult(result);
        }
        
        [HttpDelete("{taskSeq}/{transactionId}")]
        [SwaggerOperation(
            SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkTaskTransactionController.ControllerDescription,
            SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkTaskTransactionController.DeleteWorkTaskTransaction)]
        [SwaggerResponse(StatusCodes.Status200OK)]
        [SwaggerResponse(StatusCodes.Status400BadRequest)]
        [SwaggerResponse(StatusCodes.Status500InternalServerError)]
        public async Task<IResult> DeleteWorkTaskTransaction(
            int taskSeq, 
            int transactionId,
            [FromBody] DeleteWorkTaskTransactionDto request)
        {
            Result<string> result = await _sender.Send(new DeleteWorkTaskTransactionRequest(taskSeq, transactionId, request.OdataEtag));
            return HandleControllerResult.HandleResult(result);
        }
    }
}
