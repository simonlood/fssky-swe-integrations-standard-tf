namespace IFS.Service.WebApi.DataTransferObjects.In
{
    public record PatchWorkTaskTransactionDto(
            double? Quantity,
            string? ReportComment,
            DateTime? TransactionDate,
            string? ResourceGroup,
            int? ResourceGroupSeq,
            string? TimeTypeId,
            string? Objstate,
            string OdataEtag);
}
