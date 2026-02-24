using IFS.Supplier.WebApi.Repository.SupplierRepository.Models;

namespace IFS.Supplier.WebApi.Repository.SupplierRepository.Interfaces
{
    public interface ISupplierRepository
    {
        Task<List<SupplierGeneralInfo>> GetSupplierGeneralInfoAsync(string supplierId);
        Task<List<SupplierInvoiceCompanies>> GetSupplierInvoiceCompaniesAsync(string supplierId, string company);
        Task<List<SupplierAddressType>> GetSupplierAddressTypeAsync(string supplierId);
        Task<SupplierTaxInfo> GetSupplierTaxInfoAsync(string supplierId, string addressId, string company);
        Task<SupplierAddressDetails> GetSupplierAddressDetailsAsync(string supplierId, string addressId);
        Task<List<SupplierTaxCode>> GetSupplierTaxCodeAsync(string supplierId, string company);
    }
}
