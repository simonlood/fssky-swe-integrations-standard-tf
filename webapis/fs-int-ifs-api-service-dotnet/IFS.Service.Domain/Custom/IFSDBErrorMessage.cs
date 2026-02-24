namespace IFS.Service.Domain.IFSCustom;

public partial class IFSDBErrorMessage
{
    public IFSError error { get; set; } = new IFSError();
}
public class IFSError
{
    public object code { get; set; } = string.Empty; // can be string or int
    public string message { get; set; } = string.Empty;
    public List<IFSDetail> details { get; set; } = [];

}
public class IFSDetail
{
    public object code { get; set; } = string.Empty; // can be string or int
    public string message { get; set; } = string.Empty;
}
