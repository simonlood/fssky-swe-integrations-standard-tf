using Newtonsoft.Json;

namespace IFS.Supplier.WebApi.Repository.SupplierRepository.Models
{
    public class SupplierTaxInfo
    {
        [JsonProperty("@odata.context")]
        public string OdataContext { set; get; }
        public string VatNo { get; set; }
    }
}
