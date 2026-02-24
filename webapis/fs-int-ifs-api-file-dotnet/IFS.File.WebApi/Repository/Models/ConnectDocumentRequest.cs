namespace IFS.File.WebApi.Repository.Models;

public record ConnectDocumentRequest(
    string DocClass,
    string DocNo,
    string DocSheet,
    string DocRev,
    string TaskSeq);