namespace IFS.Service.Domain.Models.IFSModels.CustomerHandling
{
    public class CustomerInfoAddressPublicModel
    {
        public string luname { get; set; } = string.Empty;
        public string keyref { get; set; } = string.Empty;
        public string CustomerId { get; set; } = string.Empty;
        public string AddressId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string EanLocation { get; set; } = string.Empty;
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string Party { get; set; } = string.Empty;
        public string AddressLov { get; set; } = string.Empty;
        public bool? DefaultDomain { get; set; }
        public string SecondaryContact { get; set; } = string.Empty;
        public string PrimaryContact { get; set; } = string.Empty;
        public string Address1 { get; set; } = string.Empty;
        public string Address2 { get; set; } = string.Empty;
        public string Address3 { get; set; } = string.Empty;
        public string Address4 { get; set; } = string.Empty;
        public string Address5 { get; set; } = string.Empty;
        public string Address6 { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string County { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string CountryDesc { get; set; } = string.Empty;
        public string InCity { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string PartyType { get; set; } = string.Empty;
    }
}