terraform {
  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "~> 4"
    }
    random = {
      source  = "hashicorp/random"
      version = "~> 3.3.2"
    }
    azuread = {
      source  = "hashicorp/azuread"
      version = "~> 3"
    }
  }
  ## "Backend" is used to save the state to Azure Blob in order to avoid developing conflicts. 
  backend "azurerm" {
    use_azuread_auth = true # This flag makes TF use AD auth (RBAC) to access backend storage.
  }
}
#This is provider specific config block. Features {} is a REQUIRED property so it needs to be added here.
provider "azurerm" {
  resource_provider_registrations = "none"
  features {
    key_vault {
      purge_soft_delete_on_destroy = true # Without this flag keyvault remains in soft deleted state and cannot be re-created by TF
    }
  }
}
## "Data" is used to expose resource properties. 
data "azurerm_subscription" "current" {}
data "azurerm_client_config" "current" {}

#Declare the existing APIM Service
data "azurerm_resource_group" "rg_apim" {
  name = "fs-apim-rg-apim-${var.ENVIRONMENT_TYPE}"
}

data "azurerm_api_management" "apim" {
  name                = "fs-apim-apim-${var.ENVIRONMENT_TYPE}"
  resource_group_name = data.azurerm_resource_group.rg_apim.name
}