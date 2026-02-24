using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.WorkTask.PatchSupplierInvoice;

public sealed class PatchSupplierInvoiceHandler(IWorkTaskRepository workTaskRepository)
    : IRequestHandler<PatchSupplierInvoiceRequest, Result<string>>
{
    private readonly IWorkTaskRepository _workTaskRepository = workTaskRepository;
    public async Task<Result<string>> Handle(
        PatchSupplierInvoiceRequest request, 
        CancellationToken cancellationToken)
    {
        var patchedSupplierWorkTask = await _workTaskRepository.PatchSupplierInvoice(
            request.SupplierInvioceStatus, 
            request.TaskSeq);

        // return error
        if (patchedSupplierWorkTask.IsFailure)
        {
            return Result<string>.Failure(patchedSupplierWorkTask.Error);
        }

        return Result<string>.Success(patchedSupplierWorkTask.Value);

    }
}
