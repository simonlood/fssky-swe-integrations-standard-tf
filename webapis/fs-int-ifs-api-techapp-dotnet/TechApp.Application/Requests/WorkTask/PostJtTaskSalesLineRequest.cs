using MediatR;
using System.Text.Json.Serialization;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Requests.WorkTask;

public record PostJtTaskSalesLineRequest : IRequest<Result<JtTaskSalesLineModel>>
{
    public int TaskSeq { get; init; }
    public bool ManuallyAdded { get; init; }
    public required string CostType { get; init; }
    public double Qty { get; init; }
    public double? SalesPrice { get; init; }
    public double? Cost { get; init; }
    public required string SalesPartSite { get; init; }
    public required string SalesPartNo { get; init; }
    public string? LineDescription { get; init; }
    public string? PriceSourceDb { get; init; }
    public string? Cf_C_Sales_Integration_Id { get; init; }
}
