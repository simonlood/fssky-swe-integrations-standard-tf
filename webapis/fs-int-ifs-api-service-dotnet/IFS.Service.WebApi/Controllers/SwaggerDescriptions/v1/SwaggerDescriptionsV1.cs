namespace IFS.Service.WebApi.Controllers.SwaggerDescriptions.v1;

public static class SwaggerDescriptionsV1
{
    // Controller descriptions
    public const string Pay = "Pay";
    public const string WorkOrder = "WorkOrder";
    public const string InvoiceFactoring = "InvoiceFactoring";
    public const string DocumentBuilder = "DocumentBuilder";
    public const string Validation = "Validation";
    public const string TechnicianApp = "TechnicianApp";
    public const string Person = "Person";

    // Consumers
    public const string EmployeeOrchestrator = "fs-int-sdworx-fa-import-employeeorchestrator";
    public const string LogicAppEmployeeSdworx = "fs-int-sdworx-la-import-employee";
    public const string MessageConsumerIfsOrchestrator = "fs-int-ifs-fa-msgconsumer";
    public const string IfsValidator = "fs-int-ifs-fa-validator";
    public const string EasyInvoiceFileCreator = "InvoiceFactoring-Export-FA-EasyInvoiceFileCreator"; // TODO: Update for fssky
    public const string ReportOrchestrator = "DocumentBuilder-Export-LA-SuppInvoice"; // TODO: Update for fssky
    public const string OKQ8ExportWorkOrderLAFile = "fs-int-okq8-la-export-file";
    public const string OKQ8ImportFAWorkOrderOrchestrator = "fs-int-okq8-fa-import-workorderorchestrator";
    public const string TechnicianAppPowerApp = "TechnicianApp-PowerApp"; // TODO: Update for fssky
    public const string LejonImportFaWorkOrderOrchestrator = "fs-int-lejon-fa-import-workorderorchestrator";
    public const string LocumSosImportFaWorkOrderOrchestrator = "fs-int-locumsos-fa-import-workorderorchestrator";
    public const string LocumKsImportFaWorkOrderOrchestrator = "fs-int-locumks-fa-import-workorderorchestrator";
    public const string LocumNorrImportFaWorkOrderOrchestrator = "fs-int-locumnorr-fa-import-workorderorchestrator";
    public const string OstergotlandImportFaWorkOrderOrchestrator = "fs-int-ostergotland-fa-import-workorderorchestrator";

    public static class EmployeeController
    {
        public const string ControllerDescription = Pay;
        public const string PostNewEmployeeSummary = EmployeeOrchestrator;
        public const string PostVirtualAddress = EmployeeOrchestrator;
        public const string PostAddressDetails = EmployeeOrchestrator;
        public const string PostWorkLocation = EmployeeOrchestrator;
        public const string PostInsertPosition = EmployeeOrchestrator;
        public const string PostEmpAssistantFinish = EmployeeOrchestrator;
    }

    public static class EmployeePeriodController
    {
        public const string ControllerDescription = Pay;
        public const string GetEmployeePeriod = EmployeeOrchestrator;
        public const string PostEmployeePeriod = EmployeeOrchestrator;
        public const string PatchEmployeePeriod = EmployeeOrchestrator;
    }

    public static class ResourceController
    {
        public const string ControllerDescription = $"{Pay}, {WorkOrder}";
        public const string GetResource = $"{EmployeeOrchestrator}, {MessageConsumerIfsOrchestrator}, {OKQ8ImportFAWorkOrderOrchestrator}";
        public const string GetResourceIndividual = EmployeeOrchestrator;
        public const string GetResourceGroup = $"{MessageConsumerIfsOrchestrator}";
        public const string GetResourceDetails = $"{MessageConsumerIfsOrchestrator}";
        public const string GetConnectionSeq = EmployeeOrchestrator;
        public const string PostResourceDetails = $"{EmployeeOrchestrator}, {MessageConsumerIfsOrchestrator}";
        public const string PostResourceIndividual = EmployeeOrchestrator;
        public const string PatchMaintInfo = EmployeeOrchestrator;
        public const string PatchConnectionSeq = EmployeeOrchestrator;
        public const string PostResourcePerson = EmployeeOrchestrator;
        public const string PostResourceEmployee = EmployeeOrchestrator;
    }

