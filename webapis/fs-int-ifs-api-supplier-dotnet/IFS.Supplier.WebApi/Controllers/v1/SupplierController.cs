using AutoMapper;
using IFS.Supplier.WebApi.DataTransferObjects;
using IFS.Supplier.WebApi.Domain.Services.Interfaces;
using IFS.Supplier.WebApi.Infrastructure.Attributes;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace IFS.Supplier.WebApi.Controllers.v1;

[DomainApiKeyAuth]
public partial class SupplierController : BaseController
{
    private readonly IMapper _mapper;
    private readonly ISupplierService _supplierService;

    public SupplierController(ISupplierService supplierService, IMapper mapper)
    {
        _supplierService = supplierService;
        _mapper = mapper;
    }

    [HttpGet("GeneralInfo")]
    [SwaggerOperation(Summary = "Get Supplier General Info", Description = "Get supplier general info from IFS")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status401Unauthorized)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError, "Unexpected error occurred")]
    public async Task<IActionResult> GetSupplierGeneralInfoAsync(string supplierId)
    {
        try
        {
            var result = _mapper.Map<List<SupplierGeneralInfoDto>>(await _supplierService.GetSupplierGeneralInfoAsync(supplierId));
            return Ok(result);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpGet("InvoiceCompanies")]
    [SwaggerOperation(Summary = "Get Supplier Invoice Companies", Description = "Get supplier invoice companies from IFS")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status401Unauthorized)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError, "Unexpected error occurred")]
    public async Task<IActionResult> GetSupplierInvoiceCompaniesAsync(string supplierId, string company)
    {
        try
        {
            var result = _mapper.Map<List<SupplierInvoiceCompaniesDto>>(await _supplierService.GetSupplierInvoiceCompaniesAsync(supplierId, company));
            return Ok(result);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpGet("AddressType")]
    [SwaggerOperation(Summary = "Get Supplier Address Type", Description = "Get supplier address types from IFS")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status401Unauthorized)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError, "Unexpected error occurred")]
    public async Task<IActionResult> GetSupplierAddressTypeAsync(string supplierId)
    {
        try
        {
            var result = _mapper.Map<List<SupplierAddressTypeDto>>(await _supplierService.GetSupplierAddressTypeAsync(supplierId));
            return Ok(result);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpGet("TaxInfo")]
    [SwaggerOperation(Summary = "Get Supplier Tax Info", Description = "Get supplier tax info from IFS")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status401Unauthorized)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError, "Unexpected error occurred")]
    public async Task<IActionResult> GetSupplierTaxInfoAsync(string supplierId, string addressId, string company)
    {
        try
        {
            var result = _mapper.Map<SupplierTaxInfoDto>(await _supplierService.GetSupplierTaxInfoAsync(supplierId, addressId, company));
            return Ok(result);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpGet("AddressDetails")]
    [SwaggerOperation(Summary = "Get Supplier Address Details", Description = "Get supplier address details from IFS")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status401Unauthorized)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError, "Unexpected error occurred")]
    public async Task<IActionResult> GetSupplierAddressDetailsAsync(string supplierId, string addressId)
    {
        try
        {
            var result = _mapper.Map<SupplierAddressDetailsDto>(await _supplierService.GetSupplierAddressDetailsAsync(supplierId, addressId));
            return Ok(result);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpGet("TaxCode")]
    [SwaggerOperation(Summary = "Get Supplier Tax Code", Description = "Get supplier tax code from IFS")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status401Unauthorized)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError, "Unexpected error occurred")]
    public async Task<IActionResult> GetSupplierTaxCodeAsync(string supplierId, string company)
    {
        try
        {
            var result = _mapper.Map<List<SupplierTaxCodeDto>>(await _supplierService.GetSupplierTaxCodeAsync(supplierId, company));
            return Ok(result);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}