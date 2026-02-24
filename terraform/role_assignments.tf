# Service connection / principal used by Terraform & deployment pipeline
resource "azurerm_role_assignment" "service_principal_keyvault_secrets_officer" {
  scope                = azurerm_key_vault.keyvault.id
  role_definition_name = "Key Vault Secrets Officer"
  principal_id         = data.azurerm_client_config.current.object_id
}

resource "azurerm_role_assignment" "service_principal_storage_blob_data_contributor" {
  scope                = module.integration_resources.outputs.storage_account_logs.id
  role_definition_name = "Storage Blob Data Contributor"
  principal_id         = data.azurerm_client_config.current.object_id
}

resource "azurerm_role_assignment" "service_principal_storage_blob_data_contributor_internal" {
  scope                = azurerm_storage_account.storage_account_internal.id
  role_definition_name = "Storage Blob Data Contributor"
  principal_id         = data.azurerm_client_config.current.object_id
}

##web api app storage data reader
resource "azurerm_role_assignment" "webapiapp_ifs_article_storage_blob_data_reader" {
  scope                = module.integration_resources.outputs.storage_account_logs.id
  role_definition_name = "Storage Blob Data Reader"
  principal_id         = azurerm_windows_web_app.fs_int_ifs_api_article.identity.0.principal_id
  depends_on           = [azurerm_windows_web_app.fs_int_ifs_api_article]
}

resource "azurerm_role_assignment" "webapiapp_ifs_file_storage_blob_data_reader" {
  scope                = module.integration_resources.outputs.storage_account_logs.id
  role_definition_name = "Storage Blob Data Reader"
  principal_id         = azurerm_windows_web_app.fs_int_ifs_api_file.identity.0.principal_id
  depends_on           = [azurerm_windows_web_app.fs_int_ifs_api_file]
}

resource "azurerm_role_assignment" "webapiapp_ifs_service_storage_blob_data_reader" {
  scope                = module.integration_resources.outputs.storage_account_logs.id
  role_definition_name = "Storage Blob Data Reader"
  principal_id         = azurerm_windows_web_app.fs_int_ifs_api_service.identity.0.principal_id
  depends_on           = [azurerm_windows_web_app.fs_int_ifs_api_service]
}

resource "azurerm_role_assignment" "webapiapp_ifs_person_storage_blob_data_reader" {
  scope                = module.integration_resources.outputs.storage_account_logs.id
  role_definition_name = "Storage Blob Data Reader"
  principal_id         = azurerm_windows_web_app.fs_int_ifs_api_person.identity.0.principal_id
  depends_on           = [azurerm_windows_web_app.fs_int_ifs_api_person]
}

resource "azurerm_role_assignment" "webapiapp_ifs_supplier_storage_blob_data_reader" {
  scope                = module.integration_resources.outputs.storage_account_logs.id
  role_definition_name = "Storage Blob Data Reader"
  principal_id         = azurerm_windows_web_app.fs_int_ifs_api_supplier.identity.0.principal_id
  depends_on           = [azurerm_windows_web_app.fs_int_ifs_api_supplier]
}

resource "azurerm_role_assignment" "webapiapp_ifs_techapp_storage_blob_data_reader" {
  scope                = module.integration_resources.outputs.storage_account_logs.id
  role_definition_name = "Storage Blob Data Reader"
  principal_id         = azurerm_windows_web_app.fs_int_ifs_api_techapp.identity.0.principal_id
  depends_on           = [azurerm_windows_web_app.fs_int_ifs_api_techapp]
}

##web api app Key vault secrets user
resource "azurerm_role_assignment" "webapiapp_ifs_article_key_vault_secrets_user" {
  scope                = azurerm_key_vault.keyvault.id
  role_definition_name = "Key Vault Secrets User"
  principal_id         = azurerm_windows_web_app.fs_int_ifs_api_article.identity.0.principal_id
  depends_on           = [azurerm_windows_web_app.fs_int_ifs_api_article]
}

