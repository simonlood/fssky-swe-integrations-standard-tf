resource "azurerm_key_vault_secret" "ifs_domainapikey_secret" {
  name         = "IFS-DomainApiKey-Secret"
  value        = ""
  key_vault_id = azurerm_key_vault.keyvault.id
  expiration_date = "2036-02-02T08:37:21Z"
  depends_on = [azurerm_key_vault.keyvault, azurerm_role_assignment.service_principal_keyvault_secrets_officer]

  lifecycle {
    ignore_changes = [value, expiration_date]
  }
}

resource "azurerm_key_vault_secret" "ifsbasicauth_secret" {
  name         = "IFSBasicAuth-Secret"
  value        = ""
  key_vault_id = azurerm_key_vault.keyvault.id
  expiration_date = "2036-02-02T08:37:21Z"
  depends_on = [azurerm_key_vault.keyvault, azurerm_role_assignment.service_principal_keyvault_secrets_officer]

  lifecycle {
    ignore_changes = [value, expiration_date]
  }
}

resource "azurerm_key_vault_secret" "symbrio_sftpusername_secret" {
  name         = "Symbrio-Sftpusername-Secret"
  value        = ""
  key_vault_id = azurerm_key_vault.keyvault.id
  expiration_date = "2036-02-02T08:37:21Z"
  depends_on = [azurerm_key_vault.keyvault, azurerm_role_assignment.service_principal_keyvault_secrets_officer]

  lifecycle {
    ignore_changes = [value, expiration_date]
  }
}

resource "azurerm_key_vault_secret" "symbrio_sftppassword_secret" {
  name         = "Symbrio-Sftppassword-Secret"
  value        = ""
  key_vault_id = azurerm_key_vault.keyvault.id
  expiration_date = "2036-02-02T08:37:21Z"
  depends_on = [azurerm_key_vault.keyvault, azurerm_role_assignment.service_principal_keyvault_secrets_officer]

  lifecycle {
    ignore_changes = [value, expiration_date]
  }
}

resource "azurerm_key_vault_secret" "symbrio_sftpurl_secret" {
  name         = "Symbrio-Sftpurl-Secret"
  value        = ""
  key_vault_id = azurerm_key_vault.keyvault.id
  expiration_date = "2036-02-02T08:37:21Z"
  depends_on = [azurerm_key_vault.keyvault, azurerm_role_assignment.service_principal_keyvault_secrets_officer]

  lifecycle {
    ignore_changes = [value, expiration_date]
  }
}

resource "azurerm_key_vault_secret" "ltseifs10mw01_filesystem_username_secret" {
  name         = "Ltseifs10mw01-Filesystem-Username-Secret"
  value        = ""
  key_vault_id = azurerm_key_vault.keyvault.id
  expiration_date = "2036-02-02T08:37:21Z"
  depends_on = [azurerm_key_vault.keyvault, azurerm_role_assignment.service_principal_keyvault_secrets_officer]

  lifecycle {
    ignore_changes = [value, expiration_date]
  }
}

resource "azurerm_key_vault_secret" "ltseifs10mw01_filesystem_password_secret" {
  name         = "Ltseifs10mw01-Filesystem-Password-Secret"
  value        = ""
  key_vault_id = azurerm_key_vault.keyvault.id
  expiration_date = "2036-02-02T08:37:21Z"
  depends_on = [azurerm_key_vault.keyvault, azurerm_role_assignment.service_principal_keyvault_secrets_officer]

  lifecycle {
    ignore_changes = [value, expiration_date]
  }
}