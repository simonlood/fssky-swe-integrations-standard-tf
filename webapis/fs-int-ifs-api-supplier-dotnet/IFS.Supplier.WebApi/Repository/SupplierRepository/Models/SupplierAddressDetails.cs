using Newtonsoft.Json;

namespace IFS.Supplier.WebApi.Repository.SupplierRepository.Models
{
    public class SupplierAddressDetails
    {
        [JsonProperty("@odata.context")]
        public string OdataContext { set; get; }
        public string AddressId { get; set; } // TODO Skickar redan in detta fält?
        public string Address1 { get; set; }
        public string ZipCode { get; set; }
        public string City { get; set; }
    }
}
