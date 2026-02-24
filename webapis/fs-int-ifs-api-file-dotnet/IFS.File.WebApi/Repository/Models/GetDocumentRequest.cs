namespace IFS.File.WebApi.Repository.Models;

public record GetDocumentRequest(
    string DocClass,
    string DocNo,
    string DocSheet,
    string DocRev);
