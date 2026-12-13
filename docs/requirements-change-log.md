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
| Implementation status | In Progress — TDD preparation |
| Verification status | Pending; no completed implementation or regression claimed |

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

AC-CR-01-01–13 are specified in CIHD-48: default deadline, all priority durations, pre-response recalculation, post-response preservation, coordinator permissions, valid technician escalation, rejection rules, timing boundaries, lifecycle invariants, atomic audit, failure/concurrency integrity, authorized presentation and legacy compatibility. All remain pending verification.

TDD-CR-01-A covers revised SLA behavior; TDD-CR-01-B covers controlled technician escalation. Identify obsolete expectations including AC-SR-07-03/05, AC-SR-15-01–03, AC-US-12-01/09 and TV-19/36/46/52. Preserve existing revisions, explicitly document intentionally revised expectations, and execute focused domain, persistence, HTTP and acceptance tests and full Release regression. Revalidate current account/assignment and concurrency, including competing start-work and priority changes, reassignment and escalation, and history-write rollback. Record actual RED/GREEN/REFACTOR evidence, review, PR/main CI and merge verification after execution. No completed post-baseline change is claimed at this preparation checkpoint.
