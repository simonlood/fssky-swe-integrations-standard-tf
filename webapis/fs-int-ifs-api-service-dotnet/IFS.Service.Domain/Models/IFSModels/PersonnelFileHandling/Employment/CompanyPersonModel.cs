using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling.Employment;

public class CompanyPersonModel
{
    [JsonPropertyName("@odata.etag")]
    public string Odataetag { get; set; }
    public string luname { get; set; }
    public string keyref { get; set; }
    public string Objgrants { get; set; }
    public string CompanyId { get; set; }
    public string EmpNo { get; set; }
    public string PersonId { get; set; }
    public string Operator { get; set; }
    public string Fname { get; set; }
    public string Lname { get; set; }
    public string Sign { get; set; }
    public string EmpCard { get; set; }
    public string EmpRemark { get; set; }
    public string EmpPublicRemark { get; set; }
    public string AreaCode { get; set; }
    public string EmpNoDummy { get; set; }
    public int? PictureId { get; set; }
    public string FreeField1 { get; set; }
    public string FreeField2 { get; set; }
    public string FreeField3 { get; set; }
    public string FreeField4 { get; set; }
    public string FreeField5 { get; set; }
    public string FreeField6 { get; set; }
    public string FreeField7 { get; set; }
    public string FreeField8 { get; set; }
    public string FreeField9 { get; set; }
    public string FreeField10 { get; set; }
    public string EmpCatName { get; set; }
    public string CompanyOffice { get; set; }
    public string WorkLocationCategory { get; set; }
    public bool MasterEmployment { get; set; }
    public string Name2 { get; set; }
    public string Name3 { get; set; }
    public string Name5 { get; set; }
    public string Name6 { get; set; }
    public string Name7 { get; set; }
    public string Name8 { get; set; }
    public string EmployeeName { get; set; }
    public string InternalDisplayName { get; set; }
    public string ExternalDisplayName { get; set; }
    public string DateOfBirth { get; set; }
    public string PlaceOfBirth { get; set; }
    public string Citizenship { get; set; }
    public string InsuranceId { get; set; }
    public string Gender { get; set; }
    public string MaritalStatus { get; set; }
    public string BloodType { get; set; }
    public bool HaveChild { get; set; }
    public string EmployeeStatus { get; set; }
    public bool? TimeClockUser { get; set; }
    public string OrgCode { get; set; }
    public string PosCode { get; set; }
    public bool? CreatedByMcpr { get; set; }
    public string Url { get; set; }
    public int? DefaultCompany { get; set; }
    public string ActiveStatus { get; set; }
    public bool? ValidDataProcessingPurpose { get; set; }
    public string IsEmployeed { get; set; }
    public string WorkLocation { get; set; }
    public string JobId { get; set; }
    public string Supervisor { get; set; }
    public string EmploymentType { get; set; }
    public string EmploymentDate { get; set; }
    public string PeriodStartDate { get; set; }
    public string PeriodEndDate { get; set; }
    public string AccountDate { get; set; }
    public string DataSubjectEnable { get; set; }
    public string EnableMcpr { get; set; }
    public bool? ProtectedAccEmp { get; set; }
    public bool? DirectSub { get; set; }
    public int? TerminationProcessId { get; set; }
    public string Cf_Curr_Re { get; set; }
    public string Cf_Faktmott_Anststatus { get; set; }
    public string Cf_Faktmott_Emp_No { get; set; }
    public string Cf_Faktmott_Namn { get; set; }
}
