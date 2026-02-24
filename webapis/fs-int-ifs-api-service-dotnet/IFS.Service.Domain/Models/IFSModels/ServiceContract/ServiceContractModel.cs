namespace IFS.Service.Domain.Models.IFSModels.ServiceContract;

public class ServiceContractModel
{
    public string ContractId { get; set; } = string.Empty;
    public int LineNo { get; set; }
    public string ContractName { get; set; } = string.Empty;
    public string CustomerNo { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public ContractIdRef ContractIdRef { get; set; } = new();
}


public class ContractIdRef
{
    public string ContractId { get; set; } = string.Empty;
    public string CPCode { get; set; } = string.Empty;
    public string Cf_Org_Code { get; set; } = string.Empty;
}
