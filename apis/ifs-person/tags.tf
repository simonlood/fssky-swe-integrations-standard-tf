#creating tags and adding them to api. Tags are used in monitoring and cost management reporting

resource "azurerm_api_management_tag" "ifs_person_tag" {
  api_management_id = data.azurerm_api_management.apim.id
  name              = "swe-ifs-person"
}

resource "azurerm_api_management_api_tag" "person_api_tag" {
  api_id = azurerm_api_management_api.person_api.id
  name   = azurerm_api_management_tag.ifs_person_tag.name
}