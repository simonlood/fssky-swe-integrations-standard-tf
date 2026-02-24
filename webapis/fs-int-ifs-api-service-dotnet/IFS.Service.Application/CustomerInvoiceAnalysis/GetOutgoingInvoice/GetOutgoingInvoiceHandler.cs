using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.CustomerInvoiceAnalysis;
using MediatR;

namespace IFS.Service.Application.CustomerInvoiceAnalysis.OutgoingInvoice
{

    public record GetOutgoingInvoiceRequest(string? Filter): IRequest<Result<List<OutgoingInvoiceModel>>>;

    public sealed class GetOutgoingInvoiceHandler(ICustomerInvoiceAnalysisRepository customerInvoiceAnalysisRepository) 
        : IRequestHandler<GetOutgoingInvoiceRequest, Result<List<OutgoingInvoiceModel>>>
    {
        private readonly ICustomerInvoiceAnalysisRepository _customerInvoiceAnalysisRepository = customerInvoiceAnalysisRepository;

        public async Task<Result<List<OutgoingInvoiceModel>>> Handle(
            GetOutgoingInvoiceRequest request, 
            CancellationToken cancellationToken)
        {
            var outgoingInvoiceResult = await _customerInvoiceAnalysisRepository.GetOutgoingInvoice(
                QueryHelper.Build(
                    ("filter", request.Filter)));

            // return error
            if (outgoingInvoiceResult.IsFailure)
            {
                return Result<List<OutgoingInvoiceModel>>.Failure(outgoingInvoiceResult.Error);
            }

            return Result<List<OutgoingInvoiceModel>>.Success(outgoingInvoiceResult.Value);
        }
    }
}
