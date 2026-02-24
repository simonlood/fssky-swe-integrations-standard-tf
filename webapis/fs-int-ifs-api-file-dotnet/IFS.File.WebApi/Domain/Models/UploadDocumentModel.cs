namespace IFS.File.WebApi.Domain.Models;

public class UploadDocumentModel
{
    public string File64 { get; private set; }
    public string FileName { get; private set; }

    public UploadDocumentModel(
        string file64,
        string fileName)
    {
        File64 = file64;
        FileName = fileName;
    }
    public static UploadDocumentModel Create(string file64, 
        string fileName)
    {
        return new UploadDocumentModel(file64, fileName);
    }
}
