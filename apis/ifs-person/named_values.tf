#some general used named values already exists
#  - tenant-id
#  - apim-app-id (App Regisration for APIM Service)
#  - .. 

##display_name referenced in policies
/*
resource "azurerm_api_management_named_value" "nv_ifs_article_x_api_key" {
  name                = "ifs-article-x-api-key"
  resource_group_name = data.azurerm_resource_group.rg_apim.name
  api_management_name = data.azurerm_api_management.apim.name
  display_name        = "ifs-article-x-api-key"
  value_from_key_vault {
    secret_id = azurerm_key_vault_secret.article_x_api_key_secret.versionless_id
  }
  secret = "true"
  */