using Newtonsoft.Json;

namespace IFS.Supplier.WebApi.Repository.SupplierRepository.Models
{
    public class SupplierAddressTypeResponse
    {
        [JsonProperty("@odata.context")]
        public string OdataContext { set; get; }
        public List<SupplierAddressType> Value { get; set; }
    }
}
