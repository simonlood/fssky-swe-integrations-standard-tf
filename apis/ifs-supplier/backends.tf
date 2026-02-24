resource "azurerm_api_management_backend" "webapiapp_ifs_supplier_backend" {
  api_management_name = data.azurerm_api_management.apim.name
  name                = "webapiapp-ifs-supplier-backend"
  protocol            = "http"
  resource_group_name = data.azurerm_resource_group.rg_apim.name
  url                 = "https://fs-int-ifs-api-supplier-${var.ENVIRONMENT_TYPE}.fs-int-shared-ase-${var.ENVIRONMENT_TYPE}.appserviceenvironment.net/"
  description         = "fs-int-ifs-api-supplier-${var.ENVIRONMENT_TYPE}"
 
}