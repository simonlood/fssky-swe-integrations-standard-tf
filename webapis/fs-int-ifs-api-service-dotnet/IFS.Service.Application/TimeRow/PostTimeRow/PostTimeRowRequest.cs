using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.TimeRow;
using MediatR;

namespace IFS.Service.Application.TimeRow.PostTimeRow;

public record PostTimeRowRequest(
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
    string? CIntegrationId) : IRequest<Result<TimeRowModel>>;