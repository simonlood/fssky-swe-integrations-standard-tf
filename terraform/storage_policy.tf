resource "azurerm_storage_management_policy" "storage_account_internal_delete_policy" {
  storage_account_id = azurerm_storage_account.storage_account_internal.id

  rule {
    name    = "deleteolderthan"
    enabled = true
    filters {
      blob_types = [
        "blockBlob",
      ]
    }
    actions {
      base_blob {
        delete_after_days_since_modification_greater_than = local.ENVIRONMENT_VARIABLES.storage_policy_internal_blob_delete_older_than_d
      }
      snapshot {
        delete_after_days_since_creation_greater_than = local.ENVIRONMENT_VARIABLES.storage_policy_internal_blob_delete_older_than_d
      }
      version {
        delete_after_days_since_creation = local.ENVIRONMENT_VARIABLES.storage_policy_internal_blob_delete_older_than_d
      }
    }
  }
}