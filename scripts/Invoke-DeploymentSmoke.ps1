# Local Windows + Linux Docker Desktop deployment verification.
# Run from a clean committed checkout. No host .NET SDK is used.
param(
    [Parameter(Mandatory=$true)][ValidatePattern('^cihd-[a-z0-9-]+$')][string]$Project,
    [ValidateRange(1024,65535)][int]$Port = 7443
)
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false
$env:GIT_PAGER = 'cat'
function Git { & git.exe --no-pager @args; if ($LASTEXITCODE -ne 0) { throw "Git failed: $args" } }
function Docker {
    $old = $ErrorActionPreference
    try {
        $ErrorActionPreference = 'Continue'
        & docker.exe @args
        $code = $LASTEXITCODE
    } finally { $ErrorActionPreference = $old }
    if ($code -ne 0) { throw "Docker command failed (exit $code). Inspect the current checkpoint." }
}
function Compose { Docker compose @composeArgs @args }
function Get-ImageRevision([string]$Image) {
    $labels = (Docker image inspect $Image --format '{{json .Config.Labels}}') | ConvertFrom-Json
    return $labels.'org.opencontainers.image.revision'
}
function Get-DataVolume([string]$ContainerId) {
    $mounts = @((Docker inspect $ContainerId --format '{{json .Mounts}}' | ConvertFrom-Json) | Where-Object { $_.Destination -ceq '/app/data' })
    if ($mounts.Count -ne 1 -or $mounts[0].Type -cne 'volume' -or -not $mounts[0].Name) { throw 'Expected exactly one named SQLite data volume.' }
    return "$($mounts[0].Type):$($mounts[0].Name)"
}
function Log-Docker([string]$Name,[string[]]$Arguments) {
    $old = $ErrorActionPreference
    try {
        $ErrorActionPreference = 'Continue'
        & docker.exe @Arguments 2>&1 | ForEach-Object { $_.ToString() } | Tee-Object -FilePath (Join-Path $evidence $Name)
        $code = $LASTEXITCODE
    } finally { $ErrorActionPreference = $old }
    if ($code -ne 0) { throw "Docker operation failed; preserve $Name." }
}
# Resolve the checkout using PowerShell's native Unicode filesystem paths.
# Windows PowerShell can misdecode UTF-8 paths returned by native Git.
$root = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..')).Path
Set-Location -LiteralPath $root
if ((@(Git rev-parse --show-prefix) -join '') -ne '') { throw 'Expected the helper directly under the repository scripts directory.' }
$null = Git ls-files --error-unmatch -- scripts/Invoke-DeploymentSmoke.ps1
$revision = (Git rev-parse HEAD).Trim()
if (@(Git status --porcelain=v1 --untracked-files=all).Count) { throw 'Use a clean committed checkout; do not discard changes.' }
foreach ($name in @('CIHD_IMAGE_TAG','CIHD_SOURCE_REVISION','CIHD_CERT_PASSWORD','CIHD_CERT_FILE','CIHD_HTTPS_PORT')) {
    if (Test-Path "Env:$name") { throw "Unset pre-existing environment override $name in this shell first." }
}
foreach ($command in @('docker.exe','tar.exe','New-SelfSignedCertificate','Export-PfxCertificate','Export-Certificate','Import-Certificate')) {
    if (-not (Get-Command $command -ErrorAction SilentlyContinue)) { throw "Prerequisite unavailable: $command" }
}
if ((Docker info --format '{{.OSType}}').Trim() -ne 'linux') { throw 'Use a running Linux container engine.' }
Docker compose version
if (@(Docker ps -aq --filter "label=com.docker.compose.project=$Project").Count -or @(Docker volume ls -q --filter "label=com.docker.compose.project=$Project").Count -or @(Docker network ls -q --filter "label=com.docker.compose.project=$Project").Count) { throw 'Project resources already exist. Choose a new project for a clean attempt; never remove existing data automatically.' }
$listener = [System.Net.Sockets.TcpListener]::new([System.Net.IPAddress]::Loopback,$Port)
try { $listener.Start() } finally { $listener.Stop() }
$private = Join-Path $HOME ".cihd-deployments\$Project"
$evidence = Join-Path $root "TestResults\CIHD-42\$Project"
if ((Test-Path -LiteralPath $private) -or (Test-Path -LiteralPath $evidence)) { throw 'Existing attempt files found; preserve them and use a new project name for a new attempt.' }
Git check-ignore -q -- "TestResults/CIHD-42/$Project/result.json"
Write-Host 'This isolated test will generate a 30-day localhost TLS certificate and trust ONLY that certificate in CurrentUser Root.'
Write-Host 'It will use three synthetic accounts and a new named volume; no existing database is accessed. Local certificate and password are outside the repository.'
if ((Read-Host 'Type TRUST LOCAL CERTIFICATE to authorize this local certificate setup') -cne 'TRUST LOCAL CERTIFICATE') { throw 'Certificate setup not authorized. No files or trust changed.' }
New-Item -ItemType Directory -Path $private,$evidence | Out-Null
$src = Join-Path $private 'source'
New-Item -ItemType Directory -Path $src | Out-Null
$tar = Join-Path $private 'source.tar'
Git archive --format=tar "--output=$tar" $revision
& tar.exe -xf $tar -C $src
if ($LASTEXITCODE -ne 0) { throw 'Source export failed.' }
$cert = New-SelfSignedCertificate -DnsName 'localhost' -CertStoreLocation 'Cert:\CurrentUser\My' -Type SSLServerAuthentication -KeyExportPolicy Exportable -NotAfter (Get-Date).AddDays(30) -FriendlyName "CIHD isolated deployment $Project"
$thumb = $cert.Thumbprint
$thumb | Set-Content -LiteralPath (Join-Path $private 'certificate-thumbprint.txt') -Encoding ASCII
$certPassword = [guid]::NewGuid().ToString('N') + [guid]::NewGuid().ToString('N')
$secure = ConvertTo-SecureString $certPassword -AsPlainText -Force
$pfx = Join-Path $private 'localhost.pfx'
$cer = Join-Path $private 'localhost.cer'
Export-PfxCertificate -Cert $cert -FilePath $pfx -Password $secure -ChainOption EndEntityCertOnly | Out-Null
Export-Certificate -Cert $cert -FilePath $cer | Out-Null
Import-Certificate -FilePath $cer -CertStoreLocation 'Cert:\CurrentUser\Root' | Out-Null
if (-not (Test-Path "Cert:\CurrentUser\Root\$thumb")) { throw 'Exact local TLS certificate is not trusted.' }
$certPath = $pfx.Replace('\','/')
if ($certPath.Contains("'") -or $certPath.Contains("`n")) { throw 'Unsupported certificate path for env-file quoting.' }
$envFile = Join-Path $private '.env'
$tag = "$Project-$($revision.Substring(0,12))"
$lines = @("CIHD_IMAGE_TAG=$tag","CIHD_SOURCE_REVISION=$revision","CIHD_CERT_PASSWORD=$certPassword","CIHD_CERT_FILE='$certPath'","CIHD_HTTPS_PORT=$Port")
[IO.File]::WriteAllLines($envFile,[string[]]$lines,[Text.UTF8Encoding]::new($false))
$lines = $null; $certPassword = $null; $secure.Dispose()
$composeArgs = @('--project-name',$Project,'--project-directory',$src,'--env-file',$envFile,'-f',(Join-Path $src 'compose.yaml'))
$url = "https://localhost:$Port"
$results = [ordered]@{ SourceRevision=$revision; Project=$Project; Url=$url; Image="campus-it-help-desk:$tag"; ImageId=$null; BuildSeconds=$null; ReadinessSeconds=$null; TicketId=$null; ContainerId=$null; Volume=$null; Runtime=$null; Smoke=[ordered]@{} }
function Save-Result { $results | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $evidence 'result.json') -Encoding UTF8 }
function Pass([string]$Id,[string]$Message) { $results.Smoke[$Id] = 'PASS'; Save-Result; Write-Host "$Id PASS: $Message" }
function Ready($Watch) {
    while ($Watch.Elapsed.TotalSeconds -lt 60) {
        try {
            $page = Invoke-WebRequest -Uri "$url/Account/Login" -UseBasicParsing -TimeoutSec 3
            if ($page.StatusCode -eq 200 -and $page.Content -match 'name="Input.UserName"' -and $page.Content -match 'name="__RequestVerificationToken"') {
                $seconds = [math]::Round($Watch.Elapsed.TotalSeconds,3)
                if ($seconds -le 60) { return $seconds }
            }
        } catch { }
        Start-Sleep -Milliseconds 500
    }
    throw 'Readiness exceeded 60 seconds or HTTPS validation failed. Do not bypass TLS.'
}
function Get-Hidden([string]$Html,[string]$Name) {
    $match = [regex]::Match($Html,'(?is)<input\b[^>]*\bname="'+[regex]::Escape($Name)+'"[^>]*>')
    if (-not $match.Success) { throw "Expected form field missing: $Name" }
    $value = [regex]::Match($match.Value,'(?i)\bvalue="([^"]*)"')
    if (-not $value.Success -or -not $value.Groups[1].Value) { throw "Expected form field empty: $Name" }
    return [Net.WebUtility]::HtmlDecode($value.Groups[1].Value)
}
function Get-Page($Session,[string]$Path) {
    $page = Invoke-WebRequest -Uri "$url$Path" -WebSession $Session -UseBasicParsing -TimeoutSec 15
    if ($page.StatusCode -ne 200) { throw "Unexpected HTTP response for $Path" }
    return $page.Content
}
function Post-Form($Session,[string]$Path,[hashtable]$Fields) {
    $page = Invoke-WebRequest -Uri "$url$Path" -WebSession $Session -UseBasicParsing -Method Post -Body $Fields -TimeoutSec 15
    if ($page.StatusCode -ne 200) { throw "Unexpected final HTTP response for $Path" }
    return $page.Content
}
function Sign-In([string]$User,[string]$Role,[Security.SecureString]$Password) {
    $session = New-Object Microsoft.PowerShell.Commands.WebRequestSession
    $login = Get-Page $session '/Account/Login'
    $plain = [Net.NetworkCredential]::new('', $Password).Password
    try {
        $html = Post-Form $session '/Account/Login' @{'Input.UserName'=$User;'Input.Password'=$plain;'__RequestVerificationToken'=(Get-Hidden $login '__RequestVerificationToken')}
    } finally { $plain = $null }
    if ($html -notmatch 'You are signed in to the Campus IT Help Desk\.' -or $html -notmatch ('Role:\s*'+[regex]::Escape($Role)+'\b')) { throw "Authentication failed for synthetic $Role account." }
    return ,$session
}
function Assert-Ticket([string]$Html,[string]$Status) {
    if ($Html -notmatch [regex]::Escape($ticketId) -or $Html -notmatch [regex]::Escape($title) -or $Html -notmatch ('(?is)>Status</dt>\s*<dd[^>]*>\s*'+[regex]::Escape($Status)+'\s*</dd>') -or $Html -notmatch 'Ticket created') { throw "Ticket details did not confirm expected $Status state and creation history." }
}
$step = 'Configuration'; $requesterPassword=$null; $coordinatorPassword=$null
$oldTls=[Net.ServicePointManager]::SecurityProtocol
if ($PSVersionTable.PSVersion.Major -lt 6) { [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12 }
try {
    Save-Result
    Docker version --format 'Client={{.Client.Version}} Server={{.Server.Version}}' | Tee-Object -FilePath (Join-Path $evidence 'docker-version.txt')
    Docker info --format 'OS={{.OSType}} CPUs={{.NCPU}} MemoryBytes={{.MemTotal}}' | Tee-Object -FilePath (Join-Path $evidence 'docker-environment.txt')
    Compose config --quiet
    $step = 'Image build'; $watch=[Diagnostics.Stopwatch]::StartNew()
    Log-Docker 'image-build.log' (@('compose')+$composeArgs+@('build','--pull','--no-cache','web'))
    $watch.Stop(); $results.BuildSeconds=[math]::Round($watch.Elapsed.TotalSeconds,3)
    $step = 'Image verification'
    $results.ImageId=(Docker image inspect $results.Image --format '{{.Id}}').Trim()
    if ((Get-ImageRevision $results.Image) -ne $revision) { throw 'Image revision label mismatch.' }
    Save-Result
    $step = 'DEP-01/02'; Compose create --no-build web
    $watch=[Diagnostics.Stopwatch]::StartNew(); Compose start web
    $results.ContainerId=(Compose ps -q web).Trim()
    if (-not $results.ContainerId -or (Docker inspect $results.ContainerId --format '{{.State.Running}}').Trim() -ne 'true') { throw 'Container is not running.' }
    Pass 'DEP-01' 'Application container started.'
    $results.ReadinessSeconds=Ready $watch; $watch.Stop()
    Pass 'DEP-02' "Validated HTTPS login page within $($results.ReadinessSeconds) seconds (conservative start-command-to-response measurement)."
    $results.Volume=(Get-DataVolume $results.ContainerId)
    if ($results.Volume -ne "volume:${Project}_data") { throw 'Unexpected SQLite mount.' }
    if ((Compose exec -T web id -u).Trim() -eq '0') { throw 'Container unexpectedly runs as root.' }
    Compose exec -T web sh -c 'test -w /app/data'
    $results.Runtime=@(Compose exec -T web dotnet --list-runtimes)
    if (-not ($results.Runtime -match '^Microsoft.AspNetCore.App 10\.0\.16 ')) { throw 'Expected serviced runtime missing.' }
    if (@(Compose exec -T web dotnet --list-sdks).Count -ne 0) { throw 'Runtime image unexpectedly includes SDK.' }
    Save-Result
    $step = 'Synthetic account provisioning'
    foreach ($role in @('Requester','Technician','Coordinator')) {
        $user='smoke-'+$role.ToLowerInvariant()
        Write-Host "Provision exactly: username=$user; display name=Smoke $role; role=$role. Choose a synthetic password; never paste it into shared evidence."
        Compose exec web dotnet CampusITHelpDesk.Web.dll --provision-local-account
    }
    $step = 'DEP-03'
    $requesterPassword=Read-Host 'Synthetic smoke-requester password (hidden)' -AsSecureString
    $coordinatorPassword=Read-Host 'Synthetic smoke-coordinator password (hidden)' -AsSecureString
    $requester=Sign-In 'smoke-requester' 'Requester' $requesterPassword
    $coordinator=Sign-In 'smoke-coordinator' 'Coordinator' $coordinatorPassword
    Pass 'DEP-03' 'Requester and Coordinator authenticated via actual HTTPS forms.'
    $step='DEP-04'; $title="Deployment smoke $Project"
    $form=Get-Page $requester '/Tickets/Create'
    $html=Post-Form $requester '/Tickets/Create' @{'Input.Title'=$title;'Input.Description'='Synthetic deployment verification ticket with sufficient detail.';'Input.Category'='NetworkAndConnectivity';'Input.Location'='Synthetic deployment environment';'Input.Impact'='Individual';'__RequestVerificationToken'=(Get-Hidden $form '__RequestVerificationToken')}
    $match=[regex]::Match($html,'(?is)Ticket submitted successfully\.\s*Ticket ID:\s*<strong>([0-9a-f-]{36})</strong>')
    if (-not $match.Success) { throw 'Creation confirmation missing.' }
    $ticketId=([guid]$match.Groups[1].Value).ToString(); $results.TicketId=$ticketId
    $detailPath="/Tickets/Details/$ticketId"; $details=Get-Page $requester $detailPath
    Assert-Ticket $details 'Open'; Pass 'DEP-04' "Created and retrieved ticket $ticketId."
    $step='DEP-05'; $assignPath="/Tickets/Assign/$ticketId"; $form=Get-Page $coordinator $assignPath
    $options=@([regex]::Matches($form,'(?i)<option\b[^>]*\bvalue="([0-9a-f-]{36})"') | ForEach-Object {$_.Groups[1].Value})
    if ($options.Count -ne 1) { throw 'Expected exactly one eligible synthetic technician in the clean deployment.' }
    $technicianId=([guid]$options[0]).ToString()
    $details=Post-Form $coordinator $assignPath @{'TechnicianId'=$technicianId;'ExpectedVersion'=(Get-Hidden $form 'ExpectedVersion');'__RequestVerificationToken'=(Get-Hidden $form '__RequestVerificationToken')}
    Assert-Ticket $details 'Assigned'
    if ($details -notmatch [regex]::Escape($technicianId)) { throw 'Assigned technician identity not present.' }
    $historyIds=@([regex]::Matches($details,'Entry ID:\s*([0-9a-fA-F-]{36})') | ForEach-Object {$_.Groups[1].Value} | Sort-Object)
    if ($historyIds.Count -lt 2) { throw 'Expected creation and assignment history.' }
    Pass 'DEP-05' 'Authorized assignment, technician identity and history verified.'
    $step='DEP-06'; $dash=Get-Page $coordinator '/Operations/Dashboard'
    if ($dash -notmatch 'Operational Dashboard' -or $dash -notmatch 'id="status-Assigned"[^>]*>\s*1\s*</td>') { throw 'Dashboard did not show the expected Assigned ticket count.' }
    Pass 'DEP-06' 'Authorized operational dashboard shows one Assigned ticket.'
    $step='DEP-07'; Compose restart web
    $restartWatch=[Diagnostics.Stopwatch]::StartNew(); $null=Ready $restartWatch
    if ((Compose ps -q web).Trim() -ne $results.ContainerId -or (Get-DataVolume $results.ContainerId) -ne $results.Volume) { throw 'Container or volume identity changed unexpectedly during ordinary restart.' }
    $requester=Sign-In 'smoke-requester' 'Requester' $requesterPassword
    $after=Get-Page $requester $detailPath; Assert-Ticket $after 'Assigned'
    $afterIds=@([regex]::Matches($after,'Entry ID:\s*([0-9a-fA-F-]{36})') | ForEach-Object {$_.Groups[1].Value} | Sort-Object)
    if ($after -notmatch [regex]::Escape($technicianId) -or @((Compare-Object $historyIds $afterIds)).Count) { throw 'Ticket assignment or history changed after restart.' }
    Pass 'DEP-07' 'Same ticket, assignment and history survived restart with same named volume.'
    $results['Outcome']='PASS'; Save-Result
    Write-Host "DEP-01-07: 7/7 PASS. Evidence: $evidence"
} catch {
    $results['Outcome']='FAILED'; $results['FailedCheckpoint']=$step; Save-Result
    Write-Host "STOP: $step failed. Preserve the attempt and inspect the local error/logs; do not rerun with the same project name."
    throw
} finally {
    [Net.ServicePointManager]::SecurityProtocol=$oldTls
    if ($null -ne $requesterPassword) { $requesterPassword.Dispose() }
    if ($null -ne $coordinatorPassword) { $coordinatorPassword.Dispose() }
    try { Compose logs --no-color --tail 200 web | Set-Content -LiteralPath (Join-Path $evidence 'container.log') -Encoding UTF8 } catch { Write-Warning 'Container log collection unavailable; preserve other evidence.' }
}
Write-Host 'Container, volume and local certificate retained for recovery and follow-up. No operational data modified.'
Write-Host "Private deployment directory (do not share .env/PFX): $private"
