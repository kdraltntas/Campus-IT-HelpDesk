# Run without Docker, credentials or certificate changes from either Windows PowerShell or pwsh.
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '../../scripts/DeploymentSmokeChecks.ps1')

function Assert-SmokeRejection([string]$Case, [scriptblock]$Check) {
    try {
        & $Check | Out-Null
    } catch {
        # Only an intentional assertion failure counts. Binding and parser errors must fail the test.
        if ($_.Exception -is [Management.Automation.RuntimeException] -and
            $_.FullyQualifiedErrorId -eq $_.Exception.Message) { return }
        throw
    }
    throw "Accepted invalid response: $Case"
}

$navigation = '<a aria-current="page" href="/Dashboard">Dashboard</a>'
$logout = '<form method="post" action="/Account/Logout"></form>'
$session = $navigation + '<p class="mb-0">Role: Requester</p>' + $logout
Assert-SmokeSession $session 'Requester'
Assert-SmokeSession ($session.Replace('Requester', 'Coordinator')) 'Coordinator'
Assert-SmokeRejection 'login page' { Assert-SmokeSession '<form action="/Account/Login"></form>' 'Requester' }
Assert-SmokeRejection 'wrong role' { Assert-SmokeSession $session 'Coordinator' }
Assert-SmokeRejection 'missing sign-out' { Assert-SmokeSession ($session.Replace($logout, '')) 'Requester' }

$id = '3e53be24-b957-4357-91b0-27859b5d9aac'
$confirmation = @'
<div class="confirmation" role="status">
    <strong>Ticket submitted successfully.</strong>
    <div class="small">Ticket ID: <a href="/Tickets/Details/3e53be24-b957-4357-91b0-27859b5d9aac">3e53be24-b957-4357-91b0-27859b5d9aac</a></div>
</div>
'@
if ((Get-SmokeSubmittedTicketId $confirmation) -ne $id) { throw 'Incorrect submission ID.' }
Assert-SmokeRejection 'link without successful submission' {
    Get-SmokeSubmittedTicketId ($confirmation.Replace('submitted successfully', 'assignment failed'))
}
Assert-SmokeRejection 'wrong link target' {
    Get-SmokeSubmittedTicketId ($confirmation.Replace("/$id", '/3e53be24-b957-4357-91b0-27859b5d9aad'))
}
Assert-SmokeRejection 'malformed GUID' { Get-SmokeSubmittedTicketId ($confirmation.Replace($id, ('a' * 36))) }
Assert-SmokeRejection 'empty GUID' { Get-SmokeSubmittedTicketId ($confirmation.Replace($id, [guid]::Empty.ToString())) }
Assert-SmokeRejection 'duplicate success' { Get-SmokeSubmittedTicketId ($confirmation + $confirmation) }

$operations = '<a href="/Operations/Dashboard" aria-current="page">Operations Dashboard</a>'
$cell = '<td id="status-Assigned" class="text-end">1</td>'
Assert-SmokeOperationsDashboard ($operations + $cell)
Assert-SmokeRejection 'inactive navigation link' {
    Assert-SmokeOperationsDashboard ($navigation + $operations.Replace('aria-current="page"', '') + $cell)
}
Assert-SmokeRejection 'wrong status' { Assert-SmokeOperationsDashboard ($operations + $cell.Replace('Assigned', 'Open')) }
Assert-SmokeRejection 'zero assignments' { Assert-SmokeOperationsDashboard ($operations + $cell.Replace('1', '0')) }
Assert-SmokeRejection 'wrong count' { Assert-SmokeOperationsDashboard ($operations + $cell.Replace('1', '10')) }
Assert-SmokeRejection 'duplicate count' { Assert-SmokeOperationsDashboard ($operations + $cell + $cell) }
Write-Output 'Deployment smoke HTML checks passed.'
