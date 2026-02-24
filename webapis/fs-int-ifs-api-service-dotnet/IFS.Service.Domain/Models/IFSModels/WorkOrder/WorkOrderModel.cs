using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.WorkOrder;


public class WorkOrderModel
{
    [JsonPropertyName("@odata.etag")]
    public string OdataEtag { get; set; } = string.Empty;
    public string Luname { get; set; } = string.Empty;
    public string Keyref { get; set; } = string.Empty;
    public string Objgrants { get; set; } = string.Empty;
    public int? WoNo { get; set; }
    public string RegDate { get; set; } = string.Empty;
    public string ErrDescr { get; set; } = string.Empty;
    public string ErrDescrLo { get; set; } = string.Empty;
    public string PlanSDate { get; set; } = string.Empty;
    public string PlanFDate { get; set; } = string.Empty;
    public string RealSDate { get; set; } = string.Empty;
    public string RealFDate { get; set; } = string.Empty;
    public string WorkDone { get; set; } = string.Empty;
    public string WorkDescrLo { get; set; } = string.Empty;
    public double? PlanHrs { get; set; }
    public double? PlannedManHrs { get; set; }
    public string VendorNo { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string CodeC { get; set; } = string.Empty;
    public string CodeD { get; set; } = string.Empty;
    public string CodeG { get; set; } = string.Empty;
    public string CodeH { get; set; } = string.Empty;
    public string CodeI { get; set; } = string.Empty;
    public string CodeJ { get; set; } = string.Empty;
    public string CodeF { get; set; } = string.Empty;
    public int? ActivitySeq { get; set; }
    public int PreAccountingId { get; set; }
    public string LastActivityDate { get; set; } = string.Empty;
    public int NoteId { get; set; }
    public string RequiredStartDate { get; set; } = string.Empty;
    public string LatestFinish { get; set; } = string.Empty;
    public string ReportedBy { get; set; } = string.Empty;
    public string PriorityId { get; set; } = string.Empty;
    public string OrgCode { get; set; } = string.Empty;
    public string ErrDiscoverCode { get; set; } = string.Empty;
    public string ErrSymptom { get; set; } = string.Empty;
    public string WorkTypeId { get; set; } = string.Empty;
    public string CallCode { get; set; } = string.Empty;
    public string CostCenter { get; set; } = string.Empty;
    public string MchCode { get; set; } = string.Empty;
    public string MchCodeContract { get; set; } = string.Empty;
    public string MchCodeDescription { get; set; } = string.Empty;
    public string PerformedActionId { get; set; } = string.Empty;
    public string OpStatusId { get; set; } = string.Empty;
    public string ErrCause { get; set; } = string.Empty;
    public string WorkMasterSignId { get; set; } = string.Empty;
    public string WorkMasterSign { get; set; } = string.Empty;
    public string WorkLeaderSignId { get; set; } = string.Empty;
    public string WorkLeaderSign { get; set; } = string.Empty;
    public string PreparedById { get; set; } = string.Empty;
    public string PreparedBy { get; set; } = string.Empty;
    public string AuthorizeCode { get; set; } = string.Empty;
    public string ProjectNo { get; set; } = string.Empty;
    public string Contract { get; set; } = string.Empty;
    public string ReferenceNo { get; set; } = string.Empty;
    public string Contact { get; set; } = string.Empty;
    public string PhoneNo { get; set; } = string.Empty;
    public string EMail { get; set; } = string.Empty;
    public string CustomerNo { get; set; } = string.Empty;
    public bool FaultRepFlag { get; set; }
    public string ContractId { get; set; } = string.Empty;
    public int? LineNo { get; set; }
    public string EarliestStartDate { get; set; } = string.Empty;
    public string FixedStartDate { get; set; } = string.Empty;
    public bool? ExcludeFromScheduling { get; set; }
    public bool? FinishWithTask { get; set; }
    public string CAffkod { get; set; } = string.Empty;
    public string Address1 { get; set; } = string.Empty;
    public string Address2 { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string AddrState { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public string Address3 { get; set; } = string.Empty;
    public string Address4 { get; set; } = string.Empty;
    public string Address5 { get; set; } = string.Empty;
    public string Address6 { get; set; } = string.Empty;
    public string AddressLocation { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string LatestTransaction { get; set; } = string.Empty;
    public string OriginatingSystem { get; set; } = string.Empty;
    public int? TotalManHours { get; set; }
    public int? TotalAllocatedHours { get; set; }
    public int? TotalRemainingHours { get; set; }
    public string JobDescription { get; set; } = string.Empty;
    public bool? AuthRequired { get; set; }
    public bool? HasObsoleteJobs { get; set; }
    public bool? IsProjectConnected { get; set; }
    public bool? IsQuotationConnected { get; set; }
    public bool? HasServiceContract { get; set; }
    public bool? IsRepairWorkOrder { get; set; }
    public bool? HasDocuments { get; set; }
    public string PreparedByDesc { get; set; } = string.Empty;
    public string WorkLeaderSignDesc { get; set; } = string.Empty;
    public string WorkCenter { get; set; } = string.Empty;
    public string WorkCenterResource { get; set; } = string.Empty;
    public int? WorkCenterLoad { get; set; }
    public string WarrantySupplier { get; set; } = string.Empty;
    public bool? ObjHasCustWarranty { get; set; }
    public bool? ObjHasSupWarranty { get; set; }
    public string SubProjectDescription { get; set; } = string.Empty;
    public bool? PmGroupMergeDb { get; set; }
    public bool? InclusiveinBenefitPlan { get; set; }
    public string AddressLocationName { get; set; } = string.Empty;
    public string AddressId { get; set; } = string.Empty;
    public bool? InaStructure { get; set; }
    public bool? HasStructure { get; set; }
    public bool? SchedMaintWinDb { get; set; }
    public bool? ReportProjPlannedCostDb { get; set; }
    public string LinastLinearAssetId { get; set; } = string.Empty;
    public string LinastLinearAssetName { get; set; } = string.Empty;
    public string LinastStartElementId { get; set; } = string.Empty;
    public string LinastStartElementName { get; set; } = string.Empty;
    public string LinastEndElementId { get; set; } = string.Empty;
    public string LinastEndElementName { get; set; } = string.Empty;
    public string LinastSegmentId { get; set; } = string.Empty;
    public string LinastSegmentName { get; set; } = string.Empty;
    public string ObjectConnection { get; set; } = string.Empty;
    public int? ObjectConnectionCount { get; set; }
    public string ObjectType { get; set; } = string.Empty;
    public bool? CriticalWork { get; set; }
    public string ObjLevel { get; set; } = string.Empty;
    public string ETagAt { get; set; } = string.Empty;
    public string PlanDelDate { get; set; } = string.Empty;
    public string OrderStatus { get; set; } = string.Empty;
    public string CustOrderLineStatus { get; set; } = string.Empty;
    public string ProgrameId { get; set; } = string.Empty;
    public bool? ProjectException { get; set; }
    public string ColsStatusDb { get; set; } = string.Empty;
    public string ColsReceiveOrderNo { get; set; } = string.Empty;
    public string WoConnToCoLine { get; set; } = string.Empty;
    public string WoCoLine { get; set; } = string.Empty;
    public string IdentityType { get; set; } = string.Empty;
    public string VimPartNo { get; set; } = string.Empty;
    public string VimSerial { get; set; } = string.Empty;
    public string HeaderCreatedWoScope { get; set; } = string.Empty;
    public string HeaderCreatedWoStrScope { get; set; } = string.Empty;
    public string HeaderCreatedCustScope { get; set; } = string.Empty;
    public string HasCloseWork { get; set; } = string.Empty;
    public string HasReleaseWork { get; set; } = string.Empty;
    public string BelongsToObject { get; set; } = string.Empty;
    public string BelongsToObjectDescription { get; set; } = string.Empty;
    public string BelongsToObjectSite { get; set; } = string.Empty;
    public string SSource { get; set; } = string.Empty;
    public string HasTaskWithDemands { get; set; } = string.Empty;
    public string OperCondition { get; set; } = string.Empty;
    public string SeialPartState { get; set; } = string.Empty;
    public string ActionExists { get; set; } = string.Empty;
    public string SrvQuoStatus { get; set; } = string.Empty;
    public int? LinastInstalled { get; set; }
    public string ContractorName { get; set; } = string.Empty;
    public string Keyref2 { get; set; } = string.Empty;
    public string HasActiveWoChildren { get; set; } = string.Empty;
    public string Cf_Address5 { get; set; } = string.Empty;
    public string Cf_Address6 { get; set; } = string.Empty;
    public string Cf_Call_Out_Info { get; set; } = string.Empty;
    public string Cf_Category_Descr { get; set; } = string.Empty;
    public string Cf_Category_Id { get; set; } = string.Empty;
    public string Cf_Code_F_Description { get; set; } = string.Empty;
    public string Cf_Curr_User { get; set; } = string.Empty;
    public string Cf_Customer_Address { get; set; } = string.Empty;
    public string Cf_C_Ao_Typ { get; set; } = string.Empty;
    public string Cf_C_Contract_Id { get; set; } = string.Empty;
    public string Cf_C_Contract_Name { get; set; } = string.Empty;
    public double? Cf_C_Cost_Sum { get; set; }
    public string Cf_C_Err_Descr_Lo { get; set; } = string.Empty;
    public double? Cf_C_Invoiceable_Sum { get; set; }
    public string Cf_C_Object_Note { get; set; } = string.Empty;
    public double? Cf_C_Price_Sum { get; set; }
    public string Cf_C_Reference_No { get; set; } = string.Empty;
    public double? Cf_C_To_Invoice_Sum { get; set; }
    public string Cf_C_Work_Done { get; set; } = string.Empty;
    public string Cf_C_Wo_No { get; set; } = string.Empty;
    public int? Cf_Documents { get; set; }
    public bool? Cf_Egenkontroll { get; set; }
    public bool? Cf_Energioptimering { get; set; }
    public string Cf_Err_Class { get; set; } = string.Empty;
    public bool? Cf_Extra_Work { get; set; }
    public bool? Cf_Fastpris_Ao { get; set; }
    public bool? Cf_Fastpris_Projekt { get; set; }
    public bool? Cf_Favorite { get; set; }
    public string Cf_Internal_Message { get; set; } = string.Empty;
    public string Cf_Littra { get; set; } = string.Empty;
    public string Cf_Market { get; set; } = string.Empty;
    public bool? Cf_Notes { get; set; }
    public string Cf_Orsak { get; set; } = string.Empty;
    public bool? Cf_Pm_Work_Order { get; set; }
    public DateTime? Cf_Reg_Date { get; set; }
    public DateTime? Cf_Reminder_First { get; set; }
    public DateTime? Cf_Reminder_Late { get; set; }
    public string Cf_Room { get; set; } = string.Empty;
    public bool? Cf_Symbrio_Xml_Triggered { get; set; }
    public string Cf_Test_Av_Leverans { get; set; } = string.Empty;
    public bool? Cf_Warranty { get; set; }
    public DateTime? Cf_Warranty_End_Date { get; set; }
    public bool? Cf_Written_Order_Exist { get; set; }
    public string Objstate { get; set; } = string.Empty;
    public string ConnectionType { get; set; } = string.Empty;
    public string ReportProjPlannedCost { get; set; } = string.Empty;
    public string SchedulingConstraints { get; set; } = string.Empty;
    public string CInvoicing { get; set; } = string.Empty;
    public string ItemClassSource { get; set; } = string.Empty;
    public string Cf_Reminder { get; set; } = string.Empty;
    public string Cf_Waitsuppinvoice { get; set; } = string.Empty;
}