    public static class EmploymentHandlingController
    {
        public const string ControllerDescription = Pay;
        public const string GetLovCompanyJob = EmployeeOrchestrator;
        public const string GetWorkLocationDetails = EmployeeOrchestrator;
        public const string GetJobDetails = EmployeeOrchestrator;
        public const string GetJobIdDetails = EmployeeOrchestrator;
        public const string GetOrganizationSet = EmployeeOrchestrator;
        public const string GetOrganizations = EmployeeOrchestrator;
        public const string PatchJobDetails = EmployeeOrchestrator;
        public const string PatchCompanyPersonSet = EmployeeOrchestrator;
        public const string PatchOrganizationSet = EmployeeOrchestrator;
        public const string PatchAssignmentEmployeeWorkLocationSet = EmployeeOrchestrator;
    }

    public static class EmploymentSchedulingController
    {
        public const string ControllerDescription = Pay;
        public const string PatchEmploymentSchedule = EmployeeOrchestrator;
    }

    public static class PersonnelFilePersonalController
    {
        public const string ControllerDescription = Pay;
        public const string GetPersonnelFilePersonal = $"{EmployeeOrchestrator}, {LogicAppEmployeeSdworx}";
        public const string PatchPersonnelFilePersonal = EmployeeOrchestrator;
    }
    public static class PrivateAddressController
    {
        public const string ControllerDescription = Pay;
        public const string PostPrivateAddressController = EmployeeOrchestrator;
    }

    public static class CustomerInfoController
    {
        public const string ControllerDescription = $"{WorkOrder}, {Validation}";
        public const string GetCustomerInfo = $"{LejonImportFaWorkOrderOrchestrator}, {LocumSosImportFaWorkOrderOrchestrator}, " +
            $"{LocumKsImportFaWorkOrderOrchestrator}, {LocumNorrImportFaWorkOrderOrchestrator}, {OstergotlandImportFaWorkOrderOrchestrator}, " +
            $"{IfsValidator}, {OKQ8ImportFAWorkOrderOrchestrator}";
        public const string GetCustOrdCustomer = IfsValidator;
    }

    public static class FunctionObjectController
    {
        public const string ControllerDescription = WorkOrder;
        public const string GetFunctionalObject = $"{LejonImportFaWorkOrderOrchestrator}, {LocumSosImportFaWorkOrderOrchestrator}, " +
            $"{LocumKsImportFaWorkOrderOrchestrator}, {LocumNorrImportFaWorkOrderOrchestrator}, {OstergotlandImportFaWorkOrderOrchestrator}, " +
            $"{IfsValidator}, {OKQ8ImportFAWorkOrderOrchestrator}";
        public const string GetEquipmentObject = $"{LejonImportFaWorkOrderOrchestrator}";
    }

    public static class ServiceContractController
    {
        public const string ControllerDescription = $"{WorkOrder}, {Validation}";
        public const string GetServiceContract = $"{LejonImportFaWorkOrderOrchestrator}, {LocumSosImportFaWorkOrderOrchestrator}, " +
            $"{LocumKsImportFaWorkOrderOrchestrator}, {LocumNorrImportFaWorkOrderOrchestrator}, {OstergotlandImportFaWorkOrderOrchestrator}, " +
            $"{IfsValidator}, {OKQ8ImportFAWorkOrderOrchestrator}";
        public const string GetCustomerOnServiceContract = IfsValidator;
        public const string GetCustomerOnServiceContractHead = IfsValidator;

    }

