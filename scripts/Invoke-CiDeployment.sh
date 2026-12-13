#!/usr/bin/env bash
# Package the exact checked-out revision and deploy only in the ephemeral CI test environment.
set -euo pipefail
revision="$(git rev-parse HEAD)"
[[ "$revision" == "$GITHUB_SHA" && "$revision" =~ ^[0-9a-f]{40}$ ]]
[[ -z "$(git status --porcelain=v1 --untracked-files=all)" ]]
project=cihd-ci-deployment
export CIHD_SOURCE_REVISION="$revision"
export CIHD_IMAGE_TAG="ci-${revision}"
export CIHD_HTTPS_PORT=7443
image="campus-it-help-desk:${CIHD_IMAGE_TAG}"
evidence="$PWD/TestResults/DeploymentCI"
package="$PWD/artifacts/deployment"
[[ ! -e "$evidence" && ! -e "$package" ]]
mkdir -p "$evidence" "$package"
printf 'checked_out_revision=%s\nevent=%s\nrun_id=%s\n' "$revision" "$GITHUB_EVENT_NAME" "$GITHUB_RUN_ID" > "$evidence/revision.txt"
docker version --format 'client={{.Client.Version}} server={{.Server.Version}}' | tee "$evidence/docker-version.txt"
docker compose version | tee "$evidence/compose-version.txt"
[[ "$(docker info --format '{{.OSType}}')" == linux ]]
# The existing Build and Test job is a prerequisite of this job.
docker build --pull --build-arg "CIHD_SOURCE_REVISION=$revision" --tag "$image" .
image_id="$(docker image inspect --format '{{.Id}}' "$image")"
[[ "$(docker image inspect --format '{{index .Config.Labels "org.opencontainers.image.revision"}}' "$image")" == "$revision" ]]
printf 'revision=%s\nimage=%s\nimage_id=%s\n' "$revision" "$image" "$image_id" | tee "$package/image-metadata.txt"
docker save "$image" | gzip -1 > "$package/cihd-image.tar.gz"
(cd "$package" && sha256sum cihd-image.tar.gz > SHA256SUMS && sha256sum -c SHA256SUMS)
# Load the actual packaged archive for the deployment, not a second build.
docker image rm "$image"
docker load --input "$package/cihd-image.tar.gz"
[[ "$(docker image inspect --format '{{.Id}}' "$image")" == "$image_id" ]]
[[ -z "$(docker ps -aq --filter "label=com.docker.compose.project=$project")" ]]
[[ -z "$(docker volume ls -q --filter "name=^${project}_data$")" ]]
[[ -z "$(docker network ls -q --filter "label=com.docker.compose.project=$project")" ]]
private="$(mktemp -d)"
compose=(docker compose --project-name "$project" --file "$PWD/compose.yaml")
created=false
cleanup() {
    rc=$?
    trap - EXIT
    if [[ "$created" == true ]]; then
        # Capture non-sensitive status only; never publish environment variables, full inspect or private TLS files.
        cid="$("${compose[@]}" ps -aq web 2>/dev/null || true)"
        if [[ -n "$cid" ]]; then
            docker inspect --format 'status={{.State.Status}} exit_code={{.State.ExitCode}}' "$cid" > "$evidence/final-container-state.txt" || true
        fi
        # Only the new ephemeral CI project is removed. No developer or operational volume is accessed.
        "${compose[@]}" down --volumes --timeout 10 || rc=1
    fi
    rm -rf -- "$private"
    printf 'exit_code=%s\n' "$rc" > "$evidence/outcome.txt"
    exit "$rc"
}
trap cleanup EXIT
export CIHD_CERT_PASSWORD="$(openssl rand -hex 24)"
printf '::add-mask::%s\n' "$CIHD_CERT_PASSWORD"
openssl req -x509 -newkey rsa:2048 -nodes -days 1 -subj '/CN=localhost' \
    -addext 'subjectAltName=DNS:localhost,IP:127.0.0.1' \
    -keyout "$private/localhost.key" -out "$private/localhost.crt" 2>/dev/null
openssl pkcs12 -export -inkey "$private/localhost.key" -in "$private/localhost.crt" \
    -out "$private/localhost.pfx" -passout env:CIHD_CERT_PASSWORD
export CIHD_CERT_FILE="$private/localhost.pfx"
# The directory is private to the runner; the bind-mounted PFX must be readable by the non-root container user.
chmod 700 "$private"
chmod 644 "$CIHD_CERT_FILE"
"${compose[@]}" config --quiet
created=true
"${compose[@]}" create --no-build web
start_ms="$(date +%s%3N)"
"${compose[@]}" start web
ready=false
while (( $(date +%s%3N) - start_ms <= 60000 )); do
    if curl --silent --show-error --fail --noproxy '*' --max-time 2 --cacert "$private/localhost.crt" \
        'https://localhost:7443/Account/Login' -o "$private/login.html" 2>/dev/null &&
        grep -Fq 'name="Input.UserName"' "$private/login.html" &&
        grep -Fq 'name="__RequestVerificationToken"' "$private/login.html"; then
        elapsed_ms=$(( $(date +%s%3N) - start_ms ))
        if (( elapsed_ms <= 60000 )); then ready=true; fi
        break
    fi
    sleep 0.5
done
[[ "$ready" == true ]] || { echo 'HTTPS readiness failed or exceeded 60 seconds.' >&2; exit 1; }
cid="$("${compose[@]}" ps -q web)"
[[ -n "$cid" && "$(docker inspect --format '{{.State.Running}}' "$cid")" == true ]]
[[ "$(docker inspect --format '{{.Image}}' "$cid")" == "$image_id" ]]
[[ "$(docker inspect --format '{{range .Mounts}}{{if eq .Destination "/app/data"}}{{.Type}}:{{.Name}}{{end}}{{end}}' "$cid")" == "volume:${project}_data" ]]
uid="$("${compose[@]}" exec -T web id -u)"
[[ "$uid" =~ ^[0-9]+$ && "$uid" != 0 ]]
"${compose[@]}" exec -T web sh -c 'test -w /app/data && test -s /app/data/campus-it-help-desk.db'
"${compose[@]}" exec -T web dotnet --list-runtimes | tee "$evidence/runtimes.txt"
grep -q '^Microsoft.AspNetCore.App 10\.0\.16 ' "$evidence/runtimes.txt"
[[ -z "$("${compose[@]}" exec -T web dotnet --list-sdks)" ]]
printf 'image_id=%s\nreadiness_ms=%s\ncontainer_uid=%s\nhttps_login=PASS\nvolume=PASS\nsqlite_initialized=PASS\nruntime_without_sdk=PASS\n' "$image_id" "$elapsed_ms" "$uid" | tee "$evidence/deployment.txt"
# No user or ticket data is seeded in CI; full DEP-01–07 is separately verified in clean local deployments.
