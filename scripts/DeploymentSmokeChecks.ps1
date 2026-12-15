# HTML checks shared by the Windows deployment helper and its offline regression tests.
function Assert-SmokeCurrentPage([string]$Html, [string]$Path) {
    # A coordinator sees both dashboard links. Only the active destination counts.
    $link = '<a\b(?=[^>]*\saria-current="page")(?=[^>]*\shref="' + [regex]::Escape($Path) + '")[^>]*>'
    if ($Html -notmatch $link) {
        throw "Expected the active navigation link for $Path."
    }
}

function Assert-SmokeSession([string]$Html, [string]$Role) {
    Assert-SmokeCurrentPage $Html '/Dashboard'
    if ($Html -notmatch ('<p\b[^>]*>\s*Role:\s*' + [regex]::Escape($Role) + '\s*</p>') -or
        $Html -notmatch '<form\b[^>]*\saction="/Account/Logout"') {
        throw "Authentication failed for synthetic $Role account."
    }
}

function Get-SmokeSubmittedTicketId([string]$Html) {
    # Match the success message and its own details link, never an arbitrary GUID on the page.
    $pattern = '(?i)<strong\b[^>]*>\s*Ticket submitted successfully\.\s*</strong>\s*' +
        '<div\b[^>]*>\s*Ticket ID:\s*<a\b[^>]*\shref="/Tickets/Details/(?<id>[0-9a-f-]{36})"[^>]*>\s*\k<id>\s*</a>'
    $confirmations = [regex]::Matches($Html, $pattern)
    $id = [guid]::Empty
    if ($confirmations.Count -ne 1 -or
        -not [guid]::TryParseExact($confirmations[0].Groups['id'].Value, 'D', [ref]$id) -or
        $id -eq [guid]::Empty) {
        throw 'Expected one successful submission with matching ticket ID and details link.'
    }
    return $id.ToString('D')
}

function Assert-SmokeOperationsDashboard([string]$Html) {
    Assert-SmokeCurrentPage $Html '/Operations/Dashboard'
    $cells = [regex]::Matches($Html, '(?i)<td\b[^>]*\sid="status-Assigned"[^>]*>\s*(\d+)\s*</td>')
    if ($cells.Count -ne 1 -or $cells[0].Groups[1].Value -ne '1') {
        throw 'Dashboard did not show exactly one Assigned ticket.'
    }
}
