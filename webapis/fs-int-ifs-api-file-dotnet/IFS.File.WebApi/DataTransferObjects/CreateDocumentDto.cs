namespace IFS.File.WebApi.DataTransferObjects;

public record CreateDocumentDto(
    string DocClass,
    string DocNo,
    string DocSheet,
    string DocRev);
