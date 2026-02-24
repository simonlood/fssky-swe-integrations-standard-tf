#Storage container for web api app deployments

resource "azurerm_storage_container" "webapipackages" {
  name                 = "webapipackages"
  storage_account_name = module.integration_resources.outputs.storage_account_logs.name
  container_access_type = "private"
}

#containers in internal storage account
resource "azurerm_storage_container" "container_technician-app" {
  name                 = "technician-app"
  storage_account_name = azurerm_storage_account.storage_account_internal.name
  container_access_type = "private"
}

resource "azurerm_storage_container" "container_symbriobatchproject" {
  name                 = "symbriobatchproject"
  storage_account_name = azurerm_storage_account.storage_account_internal.name
  container_access_type = "private"
}

resource "azurerm_storage_container" "container_symbriobatchprojectarchive" {
  name                 = "symbriobatchprojectarchive"
  storage_account_name = azurerm_storage_account.storage_account_internal.name
  container_access_type = "private"
}

resource "azurerm_storage_container" "container_symbriobatchprojecterror" {
  name                 = "symbriobatchprojecterror"
  storage_account_name = azurerm_storage_account.storage_account_internal.name
  container_access_type = "private"
}

resource "azurerm_storage_container" "container_powerflow" {
  name                 = "powerflow"
  storage_account_name = azurerm_storage_account.storage_account_internal.name
  container_access_type = "private"
}