    public static class WorkAssignmentController
    {
        public const string ControllerDescription = $"{WorkOrder}, {Validation}, {TechnicianApp}";
        public const string GetWorkAssignment = $"{MessageConsumerIfsOrchestrator}, {IfsValidator}";
        public const string PostWorkAssignment = $"{MessageConsumerIfsOrchestrator}, {OKQ8ImportFAWorkOrderOrchestrator}";
        public const string ChangeStatus = MessageConsumerIfsOrchestrator;
        public const string ChangeStatusByKey = TechnicianAppPowerApp;
    }

    public static class WorkOrderController
    {
        public const string ControllerDescription = WorkOrder;
        public const string PostWorkOrder = $"{MessageConsumerIfsOrchestrator}, {OKQ8ImportFAWorkOrderOrchestrator}";
        public const string PatchWorkOrder = $"{MessageConsumerIfsOrchestrator}, {OKQ8ImportFAWorkOrderOrchestrator}";
    }

    public static class WorkTaskController
    {
        public const string ControllerDescription = $"{WorkOrder}, {Validation}";
        public const string GetWorkTask = $"{MessageConsumerIfsOrchestrator}, {IfsValidator}";
        public const string GetWorkTaskWoNo = $"{MessageConsumerIfsOrchestrator}, {IfsValidator}, {OKQ8ImportFAWorkOrderOrchestrator}";
        public const string PatchWorkTask = $"{MessageConsumerIfsOrchestrator}, {OKQ8ImportFAWorkOrderOrchestrator}";
        public const string ChangeStatus = $"{MessageConsumerIfsOrchestrator}, {OKQ8ImportFAWorkOrderOrchestrator}";
        public const string PatchSupplierInvoice = MessageConsumerIfsOrchestrator;
        public const string GetJtTaskCostLines = IfsValidator;
        public const string GetJtTaskSalesLines = IfsValidator;
    }

    public static class TimerowController
    {
        public const string ControllerDescription = $"{WorkOrder}, {Validation}";
        public const string GetTimerow = $"{MessageConsumerIfsOrchestrator}, {IfsValidator}";
        public const string PostTimerow = MessageConsumerIfsOrchestrator;
        public const string PatchTimerow = MessageConsumerIfsOrchestrator;
        public const string DeleteTimerow = MessageConsumerIfsOrchestrator;
    }

    public static class CustomerHandlingController
    {
        public const string ControllerDescription = InvoiceFactoring;
        public const string GetIdentityPayInfo = EasyInvoiceFileCreator;
        public const string GetCustomerInfoByCustomerId = EasyInvoiceFileCreator;
        public const string GetCustomerInfoPublicAddressByKey = EasyInvoiceFileCreator;
    }

    public static class CustomerInvoiceAnalysisController
    {
        public const string ControllerDescription = InvoiceFactoring;
        public const string GetOutgoingInvoice = EasyInvoiceFileCreator;
    }

    public static class CreateAndImportDocumentController
    {
        public const string ControllerDescription = $"{DocumentBuilder}, {WorkOrder}";
        public const string GetFileData = ReportOrchestrator;
        public const string GetEdmFile = OKQ8ExportWorkOrderLAFile;
        public const string PatchEdmFile = ReportOrchestrator;
    }

    public static class WorkTaskTransactionController
    {
        public const string ControllerDescription = TechnicianApp;
        public const string GetWorkTaskTransaction = TechnicianAppPowerApp;
        public const string PostWorkTaskTransaction = TechnicianAppPowerApp;
        public const string PatchWorkTaskTransaction = TechnicianAppPowerApp;
        public const string DeleteWorkTaskTransaction = TechnicianAppPowerApp;
    }

    public static class PersonHandlingController
    {
        public const string ControllerDescription = Person;
        public const string GetPersonHandling = LejonImportFaWorkOrderOrchestrator;
    }
}