resource "azurerm_api_management_api_policy" "service_policy" {
  resource_group_name = data.azurerm_resource_group.rg_apim.name
  api_management_name = data.azurerm_api_management.apim.name
  api_name            = azurerm_api_management_api.service_api.name

  xml_content = templatefile("policy/api/Service.xml", {
    backend_id = "webapiapp-ifs-service-backend"
  })
}
