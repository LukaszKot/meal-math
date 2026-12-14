variable "resource_group_name" {
  description = "The app's resource group, created by platform's bootstrap. Set from the AZURE_RESOURCE_GROUP GitHub Actions variable."
  type        = string
}

variable "container_apps_environment_id" {
  description = "The shared Container Apps environment's resource ID, from platform's container_apps_environment_id output. Set from the CONTAINER_APPS_ENVIRONMENT_ID GitHub Actions secret."
  type        = string
}

variable "sql_server_fqdn" {
  description = "The shared SQL server's FQDN, from platform's sql_server_fqdn output. Set from the SQL_SERVER_FQDN GitHub Actions secret."
  type        = string
  sensitive   = true

  validation {
    condition     = length(var.sql_server_fqdn) > 0
    error_message = "sql_server_fqdn is empty. Set the SQL_SERVER_FQDN GitHub Actions secret."
  }
}

variable "sql_database_name" {
  description = "Meal Math's database on the shared server, from platform's meal_math_database_name output. Set from the SQL_DATABASE_NAME GitHub Actions variable."
  type        = string
}

variable "key_vault_secrets_officer_object_id" {
  description = "Object ID of the user who sets Key Vault secret values by hand. Set from the KEY_VAULT_SECRETS_OFFICER_OBJECT_ID GitHub Actions secret."
  type        = string
  sensitive   = true

  validation {
    condition     = length(var.key_vault_secrets_officer_object_id) > 0
    error_message = "key_vault_secrets_officer_object_id is empty. Set the KEY_VAULT_SECRETS_OFFICER_OBJECT_ID GitHub Actions secret."
  }
}
