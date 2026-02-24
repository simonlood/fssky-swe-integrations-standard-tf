namespace IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;

public class EmployeeCategoryRefModel
{
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string CompanyId { get; set; } = string.Empty;
    public int? EmpCatId { get; set; }
    public string EmpCatName { get; set; } = string.Empty;
    public string AccrulName { get; set; } = string.Empty;
    public string CatComment { get; set; } = string.Empty;
    public bool? ContractorFlag { get; set; }
    public bool? PurchaseOrderConnected { get; set; }
    public bool? UseJobRateManagementDb { get; set; }
    public string Objstate { get; set; } = string.Empty;
}