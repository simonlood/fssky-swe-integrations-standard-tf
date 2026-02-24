namespace IFS.File.WebApi.Domain.Models;

public class ConnectDocumentModel
{
    public string DocClass { get; private set; }
    public string DocNo { get; private set; }
    public string DocSheet { get; private set; }
    public string DocRev { get; private set; }
    public string LuName { get; private set; }
    public string KeyRef { get; private set; }

    public ConnectDocumentModel(
        string docClass,
        string docNo,
        string docSheet,
        string docRev,
        string luName,
        string keyRef)
    {
        DocClass = docClass;
        DocNo = docNo;
        DocSheet = docSheet;
        DocRev = docRev;
        LuName = luName;
        KeyRef = keyRef;
    }

    public static ConnectDocumentModel Create(
        string docClass,
        string docNo,
        string docSheet,
        string docRev,
        string luName,
        string keyRef)
    {
        return new ConnectDocumentModel(
            docClass,
            docNo,
            docSheet,
            docRev,
            luName,
            keyRef);
    }
}
