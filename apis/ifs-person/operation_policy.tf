resource "azurerm_api_management_api_policy" "person_policy" {
  resource_group_name = data.azurerm_resource_group.rg_apim.name
  api_management_name = data.azurerm_api_management.apim.name
  api_name            = azurerm_api_management_api.person_api.name

  xml_content = templatefile("policy/api/Person.xml", {
    backend_id = "webapiapp-ifs-person-backend"
  })
}
