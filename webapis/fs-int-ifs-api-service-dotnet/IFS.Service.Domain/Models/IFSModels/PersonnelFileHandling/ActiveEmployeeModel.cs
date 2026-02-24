namespace IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;

public class ActiveEmployeeModel
{
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string CompanyId { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string PersonId { get; set; } = string.Empty;
    public string EmpNo { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string StructureType { get; set; } = string.Empty;
    public string StructureId { get; set; } = string.Empty;
    public string StructureName { get; set; } = string.Empty;
    public string WorkLocation { get; set; } = string.Empty;
    public string LocationDescription { get; set; } = string.Empty;
    public string Employment { get; set; } = string.Empty;
    public bool? MasterEmployment { get; set; } 
    public string OrganizationCode { get; set; } = string.Empty;
    public string OrganizationName { get; set; } = string.Empty;
    public string PositionId { get; set; } = string.Empty;
    public string PositionTitle { get; set; } = string.Empty;
    public bool? Primary { get; set; }
    public string JobId { get; set; } = string.Empty;
    public string JobName { get; set; } = string.Empty;
    public string AssignmentType { get; set; } = string.Empty;
    public bool? MatrixAssignment { get; set; } 
    public string AccessRoleId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string EmpCatName { get; set; } = string.Empty;
    public bool? DirectSub { get; set; } 
    public string Cf_Curr_Re { get; set; } = string.Empty;
    public string Cf_Faktmott_Anststatus { get; set; } = string.Empty;
    public string Cf_Faktmott_Emp_No { get; set; } = string.Empty;
    public string Cf_Faktmott_Namn { get; set; } = string.Empty;
}


