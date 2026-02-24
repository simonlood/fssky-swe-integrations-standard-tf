namespace TechApp.WebApi.Controllers.SwaggerDescriptions.v1;

public static class SwaggerDescriptionsV1
{
    // Controller descriptions
    public const string TechApp = "Technician App";

    // Consumers workflows
    public const string AppUser = "TechnicianApp-Export-LA-AppUser";
    public const string RefResourceGroup = "TechnicianApp-Export-LA-RefResourceGroup";
    public const string RefWorkTaskTimeType = "TechnicianApp-Export-LA-RefWorkTaskTimeType";
    public const string RefWorkTaskTimeTypeResource = "TechnicianApp-Export-LA-RefWorkTaskTimeTypeResource";
    public const string RefAppUserResourceGroup = "TechnicianApp-Export-LA-RefAppUserResourceGroup";

    // Consumers cloud flows
    public const string PostMatRowV2 = "PostMatRowV2";
    public const string DeleteMatRow = "DeleteMatRow";
    public const string GetMyMatRow = "GetMyMatRow";
    public const string GetAllMatRows = "GetAllMatRows";
    public const string GetContractAffod = "AffCodeParameter";
    public const string GetAllAffkod = "GetAllAffkod";
    public const string GetCauseCode = "GetCauseCode";

    // Controllers
    public static class AffCodeParameterController
    {
        public const string ControllerDescription = TechApp;
        public const string GetCAffkodParameter = GetAllAffkod;
    }

    public static class CauseCodeController
    {
        public const string ControllerDescription = TechApp;
        public const string GetCompanyPersonByKey = GetCauseCode;
    }

    public static class PersonController
    {
        public const string ControllerDescription = TechApp;
        public const string GetEmpEmployedTimeRow = AppUser;
        public const string GetCompanyPersonByKey = AppUser;
    }

    public static class PersonnelFileController
    {
        public const string ControllerDescription = TechApp;
        public const string GetEmpEmployedTimes = AppUser;
        public const string GetCompanyPersonByKey = AppUser;
        public const string GetPrivateContactInfo = AppUser;
    }

    public static class ResourceDetailsController
    {
        public const string ControllerDescription = TechApp;
        public const string GetResourcePersonByKey = $"{AppUser}, {RefAppUserResourceGroup}";
        public const string GetResourceByKey = AppUser;
    }

    public static class ResourceGroupController
    {
        public const string ControllerDescription = TechApp;
        public const string GetResourceGroup = RefResourceGroup;
    }

    public static class ServiceContractController
    {
        public const string ControllerDescription = TechApp;
        public const string GetCSCAffkod = GetContractAffod;
    }

    public static class WorkOrderTimeTypeController
    {
        public const string ControllerDescription = TechApp;
        public const string GetTimeTypes = RefWorkTaskTimeType;
        public const string GetWoTimeResources = RefWorkTaskTimeTypeResource;
    }

    public static class WorkTaskController
    {
        public const string ControllerDescription = TechApp;
        public const string PostJtTaskSalesLine = PostMatRowV2;
        public const string GetJtTaskSalesLine = $"{GetAllMatRows}, {GetMyMatRow}";
        public const string DeleteJtTaskSalesLine = DeleteMatRow;
    }
}
