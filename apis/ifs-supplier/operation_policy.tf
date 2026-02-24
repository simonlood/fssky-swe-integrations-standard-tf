resource "azurerm_api_management_api_policy" "supplier_policy" {
  resource_group_name = data.azurerm_resource_group.rg_apim.name
  api_management_name = data.azurerm_api_management.apim.name
  api_name            = azurerm_api_management_api.supplier_api.name

  xml_content = templatefile("policy/api/Supplier.xml", {
    backend_id = "webapiapp-ifs-supplier-backend"
  })
}
