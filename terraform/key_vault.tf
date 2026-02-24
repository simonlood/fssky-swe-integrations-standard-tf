resource "azurerm_key_vault" "keyvault" {
  name                            = module.resource_names.platform.key_vault
  resource_group_name             = data.azurerm_resource_group.integration.name
  location                        = data.azurerm_resource_group.integration.location
  tenant_id                       = data.azurerm_subscription.current.tenant_id
  enabled_for_template_deployment = true
  sku_name                        = "standard"
  enable_rbac_authorization       = true
  public_network_access_enabled = false

  network_acls {
    default_action             = "Deny"
    bypass                     = "AzureServices" # or "None" depending on your needs
  }

  lifecycle {
    ignore_changes = [
        tags,
        purge_protection_enabled
    ]
  }
}

resource "azurerm_private_endpoint" "keyvault" {
  name                             = "${local.ENVIRONMENT_VARIABLES.NAME_PREFIX}-kv-pe-${var.ENVIRONMENT_TYPE}"
  resource_group_name              = data.azurerm_resource_group.integration.name
  location                         = data.azurerm_resource_group.integration.location
  subnet_id                        = data.azurerm_subnet.subnet_private_endpoints.id
  private_service_connection {
    name                           = azurerm_key_vault.keyvault.name
    is_manual_connection           = false
    private_connection_resource_id = azurerm_key_vault.keyvault.id
    subresource_names              = ["vault"]
  }
  lifecycle {
    ignore_changes = [
      tags,
      private_dns_zone_group
    ]
  }
}
