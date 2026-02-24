namespace IFS.Service.WebApi.DataTransferObjects.Out
{
    public record OutgoingInvoiceDto 
    {   
        public string Company { get; set; } 
        public string InvoiceNo { get; set; } 
        public DateTime? InvoiceDate { get; set; }
        public string Identity { get; set; } 
        public string Name { get; set; } 
        public string PayerIdentity { get; set; } 
        public DateTime? DueDate { get; set; }
        public double? NetAmount { get; set; } 
        public string Currency { get; set; } 
        public string PartyType { get; set; }
        public string InvoiceAddressId { get; set; } 
    }
}


