#Create an API
#API versions are linked to version sets. If there are more than 1 version of the api in the version set, display name in portal is taken from the version set display name
resource "azurerm_api_management_api" "supplier_api" {
  resource_group_name       = data.azurerm_resource_group.rg_apim.name
  api_management_name       = data.azurerm_api_management.apim.name
  name                      = "swe-ifs-supplier-api"
  #api_type                  = Possible values are graphql, http, soap, and websocket. Defaults to http.
  display_name              = "IFS Supplier API"
  path                      = "supplier"
  protocols                 = ["https"]
  revision                  = "1"
  version                   = "v1"
  version_set_id            = azurerm_api_management_api_version_set.supplier_version_set_1.id
  depends_on                = [azurerm_api_management_api_version_set.supplier_version_set_1]
  subscription_required = true #when using multiple authentication methods on the same api, e.g. OAuth2, this has to be false. Defaults to true
  subscription_key_parameter_names {
    header = "Ocp-Apim-Subscription-Key"
    query  = "subscription-key"
  }
  import {
    content_format = "openapi+json"
    content_value  = file("openapi/swagger.json")
    # or use a URL if APIM can reach it:
    # content_value = "https://test-ifs-article-webapi.azurewebsites.net/swagger/v1/swagger.json"
  }
}