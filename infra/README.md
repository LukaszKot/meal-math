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
| `KEY_VAULT_SECRETS_OFFICER_OBJECT_ID` | Secret | Not from `platform`: your own object ID, `az ad signed-in-user show --query id -o tsv` |
| `TFSTATE_RESOURCE_GROUP` | Variable | `tfstate_resource_group_name` |
| `AZURE_RESOURCE_GROUP` | Variable | `apps["meal-math"].resource_group_name` |
| `TFSTATE_CONTAINER` | Variable | `apps["meal-math"].tfstate_container_name` |
| `SQL_DATABASE_NAME` | Variable | `meal_math_database_name` (platform `infra/main`) |
| `EXTERNAL_ID_CI_CLIENT_ID` | Secret | Not from `platform`: `meal-math-github-actions-identity`'s client ID, see [External ID](#external-id) |
| `EXTERNAL_ID_TENANT_ID` | Secret | `external_id_tenant_id` (platform `infra/main`) |
| `EXTERNAL_ID_AUTHORITY` | Secret | `external_id_authority` (platform `infra/main`) |
| `AUTH_WEB_CLIENT_ID` | Secret | Not from `platform`: this repo's `web_client_id` output, after its first apply |
| `AUTH_API_SCOPE` | Secret | Not from `platform`: this repo's `api_scope` output, after its first apply |

The External ID values are Secrets like the other identifiers, even though the web app's JavaScript carries them (ADR-0002).

The workflow sets the state key, `main.tfstate`.

## `infra/main` outputs

