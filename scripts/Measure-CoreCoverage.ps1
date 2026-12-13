param([Parameter(Mandatory=$true)][string]$ArchivePath)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive = (Resolve-Path -LiteralPath $ArchivePath).Path
$zip = [System.IO.Compression.ZipFile]::OpenRead($archive)
function Read-EntryBytes($Entry) {
    $stream = $Entry.Open()
    $memory = New-Object System.IO.MemoryStream
    try { $stream.CopyTo($memory); return ,($memory.ToArray()) }
    finally { $stream.Dispose(); $memory.Dispose() }
}
function Read-Xml([byte[]]$Bytes) {
    $stream = [System.IO.MemoryStream]::new($Bytes)
    try {
        $settings = New-Object System.Xml.XmlReaderSettings
        $settings.DtdProcessing = [System.Xml.DtdProcessing]::Prohibit
        $settings.XmlResolver = $null
        $reader = [System.Xml.XmlReader]::Create($stream,$settings)
        try { $doc = New-Object System.Xml.XmlDocument; $doc.XmlResolver = $null; $doc.Load($reader); return ,$doc }
        finally { $reader.Dispose() }
    } finally { $stream.Dispose() }
}
function Get-LineMap($Doc) {
    $map = [System.Collections.Generic.Dictionary[string,int]]::new([StringComparer]::Ordinal)
    foreach ($package in $Doc.SelectNodes('/coverage/packages/package')) {
        $assembly = $package.GetAttribute('name')
        foreach ($class in $package.SelectNodes('classes/class')) {
            $file = $class.GetAttribute('filename').Replace('\','/')
            foreach ($line in $class.SelectNodes('lines/line')) {
                $key = "$assembly|$file|$($line.GetAttribute('number'))"
                $hits = [int]$line.GetAttribute('hits')
                if (-not $map.ContainsKey($key) -or $hits -gt $map[$key]) { $map[$key] = $hits }
            }
        }
    }
    $root = $Doc.DocumentElement
    if ($map.Count -ne [int]$root.GetAttribute('lines-valid') -or @($map.Values | Where-Object { $_ -gt 0 }).Count -ne [int]$root.GetAttribute('lines-covered')) { throw 'Cobertura unique-line totals disagree with reported totals; inspect instrumentation before aggregating.' }
    return ,$map
}
function Get-ScopeStats($Map,[string[]]$Assemblies) {
    $keys = @($Map.Keys | Where-Object { ($_ -split '\|',3)[0] -in $Assemblies })
    $total = $keys.Count
    if ($total -eq 0) { throw "No measurable lines in $Assemblies" }
    $covered = @($keys | Where-Object { $Map[$_] -gt 0 }).Count
    [pscustomobject]@{ Covered = $covered; Total = $total; Percent = [math]::Round(100.0*$covered/$total,4) }
}
try {
    $maps = @{}; $reports = @(); $counts = @{}
    foreach ($suite in @('UnitTests','IntegrationTests')) {
        $xmlEntries = @($zip.Entries | Where-Object { $_.FullName -like "$suite/*" -and $_.Name -eq 'coverage.cobertura.xml' })
        if ($xmlEntries.Count -eq 0) { throw "Missing coverage for $suite" }
        $distinct = @{}
        foreach ($entry in $xmlEntries) {
            [byte[]]$bytes = Read-EntryBytes $entry
            $sha = [System.Security.Cryptography.SHA256]::Create()
            try { $hash = [BitConverter]::ToString($sha.ComputeHash($bytes)).Replace('-','').ToLowerInvariant() }
            finally { $sha.Dispose() }
            if (-not $distinct.ContainsKey($hash)) { $distinct[$hash] = $bytes }
        }
        if ($distinct.Count -ne 1) { throw "Expected one distinct report for $suite; cannot safely mix unrelated runs." }
        $hash = @($distinct.Keys)[0]
        $doc = Read-Xml $distinct[$hash]
        $maps[$suite] = Get-LineMap $doc
        $reports += [pscustomobject]@{ Suite=$suite; PhysicalReports=$xmlEntries.Count; DistinctReports=$distinct.Count; SHA256=$hash }
        $trx = @($zip.Entries | Where-Object { $_.FullName -like "$suite/*" -and $_.Name -like '*.trx' })
        if ($trx.Count -ne 1) { throw "Expected one TRX for $suite" }
        $test = Read-Xml (Read-EntryBytes $trx[0])
        $c = $test.SelectSingleNode("//*[local-name()='Counters']")
        $total = [int]$c.GetAttribute('total'); $passed = [int]$c.GetAttribute('passed')
        if ($total -le 0 -or $total -ne $passed -or [int]$c.GetAttribute('executed') -ne $total) { throw "Unsuccessful or incomplete TRX for $suite" }
        $counts[$suite] = $total
    }
    $unit = $maps.UnitTests; $integration = $maps.IntegrationTests
    $domain = 'CampusITHelpDesk.Domain'; $application = 'CampusITHelpDesk.Application'
    $scope = @($domain,$application)
    $unitCore = @($unit.Keys | Where-Object { ($_ -split '\|',3)[0] -in $scope })
    $integrationCore = @($integration.Keys | Where-Object { ($_ -split '\|',3)[0] -in $scope })
    if ($unitCore.Count -ne $integrationCore.Count -or @($unitCore | Where-Object { -not $integration.ContainsKey($_) }).Count -ne 0) { throw 'Domain/Application executable-line sets differ; do not merge these reports.' }
    $union = [System.Collections.Generic.Dictionary[string,int]]::new([StringComparer]::Ordinal)
    foreach ($map in @($unit,$integration)) {
        foreach ($key in $map.Keys) { if (-not $union.ContainsKey($key) -or $map[$key] -gt $union[$key]) { $union[$key] = $map[$key] } }
    }
    $files = @($union.Keys | Where-Object { ($_ -split '\|',3)[0] -in $scope } | ForEach-Object { ($_ -split '\|',3)[1] } | Sort-Object -Unique)
    $perFile = foreach ($file in $files) {
        $keys = @($union.Keys | Where-Object { ($_ -split '\|',3)[1] -ceq $file })
        [pscustomobject]@{ File = $file; Covered = @($keys | Where-Object { $union[$_] -gt 0 }).Count; Total = $keys.Count; Uncovered = @($keys | Where-Object { $union[$_] -eq 0 } | ForEach-Object { [int]($_ -split '\|',3)[2] } | Sort-Object) }
    }
    [pscustomobject]@{
        ArchiveSHA256=(Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash.ToLowerInvariant()
        Reports=$reports; UnitTests=$counts.UnitTests; IntegrationTests=$counts.IntegrationTests
        DomainUnit=(Get-ScopeStats $unit @($domain)); DomainIntegration=(Get-ScopeStats $integration @($domain)); DomainCombined=(Get-ScopeStats $union @($domain))
        ApplicationCombined=(Get-ScopeStats $union @($application)); DomainApplicationCombined=(Get-ScopeStats $union $scope)
        Files=@($perFile)
    }
} finally { $zip.Dispose() }
