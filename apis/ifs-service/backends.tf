resource "azurerm_api_management_backend" "webapiapp_ifs_service_backend" {
  api_management_name = data.azurerm_api_management.apim.name
  name                = "webapiapp-ifs-service-backend"
  protocol            = "http"
  resource_group_name = data.azurerm_resource_group.rg_apim.name
  url                 = "https://fs-int-ifs-api-service-${var.ENVIRONMENT_TYPE}.fs-int-shared-ase-${var.ENVIRONMENT_TYPE}.appserviceenvironment.net/"
  description         = "fs-int-ifs-api-service-${var.ENVIRONMENT_TYPE}"
 
}