using AutoMapper;
using IFS.Supplier.WebApi.Domain.Models;

namespace IFS.Supplier.WebApi.DataTransferObjects.Configurations;

public class MapConfiguration : Profile
{
    public MapConfiguration()
    {
        CreateMap<SupplierGeneralInfoModel, SupplierGeneralInfoDto>();            
        CreateMap<Repository.SupplierRepository.Models.SupplierGeneralInfo, SupplierGeneralInfoModel>();        
        
        CreateMap<SupplierInvoiceCompaniesModel, SupplierInvoiceCompaniesDto>();
        CreateMap<Repository.SupplierRepository.Models.SupplierInvoiceCompanies, SupplierInvoiceCompaniesModel>();

        CreateMap<SupplierAddressTypeModel, SupplierAddressTypeDto>();
        CreateMap<Repository.SupplierRepository.Models.SupplierAddressType, SupplierAddressTypeModel>();

        CreateMap<SupplierTaxInfoModel, SupplierTaxInfoDto>();
        CreateMap<Repository.SupplierRepository.Models.SupplierTaxInfo, SupplierTaxInfoModel>();

        CreateMap<SupplierAddressDetailsModel, SupplierAddressDetailsDto>();
        CreateMap<Repository.SupplierRepository.Models.SupplierAddressDetails, SupplierAddressDetailsModel>();

        CreateMap<SupplierTaxCodeModel, SupplierTaxCodeDto>();
        CreateMap<Repository.SupplierRepository.Models.SupplierTaxCode, SupplierTaxCodeModel>();
    }
}