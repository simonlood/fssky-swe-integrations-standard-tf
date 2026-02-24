namespace IFS.File.WebApi.Repository.Models;

public record CreateDocumentResponse(
    string DocClass,
    string DocNo,
    string DocSheet,
    string DocRev);
