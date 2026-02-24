namespace TechApp.WebApi.DTOs.In;

public class JtTaskSalesLineRequest
{
    public required int TaskSeq { get; set; }
    public bool? ManuallyAdded { get; set; }
    public required string CostType { get; set; }
    public required double Qty { get; set; }
    public double? SalesPrice { get; set; }
    public double? Cost { get; set; }
    public required string SalesPartSite { get; set; }
    public required string SalesPartNo { get; set; }
    public string? LineDescription { get; set; }
    public string? PriceSourceDb { get; set; }
    public string? Cf_C_Sales_Integration_Id { get; set; }
}
