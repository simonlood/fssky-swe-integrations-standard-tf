terraform {
  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "~> 4.7.0"
    }
    random = {
      source  = "hashicorp/random"
      version = "~> 3.6.3"
    }
    azuread = {
      source  = "hashicorp/azuread"
      version = "~> 3.0.2"
    }
    azapi = {
      source  = "azure/azapi"
      version = "~> 2.0.1"
    }
  }
  ## "Backend" is used to save the state to Azure Blob in order to avoid developing conflicts. 
  backend "azurerm" {
    use_azuread_auth = true # This flag makes TF use AD auth (RBAC) to access backend storage.
  }
}
#This is provider specific config block. Features {} is a REQUIRED property so it needs to be added here.
provider "azurerm" {
  features {
    key_vault {
      purge_soft_delete_on_destroy = true # Without this flag keyvault remains in soft deleted state and cannot be re-created by TF
    }
  }
}

provider "azapi" {
}

## "Data" is used to expose resource properties. 
data "azurerm_subscription" "current" {}
data "azurerm_client_config" "current" {}

## Shared App service plan for Logic App standard
data "azurerm_service_plan" "ase_plan" {
  resource_group_name = "fs-int-shared-rg-${var.ENVIRONMENT_TYPE}"
  name                = "fs-int-shared-plan-windows-${var.ENVIRONMENT_TYPE}"
}

## Shared Log Analytics 
data "azurerm_log_analytics_workspace" "log_analytics" {
  resource_group_name = "fs-int-shared-rg-${var.ENVIRONMENT_TYPE}"
  name                = "fs-int-shared-log-${var.ENVIRONMENT_TYPE}"
}

## Shared Service Bus Namespace
data "azurerm_servicebus_namespace" "shared_service_bus_namespace" {
  resource_group_name = "fs-int-shared-rg-${var.ENVIRONMENT_TYPE}"
  name = "fs-int-shared-sb-${var.ENVIRONMENT_TYPE}"
}

## Resource group for solution
data "azurerm_resource_group" "integration" {
  name     = "fs-int-swecommon-rg-${var.ENVIRONMENT_TYPE}"
}


module "resource_names" {
  source      = "../../cicd_components/terraform/module_resource_names"
  name_prefix = local.ENVIRONMENT_VARIABLES.NAME_PREFIX
  name_suffix = var.ENVIRONMENT_TYPE
}
output "resource_names" {
  value = module.resource_names.platform
}

module "integration_resources" {
  source              = "../../cicd_components/terraform/module_integration_resources"
  resource_names      = module.resource_names.platform
  resource_group_name = data.azurerm_resource_group.integration.name
  location            = data.azurerm_resource_group.integration.location
  function_apps       = local.function_apps
  logic_apps          = local.logic_apps
  key_vault           = azurerm_key_vault.keyvault.id
  application_insights = {
    workspace_id = data.azurerm_log_analytics_workspace.log_analytics.id
    scoped_service_name = "fs-app-ampls-la-int-swe-common-logs-${var.ENVIRONMENT_TYPE}"
  }
  storage_account_logs = {
    private_endpoint_subnet_id = data.azurerm_subnet.subnet_private_endpoints.id
    allow_public_endpoint = false
    account_replication_type = "ZRS"
  }
}
