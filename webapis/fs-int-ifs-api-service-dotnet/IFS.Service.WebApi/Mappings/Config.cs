using IFS.Service.Application.CustomerInfo.GetCustomerInfo;
using IFS.Service.Application.NewEmployee.PostVirtualAddress;
using IFS.Service.Application.Resource.PostResourceDetails;
using IFS.Service.Application.ServiceContract.GetServiceContract;
using IFS.Service.Application.TimeRow.PostTimeRow;
using IFS.Service.Application.WorkAssignment.ChangeStatus;
using IFS.Service.Application.WorkOrder.PatchWorkOrder;
using IFS.Service.Application.WorkOrder.PostWorkOrder;
using IFS.Service.Application.WorkTask.PatchWorkTask;
using IFS.Service.Application.WorkTaskTransaction.PatchWorkTaskTransaction;
using IFS.Service.Application.WorkTaskTransaction.PostWorkTaskTransaction;
using IFS.Service.Domain.Models.IFSModels.CreateAndImportDocument;
using IFS.Service.Domain.Models.IFSModels.CustomerHandling;
using IFS.Service.Domain.Models.IFSModels.CustomerInfo;
using IFS.Service.Domain.Models.IFSModels.CustomerInvoiceAnalysis;
using IFS.Service.Domain.Models.IFSModels.EmployeeAddressInformation;
using IFS.Service.Domain.Models.IFSModels.EmploymentPeriodsHandling;
using IFS.Service.Domain.Models.IFSModels.FunctionalObject;
using IFS.Service.Domain.Models.IFSModels.NewEmployeeHandling;
using IFS.Service.Domain.Models.IFSModels.PersonHandling;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling.Employment;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;
using IFS.Service.Domain.Models.IFSModels.Resource;
using IFS.Service.Domain.Models.IFSModels.ServiceContract;
using IFS.Service.Domain.Models.IFSModels.TimeRow;
using IFS.Service.Domain.Models.IFSModels.WorkAssignment;
using IFS.Service.Domain.Models.IFSModels.WorkOrder;
using IFS.Service.Domain.Models.IFSModels.WorkTask;
using IFS.Service.Domain.Models.IFSModels.WorkTaskTransaction;
using IFS.Service.WebApi.DataTransferObjects.In;
using IFS.Service.WebApi.DataTransferObjects.Out;
using IFS.Service.WebApi.DataTransferObjects.Out.CreateAndImportDocument;
using IFS.Service.WebApi.DataTransferObjects.Out.Employee;
using IFS.Service.WebApi.DataTransferObjects.Out.Lines;
using IFS.Service.WebApi.DataTransferObjects.Out.PersonnelFile;
using IFS.Service.WebApi.DataTransferObjects.Out.Resource;
using Mapster;

namespace IFS.Service.WebApi.Mappings;

public class Config : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        /* In */
        config.NewConfig<PatchWorkTaskDto, PatchWorkTaskRequest>();
        config.NewConfig<PostWorkOrderDto, PostWorkOrderRequest>();
        config.NewConfig<PatchWorkOrderDto, PatchWorkOrderRequest>();
        config.NewConfig<ChangeWorkAssignmentStatusDto, ChangeWorkAssignmentStatusRequest>();
        config.NewConfig<PostTimeRowDto, PostTimeRowRequest>();
        config.NewConfig<GetServiceContractDto, GetServiceContractRequest>();
        config.NewConfig<PostResourceDetailsDto, PostResourceDetailsRequest>();
        config.NewConfig<GetCustomerInfoDto, GetCustomerInfoRequest>();
        config.NewConfig<PostVirtualAddressDto, PostVirtualAddressRequest>();
        config.NewConfig<PostWorkTaskTransactionDto, PostWorkTaskTransactionRequest>();
        config.NewConfig<PatchWorkTaskTransactionDto, PatchWorkTaskTransactionRequest>();

        /* Out */
        config.NewConfig<TimeRowModel, TimeRowDto>();
        config.NewConfig<WorkTaskModel, WorkTaskDto>();
        config.NewConfig<WorkOrderModel, WorkOrderDto>();
        config.NewConfig<WorkAssignmentModel, WorkAssignmentDto>();
        config.NewConfig<ResourceDetailsModel, ResourceDetailsDto>();
        config.NewConfig<FunctionObjectModel, FunctionalObjectDto>();
        config.NewConfig<PersonIdRefModel, PersonIdRefDto>();
        config.NewConfig<EmpEmployedTimeModel, EmpEmployedTimeDto>();
        config.NewConfig<QryPersAddressModel, QryPersAddressDto>();
        config.NewConfig<NewEmploymentModel, NewEmploymentDto>();
        config.NewConfig<VirtualAddressModel, VirtualAddressDto>();
        config.NewConfig<CompanyPersonModel, CompanyPersonDto>();
        config.NewConfig<PersonnelFileModel, PersonnelFileDto>();
        config.NewConfig<PeriodsSetModel, PeriodSetDto>();
        config.NewConfig<JobDetailsModel, JobDetailsDto>();
        config.NewConfig<LovCompanyJobModel, LovCompanyJobDto>();
        config.NewConfig<WorkLocationDetailsModel, WorkLocationDetailsDto>();
        config.NewConfig<WorkLocationModel, WorkLocationDto>();
        config.NewConfig<OrganizationSetModel, OrganizationSetDto>();
        config.NewConfig<ResourceModel, ResourceDto>();
        config.NewConfig<ResourcePersonModel, ResourcePersonDto>();
        config.NewConfig<OrganizationsModel, OrganizationsDto>();
        config.NewConfig<ActiveEmployeeModel, ActiveEmployeeDto>();
        config.NewConfig<ResourceIndividualModel, ResourceIndividualDto>();
        config.NewConfig<IdentityPayInfoModel, IdentityPayInfoDto>();
        config.NewConfig<OutgoingInvoiceModel, OutgoingInvoiceDto>();
        config.NewConfig<JtTaskCostLineModel, CostLinesDto>();
        config.NewConfig<JtTaskSalesLinesModel, SalesLinesDto>();
        config.NewConfig<CustomerInfoModel, CustomerInfoDto>();
        config.NewConfig<CustomerInfoAddressPublicModel, CustomerInfoAddressPublicDto>();
        config.NewConfig<FileDataModel, FileDataDto>();
        config.NewConfig<ServiceContractModel, ServiceContractDto>()
            .Map(dest => dest.ContractIdRef, src => src.ContractIdRef);
        config.NewConfig<EdmFileModel, EdmFileDto>();
        config.NewConfig<WorkTaskTransactionModel, WorkTaskTransactionDto>();
        config.NewConfig<PersonModel, PersonDto>();
    }
}