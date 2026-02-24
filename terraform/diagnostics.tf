resource "azurerm_monitor_diagnostic_setting" "logic_app_diagnostics" {
  name               = "tf_general_diagnostics_settings"
  target_resource_id = module.integration_resources.outputs.logic_app_standard[module.resource_names.platform.logic_app].id
  log_analytics_workspace_id = data.azurerm_log_analytics_workspace.log_analytics.id

  enabled_log {
    category = "WorkflowRuntime"
  }

  metric {
    category = "AllMetrics"
    enabled  = true
  }
}