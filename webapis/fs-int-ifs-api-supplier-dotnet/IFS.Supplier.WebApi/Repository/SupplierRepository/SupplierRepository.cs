using IFS.Supplier.WebApi.Infrastructure.Managers.Interfaces;
using IFS.Supplier.WebApi.Repository.Exceptions;
using IFS.Supplier.WebApi.Repository.SupplierRepository.Interfaces;
using IFS.Supplier.WebApi.Repository.SupplierRepository.Models;

namespace IFS.Supplier.WebApi.Repository.SupplierRepository
{
    public class SupplierRepository : ISupplierRepository
    {
        private readonly IHttpClientManager _clientManager;
        private readonly string IFSHttpClient = "IFSHttpClient";

        public SupplierRepository(IHttpClientManager clientManager)
        {
            _clientManager = clientManager;
        }

        public async Task<List<SupplierGeneralInfo>> GetSupplierGeneralInfoAsync(string supplierId)
        {
            var httpClient = _clientManager.GetHttpClient(IFSHttpClient);

            var result = await httpClient.GetAsync($"SupplierHandling.svc/SupplierInfoGeneralSet?$filter=SupplierId eq '{supplierId}'");
            var stringResult = result.Content.ReadAsStringAsync().Result;

            if (result.IsSuccessStatusCode)
            {
                var supplierResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<SupplierGeneralInfoResponse>(stringResult);
                return supplierResponse.Value;
            }

            throw new IfsCustomException(nameof(GetSupplierGeneralInfoAsync) + stringResult);
        }        
        
        public async Task<List<SupplierInvoiceCompanies>> GetSupplierInvoiceCompaniesAsync(string supplierId, string company)
        {
            var httpClient = _clientManager.GetHttpClient(IFSHttpClient);

            var result = await httpClient.GetAsync($"SupplierHandling.svc/SupplierInfoGeneralSet(SupplierId='{supplierId}')/SupplierInvoiceCompanies?$filter=Company eq '{company}'");
            var stringResult = result.Content.ReadAsStringAsync().Result;

            if (result.IsSuccessStatusCode)
            {
                var supplierResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<SupplierInvoiceCompaniesResponse>(stringResult);
                return supplierResponse.Value;
            }

            throw new IfsCustomException(nameof(GetSupplierInvoiceCompaniesAsync) + stringResult);
        }

        public async Task<List<SupplierAddressType>> GetSupplierAddressTypeAsync(string supplierId)
        {
            var httpClient = _clientManager.GetHttpClient(IFSHttpClient);

            var result = await httpClient.GetAsync($"SupplierHandling.svc/Reference_SupplierInfoAddressType?$filter=SupplierId eq '{supplierId}' and DefAddress eq true and AddressTypeCode eq IfsApp.SupplierHandling.AddressTypeCode'Delivery'");
            var stringResult = result.Content.ReadAsStringAsync().Result;

            if (result.IsSuccessStatusCode)
            {
                var supplierResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<SupplierAddressTypeResponse>(stringResult);
                return supplierResponse.Value;
            }

            throw new IfsCustomException(nameof(GetSupplierAddressTypeAsync) + stringResult);
        }

        public async Task<SupplierTaxInfo> GetSupplierTaxInfoAsync(string supplierId, string addressId, string company)
        {
            var httpClient = _clientManager.GetHttpClient(IFSHttpClient);

            var result = await httpClient.GetAsync($"SupplierHandling.svc/Reference_SupplierDocumentTaxInfo(SupplierId='{supplierId}',AddressId='{addressId}',Company='{company}')");
            var stringResult = result.Content.ReadAsStringAsync().Result;

            if (result.IsSuccessStatusCode)
            {
                var supplierResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<SupplierTaxInfo>(stringResult);
                return supplierResponse;
            }

            throw new IfsCustomException(nameof(GetSupplierTaxInfoAsync) + stringResult);
        }

        public async Task<SupplierAddressDetails> GetSupplierAddressDetailsAsync(string supplierId, string addressId)
        {
            var httpClient = _clientManager.GetHttpClient(IFSHttpClient);

            var result = await httpClient.GetAsync($"SupplierHandling.svc/SupplierInfoGeneralSet(SupplierId='{supplierId}')/SupplierInfoAddresses(SupplierId='{supplierId}',AddressId='{addressId}')");
            var stringResult = result.Content.ReadAsStringAsync().Result;

            if (result.IsSuccessStatusCode)
            {
                var supplierResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<SupplierAddressDetails>(stringResult);
                return supplierResponse;
            }

            throw new IfsCustomException(nameof(GetSupplierAddressDetailsAsync) + stringResult);
        }

        public async Task<List<SupplierTaxCode>> GetSupplierTaxCodeAsync(string supplierId, string company)
        {
            var httpClient = _clientManager.GetHttpClient(IFSHttpClient);

            var result = await httpClient.GetAsync($"SupplierHandling.svc/SupplierInfoGeneralSet(SupplierId='{supplierId}')/SupplierInvoiceCompanies?$filter=Company eq '{company}'");
            var stringResult = result.Content.ReadAsStringAsync().Result;

            if (result.IsSuccessStatusCode)
            {
                var supplierResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<SupplierTaxCodeResponse>(stringResult);
                return supplierResponse.Value;
            }

            throw new IfsCustomException(nameof(GetSupplierTaxCodeAsync) + stringResult);
        }
    }
}
