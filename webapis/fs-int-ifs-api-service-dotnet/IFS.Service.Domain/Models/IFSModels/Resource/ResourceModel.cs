namespace IFS.Service.Domain.Models.IFSModels.Resource;

public class ResourceModel
{
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string ResourceId { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ResourceParentId { get; set; } = string.Empty;
    public string ResourceParentDesc { get; set; } = string.Empty;
    public string ResourceType { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string Site { get; set; } = string.Empty;
    public string OrgCode { get; set; } = string.Empty;
    public int ResourceSeq { get; set; }
    public int ResourceParentSeq { get; set; }
    public string VendorNo { get; set; } = string.Empty;
}
