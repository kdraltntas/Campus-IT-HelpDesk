# Requirements Change Log

This register records controlled changes to the approved initial academic MVP baseline CIHD-RB-01. The original approval, requirements snapshots and executed baseline evidence remain historical records. Approval of a change does not establish implementation or verification.

## CR-01 — Priority-Based SLA and Escalation Policy

| Attribute | Value |
|---|---|
| Request ID | CR-01 |
| Candidate | CHG-CAND-01; DEF-02, DEF-05 |
| Requester | Project author, based on prior simulated-client feedback |
| Request source | IQ-08, IQ-12, IQ-16, IQ-17; IRF-03, IRF-04; CIHD-3, CIHD-15, CIHD-16 |
| Formal request and author confirmation recorded | 2026-12-13; original stakeholder request date not established |
| Decision | Accepted for academic implementation |
| Approval evidence | Project author reports approval by Görkem Öcal, designated Simulated Client Representative, and explicitly accepts the detailed CR-01 rules. Author-attested confirmation recorded on 2026-12-13. Actual stakeholder decision date and independently authenticated approval evidence not supplied. |
| Baseline | CIHD-RB-01, DOC-015 Section 14.9 |
| Baseline implementation | `ac3b846bd2c071e57beb558aaf2ea75006c718a1` |
| Work item | [CIHD-48](https://kadiraltintas.atlassian.net/browse/CIHD-48) |
| Increment / priority | INC-05 / Must Have (High) |
| Estimated effort | 5 story points (planning estimate) |
| Planned dates | Not separately allocated; existing planned dates unchanged |
| Implementation status | Completed — CIHD-48 Done; PR #26 merged |
| Verification status | Completed — applicable pre-integration, PR CI, main CI and local post-merge regression 747/747; rendered UML author-verified |

### Previous requirement and rationale

BR-17 and SR-15 specify a uniform initial response deadline of 24 elapsed hours from creation. Priority changes preserve the deadline. BR-04 and SR-07 restrict priority modification to coordinators. Uniform response targets do not sufficiently distinguish routine requests from incidents with major operational impact. Differentiated response targets and restricted technician escalation address this concern while preserving authorization, lifecycle and historical response outcomes.

### Approved change specification

| Priority | Initial response duration |
|---|---:|
| Low | 24 elapsed hours |
| Medium (default) | 12 elapsed hours |
| High | 4 elapsed hours |
| Critical | 30 elapsed minutes |

- New tickets remain Open and Medium. The initial deadline is the original UTC creation timestamp plus the applicable duration. Calendar/business-hour rules remain deferred.
- Before the first recorded response, an actual authorized priority change recalculates the deadline from the original creation timestamp, not the change timestamp. After first response, the applicable stored deadline and response outcome remain unchanged.
- Category-only changes, unchanged priorities, assignment, reassignment, reopening and dashboard reads preserve the stored deadline. No automatic priority change is introduced.
- Active authenticated coordinators retain upward/downward priority management for Open, Assigned and In Progress tickets. Only the active authenticated currently assigned technician may strictly increase priority in Assigned or In Progress. Skipping priority levels is permitted. Technician same-priority escalation, downward escalation, category modification and unauthorized or invalid-state commands are rejected. No additional mandatory reason field is introduced.
- Unanswered tickets are overdue only strictly after the applicable deadline. Responses at or before the deadline are On Time, and later responses are Late. Overdue remains a read-time indicator; pre-response downward reprioritization can clear it. Once a response is recorded, its historical outcome cannot be altered by reprioritization.
- Existing tickets retain stored deadlines unless an actual authorized priority change occurs before the first response. No bulk recalculation is performed. Legacy and newly created tickets may consequently have different applicable durations for the same priority.
- Audit actual old/new priority and, when changed, old/new deadline, with actor and UTC timestamp. Commit ticket, renewed version and history atomically. Revalidate live actor, assignment and expected version. Invalid, unauthorized, stale or failed commands preserve stored ticket data and history.
- No new lifecycle status, notification service, business-hour calendar, automatic closure or technician category/assignment authority is introduced.

### Impact and traceability

UR-02/03/05/08; SR-02/04/07/15/18/19/23 (revision as applicable); SR-11/16/17/20/21 (regression); BR-04/17 (revised); BR-10/11/12/18/20/21 (retained or extended as applicable); NFR-02/03/05 (affected verification, unchanged thresholds). Update DOC-004/005/007/013/014/015, applicable editable and rendered UML and README. Preserve CIHD-RB-01, historical test reports and TDD-06 revisions. Reuse the existing architecture, stored deadline and response evaluator; no schema change anticipated, subject to implementation inspection.

### Acceptance criteria and verification plan

AC-CR-01-01–13 are specified in CIHD-48: default deadline, all priority durations, pre-response recalculation, post-response preservation, coordinator permissions, valid technician escalation, rejection rules, timing boundaries, lifecycle invariants, atomic audit, failure/concurrency integrity, authorized presentation and legacy compatibility. Focused verification evidence is recorded below; final regression, integration and closure remain pending.

TDD-CR-01-A covers revised SLA behavior; TDD-CR-01-B covers controlled technician escalation. Identify obsolete expectations including AC-SR-07-03/05, AC-SR-15-01–03, AC-US-12-01/09 and TV-19/36/46/52. Preserve existing revisions, explicitly document intentionally revised expectations, and execute focused domain, persistence, HTTP and acceptance tests and full Release regression. Revalidate current account/assignment and concurrency, including competing start-work and priority changes, reassignment and escalation, and history-write rollback. Record actual RED/GREEN/REFACTOR evidence, review, PR/main CI and merge verification after execution. No completed post-baseline change is claimed at this preparation checkpoint.

### TDD-CR-01-A — Domain SLA evidence

- RED: `d2ce9c1d319c82b4c887f4242f4b024c92855850`; eight SLA cases compiled; six expected assertion failures and two passes. Local TRX: `TestResults/CIHD-48/RedA/cihd-48-sla-red.trx`.
- Initial GREEN attempt: all eight unchanged SLA tests passed, but the Release unit regression returned 241/250 passed. Nine failures came from two legacy test methods (one assignment case and eight reassignment theory cases). Both fixtures explicitly reprioritize to Critical before assignment. Their superseded 24-hour assertions were incorrectly replaced with the Medium 12-hour default instead of the applicable Critical 30-minute deadline. Local TRX: `TestResults/CIHD-48/GreenA/cihd-48-sla-green.trx`. This was a local test-expectation defect, not a failed CI run.
- GREEN recovery: corrected only the two literal deadline expectations to creation + 30 minutes. Existing state-preservation, history and authorization assertions and all eight original RED tests were retained. The unchanged eight SLA cases passed within the Release unit regression (250/250 passed). Local TRX: `TestResults/CIHD-48/GreenA-Recovery/cihd-48-sla-green-recovery.trx`. This is local unit evidence, not integration, CI or release verification.
- Intentionally superseded unit expectations: TicketCreationTests (default 12h); TicketAssignmentTests and TicketReassignmentTests (preserve the applicable Critical 30-minute deadline); TicketClassificationTests (pre-response reprioritization and deadline audit); TicketResponseDeadlineTests (priority-specific applicable deadline, preserved lifecycle and strict-boundary checks). Original assertions remain in the baseline revision. Evaluator-only fixtures with explicit stored deadlines remain valid.
- Implementation: central private elapsed-time deadline calculation in Ticket; pre-response priority changes create ModifyResponseDeadline history only when the stored deadline changes; existing classification history and version behavior reused. No separate REFACTOR revision required for this change. Controlled escalation, persistence/HTTP verification, normative documentation updates and full regression remain pending.

### TDD-CR-01-B — Controlled escalation RED

- Starting revision: `afd69e8c75e939da0ff223aebd234a818d52da3b`; GREEN A evidence retained. No additional SLA regression run was required before this focused cycle.
- Added a distinct EscalatePriority authorization operation, without a permission grant, and a fail-closed domain method contract solely to compile the RED tests. No operational escalation behavior or endpoint is enabled.
- Focused Release tests: 36 cases, 8 expected assertion failures, 28 passes. Failures: six valid assigned-technician escalation cases, invalid-priority exception contract, and the new authorization matrix row. Passing denial tests are not evidence of implemented escalation guards until GREEN. Local TRX: `TestResults/CIHD-48/RedB/cihd-48-escalation-red.trx`.
- AC-CR-01-03/04/06/07/10/11/13: verify upward escalation, original creation-based deadlines (including a synthetic legacy stored deadline), frozen first-response outcome, invalid-state/actor/priority rejection and history. Existing coordinator ModifyPriority/ModifyCategory permissions are unchanged. Application service, persistence concurrency, HTTP/UI and full regression verification remain pending.

### TDD-CR-01-B — Controlled escalation GREEN

- RED revision: `91311f8b9cdf62e5fd90cd04554f4ae7d1103764`; focused Release run compiled and produced eight expected assertion failures and 28 passes. Original RED B tests and report retained.
- GREEN: implemented the distinct assigned-technician authorization grant and guarded domain escalation (active eligible technician, current assignment, Assigned/In Progress, defined and strictly higher priority). Coordinator classification authority remains unchanged. Reused ChangeClassification with the current category to apply priority, applicable deadline, audit history and version changes consistently; no separate REFACTOR revision is required at this checkpoint.
- Unchanged focused RED B cases: 18/18 escalation and 18/18 authorization cases passed. Original SLA cases: 8/8 passed. Full Release unit regression: 270/270 passed. Local TRX: `TestResults/CIHD-48/GreenB/cihd-48-escalation-green.trx`.
- Domain and authorization-policy evidence only. The application command, transactional persistence with live actor/assignment checks, HTTP/UI, legacy database verification, acceptance regression and normative documentation remain pending. CR-01 and CIHD-48 remain In Progress. No deployment, CI, merge or release verification is claimed.

### Cross-layer implementation and focused verification

- GREEN B revision: `c989b15`. Application classification service exposes a separate technician escalation command; the infrastructure store revalidates live account role/activity, original ticket revision and relationship inside a serializable transaction. The versioned, antiforgery-protected Escalate page and conditional Details action preserve Coordinator-only Classify. No schema or dependency change.
- Focused local Release verification: 49/49 cases passed, including 15 new integration cases (authorized escalation before/after first response, invalid targets, live account deactivation, competing start-work and reassignment, audit rollback, legacy deadlines, HTTP overposting, wrong roles and antiforgery). TRX: `TestResults/CIHD-48/CrossLayer/cihd-48-cross-layer.trx`. Results are local execution evidence, not CI.

### Intentional baseline-test supersession and documentation synchronization

- Creation persistence/HTTP/tracking assertions now expect default Medium creation + 12h; assignment/reopening tests preserve the applicable Medium deadline. Classification tests distinguish pre-response deadline recalculation and extra audit from post-response preservation.
- AT-04/dashboard fixtures now derive creation from independent priority duration literals and the scenario deadline. The Critical tie uses the actual 30-minute duration. Existing exact-boundary, ordering, workload, history and non-mutation assertions remain. Original baseline tests are retained in Git.
- Controlled overlays in DOC-004/005/007/013/014/015 preserve the initial approval and historical content while making approved CR-01 the effective rule. README current descriptions updated. Existing UML-01/02/05 editable sources updated; rendered exports and visual validation remain required. UML-03/04 unchanged. No separate REFACTOR needed for the two core cycles.
- Final Release unit/integration regression, rendered UML confirmation, technical review, required PR/main CI, merge and closure remain pending until evidence exists.

### Pre-integration regression and AT-02 recovery

- Release solution build passed. Initial regression: 270/270 unit and 476/477 integration cases passed; the sole failure was AT02_CompleteTechnicianAssignmentAndResolutionWorkflow, which still asserted the original Medium deadline after a real coordinator change to High. Local reports: `TestResults/CIHD-48/ReleaseRegression/cihd-48-unit.trx` and `TestResults/CIHD-48/ReleaseRegression/cihd-48-integration.trx`.
- Root cause: superseded AT-02 expectation under CR-01, not an observed production SLA failure. The test now asserts initial Medium +12h, High +4h from original creation, preservation through assignment/start/resolution, and nine audit entries including the actor, timestamp and old/new deadline. Original workflow and authorization assertions retained. No production or unit-test changes made during this recovery.
- Recovery: integration Release build passed; all 477 integration cases passed, including AT-02. New report: `TestResults/CIHD-48/ReleaseRegression-AT02-Recovery/cihd-48-integration-recovery.trx`. The unchanged 270/270 unit result is reused; applicable total 747/747, not a single new run. Failed report retained. Local test-expectation recovery is not failed CI evidence. PR/main CI, rendered UML verification and release readiness remain pending.

### Rendered UML verification

- UML-01, UML-02 and UML-05: editable and rendered SVG pairs updated; XML and visible label checks passed. The project author confirmed visual inspection and local diff review before integration (author-attested self-verification, not independent review). UML-03/04 unchanged. No executable changes or additional test runs for export-only synchronization.

### CR-01 closure

PR [#26](https://github.com/kdraltntas/Campus-IT-HelpDesk/pull/26) merged at `6fe0b9abfa1d93883a4e1f64ef747370f976ae6d`; CIHD-48 Done. Required [PR CI #50](https://github.com/kdraltntas/Campus-IT-HelpDesk/actions/runs/49128252055) and [main CI #51](https://github.com/kdraltntas/Campus-IT-HelpDesk/actions/runs/49128636453) each passed 747/747. Author-reported local post-merge 747/747, clean synchronized main, both feature branches removed; review and checklists recorded in PR. Historical pending statements above remain checkpoints. Project-wide coverage and release verification remain separate.

## CR-02 — Automatic Closure of Unconfirmed Resolved Tickets

| Attribute | Value |
|---|---|
| Request ID | CR-02 |
| Candidate | CHG-CAND-02; DEF-06 |
| Requester | Project author, based on simulated-client feedback |
| Request source | IQ-04, FB-09, IRF-07 |
| Formal request and author confirmation recorded | 2026-12-13; original stakeholder request and actual stakeholder decision dates not established |
| Decision | Accepted for academic implementation |
| Approval evidence | Project author explicitly accepts the detailed CR-02 policy and reports approval by Görkem Öcal, designated Simulated Client Representative. Author-attested, not independently authenticated or signed. |
| Baseline | CIHD-RB-01 + CR-01; `6fe0b9abfa1d93883a4e1f64ef747370f976ae6d` |
| Work item | [CIHD-49](https://kadiraltintas.atlassian.net/browse/CIHD-49) |
| Increment / priority | INC-05 / Must Have (High); previous candidate Could Have |
| Estimated effort | 5 story points (planning estimate) |
| Planned dates | Not separately allocated; existing planned dates unchanged |
| Implementation status | Completed — CIHD-49 Done; PR #27 merged |
| Verification status | Completed — local pre/post-merge and PR/main CI 783/783; rendered UML author-verified |

### Previous requirement and rationale

BR-09 and SR-13 require requester confirmation; AC-SR-13-06 excludes automatic closure. Unconfirmed Resolved tickets may accumulate indefinitely. CR-02 adds system-initiated closure without shortening the inclusive reopening window. The feedback estimate about user behavior is not treated as measured evidence.

### Approved change specification

- Automatic closure is restricted to Resolved tickets with a valid latest resolution timestamp, strictly more than 72 elapsed hours after that timestamp (UTC). Missing/future timestamps and all other states are ineligible. Exactly 72 hours remains eligible for reopening if existing guards hold; each new resolution starts a new window.
- Manual closure and reopening authorization remain unchanged. Account inactivity or role ineligibility does not block automatic closure. Closed remains terminal. No new operational role, login, HTTP mutation route or status.
- Preserve ownership, assignment, creation, classification, first response, CR-01 SLA, resolution information and history. Set ClosedAtUtc to the actual successful operation time, renew Version once; exactly one AutoCloseTicket audit entry with null ActorId (System), UTC timestamp, Resolved/Closed old/new values. Ordinary user operations retain a valid user actor and FK. Enforce the system-only null actor invariant in domain and database.
- Use a scoped internal service, injected TimeProvider and BackgroundService: immediate startup after DB initialization, 60-second default interval, fresh scope per execution, persisted candidates re-evaluated after restart. Do not backdate closure or guarantee execution while stopped. Filter by status in SQLite; evaluate elapsed time in application and revalidate current persisted revision, status and latest resolution in the write transaction. Atomic ticket/history persistence; stale/conflicting operations rejected, failures rolled back and retried on a subsequent execution, duplicate processing idempotent.
- Versioned migration makes audit actor nullable with an operation-specific constraint and preserves existing data and foreign key integrity. No notifications, external dependencies or changes to CR-01 policy.

### Impact and verification plan

UR-03/06/07/08; SR-10/13/18 revised; SR-02/05/14/19/20/23 regression; BR-07/09/11 revised; BR-12/16/17/18/21 retained; NFR-02/03/05/06 thresholds unchanged. AC-CR-02-01–16 in CIHD-49 cover strict boundary, state/timestamp rejection, audit and data preservation, manual operations, latest resolution, concurrency, rollback, idempotence, restart, internal authorization, authorized presentation and migration preservation. Explicitly supersede AC-SR-13-06 and incompatible initial-baseline statements; retain prior evidence. Update DOC-004/005/007/013/014/015, README and affected editable/rendered UML-01/02/05; inspect UML-04. Regression AT-01–05. Dependencies CIHD-32/33/48 Done. Risks: migration, SQLite timing, competing commands, worker test isolation and restart handling. TDD-CR-02 covers domain rules first; integration tests cover real SQLite, service, worker, migration and HTTP read behavior.

### TDD-CR-02 RED

- Starting revision: `6fe0b9abfa1d93883a4e1f64ef747370f976ae6d`. Added fail-closed compile-time domain contracts only; no operational automatic closure enabled.
- Focused Release compilation passed; 18 cases, 6 expected assertion failures and 12 passes. Failures demonstrate missing strict-expiry eligibility, valid automatic closure, subsequent resolution and repeat-closure behavior. Passing denial cases alone do not establish implemented guards. Local TRX: `TestResults/CIHD-49/Red/cihd-49-auto-closure-red.trx`. GREEN and cross-layer verification pending.

### TDD-CR-02 GREEN

- RED revision: `a186f21a951aa64763f82abd64357fe380c69d3a`; 18 focused cases compiled, with six expected assertion failures and 12 passes. Original test source and TRX preserved.
- GREEN: implemented strict elapsed-time eligibility from the latest resolution, guarded automatic closure, actual UTC closure timestamp, one renewed version, and a single AutoCloseTicket history entry. Nullable history actor denotes System only for automatic closure; all ordinary history construction requires a nonempty user identifier. The read contract carries the same nullable actor type. Existing manual close/reopen rules and CR-01 response behavior are unchanged. No separate refactor required at this checkpoint.
- All 18 unchanged RED cases and the full Release unit suite (288/288) passed. Local TRX: `TestResults/CIHD-49/Green/cihd-49-auto-closure-green.trx`.
- This is domain and unit verification only. No system closure is scheduled or exposed; the database model/schema migration and check constraint, System actor UI, internal application service, transactional store, worker, migration/restart tests and full integration regression remain pending. Do not deploy this intermediate revision or interpret the unit result as database compatibility or AC-CR-02-01–16 completion.

### CR-02 persistence and migration verification

- Internal application sweep and dedicated transactional SQLite store implemented. Each attempt rechecks the current version, status and latest resolution in a serializable transaction and samples the controlled clock immediately before the guarded domain operation. Failed transactions roll back; the next sweep can retry. No external command or scheduler is registered at this checkpoint.
- Versioned AllowSystemAuditActor migration retains the user foreign key and enforces the operation-specific nullable actor constraint. Downgrade is explicitly unsupported: restore a verified pre-upgrade backup rather than invent an actor or discard system history. Isolated migration tests verify upgrade and existing history preservation; operational data has not been migrated by these checks.
- Focused Release verification: 15 new persistence cases and four existing migration cases, 19/19 passed. Local report: `TestResults/CIHD-49/Persistence/cihd-49-persistence.trx`. Release build log and model snapshot check retained. Worker, authorized UI, full regression and normative documentation remain pending.

### CR-02 hosted execution and HTTP verification

- Registered the internal scoped service/store and a hosted worker that runs immediately after initialization and then every 60 seconds, using TimeProvider, a fresh scope and subsequent-sweep retry. Scheduling defaults to enabled; AutomaticClosure:Enabled=false explicitly isolates existing HTTP fixtures or permits maintenance. No operational role or HTTP automatic-close command was added.
- Authorized details display System and automatic closure explanation; coordinator dashboard uses existing persisted state aggregation. Three dedicated hosted integration cases use the real worker and a manually triggered timer, including inclusive boundary, restarted worker catch-up, authorized/denied HTTP reads, absent automatic-close route, rollback and retry. The ordinary test hosts explicitly disable the scheduler; their original assertions are otherwise unchanged.
- Corrected xUnit2003 in the automatic closure unit tests by replacing Assert.Equal<Guid?>(null, entry.ActorId) with the equivalent Assert.Null(entry.ActorId), after the original unchanged RED/GREEN evidence had already been established. No rule or expectation changed; original commits/reports retained. Focused Release results: 18/18 unit passed (analyzer correction; reused unchanged evidence). The initial hosted run passed 2/3; the restart test expected only HTTP 404 for a POST to the nonexistent automatic-close route but received HTTP 405. Corrected the test to accept only 404 or 405 for POST, retain strict GET 404 and inspect registered route patterns for absence of AutoClose, retain all authorization, dashboard and database snapshot assertions. No production change. Recovery: 3/3 hosted cases passed. Original failure report retained in `TestResults/CIHD-49/Worker/`; new report in `TestResults/CIHD-49/Worker-Recovery/cihd-49-worker-recovery.trx`. This is local test-expectation recovery, not failed CI evidence.
- Full regression, controlled requirements overlays, editable/rendered UML, review and integration remain pending.

### CR-02 requirements and model synchronization

- Controlled overlays in DOC-004/005/007/013/014/015 supersede conflicting initial/CR-01 exclusions while preserving baseline decisions and original evidence. README documents scheduler behavior, configuration, migration and backup-based rollback. UML-01/02/05 editable models updated; matching SVG exports and visual confirmation pending. UML-03/04 reviewed and unchanged. TR-07 is an alternative trigger on the existing Resolved-to-Closed transition, not a new status. No new external use case actor.

### CR-02 final local Release regression

- Release build and full unit/integration regression passed: 288/288 unit, 495/495 integration, 783/783 aggregate, no skipped cases. Reports: `TestResults/CIHD-49/ReleaseRegression/cihd-49-unit.trx` and `cihd-49-integration.trx`. Prior RED/GREEN, persistence, analyzer and hosted failure/recovery reports retained. Rendered UML, final review and PR/main CI remain pending.

### CR-02 rendered UML verification

- UML-01/02/05 editable and rendered pairs updated; XML and visible-label checks passed. Project author confirmed local diff and visual inspection (author-attested, not independent review). UML-03/04 unchanged. No executable changes or test rerun for export-only synchronization.

### CR-02 integration and closure

- PR #27 merged at 931556394af885bbf49992956a02eaee95080c15; exact-revision [PR CI #52](https://github.com/kdraltntas/Campus-IT-HelpDesk/actions/runs/49135103275) and [main CI #53](https://github.com/kdraltntas/Campus-IT-HelpDesk/actions/runs/49135660533) passed 783/783, zero warnings/errors/failures/skips. Local post-merge regression 783/783; AT-02–05 and all three hosted worker tests passed. Branch cleanup, synchronized main, clean tree and retained reports confirmed; [CIHD-49 Done](https://kadiraltintas.atlassian.net/browse/CIHD-49?focusedCommentId=10260). Author technical self-review and technical inspection, not independent approval. Local hosted recovery is not failed CI evidence. Maintenance-disabled details wording remains a nonblocking limitation; operational rollback and release verification separate.
