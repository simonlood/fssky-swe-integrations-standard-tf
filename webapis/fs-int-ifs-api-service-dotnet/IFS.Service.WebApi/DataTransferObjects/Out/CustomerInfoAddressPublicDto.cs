namespace IFS.Service.WebApi.DataTransferObjects.Out
{
    public record CustomerInfoAddressPublicDto
    {
        public string? CustomerId { get; init; }
        public string? AddressId { get; init; }
        public string? Name { get; init; }
        public string? Address { get; init; }
        public DateTime? ValidFrom { get; init; }
        public DateTime? ValidTo { get; init; }
        public string? Address1 { get; init; } 
        public string? Address2 { get; init; }
        public string? Address3 { get; init; } 
        public string? Address4 { get; set; } 
        public string? Address5 { get; init; } 
        public string? Address6 { get; init; } 
        public string? ZipCode { get; init; } 
        public string? City { get; init; } 
        public string? County { get; init; } 
        public string? State { get; init; } 
        public string? CountryDesc { get; init; } 
        public string? Country { get; init; } 
        public string? PartyType { get; init; } 
    }
}