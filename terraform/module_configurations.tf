locals {
  # Additional app settings for function app and logic app in integration resources module can be applied here

function_apps = [
  {
    function_app_name = module.resource_names.platform.function_app_dotnet
    app_service_id                  = data.azurerm_service_plan.ase_plan.id  
    https_only                      = true      
    public_network_access_enabled   = true
    vnet_image_pull_enabled         = true
    os_type                         = "windows"

    site_config = {
      always_on                     = true
      vnet_route_all_enabled        = true
      application_stack = {
        dotnet_version              = "v8.0"
        use_dotnet_isolated_runtime = true
      }               
    }

    ip_restriction = [
    {
      virtual_network_subnet_id = data.azurerm_subnet.subnet_private_endpoints.id
      name                      = "Allow-iPaaS-Subnet"
      action                    = "Allow"
      priority                  = 100
    }
  ]

    app_settings = {
      "ENVIRONMENT_TYPE"         = "${var.ENVIRONMENT_TYPE}"
      "FUNCTIONS_WORKER_RUNTIME" = "dotnet-isolated"
      "WEBSITE_CONTENTOVERVNET"   = "1"
    }
  },

]

  logic_apps = [
    {
      logic_app_name = module.resource_names.platform.logic_app
      app_service_id                = data.azurerm_service_plan.ase_plan.id
      https_only                    = true
      identity = {
        type = "SystemAssigned"
      }
      
      site_config = {
        public_network_access_enabled   = true
        always_on                       = true
        vnet_route_all_enabled          = true
      }


      app_settings = {
        "ENVIRONMENT_TYPE" = "${var.ENVIRONMENT_TYPE}"
        "WEBSITE_CONTENTOVERVNET"   = "1"
        "IFSAPIKeySecret" = "@Microsoft.KeyVault(SecretUri=${azurerm_key_vault_secret.ifs_domainapikey_secret.versionless_id})"
        "SymbrioSftpUsernameSecret" = "@Microsoft.KeyVault(SecretUri=${azurerm_key_vault_secret.symbrio_sftpusername_secret.versionless_id})"
        "SymbrioSftpPasswordSecret" = "@Microsoft.KeyVault(SecretUri=${azurerm_key_vault_secret.symbrio_sftppassword_secret.versionless_id})"
        "SymbrioSftpUrlSecret" = "@Microsoft.KeyVault(SecretUri=${azurerm_key_vault_secret.symbrio_sftpurl_secret.versionless_id})"
        "Ltseifs10mw01FileSystemUsername" = "@Microsoft.KeyVault(SecretUri=${azurerm_key_vault_secret.ltseifs10mw01_filesystem_username_secret.versionless_id})"
        "Ltseifs10mw01FileSystemPassword" = "@Microsoft.KeyVault(SecretUri=${azurerm_key_vault_secret.ltseifs10mw01_filesystem_password_secret.versionless_id})"
        "IFSBasicAuthKeySecret" = "@Microsoft.KeyVault(SecretUri=${azurerm_key_vault_secret.ifsbasicauth_secret.versionless_id})"
      }
    }
  ]
}
