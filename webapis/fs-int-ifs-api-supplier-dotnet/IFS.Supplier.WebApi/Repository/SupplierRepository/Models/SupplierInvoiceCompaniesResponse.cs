using Newtonsoft.Json;

namespace IFS.Supplier.WebApi.Repository.SupplierRepository.Models
{
    public class SupplierInvoiceCompaniesResponse
    {
        [JsonProperty("@odata.context")]
        public string OdataContext { set; get; }
        public List<SupplierInvoiceCompanies> Value { get; set; }
    }
}
