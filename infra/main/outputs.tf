output "resource_group_location" {
  value = data.azurerm_resource_group.app.location
}

output "api_fqdn" {
  description = "The API's public ingress FQDN."
  value       = azurerm_container_app.api.ingress[0].fqdn
}

output "web_default_hostname" {
  description = "The web app's default hostname on Static Web Apps."
  value       = azurerm_static_web_app.web.default_host_name
}

output "web_client_id" {
  value     = azuread_application.web.client_id
  sensitive = true
}

output "ios_client_id" {
  value     = azuread_application.ios.client_id
  sensitive = true
}

output "api_scope" {
  value     = "${azuread_application_identifier_uri.api.identifier_uri}/access_as_user"
  sensitive = true
}

output "key_vault_name" {
  value = azurerm_key_vault.main.name
}

output "key_vault_uri" {
  value = azurerm_key_vault.main.vault_uri
}

output "key_vault_secret_names" {
  description = "Names of the secrets whose values are set by hand. See infra/README.md."
  value       = local.key_vault_secret_names
}

output "data_protection_blob_uri" {
  value = "${azurerm_storage_container.data_protection.url}/keys.xml"
}

# Identifiers, so sensitive: apply logs are public. PA-281 reads the client
# IDs to create the database users; see infra/README.md.
output "api_identity_client_id" {
  value     = azurerm_user_assigned_identity.api.client_id
  sensitive = true
}

output "api_identity_principal_id" {
  value     = azurerm_user_assigned_identity.api.principal_id
  sensitive = true
}

output "jobs_identity_client_id" {
  value     = azurerm_user_assigned_identity.jobs.client_id
  sensitive = true
}

output "jobs_identity_principal_id" {
  value     = azurerm_user_assigned_identity.jobs.principal_id
  sensitive = true
}

output "migrations_identity_client_id" {
  value     = azurerm_user_assigned_identity.migrations.client_id
  sensitive = true
}

output "migrations_identity_principal_id" {
  value     = azurerm_user_assigned_identity.migrations.principal_id
  sensitive = true
}
