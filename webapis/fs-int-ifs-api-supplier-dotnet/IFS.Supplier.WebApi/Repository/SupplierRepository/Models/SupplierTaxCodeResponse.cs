using Newtonsoft.Json;

namespace IFS.Supplier.WebApi.Repository.SupplierRepository.Models
{
    public class SupplierTaxCodeResponse
    {
        [JsonProperty("@odata.context")]
        public string OdataContext { set; get; }
        public List<SupplierTaxCode> Value { get; set; }
    }
}
