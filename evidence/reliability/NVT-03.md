# NVT-03 · Reliability and data integrity

[CIHD-39](https://kadiraltintas.atlassian.net/browse/CIHD-39) · QT-03 · NFR-03 · [DOC-006 §5.3](../../docs/non-functional-requirements.md#53-nfr-03--reliability-and-data-integrity) · [Effective requirements](../../docs/requirements-validation-and-baseline.md)

**PASS in the local Release run.** All eight scenarios passed ten independently prepared cases each. Across those 80 cases the tests observed zero integrity violations, successful stale writes, duplicate current assignments or partial ticket/history transactions. The final suite passed 288 unit and 555 integration cases, including these 80. No cases failed or were skipped.

## Observed results

Each row identifies the xUnit method in the linked files below. Each case uses a unique SQLite file, fresh accounts and new ticket identifiers where applicable. The result counts come from the final integration TRX, with ten distinct test names and execution IDs per method.

| ID | Result | Test method | Checked outcome |
| --- | --- | --- | --- |
| REL-01 | 10/10 | `InvalidInput_ShouldRejectWithoutPersistence` | Missing, invalid or duplicate mandatory fields returned validation errors. No ticket or creation history was stored. |
| REL-02 | 10/10 | `UnauthorizedActor_ShouldNotReadOrAssign` | Anonymous, unauthorized, inactive, unauthenticated or inconsistent actors obtained no assignment details. Assignment returned Forbidden and the original ticket, version and history were unchanged. |
| REL-03 | 10/10 | `ConcurrentAssignments_ShouldCommitOnlyOneWinner` | Two eligible technicians competed for one Open ticket. Each pair returned one Success and one Conflict. The saved ticket matched the winner, with one assignee, a renewed version, the original creation entry and exactly the two winning audit entries. |
| REL-04 | 10/10 | `ConcurrentClosureAndReopening_ShouldCommitOnlyOneWinner` | Closure and reopening of the same Resolved revision produced one Success and one Conflict. The winner alone determined the new version and Closed or In Progress state. The original history remained intact and only the winning transition was appended. |
| REL-05 | 10/10 | `ClassificationAfterAssignmentSnapshot_ShouldCauseConflict` | A classification change committed before a prepared assignment. The stale assignment returned Conflict. The ticket remained Open and unassigned, with the winning version, High priority, four-hour deadline and four expected history entries. |
| REL-06 | 10/10 | `HistoryInsertFailure_ShouldRollbackEntireAssignment` | A controlled SQLite trigger rejected the required status entry. The operation returned PersistenceFailure. The original ticket and history matched the pre-operation snapshot and a second save wrote nothing. Removing the trigger allowed one successful retry with the original version. |
| REL-07 | 10/10 | `InvalidNote_ShouldNotPersist` | Null, blank, short and Unicode boundary cases returned InvalidInput. The original In Progress state, resolution fields, version and history were preserved. |
| REL-08 | 10/10 | `Restart_ShouldRetainCommittedTicketAndHistory` | After an authenticated creation and controlled host restart, a fresh session retrieved the same ticket by ID. Its full stored state and creation entry matched the pre-restart snapshot. |

## Method and limits

- [Creation and restart](../../tests/CampusITHelpDesk.IntegrationTests/Endpoints/TicketCreationEndpointTests.cs) use the application through WebApplicationFactory. REL-08 disposes the client and first application host, then starts a new host using the same file with connection pooling disabled. A fresh client signs in, retrieves the details page and checks the ticket and history. The automatic closure worker is disabled for isolation. This measures an orderly application-host restart within the test process. Crash recovery, power loss and operating system restart are outside the procedure.
- [Assignment, stale writes and rollback](../../tests/CampusITHelpDesk.IntegrationTests/Tickets/TicketAssignmentPersistenceTests.cs), [closure versus reopening](../../tests/CampusITHelpDesk.IntegrationTests/Tickets/TicketReopeningPersistenceTests.cs) and [resolution](../../tests/CampusITHelpDesk.IntegrationTests/Tickets/TicketResolutionPersistenceTests.cs) use the real EF Core SQLite provider with foreign keys enabled and pooling disabled. The store fixtures create the current schema. The application host runs normal schema initialization.
- In REL-03 and REL-04 two independent contexts load the same expected version and prepare both changes before either save. [The shared gate](../../tests/CampusITHelpDesk.IntegrationTests/Reliability.cs) releases both asynchronous saves together. SQLite serializes writers. The tests accept either winner and require one explicit conflict. A fresh context checks the result. The rejected context must have detached the losing ticket and must save zero changes. Separate ordered controls cover both closure-first and reopening-first outcomes outside the 80 cases. No scheduler fairness or throughput claim is made.
- The first response and deadline survive REL-04. The pre-response classification change in REL-05 follows the [CR-01 deadline policy](../../docs/requirements-change-log.md). REL-04 exercises manual owner actions inside the reopening window. Separate CR-02 tests cover automatic closure. The injected REL-06 failure is an expected test condition. All eight methods use isolated synthetic data and require no operational database.

## Acceptance and traceability

| Criterion | Evidence | Result |
| --- | --- | --- |
| AC-NFR-03-01 | REL-01 through REL-08 | PASS |
| AC-NFR-03-02 | Ten independent cases per scenario with fresh database reads | PASS |
| AC-NFR-03-03 | REL-03, REL-04 and REL-05 conflict outcomes and winning versions | PASS |
| AC-NFR-03-04 | REL-02, REL-03, REL-05 and REL-06 assignment state and history | PASS |
| AC-NFR-03-05 | REL-06 rollback, empty subsequent save and successful retry | PASS |
| AC-NFR-03-06 | REL-01 through REL-07 history counts, snapshots or winning entries | PASS |
| AC-NFR-03-07 | REL-08 authenticated retrieval and stored state equality after restart | PASS |

UR-04/06/07 · SR-08–14/18/19/23 · [BR-06/07/11/12/16–18](../../docs/business-rules.md). The tests exercise existing behavior. No core business rule changed and no new business-rule TDD cycle is claimed.

## Reproduction and retained evidence

The local run on 15 December 2026 used Windows, SDK 10.0.405 and Release configuration. The product is unchanged from [d65e36e](https://github.com/kdraltntas/Campus-IT-HelpDesk/commit/d65e36eb7d6fbbbad82f5ccc27b7d1eacc2c751b). Use the revision containing this report for the test fixtures. The initial focused run passed 80/80. After strengthening history comparisons, actor cases and the rollback retry, the full Release build had zero warnings or errors. The final full regression results above are authoritative. No failed test required a product correction.

Run from the repository root in PowerShell. For a focused check, pass `--filter "Reliability~REL-"` to the integration test invocation only. The full run below includes the ordered controls.

```powershell
$results = Join-Path 'TestResults/CIHD-39' ([guid]::NewGuid().ToString('N'))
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

The original local records are under `TestResults/CIHD-39/Regression/`. Use the recorded hashes to identify those files. Each new run creates distinct execution IDs and timestamps. The pull request links the CI results for the submitted revision.

| Record | SHA-256 |
| --- | --- |
| `UnitTests/UnitTests.trx` | `2fc0e2dcc6a88c19f534f54aa467f5eabfc41594580f7991537dde489b039dac` |
| `IntegrationTests/IntegrationTests.trx` | `acb7820c15fbd67dc1caa1f7355be40d354b541db6d244a364c896465b577923` |
