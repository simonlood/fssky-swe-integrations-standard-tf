data "azurerm_api_management_product" "internal_product" {
  product_id          = "internal"
  resource_group_name = data.azurerm_resource_group.rg_apim.name
  api_management_name = data.azurerm_api_management.apim.name

}

resource "azurerm_api_management_product_api" "internal_product_assignment" {
  api_name            = azurerm_api_management_api.supplier_api.name
  product_id          = data.azurerm_api_management_product.internal_product.product_id
  resource_group_name = data.azurerm_resource_group.rg_apim.name
  api_management_name = data.azurerm_api_management.apim.name
}