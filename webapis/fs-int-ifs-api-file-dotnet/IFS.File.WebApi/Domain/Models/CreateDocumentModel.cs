namespace IFS.File.WebApi.Domain.Models;

public class CreateDocumentModel
{
    public string DocClass { get; private set; }
    public string Title { get; private set; }
    public string CreateFileRef { get; private set; }

    public CreateDocumentModel(
        string docClass,
        string title,
        string createFileRef
        )
    {
        DocClass = docClass;
        Title = title;
        CreateFileRef = createFileRef;
    }

    public static CreateDocumentModel Create(
        string docClass,
        string title,
        string createFileRef)
    {
        return new CreateDocumentModel(
            docClass,
            title,
            createFileRef);
    }
}