| Output | What it is |
|---|---|
| `resource_group_location` | The location of `rg-meal-math`. Nothing consumes it. It shows that CI can read the resource group. |
| `api_fqdn` | The API's public hostname. |
| `web_default_hostname` | The web app's default hostname on Static Web Apps. |
| `key_vault_name`, `key_vault_uri` | The Key Vault's name and URI. |
| `key_vault_secret_names` | The names of the secrets whose values are set by hand. See [Key Vault](#key-vault). |
| `data_protection_blob_uri` | The blob that holds the API's data protection key ring. |
| `web_client_id`, `ios_client_id` | Client IDs of the `meal-math-web` and `meal-math-ios` registrations in External ID. Sensitive. |
| `api_scope` | The API scope that the web and iOS apps request, `api://<api client id>/access_as_user`. Sensitive. |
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

All three workloads get `ConnectionStrings__MealMath`, with `Authentication=Active Directory Managed Identity` and their own identity's client ID as `User Id`. There are no SQL passwords. Each module has its own schema and its own migrations history (ADR-0005). Tenancy's tables and `tenancy.__EFMigrationsHistory` are in `tenancy`. Tenancy's `InitialCreate` drops the pre-module `mealmath.__EFMigrationsHistory`.

To add a migration (.NET 11 SDK):

```sh
dotnet tool exec dotnet-ef@11.0.0 -- migrations add <Name> \
  -p src/Modules/<Module>/MealMath.<Module>.Infrastructure -s src/Hosts/MealMath.Jobs -o Persistence/Migrations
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
- The build gets the API's URL as `VITE_API_BASE_URL`, read from `meal-math-api`'s ingress, and the sign-in settings `VITE_AUTH_CLIENT_ID`, `VITE_AUTH_AUTHORITY` and `VITE_API_SCOPE` from the variables above. Fork and Dependabot PRs can't sign in to Azure, so `web.yml` doesn't build them; the `web` job in `ci.yml` still lints, tests and builds them.
- The API's CORS allows only the production origin, `https://<web_default_hostname>` (`Cors__AllowedOrigins__0` on `meal-math-api`), and `http://localhost:5173` in development (`appsettings.Development.json`). PR previews have their own hostnames, so they can't call the API.

The first merge that adds the app can run `web.yml` before the Terraform apply has created it. If the deploy fails for that reason, re-run it once the apply is done.

## External ID

`identity.tf` registers Meal Math in platform's shared External ID tenant (ADR-0002):

- `meal-math-api` exposes the scope `access_as_user` and issues v2 access tokens. Its identifier URI is `api://<client id>`.
- `meal-math-web` is the SPA. Its redirect URIs are `https://<web_default_hostname>/` and `http://localhost:5173/`.
- `meal-math-ios` is a public client with the redirect URI `msauth.com.lukaszkot.mealmath://auth`.
- The web and iOS apps are pre-authorised for the API scope. They also have an admin grant for Graph `openid` and `offline_access`, because External ID users can't consent themselves.
- The user flow `meal-math` (email with password) is linked to the web and iOS apps, with **self-service sign-up disabled**. Only accounts that already exist in the tenant can sign in.

The API gets `Authentication__Authority` (`https://<tenant name>.ciamlogin.com/<tenant id>/v2.0`) and `Authentication__Audience` (the API's client ID). Every route under `/api/v1` needs a token for that audience with the `access_as_user` scope. `GET /api/v1/me` returns the caller's `oid`, name and email.

PR previews can't sign in, because SPA redirect URIs can't use wildcards.

### One-time setup by hand

The `azuread` and `msgraph` providers sign in to the External ID tenant as `meal-math-github-actions-identity`. Meal Math's main CI identity lives in the workforce tenant and has no rights there. Before the first plan that includes `identity.tf`, while signed in to the External ID tenant as an admin:

1. Create an app registration `meal-math-github-actions-identity`.
2. Add federated credentials for GitHub Actions. The repo uses GitHub's immutable subject format, with owner ID `34397687` and repository ID `1479523900`, so the subjects are `repo:LukaszKot@34397687/meal-math@1479523900:ref:refs/heads/main` and `repo:LukaszKot@34397687/meal-math@1479523900:pull_request`.
3. Add these Microsoft Graph **application** permissions and grant admin consent:
   - `Application.ReadWrite.OwnedBy`
   - `Application.Read.All`
   - `DelegatedPermissionGrant.ReadWrite.All`
   - `EventListener.ReadWrite.All`
4. Set its client ID as the `EXTERNAL_ID_CI_CLIENT_ID` secret, and platform's External ID outputs as the `EXTERNAL_ID_TENANT_ID` and `EXTERNAL_ID_AUTHORITY` secrets.

After the first apply, set the `AUTH_WEB_CLIENT_ID` and `AUTH_API_SCOPE` secrets, then re-run the Web workflow on `main`. The outputs are sensitive, so read the values from the External ID tenant:

```sh
az login --tenant <external id tenant id> --allow-no-subscriptions
az ad app list --display-name meal-math-web --query "[0].appId" -o tsv
az ad app list --display-name meal-math-api --query "[0].identifierUris[0]" -o tsv
```

`AUTH_WEB_CLIENT_ID` is the first value. `AUTH_API_SCOPE` is the second value followed by `/access_as_user`.

For local sign-in, copy `web/.env.example` to `web/.env.local` and fill in the same values: `VITE_AUTH_AUTHORITY` is `<authority><tenant id>`. Run the API with `Authentication__Authority` and `Authentication__Audience` set the same way as the container app.

## Key Vault

`key_vault.tf` creates `kv-meal-math-<suffix>` in `rg-meal-math`. The suffix is the first 6 characters of the SHA-1 of the resource group's ID, because vault names are globally unique. It uses RBAC authorisation (ADR-0001), with no access policies:

| Who | Role |
|---|---|
| `id-meal-math-api` | Key Vault Secrets User |
| `id-meal-math-jobs` | Key Vault Secrets User |
| The user in `KEY_VAULT_SECRETS_OFFICER_OBJECT_ID` | Key Vault Secrets Officer, to set the values below |

The migrations identity and the CI identity have no data-plane access. Owner on the subscription doesn't grant it either, because the vault uses RBAC.

Terraform defines only the secret **names**. The values are never in the repo or in Terraform state:

| Secret | Holds | Used by |
|---|---|---|
| `apns-auth-key` | The APNs token-auth `.p8` key (PA-78). Its key ID and team ID are the `APNS_KEY_ID` and `APPLE_TEAM_ID` GitHub Variables. | APNs sender (PA-74) |
| `webpush-vapid-private-key` | The Web Push VAPID private key. The public key isn't secret. | Web Push sender (PA-73) |
| `garmin-personal-api-key` | The owner's Garmin Personal API key (spec §6.2, phase A). | Garmin sync (PA-83, PA-84) |

Set a value by hand once the vault exists:

```sh
az keyvault secret set --vault-name <key_vault_name> --name apns-auth-key --file AuthKey_<KEYID>.p8
az keyvault secret set --vault-name <key_vault_name> --name <name> --value '<value>'
```

## Known limitation: Key Vault soft delete and purge

Deleted vaults stay soft-deleted for 7 days (`soft_delete_retention_days`), and their name stays taken. Purge protection is off, so a soft-deleted vault can be purged.

Purging needs `Microsoft.KeyVault/locations/deletedVaults/purge/action`, which is a subscription-level permission. The CI identity only has roles on `rg-meal-math`, so it can't purge. The provider is therefore set to `purge_soft_delete_on_destroy = false`. If a change ever destroys or replaces the vault, CI's apply succeeds and the vault stays soft-deleted.

On the next create, the provider recovers the soft-deleted vault with the same name, together with its secrets (`recover_soft_deleted_key_vaults`, on by default). Two cases need a person with subscription rights:
- **A replacement that changes the name or location:** the old vault isn't recovered. Purge it with `az keyvault purge --name <vault-name> --location <region>`, or let it expire after 7 days.
- **Recreating with the same name but a different configuration:** recovery fails. Purge the old vault the same way, then re-run the workflow (`gh run rerun <run-id>`).

In both cases, set the secret values again afterwards.

## Data protection

ASP.NET Core data protection keys persist to a blob, so they survive scale to zero and new revisions (platform ADR-0004, ADR-0001). `data_protection.tf` creates the storage account `stmealmath<suffix>` (Standard LRS, TLS 1.2) and the private container `dataprotection`. Only `id-meal-math-api` has a data role on it: Storage Blob Data Contributor, scoped to that container.

The API gets two settings:
- `DataProtection__BlobUri`, pointing at `dataprotection/keys.xml`;
- `AZURE_CLIENT_ID`, its identity's client ID.

It connects with that managed identity, not with an account key. Outside Development, the API refuses to start without `DataProtection__BlobUri`. In Development, it uses the local key ring.

Shared Key access stays enabled on the account. The app doesn't use it, and turning it off would make the azurerm provider use Entra ID for data-plane reads. That needs data roles for the CI identity.
