using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.CustomerInvoiceAnalysis;

namespace IFS.Service.Application.Common.Interfaces.Repositories
{
    public interface ICustomerInvoiceAnalysisRepository
    {
        Task<Result<List<OutgoingInvoiceModel>>> GetOutgoingInvoice(string filter);
    }
}
