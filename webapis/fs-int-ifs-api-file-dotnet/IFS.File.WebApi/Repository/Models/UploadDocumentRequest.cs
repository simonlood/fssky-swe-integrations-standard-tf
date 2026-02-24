namespace IFS.File.WebApi.Repository.Models;
public record UploadDocumentRequest(
    string file64,
    string url,
    string fileName);