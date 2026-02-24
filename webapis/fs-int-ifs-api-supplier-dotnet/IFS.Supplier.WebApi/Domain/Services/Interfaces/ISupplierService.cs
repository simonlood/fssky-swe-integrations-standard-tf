using IFS.Supplier.WebApi.Domain.Models;

namespace IFS.Supplier.WebApi.Domain.Services.Interfaces;

public interface ISupplierService
{
    Task<List<SupplierGeneralInfoModel>> GetSupplierGeneralInfoAsync(string supplierId);
    Task<List<SupplierInvoiceCompaniesModel>> GetSupplierInvoiceCompaniesAsync(string supplierId, string company);
    Task<List<SupplierAddressTypeModel>> GetSupplierAddressTypeAsync(string supplierId);
    Task<SupplierTaxInfoModel> GetSupplierTaxInfoAsync(string supplierId, string addressId, string company);
    Task<SupplierAddressDetailsModel> GetSupplierAddressDetailsAsync(string supplierId, string addressId);
    Task<List<SupplierTaxCodeModel>> GetSupplierTaxCodeAsync(string supplierId, string company);
}