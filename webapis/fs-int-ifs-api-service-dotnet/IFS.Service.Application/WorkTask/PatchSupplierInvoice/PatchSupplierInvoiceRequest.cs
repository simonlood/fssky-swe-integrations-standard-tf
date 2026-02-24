using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.WorkTask.PatchSupplierInvoice;

public record PatchSupplierInvoiceRequest(
    bool SupplierInvioceStatus,
    int TaskSeq) : IRequest<Result<string>>;
