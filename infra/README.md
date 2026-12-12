# Infrastructure

There's one Terraform config, `main/`. It runs only in GitHub Actions (`.github/workflows/terraform.yml`):
- on pull requests that touch `infra/main/**`: `fmt -check`, `validate` and `plan`;
- on push to `main`: `apply`.

It's never initialised, planned or applied locally against real infrastructure.

This repo has no bootstrap. `platform`'s bootstrap creates the resource group `rg-meal-math`, the `meal-math` state container and the GitHub Actions OIDC identity (platform ADR-0007, PA-279). The identity has:
- Contributor and User Access Administrator on `rg-meal-math`;
- Storage Blob Data Contributor on its own state container only;
- access to the shared Container Apps environment and Log Analytics workspace (PA-280).

CI signs in with OIDC and has no client secret. The azurerm provider and the azurerm backend request their own federated token (`ARM_USE_OIDC`), so the Terraform workflow has no `azure/login` step.

## GitHub Actions settings

This repo is public, and so are its Actions logs. Identifiers are therefore **Secrets**, which GitHub masks in logs. Plain resource names are **Variables**. No values are committed here.

Copy them from `platform/infra/bootstrap`'s outputs (`terraform output -json apps` for the per-app values) into **Settings → Secrets and variables → Actions**:

| Name | Kind | Platform output |
|---|---|---|
| `AZURE_CLIENT_ID` | Secret | `apps["meal-math"].github_actions_client_id` |
| `AZURE_TENANT_ID` | Secret | `azure_tenant_id` |
| `AZURE_SUBSCRIPTION_ID` | Secret | `azure_subscription_id` |
| `TFSTATE_STORAGE_ACCOUNT` | Secret | `tfstate_storage_account_name` |
| `CONTAINER_APPS_ENVIRONMENT_ID` | Secret | `container_apps_environment_id` (platform `infra/main`, not bootstrap) |
| `SQL_SERVER_FQDN` | Secret | `sql_server_fqdn` (platform `infra/main`) |
| `TFSTATE_RESOURCE_GROUP` | Variable | `tfstate_resource_group_name` |
| `AZURE_RESOURCE_GROUP` | Variable | `apps["meal-math"].resource_group_name` |
| `TFSTATE_CONTAINER` | Variable | `apps["meal-math"].tfstate_container_name` |
| `SQL_DATABASE_NAME` | Variable | `meal_math_database_name` (platform `infra/main`) |

The workflow sets the state key, `main.tfstate`.

## `infra/main` outputs

| Output | What it is |
|---|---|
| `resource_group_location` | The location of `rg-meal-math`. Nothing consumes it. It shows that CI can read the resource group. |
| `api_fqdn` | The API's public hostname. |
| `web_default_hostname` | The web app's default hostname on Static Web Apps. |
| `api_identity_client_id`, `jobs_identity_client_id`, `migrations_identity_client_id` | Client IDs of the three managed identities. Sensitive. `platform` creates database users from them (PA-281). |
| `api_identity_principal_id`, `jobs_identity_principal_id`, `migrations_identity_principal_id` | Principal IDs of the same identities, for role assignments. Sensitive. |

Non-sensitive outputs are visible in the `Terraform apply` step log of the merge-to-main run. Sensitive ones aren't, because the logs are public. To read an identity's client ID, use the portal or:

```sh
az identity show -g rg-meal-math -n id-meal-math-api --query clientId -o tsv
az identity show -g rg-meal-math -n id-meal-math-jobs --query clientId -o tsv
az identity show -g rg-meal-math -n id-meal-math-migrations --query clientId -o tsv
```

Copy them into `platform`'s GitHub Actions Variables for PA-281.

## Container apps

`container_apps.tf` puts three things into platform's shared environment, in West Europe:

- `meal-math-api`, the API container app. It scales to zero (`min_replicas = 0`, `max_replicas = 1`, 0.25 vCPU and 0.5Gi) and runs under `id-meal-math-api`.
- `meal-math-jobs`, a Container Apps Job on the cron `0 10,11 * * *` (UTC). It runs the same image with the jobs entrypoint (`dotnet /app/jobs/MealMath.Jobs.dll`) under `id-meal-math-jobs`, with the same limits.
- `meal-math-migrate`, a manually triggered Container Apps Job. It runs the same image with `dotnet /app/jobs/MealMath.Jobs.dll migrate` under `id-meal-math-migrations`, which applies the EF Core migrations. It times out after 10 minutes and isn't retried.

## Database

`platform` owns Meal Math's database, `sqldb-meal-math`, on the shared server (PA-281). It also creates the contained users `id-meal-math-api`, `id-meal-math-jobs` and `id-meal-math-migrations`. Platform grants only one role: `db_owner` to `id-meal-math-migrations`. Meal Math's migrations grant the rest. `InitialCreate` gives the API and the jobs `db_datareader` and `db_datawriter`.

All three workloads get `ConnectionStrings__MealMath`, with `Authentication=Active Directory Managed Identity` and their own identity's client ID as `User Id`. There are no SQL passwords. The tables, and the migrations history (`mealmath.__EFMigrationsHistory`), are in the `mealmath` schema.

To add a migration (.NET 11 SDK):

```sh
dotnet tool exec dotnet-ef@11.0.0 -- migrations add <Name> \
  -p src/MealMath.Infrastructure -s src/MealMath.Jobs -o Persistence/Migrations
```

The migration runs before the new API revision is live, while the old one still serves traffic, so it must stay backward compatible.

Terraform sets only the first image (`:latest`) and then ignores it. On every merge to `main`, the `deploy` job in `.github/workflows/ci.yml`:
1. points `meal-math-migrate` at the new `sha-<short>` image, starts it, and waits for it to succeed; a failed migration stops the rollout;
2. points the app and the scheduled job at the new image;
3. checks that `/health` answers on the app's URL.

The first merge that changes both `infra/main` and the image can deploy before the Terraform apply has finished. If `deploy` fails for that reason, re-run it once the apply is done.

Images are public GHCR packages, so no registry credentials are needed.

## Static Web App

`static_web_app.tf` creates `stapp-meal-math`, the React SPA's host, on the Free tier in West Europe (ADR-0001). Terraform only creates it; it has no repository link. `.github/workflows/web.yml` builds `web/` and deploys it: to production on merge to `main`, and to a preview environment for each same-repo PR, which it closes when the PR closes. Free allows 3 previews at a time, so fork and Dependabot PRs only build.

- CI has no stored deployment token. It signs in with OIDC, reads the token with `az staticwebapp secrets list` and masks it.
- It's in West Europe because Static Web Apps isn't offered in Poland Central. The content is served from SWA's global edge.
- A deploy with the deployment token records the repository and branch on the app, so Terraform ignores `repository_branch` and `repository_url`.
- Runs are grouped per PR, or one group for `main`. A new push to a PR cancels its running preview deploy, and deploys to `main` always finish.
- `web/public/staticwebapp.config.json` rewrites unknown paths to `index.html`, so client-side routes work on reload.
- The API's CORS allows only the production origin, `https://<web_default_hostname>` (`Cors__AllowedOrigins__0` on `meal-math-api`), and `http://localhost:5173` in development (`appsettings.Development.json`). PR previews have their own hostnames, so they can't call the API.

The first merge that adds the app can run `web.yml` before the Terraform apply has created it. If the deploy fails for that reason, re-run it once the apply is done.
