## Subnet for private endpoints
data "azurerm_virtual_network" "vnet_backend" {
  name                 = "fs-int-vnet-${var.ENVIRONMENT_TYPE}"
  resource_group_name  = data.azurerm_resource_group.vnet_rg.name
}

data "azurerm_resource_group" "vnet_rg" {
  name     = "fs-int-rg-vnet-${var.ENVIRONMENT_TYPE}"
}

data "azurerm_subnet" "subnet_private_endpoints" {
  resource_group_name = data.azurerm_resource_group.vnet_rg.name
  virtual_network_name = data.azurerm_virtual_network.vnet_backend.name
  name                = "fs-int-shared-snet-private-${var.ENVIRONMENT_TYPE}"
}