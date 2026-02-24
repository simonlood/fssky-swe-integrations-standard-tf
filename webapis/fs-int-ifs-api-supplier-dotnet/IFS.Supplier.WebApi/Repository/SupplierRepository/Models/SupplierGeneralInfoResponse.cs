using Newtonsoft.Json;

namespace IFS.Supplier.WebApi.Repository.SupplierRepository.Models
{
    public class SupplierGeneralInfoResponse
    {
        [JsonProperty("@odata.context")]
        public string OdataContext { set; get; }
        public List<SupplierGeneralInfo> Value { get; set; }
    }
}
