resource "azurerm_storage_account" "storage_account_internal" {
  name                            = "stswecommon${var.ENVIRONMENT_TYPE}"
  resource_group_name             = data.azurerm_resource_group.integration.name
  location                        = data.azurerm_resource_group.integration.location
  account_kind                    = "StorageV2"
  allow_nested_items_to_be_public = false
  default_to_oauth_authentication  = true
  account_tier                    = "Standard"
  account_replication_type        = "ZRS"
  public_network_access_enabled    = false
  shared_access_key_enabled        = true
  cross_tenant_replication_enabled = false
  https_traffic_only_enabled       = true
  min_tls_version                  = "TLS1_2"
  large_file_share_enabled        = true

  network_rules {
    default_action = "Deny"
    bypass         = ["AzureServices"]
  }

  lifecycle {
    ignore_changes = [
      tags
    ]
  }
}