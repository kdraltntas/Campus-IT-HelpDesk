# NVT-02 · Security verification

[CIHD-38](https://kadiraltintas.atlassian.net/browse/CIHD-38) · QT-02 · NFR-02 · [DOC-006 §5.2](../../docs/non-functional-requirements.md#52-nfr-02--security) · [Approved baseline and amendments](../../docs/requirements-validation-and-baseline.md)

**Local result — PASS, 18/18 scenarios.** The final Release run passed 288 unit and 496 integration cases with no failures or skips. No tested unauthorized request disclosed restricted ticket data or committed a protected change. All 12 antiforgery cases passed. The scenario count groups related tests and inspections. The 784 regression cases include other product requirements.

## Scope and method

On 15 December 2026, the Windows run used .NET SDK 10.0.405, .NET and ASP.NET Core 10.0.16, xUnit, WebApplicationFactory and isolated SQLite data. The product matches [6a23461](https://github.com/kdraltntas/Campus-IT-HelpDesk/commit/6a2346147d464f400bc0c0608e4ce61d0c2fe65a). Use this report's revision for the updated test fixtures. Restore and the seven-project Release build succeeded with zero build warnings or errors.

The [endpoint tests](../../tests/CampusITHelpDesk.IntegrationTests/Endpoints/) exercise application handlers through the test host. [Persistence tests](../../tests/CampusITHelpDesk.IntegrationTests/Tickets/) check stored changes. The tables identify the test class or method to locate in the source and TRX reports. Each row below passed.

## Scenario results

| ID | Executable check | Observed result |
| --- | --- | --- |
| SEC-01 | AuthenticationTests · `Login_ActiveSupportedAccount_ShouldGrantAccess` | All three active roles reached the authenticated dashboard. |
| SEC-02 | AuthenticationTests · `Login_InvalidOrInactiveAccount_ShouldDenyAccess` | Wrong password and unknown account gave no protected access. |
| SEC-03 | Same theory, inactive account | The account could not access the dashboard. |
| SEC-04 | AuthenticationTests · `Dashboard_AnonymousUser_ShouldRedirectToLogin` and TicketTrackingEndpointTests · `AnonymousAccess_ShouldRedirectToLogin` | Anonymous requests were redirected to login. |
| SEC-05 | TicketTrackingEndpointTests · `InaccessibleDetails_ShouldNotDiscloseOrMutate` | The other requester's details returned 404 without ticket markers or state changes. |
| SEC-06 | TicketClosureEndpointTests · `AT05_UnauthorizedOperationRejection` | Cross-owner closure and reopening were denied. Ticket and history snapshots matched. |
| SEC-07 | TicketTrackingEndpointTests · `InaccessibleDetails_ShouldNotDiscloseOrMutate` and `UnassignedTicket_EnforcesAccessRules` | The technician could not read the unassigned Bravo ticket or its history. |
| SEC-08 | TicketStartWorkEndpointTests and TicketResolutionEndpointTests · `UnauthorizedActor_ShouldNotAccessOrModify` | A different technician could neither start nor resolve the assigned ticket. |
| SEC-09 | TicketAssignmentEndpointTests · `UnauthorizedAccess_ShouldRejectGetAndPost` | A requester could not access or submit the assignment form. |
| SEC-10 | TicketClassificationEndpointTests · `UnauthorizedAccess_ShouldRejectGetAndPost` and `AssignedTechnicianEscalation_ShouldPersistWithoutCategoryOverpost` | General priority editing was denied to technicians. The separate CR-01 operation allowed eligible upward escalation only. |
| SEC-11 | TicketReopeningEndpointTests · `OperationalDashboard_NonCoordinator_DeniedWithoutDisclosure` | Requester and technician were denied operational statistics. |
| SEC-12 | AuthenticationTests and all ticket mutation suites, including `MissingOrInvalidAntiforgeryToken_ShouldRejectSubmission` | The 11 missing-token cases and one invalid-token case passed. Creation returned 400 with no tickets or history rows in either case. |
| SEC-13 | AuthenticationTests · `PasswordStorage_ShouldContainDistinctSaltedHashes` | Four distinct hashes verified for the same synthetic password. No plaintext match in the inspected fields or SQLite file. |
| SEC-14 | AuthenticationTests · `Authentication_ShouldNotExposeSecrets` and final report inspection | No tested password, stored hash or authentication cookie value in the sampled HTML or captured application logs. See the reporting correction below. |
| SEC-15 | AuthenticationTests · `Logout_ShouldTerminateAuthenticatedSession` and `Logout_RevokedCookie_ShouldNotBeReusable` | Logout terminated access and the previous session was rejected. |
| SEC-16 | TicketTrackingSecurityTests · `UserSuppliedText_ShouldBeHtmlEncoded` | List and detail HTML contained encoded text that decoded to the original title. Raw markup was absent. |
| SEC-17 | TicketCreationEndpointTests · `ValidSubmission_ShouldUseAuthenticatedOwnerAndDefaults` and AT-05 | The server retained the authenticated owner and permitted defaults. Submitted identity and role fields conferred no extra authority. |
| SEC-18 | AuthenticationTests · `Session_DeactivatedAccount_ShouldDenyAccess`, TicketTrackingSecurityTests · `DeactivatedAccount_ShouldLoseTrackingAccess` and `InvalidatedSession_ShouldRejectSubmission` | Disabling the account denied subsequent protected reads and submission. |

## Authorization matrix

[DOC-004 §7.2](../../docs/business-rules.md#72-authorization-matrix) and [CR-01/02](../../docs/requirements-change-log.md) govern these results. [Matrix_EnforcesRoleAndRelationship](../../tests/CampusITHelpDesk.UnitTests/Authorization/TicketAuthorizationTests.cs) passed 14 rows with five actor checks each (70 decisions). The three ticket-view relationships below share one resource-aware ViewTicket operation. The distinct CR-01 escalation operation adds a row. [Boundary tests](../../tests/CampusITHelpDesk.UnitTests/Authorization/TicketAuthorizationBoundaryTests.cs) cover unassigned tickets. `HttpPolicy_EnforcesRoleAccess` passed 16 cases. The HTTP and persistence suites exercise additional state, timing and ownership conditions.

| Operation | Requester | Technician | Coordinator | Endpoint evidence |
| --- | --- | --- | --- | --- |
| Create | Allow | Deny | Deny | TicketCreationEndpointTests |
| View owner's ticket | Owner | Assigned | Allow | TicketTrackingEndpointTests |
| View assigned ticket | Owner | Assigned | Allow | TicketTrackingEndpointTests |
| View another requester's ticket | Deny | Assigned | Allow | TicketTrackingEndpointTests |
| View all tickets | Deny | Deny | Allow | `List_ShouldReturnOnlyPermittedTickets` |
| Modify category | Deny | Deny | Eligible state | TicketClassificationEndpointTests |
| Modify priority | Deny | Deny | Eligible state | TicketClassificationEndpointTests |
| Escalate priority (CR-01) | Deny | Assigned, upward only | Deny | TicketClassificationEndpointTests |
| Assign | Deny | Deny | Open, unassigned | TicketAssignmentEndpointTests |
| Reassign | Deny | Deny | Eligible state | TicketReassignmentEndpointTests |
| Start work | Deny | Assigned | Deny | TicketStartWorkEndpointTests |
| Resolve | Deny | Assigned | Deny | TicketResolutionEndpointTests |
| Close manually | Owner, Resolved | Deny | Deny | TicketClosureEndpointTests |
| Reopen | Eligible owner | Deny | Deny | TicketReopeningEndpointTests |
| View history | Owner | Assigned | Allow | `Details_ShouldDisplayAuthorizedPersistedData` |
| View operational dashboard | Deny | Deny | Allow | TicketReopeningEndpointTests · AT-04 |

All grants require an active authenticated account and applicable lifecycle, version and validation checks. Coordinator classification covers Open, Assigned and In Progress. Technician escalation requires Assigned or In Progress. `IneligibleEscalation_ShouldRejectWithoutMutation` passed 11 cases. CR-02 grants no new browser permission. `AutomaticClosureWorker_Restart_ShouldCatchUpAndExposeOnlyAuthorizedReadBehavior` verifies the separate system path.

## Configuration and reporting

- [Web registration](../../src/CampusITHelpDesk.Web/Program.cs) selects ASP.NET Core cookie authentication, Identity PasswordHasher and SQLite. The authentication cookie uses HttpOnly, Secure Always and SameSite Lax. The antiforgery cookie uses HttpOnly, Secure Always and SameSite Strict. `Authentication_ShouldProtectCookiesAndCache` checks the emitted authentication cookie and no-store responses.
- [Login](../../src/CampusITHelpDesk.Web/Pages/Account/Login.cshtml.cs) sets a nonpersistent session with refresh disabled. [Session validation](../../src/CampusITHelpDesk.Infrastructure/Identity/LocalAuthenticationService.cs) uses an eight-hour lifetime. [Cookie events](../../src/CampusITHelpDesk.Web/Identity/LocalCookieEvents.cs) check the live account, session and role. [Logout](../../src/CampusITHelpDesk.Web/Pages/Account/Logout.cshtml.cs) removes the session and signs out.
- Login, logout, creation, classification, escalation, assignment, reassignment, start, resolution, closure and reopening each have a missing-token test. The error page's antiforgery exception applies to a read-only error handler. Outside Development the app uses HTTPS redirection, HSTS and a generic exception page. `HistoryFailure_ShouldReturnSafeErrorAndRollBack` verified a safe response and rollback.
- The reviewed authentication and ticket reads use EF Core LINQ predicates. [Schema initialization](../../src/CampusITHelpDesk.Infrastructure/Persistence/DatabaseSchemaInitializer.cs) uses fixed SQL and binds migration metadata as parameters. The tracked web settings contain logging, host or development options. No operational credential was found in those settings or the changed files.
- **Reporting correction.** The initial test report included a synthetic fixture password in xUnit theory names. The three login scenarios now pass a Boolean selector and construct the password inside the test. The two creation cases also use Boolean labels. The final two TRX files and three build/test logs contained none of the three checked authentication fixture password strings. Earlier local reports remain private. This check makes no claim about every historical artifact.

## Acceptance and limits

| Criterion | Evidence | Result |
| --- | --- | --- |
| AC-NFR-02-01 | SEC-01–18, role matrix and configuration inspection | PASS |
| AC-NFR-02-02 | SEC-03–11, SEC-17–18 and positive controls | PASS |
| AC-NFR-02-03 | SEC-06, SEC-08–10, SEC-12, SEC-17 and AT-05 snapshots | PASS |
| AC-NFR-02-04 | SEC-13 and Identity configuration | PASS |
| AC-NFR-02-05 | SEC-14 and final report checks | PASS |
| AC-NFR-02-06 | SEC-12 across authentication and ticket forms | PASS |
| AC-NFR-02-07 | SEC-15 and SEC-18 | PASS |

Traceability covers UR-01/03/04/06/07, SR-01/02/05/08–14/18/23 and BR-01/04/05/08/09/12. No business rule changed. This work extends regression coverage without a new core-rule TDD cycle.

SEC-16 checks returned HTML without executing a browser. SEC-18 checks access while the account is disabled. Permanent invalidation across later reactivation or role restoration, login throttling, expired-session housekeeping and concurrent provisioning remain separate follow-ups. The results apply to these synthetic workflows and sampled outputs. They do not certify production security.

## Reproduction and evidence

From a clean checkout of this revision, run the following PowerShell commands. Each run uses a fresh ignored results directory. Inspect the test counters and individual test names in the TRX files. The PR links the corresponding CI execution and artifacts.

```powershell
$results = Join-Path 'TestResults/CIHD-38' ([guid]::NewGuid().ToString('N'))
dotnet restore CampusITHelpDesk.slnx
if ($LASTEXITCODE) { throw 'Restore failed' }
dotnet build CampusITHelpDesk.slnx -c Release --no-restore
if ($LASTEXITCODE) { throw 'Build failed' }
foreach ($suite in 'UnitTests','IntegrationTests') {
    dotnet test "tests/CampusITHelpDesk.$suite" -c Release --no-build --no-restore `
        --results-directory (Join-Path $results $suite) --logger "trx;LogFileName=$suite.trx"
    if ($LASTEXITCODE) { throw "$suite failed" }
}
```

Original local records under `TestResults/CIHD-38/Final/` (SHA-256). New runs generate their own identifiers and timestamps.

| Record | SHA-256 |
| --- | --- |
| `UnitTests/UnitTests.trx` | `e8834a1e91437aed534c430bbb17a4590a73bc040cd1a993355d7dbe6d84a9cb` |
| `IntegrationTests/IntegrationTests.trx` | `087025365caa5a90a5ff9817d4655f1eb4fb140b000a846604820ea24c8fdfc4` |
