using Mapster;
using TechApp.Application.Requests.WorkTask;
using TechApp.Domain.Models;
using TechApp.WebApi.DTOs.In;
using TechApp.WebApi.DTOs.Out;

namespace TechApp.WebApi.Mappings;

public class Config : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        // Out
        config.NewConfig<EmpEmployedTimeRowModel, EmpEmployedTimeRow>();
        config.NewConfig<CompanyPersonModel, CompanyPerson>();
        config.NewConfig<PersonInfoModel, PersonInfo>();
        config.NewConfig<PrivateContactInfoModel, PrivateContactInfo>();
        config.NewConfig<ResourcePersonModel, ResourcePerson>();
        config.NewConfig<ResourceModel, Resource>();
        config.NewConfig<CSCAffkodModel, CSCAffkod>();
        config.NewConfig<CAffkodParameterModel, CAffkodParameter>();
        config.NewConfig<ResourceGroupModel, ResourceGroup>();
        config.NewConfig<TimeTypeModel, TimeType>();
        config.NewConfig<JtTaskSalesLineModel, JtTaskSalesLine>();
        config.NewConfig<MaintenanceCauseCodeModel, MaintenanceCauseCode>();

        // In
        config.NewConfig<JtTaskSalesLineRequest, PostJtTaskSalesLineRequest>();
    }
}
