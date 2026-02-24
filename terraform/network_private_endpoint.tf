resource "azurerm_private_endpoint" "storage_account_internal_blob" {
  name                = "fs-int-common-pe-st-internal-blob-${var.ENVIRONMENT_TYPE}"
  location            = data.azurerm_resource_group.integration.location
  resource_group_name = data.azurerm_resource_group.integration.name
  subnet_id           = data.azurerm_subnet.subnet_private_endpoints.id

  private_service_connection {
    name                           = "fs-int-common-pe-st-internal-blob-${var.ENVIRONMENT_TYPE}"
    private_connection_resource_id = azurerm_storage_account.storage_account_internal.id
    subresource_names              = ["blob"]
    is_manual_connection           = false
  }

  lifecycle {
    ignore_changes = [
      private_dns_zone_group,
      tags
    ]
  }
}

resource "azurerm_private_endpoint" "storage_account_internal_file" {
  name                = "fs-int-common-pe-st-internal-file-${var.ENVIRONMENT_TYPE}"
  location            = data.azurerm_resource_group.integration.location
  resource_group_name = data.azurerm_resource_group.integration.name
  subnet_id           = data.azurerm_subnet.subnet_private_endpoints.id

  private_service_connection {
    name                           = "fs-int-common-pe-st-internal-file-${var.ENVIRONMENT_TYPE}"
    private_connection_resource_id = azurerm_storage_account.storage_account_internal.id
    subresource_names              = ["file"]
    is_manual_connection           = false
  }

  lifecycle {
    ignore_changes = [
      private_dns_zone_group,
      tags
    ]
  }
}

resource "azurerm_private_endpoint" "storage_account_internal_table" {
  name                = "fs-int-common-pe-st-internal-table-${var.ENVIRONMENT_TYPE}"
  location            = data.azurerm_resource_group.integration.location
  resource_group_name = data.azurerm_resource_group.integration.name
  subnet_id           = data.azurerm_subnet.subnet_private_endpoints.id

  private_service_connection {
    name                           = "fs-int-common-pe-st-internal-table-${var.ENVIRONMENT_TYPE}"
    private_connection_resource_id = azurerm_storage_account.storage_account_internal.id
    subresource_names              = ["table"]
    is_manual_connection           = false
  }

  lifecycle {
    ignore_changes = [
      private_dns_zone_group,
      tags
    ]
  }
}

resource "azurerm_private_endpoint" "storage_account_internal_queue" {
  name                = "fs-int-common-pe-st-internal-queue-${var.ENVIRONMENT_TYPE}"
  location            = data.azurerm_resource_group.integration.location
  resource_group_name = data.azurerm_resource_group.integration.name
  subnet_id           = data.azurerm_subnet.subnet_private_endpoints.id

  private_service_connection {
    name                           = "fs-int-common-pe-st-internal-queue-${var.ENVIRONMENT_TYPE}"
    private_connection_resource_id = azurerm_storage_account.storage_account_internal.id
    subresource_names              = ["queue"]
    is_manual_connection           = false
  }

  lifecycle {
    ignore_changes = [
      private_dns_zone_group,
      tags
    ]
  }
}