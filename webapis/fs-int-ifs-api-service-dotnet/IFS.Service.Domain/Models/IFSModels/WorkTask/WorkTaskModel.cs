using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.WorkTask;

public class WorkTaskModel
{
    [JsonPropertyName("@odata.etag")]
    public string OdataEtag { get; set; } = string.Empty;
    public string Objstate { get; set; } = string.Empty;
    public int TaskSeq { get; set; }
    public int WoNo { get; set; }
    public string OriginatingSystemId { get; set; } = string.Empty; // Custom 
    public string ResourceId { get; set; } = string.Empty; // Custom
    public string ResourceName { get; set; } = string.Empty; // Custom
    public string ResourcePhone { get; set; } = string.Empty; // Custom
    public string CustomerStatus { get; set; } = string.Empty; // Custom
    public string Site { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string OrganizationSite { get; set; } = string.Empty;
    public string OrganizationId { get; set; } = string.Empty;
    public string PriorityId { get; set; } = string.Empty;
    public string WorkTypeId { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string LongDescription { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public string PreparedBy { get; set; } = string.Empty;
    public string ReportedBy { get; set; } = string.Empty;
    public DateTime ReportedDate { get; set; }
    public DateTime? MpbLatestUpdate { get; set; }
    public DateTime? PlannedStart { get; set; }
    public DateTime? PlannedFinish { get; set; }
    public double? Duration { get; set; }
    public DateTime? ActualStart { get; set; }
    public DateTime? ActualFinish { get; set; }
    public DateTime? EarliestStart { get; set; }
    public DateTime? LatestStart { get; set; }
    public DateTime? LatestFinish { get; set; }
    public DateTime? FixedStart { get; set; }
    public int? SlaOrderNo { get; set; }
    public int? SlaOrderLineNo { get; set; }
    public bool ExcludeFromScheduling { get; set; }
    public string Remark { get; set; } = string.Empty;
    public string InternalRemark { get; set; } = string.Empty;
    public string ActionTaken { get; set; } = string.Empty;
    public string CancelCause { get; set; } = string.Empty;
    public string SourceConnectionRowkey { get; set; } = string.Empty;
    public string ReportedObjConnRowkey { get; set; } = string.Empty;
    public string ActualObjConnRowkey { get; set; } = string.Empty;
    public string OperationalStatusId { get; set; } = string.Empty;
    public int? TestPointSeq { get; set; }
    public string ErrorCauseLong { get; set; } = string.Empty;
    public string ErrorType { get; set; } = string.Empty;
    public string ErrorClass { get; set; } = string.Empty;
    public string ErrorDiscoverCode { get; set; } = string.Empty;
    public string ErrorSymptom { get; set; } = string.Empty;
    public string ItemClassId { get; set; } = string.Empty;
    public string ErrorCause { get; set; } = string.Empty;
    public string ItemClassFunction { get; set; } = string.Empty;
    public string FailingComponent { get; set; } = string.Empty;
    public string PerformedActionId { get; set; } = string.Empty;
    public string PerformedWork { get; set; } = string.Empty;
    public string CustomerNo { get; set; } = string.Empty;
    public string VendorNo { get; set; } = string.Empty;
    public string ContractId { get; set; } = string.Empty;
    public int? LineNo { get; set; }
    public string Contact { get; set; } = string.Empty;
    public string ContactPhoneNo { get; set; } = string.Empty;
    public string EMail { get; set; } = string.Empty;
    public string CustOrderType { get; set; } = string.Empty;
    public string CurrencyCode { get; set; } = string.Empty;
    public string DeliveryAddress { get; set; } = string.Empty;
    public string CustOrderNo { get; set; } = string.Empty;
    public string AuthorizeCode { get; set; } = string.Empty;
    public string ReferenceNo { get; set; } = string.Empty;
    public string CustWarrType { get; set; } = string.Empty;
    public int? CustWarranty { get; set; }
    public int? ObjCustWarranty { get; set; }
    public string SupWarrType { get; set; } = string.Empty;
    public int? SupWarranty { get; set; }
    public int? ObjSupWarranty { get; set; }
    public string ContractorOwner { get; set; } = string.Empty;
    public int? JobId { get; set; }
    public string MaintTeamSite { get; set; } = string.Empty;
    public string TeamId { get; set; } = string.Empty;
    public int PreAccountingId { get; set; }
    public int NoteId { get; set; }
    public string SourceRef1 { get; set; } = string.Empty;
    public string SourceRef2 { get; set; } = string.Empty;
    public string SourceRef3 { get; set; } = string.Empty;
    public string SourceRef4 { get; set; } = string.Empty;
    public int? MasterTaskSeq { get; set; }
    public string CostCode { get; set; } = string.Empty;
    public string QuotationNo { get; set; } = string.Empty;
    public int? QuotationRev { get; set; }
    public int? QuoTaskSeq { get; set; }
    public string MobileTaskId { get; set; } = string.Empty;
    public string InspectionNote { get; set; } = string.Empty;
    public bool GenerateNote { get; set; }
    public string WorkStageId { get; set; } = string.Empty;
    public string PmGroupId { get; set; } = string.Empty;
    public DateTime ChangedDate { get; set; }
    public bool AllowMultipleVisits { get; set; }
    public int? MinVisitDuration { get; set; }
    public string CAffkod { get; set; } = string.Empty;
    public string ReportedObjectSite { get; set; } = string.Empty;
    public string ReportedObjectId { get; set; } = string.Empty;
    public string ReportedObjectDescription { get; set; } = string.Empty;
    public string ReportedObjConnLuNameDb { get; set; } = string.Empty;
    public string ActualObjectSite { get; set; } = string.Empty;
    public string ActualObjectId { get; set; } = string.Empty;
    public string ActualObjectDescription { get; set; } = string.Empty;
    public string ActualObjConnLuNameDb { get; set; } = string.Empty;
    public string ItemClassSource { get; set; } = string.Empty;
    public string TestPointId { get; set; } = string.Empty;
    public string OperationalStatusType { get; set; } = string.Empty;
    public string WarrantySupplier { get; set; } = string.Empty;
    public string SupplierWarrantyTypeDesc { get; set; } = string.Empty;
    public bool HasSupplierWarranty { get; set; }
    public string CustomerWarrantyTypeDesc { get; set; } = string.Empty;
    public bool HasCustomerWarranty { get; set; }
    public string Dependencies { get; set; } = string.Empty;
    public int Progress { get; set; }
    public int ProgressRemaining { get; set; }
    public bool ActiveWAChildrens { get; set; }
    public string VendorNoDesc { get; set; } = string.Empty;
    public bool AllowMultipleVisitsDb { get; set; }
    public bool Handover { get; set; }
    public bool DocumentText { get; set; }
    public bool ProjectConnected { get; set; }
    public bool OnHoldDb { get; set; }
    public bool FinallyPosted { get; set; }
    public bool AuthRequired { get; set; }
    public bool TransferredToMobile { get; set; }
    public string ActualObjLevel { get; set; } = string.Empty;
    public string ReportedObjLevel { get; set; } = string.Empty;
    public string TaskLocation { get; set; } = string.Empty;
    public string JobDescription { get; set; } = string.Empty;
    public bool HasSrvQuo { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string SourceConnectionLuNameDb { get; set; } = string.Empty;
    public string SourceObjectSite { get; set; } = string.Empty;
    public string SourceObjectId { get; set; } = string.Empty;
    public string SourceObjectDescription { get; set; } = string.Empty;
    public string SourceObjectIdDescription { get; set; } = string.Empty;
    public bool SchedulingInsideOneMaint { get; set; }
    public bool SchedulingObstructive { get; set; }
    public bool CriticalWork { get; set; }
    public int LinastInstalled { get; set; }
    public string WoObjState { get; set; } = string.Empty;
    public string HasResourceDemands { get; set; } = string.Empty;
    public string IsInternallySourced { get; set; } = string.Empty;
    public bool ActiveWorkAssignments { get; set; }
    public bool NeedSignOff { get; set; }
    public bool PerformedSignOff { get; set; }
    public string InspectorSignOffExists { get; set; } = string.Empty;
    public string IndependentSignOffExists { get; set; } = string.Empty;
    public string InspectorSignOffPerformed { get; set; } = string.Empty;
    public string IndependentSignOffPerformed { get; set; } = string.Empty;
    public string HasSignature { get; set; } = string.Empty;
    public string WoObjectCurrentPos { get; set; } = string.Empty;
    public string TaskObjectCurrentPos { get; set; } = string.Empty;
    public string IsReleased { get; set; } = string.Empty;
    public string IsActive { get; set; } = string.Empty;
    public string HasCostLines { get; set; } = string.Empty;
    public string HasWipAccounting { get; set; } = string.Empty;
    public string IsOnHold { get; set; } = string.Empty;
    public string DummyVal { get; set; } = string.Empty;
    public string TaskSeqChar { get; set; } = string.Empty;
    public string IsIssueAllowed { get; set; } = string.Empty;
    public string IsUnissueAllowed { get; set; } = string.Empty;
    public string IsValidStatusForReturn { get; set; } = string.Empty;
    public string IsReserveAllowed { get; set; } = string.Empty;
    public string EnableReserve { get; set; } = string.Empty;
    public string EnableUnIssue { get; set; } = string.Empty;
    public string EnableUnReserve { get; set; } = string.Empty;
    public string CurrUser { get; set; } = string.Empty;
    public int TaskCount { get; set; }
    public int OngoingStepsCount { get; set; }
    public bool WorkTaskDependencies { get; set; }
    public string DuplicateTypeDb { get; set; } = string.Empty;
    public bool HasPermit { get; set; }
    public string Keyref2 { get; set; } = string.Empty;
    public string WoStatus { get; set; } = string.Empty;
    public string WoConnectionType { get; set; } = string.Empty;
    public string WoHasStructure { get; set; } = string.Empty;
    public string HasActiveWoChildren { get; set; } = string.Empty;
    public string FinishWithTask { get; set; } = string.Empty;
    public int MaintMatReqLineCount { get; set; }
    public int MatReturnLinesCount { get; set; }
    public bool CWaitingForSupInv { get; set; }
    public string Cf_Contact_Daytime { get; set; } = string.Empty;
    public string Cf_Contact_Emergency { get; set; } = string.Empty;
    public int Cf_Count_Documents { get; set; }
    public string Cf_C_Affkod { get; set; } = string.Empty;
    public string Cf_C_Affkod_Id { get; set; } = string.Empty;
    public string Cf_C_Customer_Name { get; set; } = string.Empty;
    public string Cf_C_Performed_By { get; set; } = string.Empty;
    public string Cf_C_Tekniker1 { get; set; } = string.Empty;
    public string Cf_C_Tekniker2 { get; set; } = string.Empty;
    public bool Cf_Pm_Work_Task { get; set; }
    public bool Cf_Symbrio_Xml_Triggered { get; set; }
    public string Cf_Work_Master_Sign { get; set; } = string.Empty;
    public string SourceConnectionLuName { get; set; } = string.Empty;
    public string ReportedConnectionType { get; set; } = string.Empty;
    public string ReportedObjConnLuName { get; set; } = string.Empty;
    public string ActualConnectionType { get; set; } = string.Empty;
    public string ActualObjConnLuName { get; set; } = string.Empty;
    public string DuplicateType { get; set; } = string.Empty;
    public string SchedulingStatus { get; set; } = string.Empty;
}
