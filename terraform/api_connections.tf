resource "azurerm_resource_group_template_deployment" "fs-apiconnection-file-ifsinvoice" {
  name                = "fs-apiconnection-file-ifsinvoice"
  resource_group_name = data.azurerm_resource_group.integration.name
  deployment_mode     = "Incremental"
  template_content    = templatefile("../../cicd_components/templates/managed_api_connections/fileshare_with_datagw.json", {})
  parameters_content = jsonencode({
    "connectionName" = {
      value = "fs-apiconnection-file-ifsinvoice"
    },
    "resourceLocation" = {
      value = data.azurerm_resource_group.integration.location
    },
    "connectionGateways_externalid" = {
      value = "${var.ENVIRONMENT_TYPE}" == "prod" ? "/subscriptions/6a873589-91c7-483e-93dd-bb85bc85e608/resourceGroups/fs-int-shared-azgw-rg-prod/providers/Microsoft.Web/connectionGateways/fs-int-shared-azgw-${var.ENVIRONMENT_TYPE}" : "${var.ENVIRONMENT_TYPE}" == "test" ? "/subscriptions/63aaaedc-678c-4fcf-b8c6-a9e7e38a6d42/resourceGroups/fs-int-shared-azgw-rg-test/providers/Microsoft.Web/connectionGateways/fs-int-shared-azgw-${var.ENVIRONMENT_TYPE}" : "/subscriptions/63aaaedc-678c-4fcf-b8c6-a9e7e38a6d42/resourceGroups/fs-int-shared-azgw-rg-test/providers/Microsoft.Web/connectionGateways/fs-int-shared-azgw-test"
      
    },
    "connectionGateways_name" = {
      value = "${var.ENVIRONMENT_TYPE}" == "prod" ? "fs-int-shared-azgw-${var.ENVIRONMENT_TYPE}" : "${var.ENVIRONMENT_TYPE}" == "test" ? "fs-int-shared-azgw-${var.ENVIRONMENT_TYPE}" : "fs-int-shared-azgw-test" 
    },
    "rootfolder": {
      value = "${var.ENVIRONMENT_TYPE}" == "prod" ? "\\\\10.16.8.101\\Symbrio\\" : "${var.ENVIRONMENT_TYPE}" == "test" ? "\\\\10.16.8.102\\Symbrio\\" : "\\\\10.16.8.102\\Symbrio\\" 
    },
    "subscriptionId" = {
      value = data.azurerm_subscription.current.subscription_id
    },
    "tenantId" = {
      value = data.azurerm_subscription.current.tenant_id
    },
    "password" = {
      value = "${azurerm_key_vault_secret.ltseifs10mw01_filesystem_password_secret.value}"
    },
    "username" = {
      value = "${azurerm_key_vault_secret.ltseifs10mw01_filesystem_username_secret.value}"
    },
    "servicePrincipalObjects" = { value = [
      { "ObjectId" : module.integration_resources.outputs.logic_app_standard[module.resource_names.platform.logic_app].identity.0.principal_id, "IdentityName" : module.integration_resources.outputs.logic_app_standard[module.resource_names.platform.logic_app].name }
      ]
    }
  })
  lifecycle {
    ignore_changes = [parameters_content, template_content]
  }
}