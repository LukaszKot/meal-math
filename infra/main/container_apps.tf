# The API container app and the scheduled jobs, in platform's shared
# Container Apps environment (ADR-0001, platform ADR-0004). Images come from
# public GHCR packages, so there's no registry block.
#
# Terraform only sets the first image. CI rolls out each new sha- tag
# (.github/workflows/ci.yml, deploy job), so the image is ignored here.

locals {
  # Apps and jobs must be in the environment's region (West Europe).
  container_apps_location = "westeurope"

  sql_connection_string = "Server=tcp:${var.sql_server_fqdn},1433;Database=${var.sql_database_name};Authentication=Active Directory Managed Identity;Encrypt=True"
}

resource "azurerm_user_assigned_identity" "api" {
  name                = "id-meal-math-api"
  resource_group_name = data.azurerm_resource_group.app.name
  location            = data.azurerm_resource_group.app.location
}

resource "azurerm_user_assigned_identity" "jobs" {
  name                = "id-meal-math-jobs"
  resource_group_name = data.azurerm_resource_group.app.name
  location            = data.azurerm_resource_group.app.location
}

resource "azurerm_user_assigned_identity" "migrations" {
  name                = "id-meal-math-migrations"
  resource_group_name = data.azurerm_resource_group.app.name
  location            = data.azurerm_resource_group.app.location
}

resource "azurerm_container_app" "api" {
  name                         = "meal-math-api"
  resource_group_name          = data.azurerm_resource_group.app.name
  container_app_environment_id = var.container_apps_environment_id
  revision_mode                = "Single"
  workload_profile_name        = "Consumption"

  identity {
    type         = "UserAssigned"
    identity_ids = [azurerm_user_assigned_identity.api.id]
  }

  # Container Apps ingress only serves TLS 1.2 and 1.3; there's no setting
  # for it on the app.
  ingress {
    external_enabled           = true
    target_port                = 8080
    allow_insecure_connections = false

    traffic_weight {
      latest_revision = true
      percentage      = 100
    }
  }

  template {
    min_replicas = 0
    max_replicas = 1

    container {
      name   = "api"
      image  = "ghcr.io/lukaszkot/meal-math-api:latest"
      cpu    = 0.25
      memory = "0.5Gi"

      env {
        name  = "ConnectionStrings__MealMath"
        value = "${local.sql_connection_string};User Id=${azurerm_user_assigned_identity.api.client_id}"
      }

      env {
        name  = "Cors__AllowedOrigins__0"
        value = "https://${azurerm_static_web_app.web.default_host_name}"
      }

      env {
        name  = "DataProtection__BlobUri"
        value = "${azurerm_storage_container.data_protection.url}/keys.xml"
      }

      env {
        name  = "AZURE_CLIENT_ID"
        value = azurerm_user_assigned_identity.api.client_id
      }

      env {
        name  = "Authentication__Authority"
        value = "${trimsuffix(var.external_id_authority, "/")}/${var.external_id_tenant_id}/v2.0"
      }

      env {
        name  = "Authentication__Audience"
        value = azuread_application.api.client_id
      }
    }
  }

  lifecycle {
    ignore_changes = [template[0].container[0].image]
  }
}

# Reminders and the Garmin sync. 10:00 and 11:00 UTC cover 12:00
# Europe/Warsaw in summer and winter time; each run sends only what's due
# and not yet sent (ADR-0001).
resource "azurerm_container_app_job" "jobs" {
  name                         = "meal-math-jobs"
  resource_group_name          = data.azurerm_resource_group.app.name
  location                     = local.container_apps_location
  container_app_environment_id = var.container_apps_environment_id
  workload_profile_name        = "Consumption"
  replica_timeout_in_seconds   = 1800
  replica_retry_limit          = 0

  schedule_trigger_config {
    cron_expression          = "0 10,11 * * *"
    parallelism              = 1
    replica_completion_count = 1
  }

  identity {
    type         = "UserAssigned"
    identity_ids = [azurerm_user_assigned_identity.jobs.id]
  }

  template {
    container {
      name    = "jobs"
      image   = "ghcr.io/lukaszkot/meal-math-api:latest"
      command = ["dotnet", "/app/jobs/MealMath.Jobs.dll"]
      cpu     = 0.25
      memory  = "0.5Gi"

      env {
        name  = "ConnectionStrings__MealMath"
        value = "${local.sql_connection_string};User Id=${azurerm_user_assigned_identity.jobs.client_id}"
      }
    }
  }

  lifecycle {
    ignore_changes = [template[0].container[0].image]
  }
}

resource "azurerm_container_app_job" "migrate" {
  name                         = "meal-math-migrate"
  resource_group_name          = data.azurerm_resource_group.app.name
  location                     = local.container_apps_location
  container_app_environment_id = var.container_apps_environment_id
  workload_profile_name        = "Consumption"
  replica_timeout_in_seconds   = 600
  replica_retry_limit          = 0

  manual_trigger_config {}

  identity {
    type         = "UserAssigned"
    identity_ids = [azurerm_user_assigned_identity.migrations.id]
  }

  template {
    container {
      name    = "migrate"
      image   = "ghcr.io/lukaszkot/meal-math-api:latest"
      command = ["dotnet", "/app/jobs/MealMath.Jobs.dll", "migrate"]
      cpu     = 0.25
      memory  = "0.5Gi"

      env {
        name  = "ConnectionStrings__MealMath"
        value = "${local.sql_connection_string};User Id=${azurerm_user_assigned_identity.migrations.client_id}"
      }
    }
  }

  lifecycle {
    ignore_changes = [template[0].container[0].image]
  }
}
