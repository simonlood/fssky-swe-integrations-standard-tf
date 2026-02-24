using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkTaskTransaction;
using MediatR;

namespace IFS.Service.Application.WorkTaskTransaction.PostWorkTaskTransaction
{
    public record PostWorkTaskTransactionRequest(
        int TaskSeq,
        string? DemandType,
        double Quantity,
        string? ReportComment,
        string? ResourceGroup,
        string? TimeTypeId,
        DateTime? TransactionDate,
        string? ResourceId,
        string? EmployeeId,
        string? Site,
        string? OrganizationSite,
        string? TaskMaintOrgSite,
        string? OrganizationId,
        string? TaskMaintOrg,
        string? Company,
        int? ResourceSeq,
        int? ResourceGroupSeq,
        string? TransactionType,
        string? CIntegrationId,
        string? UnitCode,
        double? CostAmount,
        string? CostCategoryId,
        string? Objstate,
        int? ExecutionInstanceSeq) : IRequest<Result<WorkTaskTransactionModel>>;
}

