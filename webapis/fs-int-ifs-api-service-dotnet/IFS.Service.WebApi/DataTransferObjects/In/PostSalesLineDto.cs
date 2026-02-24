namespace IFS.Service.WebApi.DataTransferObjects.In
{
    public class PostSalesLineDto
    {
        public int TaskSeq { get; set; }
        public string? CostType { get; set; }
        public double? Qty { get; set; }
        public string? SalesPartSite { get; set; }
        public string? LineDescription { get; set; }
        public string? Cf_C_Sales_Integration_Id { get; set; }
        public string? SalesPartNo { get; set; }
        public bool ManuallyAdded { get; set; }
        public string? PriceSourceDb { get; set; }
        public double? SalesPrice { get; set; }
        public double? QtyToInvoice { get; set; }
    }
}
