namespace IFS.Service.WebApi.DataTransferObjects.Out.Lines;

public record CostLinesDto(
    int TaskSeq,
    double? Qty,
    string Objstate);
