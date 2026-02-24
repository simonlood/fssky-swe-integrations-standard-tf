using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;

public class PersonnelFileModel
{
    [JsonPropertyName("@odata.etag")]
    public string Odataetag { get; set; } = string.Empty;
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string Objgrants { get; set; } = string.Empty;
    public string CompanyId { get; set; } = string.Empty;
    public string EmpNo { get; set; } = string.Empty;
    public string PersonId { get; set; } = string.Empty;
    public string Operator { get; set; } = string.Empty;
    public string Fname { get; set; } = string.Empty;
    public string Lname { get; set; } = string.Empty;
    public string Sign { get; set; } = string.Empty;
    public string EmpCard { get; set; } = string.Empty;
    public string EmpRemark { get; set; } = string.Empty;
    public string EmpPublicRemark { get; set; } = string.Empty;
    public string AreaCode { get; set; } = string.Empty;
    public string EmpNoDummy { get; set; } = string.Empty;
    public int? PictureId { get; set; }
    public string FreeField1 { get; set; } = string.Empty;
    public string FreeField2 { get; set; } = string.Empty;
    public string FreeField3 { get; set; } = string.Empty;
    public string FreeField4 { get; set; } = string.Empty;
    public string FreeField5 { get; set; } = string.Empty;
    public string FreeField6 { get; set; } = string.Empty;
    public string FreeField7 { get; set; } = string.Empty;
    public string FreeField8 { get; set; } = string.Empty;
    public string FreeField9 { get; set; } = string.Empty;
    public string FreeField10 { get; set; } = string.Empty;
    public string EmpCatName { get; set; } = string.Empty;
    public string CompanyOffice { get; set; } = string.Empty;
    public string WorkLocationCategory { get; set; } = string.Empty;
    public bool MasterEmployment { get; set; }
    public string Name2 { get; set; } = string.Empty;
    public string Name3 { get; set; } = string.Empty;
    public string Name5 { get; set; } = string.Empty;
    public string Name6 { get; set; } = string.Empty;
    public string Name7 { get; set; } = string.Empty;
    public string Name8 { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string InternalDisplayName { get; set; } = string.Empty;
    public string ExternalDisplayName { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public string PlaceOfBirth { get; set; } = string.Empty;
    public string Citizenship { get; set; } = string.Empty;
    public string InsuranceId { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public string MaritalStatus { get; set; } = string.Empty;
    public string BloodType { get; set; } = string.Empty;
    public bool HaveChild { get; set; }
    public string EmployeeStatus { get; set; } = string.Empty;
    public string TimeClockUser { get; set; } = string.Empty;
    public string OrgCode { get; set; } = string.Empty;
    public string PosCode { get; set; } = string.Empty;
    public bool? CreatedByMcpr { get; set; }
    public string Url { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public string Prefix { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string BirthName { get; set; } = string.Empty;
    public string Alias { get; set; } = string.Empty;
    public string Initials { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string IntDisplayName { get; set; } = string.Empty;
    public string ExtDisplayName { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public int? GenderId { get; set; }
    public int? MaritalStatusId { get; set; }
    public string ProtectedAccess { get; set; } = string.Empty;
    public string CurrentUserPersonId { get; set; } = string.Empty;
    public string DateOfBirthProtectedAccess { get; set; } = string.Empty;
    public string PlaceOfBirthProtectedAccess { get; set; } = string.Empty;
    public string CitizenshipProtectedAccess { get; set; } = string.Empty;
    public string InsuranceIdProtectedAccess { get; set; } = string.Empty;
    public string GenderProtectedAccess { get; set; } = string.Empty;
    public string BloodTypeProtectedAccess { get; set; } = string.Empty;
    public string MaritalStatusProtectedAccess { get; set; } = string.Empty;
    public string HaveChildProtectedAccess { get; set; } = string.Empty;
    public string EmployeePicture { get; set; } = string.Empty;
    public int DefaultCompany { get; set; }
    public string IsEmployeed { get; set; } = string.Empty;
    public DateTime? AccountDate { get; set; }
    public string WorkLocation { get; set; } = string.Empty;
    public int? TerminationProcessId { get; set; }
    public string JobId { get; set; } = string.Empty;
    public string Supervisor { get; set; } = string.Empty;
    public string EmploymentType { get; set; }
    public DateTime? EmploymentDate { get; set; }
    public DateTime? PeriodStartDate { get; set; }
    public DateTime? PeriodEndDate { get; set; }
    public string WorkAddress { get; set; } = string.Empty;
    public string WorkPhone { get; set; } = string.Empty;
    public string WorkFax { get; set; } = string.Empty;
    public string WorkMobile { get; set; } = string.Empty;
    public string WorkEmail { get; set; } = string.Empty;
    public string ActiveStatus { get; set; } = string.Empty;
    public bool ValidDataProcessingPurpose { get; set; }
    public string DataSubjectEnable { get; set; } = string.Empty;
    public string EnableMcpr { get; set; } = string.Empty;
    public bool CurrentlyEmployed { get; set; }
    public string Address1 { get; set; } = string.Empty;
    public string Address2 { get; set; } = string.Empty;
    public string Address3 { get; set; } = string.Empty;
    public string Address4 { get; set; } = string.Empty;
    public string Address5 { get; set; } = string.Empty;
    public string Address6 { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string County { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string CountryDb { get; set; } = string.Empty;
    public bool ProtectedAccEmp { get; set; }
    public bool DirectSub { get; set; }
    public string CfCurrRe { get; set; } = string.Empty;
    public string CfFaktmottAnststatus { get; set; } = string.Empty;
    public string CfFaktmottEmpNo { get; set; } = string.Empty;
    public string CfFaktmottNamn { get; set; } = string.Empty;
    public string BloodTypeEnum { get; set; } = string.Empty;

}
