resource "azurerm_api_management_api_version_set" "person_version_set_1" {
  name                = "person-api-version-set"
  resource_group_name = data.azurerm_resource_group.rg_apim.name
  api_management_name = data.azurerm_api_management.apim.name
  display_name        = "IFS Person API"
  versioning_scheme   = "Segment"
}


