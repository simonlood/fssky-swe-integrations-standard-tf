namespace IFS.Service.WebApi.DataTransferObjects.Out.Lines;

public record SalesLinesDto(
    int TaskSeq,
    double? Qty,
    string Objstate);