resource "azurerm_role_assignment" "webapiapp_ifs_file_key_vault_secrets_user" {
  scope                = azurerm_key_vault.keyvault.id
  role_definition_name = "Key Vault Secrets User"
  principal_id         = azurerm_windows_web_app.fs_int_ifs_api_file.identity.0.principal_id
  depends_on           = [azurerm_windows_web_app.fs_int_ifs_api_file]
}

resource "azurerm_role_assignment" "webapiapp_ifs_service_key_vault_secrets_user" {
  scope                = azurerm_key_vault.keyvault.id
  role_definition_name = "Key Vault Secrets User"
  principal_id         = azurerm_windows_web_app.fs_int_ifs_api_service.identity.0.principal_id
  depends_on           = [azurerm_windows_web_app.fs_int_ifs_api_service]
}

resource "azurerm_role_assignment" "webapiapp_ifs_person_key_vault_secrets_user" {
  scope                = azurerm_key_vault.keyvault.id
  role_definition_name = "Key Vault Secrets User"
  principal_id         = azurerm_windows_web_app.fs_int_ifs_api_person.identity.0.principal_id
  depends_on           = [azurerm_windows_web_app.fs_int_ifs_api_person]
}

resource "azurerm_role_assignment" "webapiapp_ifs_supplier_key_vault_secrets_user" {
  scope                = azurerm_key_vault.keyvault.id
  role_definition_name = "Key Vault Secrets User"
  principal_id         = azurerm_windows_web_app.fs_int_ifs_api_supplier.identity.0.principal_id
  depends_on           = [azurerm_windows_web_app.fs_int_ifs_api_supplier]
}

resource "azurerm_role_assignment" "webapiapp_ifs_techapp_key_vault_secrets_user" {
  scope                = azurerm_key_vault.keyvault.id
  role_definition_name = "Key Vault Secrets User"
  principal_id         = azurerm_windows_web_app.fs_int_ifs_api_techapp.identity.0.principal_id
  depends_on           = [azurerm_windows_web_app.fs_int_ifs_api_techapp]
}

# Service connection / principal used by Logic App
resource "azurerm_role_assignment" "service_principal_servicebus_data_sender" {
  scope                = data.azurerm_servicebus_namespace.shared_service_bus_namespace.id
  role_definition_name = "Azure Service Bus Data Sender"
  principal_id         = module.integration_resources.outputs.logic_app_standard[module.resource_names.platform.logic_app].identity.0.principal_id
}

# Service connection / principal used by Logic App
resource "azurerm_role_assignment" "service_principal_servicebus_data_receiver" {
  scope                = data.azurerm_servicebus_namespace.shared_service_bus_namespace.id
  role_definition_name = "Azure Service Bus Data Receiver"
  principal_id         = module.integration_resources.outputs.logic_app_standard[module.resource_names.platform.logic_app].identity.0.principal_id
}

##storage roles for logic app
resource "azurerm_role_assignment" "la_storage_table_contributor" {
  scope                = azurerm_storage_account.storage_account_internal.id
  role_definition_name = "Storage Table Data Contributor"
  principal_id         = module.integration_resources.outputs.logic_app_standard[module.resource_names.platform.logic_app].identity.0.principal_id
}

resource "azurerm_role_assignment" "la_storage_blob_contributor" {
  scope                = azurerm_storage_account.storage_account_internal.id
  role_definition_name = "Storage Blob Data Contributor"
  principal_id         = module.integration_resources.outputs.logic_app_standard[module.resource_names.platform.logic_app].identity.0.principal_id
}

resource "azurerm_role_assignment" "la_storage_share_contributor" {
  scope                = azurerm_storage_account.storage_account_internal.id
  role_definition_name = "Storage File Data SMB Share Contributor"
  principal_id         = module.integration_resources.outputs.logic_app_standard[module.resource_names.platform.logic_app].identity.0.principal_id
}

##storage roles for function app
resource "azurerm_role_assignment" "func_storage_table_contributor" {
  scope                = azurerm_storage_account.storage_account_internal.id
  role_definition_name = "Storage Table Data Contributor"
  principal_id         = module.integration_resources.outputs.function_app_windows[module.resource_names.platform.function_app_dotnet].identity.0.principal_id
}
