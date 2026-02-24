using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkOrder;
using MediatR;
using System.Runtime.InteropServices;

namespace IFS.Service.Application.WorkOrder.PostWorkOrder;

public sealed class PostWorkOrderHandler(IWorkOrderRepository workOrderRepository)
    : IRequestHandler<PostWorkOrderRequest, Result<WorkOrderModel>>
{
    private readonly IWorkOrderRepository _workOrderRepository = workOrderRepository;
    public async Task<Result<WorkOrderModel>> Handle(
        PostWorkOrderRequest request, 
        CancellationToken cancellationToken)
    {
        string RegDate = "";

        // Windows
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            RegDate = TimeZoneInfo
                .ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo
                .FindSystemTimeZoneById("W. Europe Standard Time")).ToString("yyyy-MM-ddTHH:mm:ss");
        }
        else //Assume unix
        {
            RegDate = 
                TimeZoneInfo
                .ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo
                .FindSystemTimeZoneById("Europe/Stockholm")).ToString("yyyy-MM-ddTHH:mm:ss");
        }
        
        /* Set RegDate if not defined in request */

        if(RegDate is null)
        {
            request.RegDate = RegDate;
        }
        
        var workOrder = await _workOrderRepository.PostWorkOrder(request);


        // return error
        if (workOrder.IsFailure)
        {
            return Result<WorkOrderModel>.Failure(workOrder.Error);
        }

        return Result<WorkOrderModel>.Success(workOrder.Value);
    }
}
