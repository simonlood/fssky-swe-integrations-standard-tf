namespace IFS.File.WebApi.Domain.Models;

public class GetDocumentModel
{
    public string DocClass { get; private set; }
    public string DocNo { get; private set; }
    public string DocSheet { get; private set; }
    public string DocRev { get; private set; }

    public GetDocumentModel(
        string docClass,
        string docNo,
        string docSheet,
        string docRev
        )
    {
        DocClass = docClass;
        DocNo = docNo;
        DocSheet = docSheet;
        DocRev = docRev;
    }

    public static GetDocumentModel Create(
        string docClass,
        string docNo,
        string docSheet,
        string docRev)
    {
        return new GetDocumentModel(docClass, docNo, docSheet, docRev);
    }
}
