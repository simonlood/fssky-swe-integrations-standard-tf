using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.CustomerInvoiceAnalysis;
using IFS.Service.Infrastructure.Extension;

namespace IFS.Service.Infrastructure.Repositories.Customer
{
    public class CustomerInvoiceAnalysisRepository(IHttpClientFactory factory) : ICustomerInvoiceAnalysisRepository
    {
        private readonly HttpClient _client = factory.CreateClient("IFSClient");
        private const string ServiceUri = "CustomerInvoiceAnalysis.svc";

        public async Task<Result<List<OutgoingInvoiceModel>>> GetOutgoingInvoice(string filter)
        {
            string requestUri = $"{ServiceUri}/OutgoingInvoiceSet{filter}";
            var response = await _client.GetAsync(requestUri);
            return await response.HandleResponseDefaultOrFailure<List<OutgoingInvoiceModel>>("GetOutgoingInvoice");
        }
    }
}
