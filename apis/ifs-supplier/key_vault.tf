
data "azurerm_key_vault" "apimconf" {
  name                = "fs-apim-kv-apim-${var.ENVIRONMENT_TYPE}"
  resource_group_name = data.azurerm_resource_group.rg_apim.name
}


#Create secret via terraform. Set value manually. Don't set/store real values to code.
resource "azurerm_key_vault_secret" "supplier_x_api_key_secret" {
  name         = "ifs-supplier-x-api-key-secret"
  value        = "placeholder-value"
  key_vault_id = data.azurerm_key_vault.apimconf.id
  expiration_date = "2999-08-28T08:37:21Z"
  lifecycle {
    ignore_changes = [value, expiration_date]
  }
}
