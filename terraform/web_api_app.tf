resource "azurerm_windows_web_app" "fs_int_ifs_api_article" {
  name                = "fs-int-ifs-api-article-${var.ENVIRONMENT_TYPE}"
  resource_group_name = data.azurerm_resource_group.integration.name
  location            = data.azurerm_resource_group.integration.location
  service_plan_id     = data.azurerm_service_plan.ase_plan.id
  public_network_access_enabled = true

  site_config {
    always_on = true
    application_stack {
      current_stack  = "dotnet"
      dotnet_version = "v8.0"
    }
  }
  identity {
    type = "SystemAssigned"
  }

  app_settings = {
    "APPLICATIONINSIGHTS_CONNECTION_STRING" =  module.integration_resources.outputs.application_insights.connection_string
    "ASPNETCORE_ENVIRONMENT"   = "Production"
    "WEBSITE_RUN_FROM_PACKAGE" = "https://${module.integration_resources.outputs.storage_account_logs.name}.blob.core.windows.net/webapipackages/latest/IFS.Article.WebApi.zip"
    "Settings__DomainApiKey"  = "@Microsoft.KeyVault(SecretUri=${azurerm_key_vault_secret.ifs_domainapikey_secret.versionless_id})"
    "Settings__IfsBasicAuth"  = "@Microsoft.KeyVault(SecretUri=${azurerm_key_vault_secret.ifsbasicauth_secret.versionless_id})"
    "Settings__IfsUri"  = local.ENVIRONMENT_VARIABLES.IFS_URI
    "Settings__IsImpersonated"  = false
  }
}

resource "azurerm_windows_web_app" "fs_int_ifs_api_file" {
  name                = "fs-int-ifs-api-file-${var.ENVIRONMENT_TYPE}"
  resource_group_name = data.azurerm_resource_group.integration.name
  location            = data.azurerm_resource_group.integration.location
  service_plan_id     = data.azurerm_service_plan.ase_plan.id
  public_network_access_enabled = true

  site_config {
    always_on = true
    application_stack {
      current_stack  = "dotnet"
      dotnet_version = "v8.0"
    }
  }
  identity {
    type = "SystemAssigned"
  }

  app_settings = {
    "APPLICATIONINSIGHTS_CONNECTION_STRING" =  module.integration_resources.outputs.application_insights.connection_string
    "ASPNETCORE_ENVIRONMENT"   = "Production"
    "WEBSITE_RUN_FROM_PACKAGE" = "https://${module.integration_resources.outputs.storage_account_logs.name}.blob.core.windows.net/webapipackages/latest/IFS.File.WebApi.zip"
    "Settings__DomainApiKey"  = "@Microsoft.KeyVault(SecretUri=${azurerm_key_vault_secret.ifs_domainapikey_secret.versionless_id})"
    "Settings__IfsBasicAuth"  = "@Microsoft.KeyVault(SecretUri=${azurerm_key_vault_secret.ifsbasicauth_secret.versionless_id})"
    "Settings__IfsUri"  = local.ENVIRONMENT_VARIABLES.IFS_URI
    "Settings__IsImpersonated"  = false
  }
}

resource "azurerm_windows_web_app" "fs_int_ifs_api_service" {
  name                = "fs-int-ifs-api-service-${var.ENVIRONMENT_TYPE}"
  resource_group_name = data.azurerm_resource_group.integration.name
  location            = data.azurerm_resource_group.integration.location
  service_plan_id     = data.azurerm_service_plan.ase_plan.id
  public_network_access_enabled = true

  site_config {
    always_on = true
    application_stack {
      current_stack  = "dotnet"
      dotnet_version = "v8.0"
    }
  }
  identity {
    type = "SystemAssigned"
  }

  app_settings = {
    "APPLICATIONINSIGHTS_CONNECTION_STRING" =  module.integration_resources.outputs.application_insights.connection_string
    "ASPNETCORE_ENVIRONMENT"   = "Production"
    "WEBSITE_RUN_FROM_PACKAGE" = "https://${module.integration_resources.outputs.storage_account_logs.name}.blob.core.windows.net/webapipackages/latest/IFS.Service.WebApi.zip"
    "Settings__DomainApiKey"  = "@Microsoft.KeyVault(SecretUri=${azurerm_key_vault_secret.ifs_domainapikey_secret.versionless_id})"
    "Settings__IfsBasicAuth"  = "@Microsoft.KeyVault(SecretUri=${azurerm_key_vault_secret.ifsbasicauth_secret.versionless_id})"
    "Settings__IfsUri"  = local.ENVIRONMENT_VARIABLES.IFS_URI
    "Settings__IsImpersonated"  = false
    "Settings__AppInsightConnectionString" = module.integration_resources.outputs.application_insights.connection_string
  }
}

