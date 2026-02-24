using AutoMapper;
using IFS.Supplier.WebApi.Domain.Models;
using IFS.Supplier.WebApi.Domain.Services.Interfaces;
using IFS.Supplier.WebApi.Repository.SupplierRepository.Interfaces;

namespace IFS.Supplier.WebApi.Domain.Services;

public class SupplierService : ISupplierService
{
    private readonly IMapper _mapper;
    private readonly ISupplierRepository _supplierRepository;

    public SupplierService(IMapper mapper, ISupplierRepository supplierRepository)
    {
        _mapper = mapper;
        _supplierRepository = supplierRepository;
    }
    
    public async Task<List<SupplierGeneralInfoModel>> GetSupplierGeneralInfoAsync(string supplierId)
    {
        var response = await _supplierRepository.GetSupplierGeneralInfoAsync(supplierId);
        return _mapper.Map<List<SupplierGeneralInfoModel>>(response);
    }    
    
    public async Task<List<SupplierInvoiceCompaniesModel>> GetSupplierInvoiceCompaniesAsync(string supplierId, string company)
    {
        var response = await _supplierRepository.GetSupplierInvoiceCompaniesAsync(supplierId, company);
        return _mapper.Map<List<SupplierInvoiceCompaniesModel>>(response);
    }

    public async Task<List<SupplierAddressTypeModel>> GetSupplierAddressTypeAsync(string supplierId)
    {
        var response = await _supplierRepository.GetSupplierAddressTypeAsync(supplierId);
        return _mapper.Map<List<SupplierAddressTypeModel>>(response);
    }

    public async Task<SupplierTaxInfoModel> GetSupplierTaxInfoAsync(string supplierId, string addressId, string company)
    {
        var response = await _supplierRepository.GetSupplierTaxInfoAsync(supplierId, addressId, company);
        return _mapper.Map<SupplierTaxInfoModel>(response);
    }

    public async Task<SupplierAddressDetailsModel> GetSupplierAddressDetailsAsync(string supplierId, string addressId)
    {
        var response = await _supplierRepository.GetSupplierAddressDetailsAsync(supplierId, addressId);
        return _mapper.Map<SupplierAddressDetailsModel>(response);
    }

    public async Task<List<SupplierTaxCodeModel>> GetSupplierTaxCodeAsync(string supplierId, string company)
    {
        var response = await _supplierRepository.GetSupplierTaxCodeAsync(supplierId, company);
        return _mapper.Map<List<SupplierTaxCodeModel>>(response);
    }
}