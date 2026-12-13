# Reproducible Deployment — NVT-06

## Scope and prerequisites

Local academic test deployment on Windows 11 with PowerShell, Git, Docker Desktop in Linux-container mode and an available loopback port (default 7443). The host does not need the .NET SDK to build or execute the container. Use an exact committed revision, a fresh Compose project and a new named volume for each clean attempt. The Dockerfile uses the approved SDK 10.0.405 and ASP.NET Core runtime 10.0.16 on Ubuntu Noble; record actual image ID and runtime from execution. Versioned tags are not immutable digests; record the tested image and use a verified supported servicing revision for future releases.

The container runs as the non-root `app` user, exposes HTTPS only, publishes to `127.0.0.1`, and persists SQLite under `/app/data`. Existing secure cookie/antiforgery settings, startup migrations, authorization and automatic closure remain unchanged. Do not expose this academic localhost deployment publicly. A real public deployment needs separately managed trusted TLS, secrets, backup, security and operations controls.

## Clean deployment and smoke verification

From the clean committed checkout of the chosen source revision:

```powershell
& .\scripts\Invoke-DeploymentSmoke.ps1 -Project cihd-deploy-a -Port 7443
```

The helper exports the exact tracked Git source into a private directory outside the checkout, creates a fresh local TLS certificate, and requires explicit consent before trusting that exact localhost certificate in the current user's trust store. It creates a separate local `.env` and PFX under `$HOME/.cihd-deployments/<project>/` (never commit or share them), builds the image with `--pull --no-cache`, creates and starts the container, and measures successful HTTPS login-page retrieval from the start command (conservative upper bound, excluding image build/download). It does not bypass certificate validation. The password protects the PFX but Docker administrators can inspect the local container environment; treat the deployment directory and Docker access as sensitive. Do not capture full `docker inspect`, `docker compose config`, secrets or passwords in evidence.

Provision the three prompted synthetic usernames exactly as displayed using the existing interactive account provisioning command. Use only synthetic passwords and never share them. The helper then authenticates Requester and Coordinator, submits a valid ticket, retrieves it, assigns the single eligible Technician, verifies the dashboard, restarts the container and signs in afresh to verify the original ticket, assignment and history. Evidence is written to `TestResults/CIHD-42/<project>/result.json` with build/runtime/log records. Inspect logs before sharing. Each new attempt requires a distinct project name and port; do not overwrite failed evidence or reuse a previously initialized volume. Record the operator and environment separately using actual participation. The helper is a verification procedure, not proof of a successful deployment until executed.

| ID | Required observation |
|---|---|
| DEP-01 | Running application container |
| DEP-02 | HTTPS login readiness within 60 seconds after startup |
| DEP-03 | Valid synthetic account authentication |
| DEP-04 | Ticket creation and persisted detail retrieval |
| DEP-05 | Authorized assignment and Assigned state |
| DEP-06 | Authorized operational dashboard |
| DEP-07 | Same committed ticket, assignment and history after ordinary restart |

For the second clean attempt obtain the tested revision in a separate clean checkout/environment and select a new project name and free port. A real non-author must perform the independent setup required by the course; two executions by the original author do not establish independent participation. No manual source modifications or host SDK commands are required. The first deployment and independent attempt results are pending execution at this configuration checkpoint.

## Manual operations

The helper retains its exported source, local configuration, container and named volume. To manage the exact deployment from PowerShell, substitute its actual project name:

```powershell
$project = 'cihd-deploy-a'
$private = Join-Path $HOME ".cihd-deployments/$project"
$source = Join-Path $private 'source'
$compose = @('--project-name',$project,'--project-directory',$source,'--env-file',(Join-Path $private '.env'),'-f',(Join-Path $source 'compose.yaml'))
docker compose @compose ps
docker compose @compose stop web
docker compose @compose start web
```

Use `docker compose @compose exec web dotnet CampusITHelpDesk.Web.dll --provision-local-account` for new synthetic accounts when the application is running. The database is initialized/migrated on application startup; existing account credentials are not overwritten. Do not run multiple application instances against a single SQLite volume. Ordinary `stop/start` or `restart` retains database data. `down` removes containers but preserves named volumes unless `-v` is supplied; do not use `down -v` except for an explicitly identified disposable synthetic reset with no required evidence or data. New containers may invalidate existing authentication cookies because Data Protection keys are not explicitly persisted across container replacement; sign in again. This is distinct from database persistence.

Before an application/schema upgrade stop all instances and back up the full consistent SQLite storage, including applicable sidecars. CR-02 migration cannot be downgraded directly; restore the verified pre-upgrade backup with the matching previous application version. A fresh container or image alone does not reverse schema changes. Actual recovery verification will be recorded separately; do not apply exercises to operational data.

When the test deployment is no longer needed, stop it and preserve required evidence. Remove only the generated certificate identified by the exact thumbprint stored in `certificate-thumbprint.txt` from CurrentUser Root and My after verifying its identity and that no running deployment uses it. Never remove unrelated certificates or data. Securely retain or delete the corresponding private PFX/env configuration according to local test needs. Certificate expiry requires renewal before reuse.

## Verification and limitations

NFR-06 / AC-NFR-06-01–07 and DEP-01–07 remain authoritative in DOC-006. Record exact tested source revision, image ID, actual startup and build durations, all smoke results, restart persistence, independent participation and recovery. CI packaging and test-environment deployment must be gated on successful build/test checks; configuration and actual CI execution evidence are separate from the first local deployment. No release readiness, independent setup, recovery or successful deployment is claimed until evidenced.

### Deployment preflight correction

The initial local candidate `bcb6cd5` was committed, but its first smoke invocation stopped at `Set-Location` before certificate setup, image build or container startup. The Git top-level path captured by Windows PowerShell contained misdecoded non-ASCII characters in the Windows profile path. The helper now resolves the repository root relative to its own script directory using PowerShell filesystem APIs, and verifies that location using repository-relative Git checks. The original commit and reported failure are retained; no DEP-01–07 result or failed CI execution is claimed for this preflight failure. The corrected helper must still complete actual deployment verification.

### Docker inspection correction

The corrected path-resolution candidate successfully built and exported the first application image. Subsequent image-label inspection failed with exit 64 (`template parsing error: function "org" not defined`) in Windows PowerShell native argument passing: the quoted label key inside the Go template was not preserved. The generic failure checkpoint reported "Image build" even though the build had succeeded. Inspect label and mount JSON using PowerShell rather than nested native template string literals; report image verification as a separate checkpoint and create from the already-built image without rebuilding. The original build and failed result remain intact. A guarded continuation may reuse that verified image and certificate only if no container, network, volume or smoke result was created; recovery evidence is separate and records the original image source revision and corrected verification revision. This local tooling failure is not a failed CI or failed product smoke assertion. Successful recovery and the second clean deployment require actual execution evidence.