resource "azurerm_windows_web_app" "fs_int_ifs_api_person" {
  name                = "fs-int-ifs-api-person-${var.ENVIRONMENT_TYPE}"
  resource_group_name = data.azurerm_resource_group.integration.name
  location            = data.azurerm_resource_group.integration.location
  service_plan_id     = data.azurerm_service_plan.ase_plan.id
  public_network_access_enabled = true

  site_config {
    always_on = true
    application_stack {
      current_stack  = "dotnet"
      dotnet_version = "v8.0"
    }
  }
  identity {
    type = "SystemAssigned"
  }

  app_settings = {
    "APPLICATIONINSIGHTS_CONNECTION_STRING" =  module.integration_resources.outputs.application_insights.connection_string
    "ASPNETCORE_ENVIRONMENT"   = "Production"
    "WEBSITE_RUN_FROM_PACKAGE" = "https://${module.integration_resources.outputs.storage_account_logs.name}.blob.core.windows.net/webapipackages/latest/IFS.Person.WebApi.zip"
    "Settings__DomainApiKey"  = "@Microsoft.KeyVault(SecretUri=${azurerm_key_vault_secret.ifs_domainapikey_secret.versionless_id})"
    "Settings__IfsBasicAuth"  = "@Microsoft.KeyVault(SecretUri=${azurerm_key_vault_secret.ifsbasicauth_secret.versionless_id})"
    "Settings__IfsUri"  = local.ENVIRONMENT_VARIABLES.IFS_URI
    "Settings__IsImpersonated"  = false
  }
}

resource "azurerm_windows_web_app" "fs_int_ifs_api_supplier" {
  name                = "fs-int-ifs-api-supplier-${var.ENVIRONMENT_TYPE}"
  resource_group_name = data.azurerm_resource_group.integration.name
  location            = data.azurerm_resource_group.integration.location
  service_plan_id     = data.azurerm_service_plan.ase_plan.id
  public_network_access_enabled = true

  site_config {
    always_on = true
    application_stack {
      current_stack  = "dotnet"
      dotnet_version = "v8.0"
    }
  }
  identity {
    type = "SystemAssigned"
  }

  app_settings = {
    "APPLICATIONINSIGHTS_CONNECTION_STRING" =  module.integration_resources.outputs.application_insights.connection_string
    "ASPNETCORE_ENVIRONMENT"   = "Production"
    "WEBSITE_RUN_FROM_PACKAGE" = "https://${module.integration_resources.outputs.storage_account_logs.name}.blob.core.windows.net/webapipackages/latest/IFS.Supplier.WebApi.zip"
    "Settings__DomainApiKey"  = "@Microsoft.KeyVault(SecretUri=${azurerm_key_vault_secret.ifs_domainapikey_secret.versionless_id})"
    "Settings__IfsBasicAuth"  = "@Microsoft.KeyVault(SecretUri=${azurerm_key_vault_secret.ifsbasicauth_secret.versionless_id})"
    "Settings__IfsUri"  = local.ENVIRONMENT_VARIABLES.IFS_URI
    "Settings__IsImpersonated"  = false
  }
}

resource "azurerm_windows_web_app" "fs_int_ifs_api_techapp" {
  name                = "fs-int-ifs-api-techapp-${var.ENVIRONMENT_TYPE}"
  resource_group_name = data.azurerm_resource_group.integration.name
  location            = data.azurerm_resource_group.integration.location
  service_plan_id     = data.azurerm_service_plan.ase_plan.id
  public_network_access_enabled = true

  site_config {
    always_on = true
    application_stack {
      current_stack  = "dotnet"
      dotnet_version = "v8.0"
    }
  }
  identity {
    type = "SystemAssigned"
  }

  app_settings = {
    "APPLICATIONINSIGHTS_CONNECTION_STRING" =  module.integration_resources.outputs.application_insights.connection_string
    "ASPNETCORE_ENVIRONMENT"   = "Production"
    "WEBSITE_RUN_FROM_PACKAGE" = "https://${module.integration_resources.outputs.storage_account_logs.name}.blob.core.windows.net/webapipackages/latest/TechApp.WebApi.zip"
    "Settings__DomainApiKey"  = "@Microsoft.KeyVault(SecretUri=${azurerm_key_vault_secret.ifs_domainapikey_secret.versionless_id})"
    "Settings__IfsBasicAuth"  = "@Microsoft.KeyVault(SecretUri=${azurerm_key_vault_secret.ifsbasicauth_secret.versionless_id})"
    "Settings__IfsUri"  = local.ENVIRONMENT_VARIABLES.IFS_URI
    "Settings__IsImpersonated"  = false
    "Settings__AppInsightConnectionString" = module.integration_resources.outputs.application_insights.connection_string
  }
}