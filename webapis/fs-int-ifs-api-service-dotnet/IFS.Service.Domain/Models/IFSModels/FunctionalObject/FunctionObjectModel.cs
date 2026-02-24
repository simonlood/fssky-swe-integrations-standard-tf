using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.FunctionalObject;

public class FunctionObjectModel
{
    [JsonPropertyName("@odata.etag")]
    public string Odataetag { get; set; } = string.Empty;
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string MchCode { get; set; } = string.Empty;
    public string MchName { get; set; } = string.Empty;
    public string Contract { get; set; } = string.Empty;
    public string GroupId { get; set; } = string.Empty;
    public string SupMchCode { get; set; } = string.Empty;
    public string SerialNo { get; set; } = string.Empty;
    public string OperationalStatusDb { get; set; } = string.Empty;
    public string Objgrants { get; set; } = string.Empty;
    public string MchLoc { get; set; } = string.Empty;
    public string MchPos { get; set; } = string.Empty;
    public string MchType { get; set; } = string.Empty;
    public string CostCenter { get; set; } = string.Empty;
    public string ObjectNo { get; set; } = string.Empty;
    public string CategoryId { get; set; } = string.Empty;
    public string ManufacturerNo { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string SupContract { get; set; } = string.Empty;
    public string PartNo { get; set; } = string.Empty;
    public string LocationMchCode { get; set; } = string.Empty;
    public string LocationContract { get; set; } = string.Empty;
    public string FromMchCode { get; set; } = string.Empty;
    public string FromContract { get; set; } = string.Empty;
    public string ToMchCode { get; set; } = string.Empty;
    public string ToContract { get; set; } = string.Empty;
    public string ProcessMchCode { get; set; } = string.Empty;
    public string ProcessContract { get; set; } = string.Empty;
    public string PipeMchCode { get; set; } = string.Empty;
    public string PipeContract { get; set; } = string.Empty;
    public string CircuitMchCode { get; set; } = string.Empty;
    public string CircuitContract { get; set; } = string.Empty;
    public string Criticality { get; set; } = string.Empty;
    public string ItemClassId { get; set; } = string.Empty;
    public string LocationId { get; set; } = string.Empty;
    public string AppliedPmProgramId { get; set; } = string.Empty;
    public string AppliedPmProgramRev { get; set; } = string.Empty;
    public DateTime? AppliedDate { get; set; }
    public bool PmProgApplicationStatus { get; set; }
    public string NotApplicableReason { get; set; } = string.Empty;
    public string NotApplicableSetUser { get; set; } = string.Empty;
    public DateTime? NotApplicableSetDate { get; set; }
    public string ProcessClassId { get; set; } = string.Empty;
    public string ObjLevel { get; set; } = string.Empty;
    public string MchDoc { get; set; } = string.Empty;
    public decimal? PurchPrice { get; set; }
    public DateTime? PurchDate { get; set; }
    public DateTime? WarrExp { get; set; }
    public string Note { get; set; } = string.Empty;
    public string Info { get; set; } = string.Empty;
    public string Data { get; set; } = string.Empty;
    public DateTime? ProductionDate { get; set; }
    public string HasStructure { get; set; } = string.Empty;
    public string HasConnection { get; set; } = string.Empty;
    public string VendorNo { get; set; } = string.Empty;
    public DateTime? ManufacturedDate { get; set; }
    public string Company { get; set; } = string.Empty;
    public string ObjectSiteDesc { get; set; } = string.Empty;
    public string SupMchCodeSaved { get; set; } = string.Empty;
    public string ManufacturerName { get; set; } = string.Empty;
    public bool Requirements2 { get; set; }
    public bool SpareParts { get; set; }
    public bool Warranty { get; set; }
    public bool Documents2 { get; set; }
    public bool Connections { get; set; }
    public bool TestPoints { get; set; }
    public bool Parties { get; set; }
    public bool Notes { get; set; }
    public bool Requirements3 { get; set; }
    public bool Documents3 { get; set; }
    public bool IsCategoryObject { get; set; }
    public bool IsGeographicObject { get; set; }
    public bool SupplierWarranty { get; set; }
    public bool CustomerWarranty { get; set; }
    public string LocationalParentDescription { get; set; } = string.Empty;
    public string FromObjectDescription { get; set; } = string.Empty;
    public string ToObjectDescription { get; set; } = string.Empty;
    public string ProcessMchCodeDescription { get; set; } = string.Empty;
    public string PipeSystemDescription { get; set; } = string.Empty;
    public string ElectricalDescription { get; set; } = string.Empty;
    public string AppliedPmProgramDescription { get; set; } = string.Empty;
    public string PMProgramStatus { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? DateModified { get; set; }
    public string ChildObjects { get; set; } = string.Empty;
    public string PlanStatus { get; set; } = string.Empty;
    public string OutOperStatus { get; set; } = string.Empty;
    public string InOperStatus { get; set; } = string.Empty;
    public string Scrapped { get; set; } = string.Empty;
    public string ObjExist { get; set; } = string.Empty;
    public string FetchCostCenter { get; set; } = string.Empty;
    public string CostCenterCodePart { get; set; } = string.Empty;
    public string HideCostCenter { get; set; } = string.Empty;
    public string FetchObjectNo { get; set; } = string.Empty;
    public string HideObjectNo { get; set; } = string.Empty;
    public string ObjtsCstCenterView { get; set; } = string.Empty;
    public string ObjtsObjectNoView { get; set; } = string.Empty;
    public string ObjectCodePart { get; set; } = string.Empty;
    public string RemoveRequirements { get; set; } = string.Empty;
    public string OldMchType { get; set; } = string.Empty;
    public string OldType { get; set; } = string.Empty;
    public string MchTypeHasTechReference { get; set; } = string.Empty;
    public string CmStdId { get; set; } = string.Empty;
    public int? TechnicalSpecNo { get; set; }
    public string Objkey { get; set; } = string.Empty;
    public int? Cf_Class_Code1 { get; set; }
    public int? Cf_Class_Code2 { get; set; }
    public int? Cf_Class_Code3 { get; set; }
    public int? Cf_Class_Code4 { get; set; }
    public int? Cf_Class_Code5 { get; set; }
    public string Cf_Contact_Daytime { get; set; } = string.Empty;
    public string Cf_Contact_Emergency { get; set; } = string.Empty;
    public string Cf_Default_Executor1 { get; set; } = string.Empty;
    public string Cf_Default_Executor2 { get; set; } = string.Empty;
    public string Cf_Default_Executor3 { get; set; } = string.Empty;
    public string Cf_Default_Executor4 { get; set; } = string.Empty;
    public string Cf_Default_Executor5 { get; set; } = string.Empty;
    public string Cf_Def_Executor_Name1 { get; set; } = string.Empty;
    public string Cf_Def_Executor_Name2 { get; set; } = string.Empty;
    public string Cf_Def_Executor_Name3 { get; set; } = string.Empty;
    public string Cf_Def_Executor_Name4 { get; set; } = string.Empty;
    public string Cf_Def_Executor_Name5 { get; set; } = string.Empty;
    public string Cf_Preferred_Executor_1 { get; set; } = string.Empty;
    public string Cf_Preferred_Executor_2 { get; set; } = string.Empty;
    public string Cf_Preferred_Executor_3 { get; set; } = string.Empty;
    public string Cf_Preferred_Executor_4 { get; set; } = string.Empty;
    public string Cf_Preferred_Executor_5 { get; set; } = string.Empty;
    public string Cf_Pref_Executor_Name_1 { get; set; } = string.Empty;
    public string Cf_Pref_Executor_Name_2 { get; set; } = string.Empty;
    public string Cf_Pref_Executor_Name_3 { get; set; } = string.Empty;
    public string Cf_Pref_Executor_Name_4 { get; set; } = string.Empty;
    public string Cf_Pref_Executor_Name_5 { get; set; } = string.Empty;
    public string EquipmentMainPosition { get; set; } = string.Empty;
    public string SafeAccessCode { get; set; } = string.Empty;
    public string OperationalStatus { get; set; } = string.Empty;
    public string SelectionParameters { get; set; } = string.Empty;
}