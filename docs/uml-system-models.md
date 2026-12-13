# Campus IT Help Desk
## UML System Models

## Controlled change overlay — CR-02

**Effective approved requirements:** CIHD-RB-01 + CR-01 + [CR-02 — Automatic Closure of Unconfirmed Resolved Tickets](requirements-change-log.md#cr-02--automatic-closure-of-unconfirmed-resolved-tickets) ([CIHD-49](https://kadiraltintas.atlassian.net/browse/CIHD-49)). This later delta takes precedence over incompatible initial-baseline and CR-01 statements excluding automatic closure. Earlier versions, approvals, planned dates and evidence remain historical; all unaffected rules (including the CR-01 SLA policy) remain effective. Implementation and verification status are tracked separately in the change log.

| Model | CR-02 delta |
|---|---|
| UML-01 | Internal scheduled behavior annotated inside the application boundary; not a new external actor, operational role, or user-invocable use case. UC06/07/15 and all existing associations remain unchanged. |
| UML-02 | Add conceptual canAutoClose(nowUtc) and autoClose() operations; history actor multiplicity 0..1 (absence only for AutoCloseTicket / System). Existing user ownership and assignment associations retained. |
| UML-03 | Assignment sequence unchanged; automatic closure is not an assignment operation. |
| UML-04 | Reviewed reopening sequence: inclusive 0–72h guard, terminal-state rejection and concurrent closure/version conflict already model the relevant alternatives. No behavior change or re-export required. |
| UML-05 | Keep TR-05 manual closure; add TR-07 alternative trigger on Resolved to Closed, internal worker and elapsed >72h guard. Same terminal state; preserve response/resolution, atomic history and version. |

TR-07 / internal scheduled behavior: UR-07, SR-10/13/18/19/23, BR-07/09/11/12/16, AC-CR-02-01–14/16. Authorized presentation: SR-05/20, AC-CR-02-15. Updated editable UML-01/02/05 require corresponding SVG export and author visual verification before integration. Original baseline diagrams remain in Git history.

---

## Controlled change overlay — CR-01

**Effective approved requirements:** initial baseline CIHD-RB-01 plus [CR-01 — Priority-Based SLA and Escalation Policy](requirements-change-log.md#cr-01--priority-based-sla-and-escalation-policy) (CIHD-48). The original document version, planned dates, initial approval, and baseline content below are retained as historical records. Where the following delta conflicts with the original baseline, the approved CR-01 specification takes precedence; all unaffected requirements remain applicable. Implementation, regression and integration status are tracked separately in the change log.

| Model | CR-01 delta |
|---|---|
| UML-01 | Add UC15 — Escalate Priority, associated only with IT Technician, constrained to active current assignee, Assigned/In Progress and strictly higher priority. UC11 remains Coordinator authority. |
| UML-02 | Add conceptual escalatePriority() operation. Medium creation + 12h, Low 24h / High 4h / Critical 30min; actual pre-response priority change recalculates from creation; first response freezes deadline and outcome. Existing domain associations and values remain unchanged. |
| UML-03 | Assignment sequence remains valid: assignment preserves the applicable stored deadline. No role or lifecycle change. |
| UML-04 | Reopening sequence remains valid: stored deadline and response preserved; no change to inclusive 72-hour window. |
| UML-05 | TR-01 initializes Medium creation + 12h. Coordinator classification and technician escalation are state-preserving; deadline changes only for actual eligible pre-response priority changes. No additional lifecycle states or transitions. |

UC15 traceability: UR-03/05, SR-02/07/15/18/19/23, BR-04/11/12/17, AC-CR-01-03–07/10/11. Updated editable Draw.io and corresponding rendered SVG artifacts for UML-01/02/05 are the current conceptual models. The original diagram versions remain in the baseline Git revision. UML-03/04 do not need re-export because their modeled behavior is unchanged.

---

| Document Information | Value |
|---|---|
| Document ID | CIHD-DOC-014 |
| Related Work Item | CIHD-14 |
| Version | 1.0 |
| Status | Draft |
| Methodology | Kanban |
| Modeling Technology | Draw.io and PlantUML |
| Planned Start | 2026-11-25 |
| Planned Completion | 2026-11-27 |
| Model Verification Checkpoint | 2026-12-08 |
| Requirements Source Revision | 065bf24bd307592b030803ccccee999f066389c6 |

## 1. Purpose and Scope

This document describes the five UML models required by
Section 4 of the semester project guidelines and Section 19
of CIHD-DOC-013.

The models represent the planned product behavior and domain
design. They do not constitute implemented functionality,
executed product tests or formal requirements approval.

Existing textual requirements and business rules remain
authoritative.

## 2. Model Register

| ID | Model | Editable Source | Rendered Diagram | Design Status |
|---|---|---|---|---|
| UML-01 | Use Case | [Draw.io](uml/use-case.drawio) | [SVG](uml/use-case.svg) | Prepared and reviewed |
| UML-02 | Core Domain Class | [Draw.io](uml/domain-class.drawio) | [SVG](uml/domain-class.svg) | Prepared and reviewed |
| UML-03 | Technician Assignment | [PlantUML](uml/sequence-assignment.puml) | [SVG](uml/sequence-assignment.svg) | Prepared and reviewed |
| UML-04 | Ticket Reopening | [PlantUML](uml/sequence-reopening.puml) | [SVG](uml/sequence-reopening.svg) | Prepared and reviewed |
| UML-05 | Ticket State Machine | [Draw.io](uml/ticket-state-machine.drawio) | [SVG](uml/ticket-state-machine.svg) | Prepared and reviewed |

### 2.1 Modeling Technology Decision

PlantUML was initially selected for all five models.

During visual review, UML-01, UML-02 and UML-05 were migrated
to Draw.io native XML to provide more precise control over
element placement, relationship routing and portrait-oriented
report presentation.

UML-03 and UML-04 retain their PlantUML sources because
their message-oriented layouts remain suitable for sequence
modeling and reproducible rendering.

Each model has one authoritative editable source and one
corresponding SVG representation. Superseded PlantUML sources
for the three migrated models are excluded from the final
repository inventory.

The modeling technology adjustment does not change the
application architecture, requirements, business rules or
implementation scope.

Temporary PlantUML exports under the repository-root out/
directory are excluded from version control.

## 3. UML-01 - Use Case Diagram

![Use Case Diagram](uml/use-case.svg)

The diagram identifies the operational system boundary,
Requester, IT Technician and Help Desk Coordinator.

Operational User is an abstract UML actor representing
shared interactions. It is not an additional application
role and does not alter role-based authorization.

The IT Department Manager remains an indirect stakeholder.

The associations represent supported interactions, not
unconditional permission grants. Detailed authorization
remains defined by the SRS.

### Use Case Identifier Register

| ID | Use Case |
|---|---|
| UC01 | Sign In |
| UC02 | Sign Out |
| UC03 | View Permitted Tickets and Ticket Details |
| UC04 | View Ticket History |
| UC05 | Create Ticket |
| UC06 | Confirm Resolution and Close Ticket |
| UC07 | Reopen Ticket |
| UC08 | Start Technical Work |
| UC09 | Resolve Ticket |
| UC10 | Modify Category |
| UC11 | Modify Priority |
| UC12 | Assign Technician |
| UC13 | Reassign Technician |
| UC14 | View Operational Dashboard |

The identifiers are maintained in this register for
traceability even when they are not displayed as labels
inside the rendered use case diagram.

### User Requirement Traceability

| Requirement | Related Use Cases |
|---|---|
| UR-01 | UC01, UC02, UC03, UC04 |
| UR-02 | UC05 |
| UR-03 | UC03, UC04 |
| UR-04 | UC12, UC13 |
| UR-05 | UC05, UC10, UC11 |
| UR-06 | UC08, UC09 |
| UR-07 | UC06, UC07 |
| UR-08 | UC14 |

Relevant rules include BR-01, BR-04, BR-05, BR-07,
BR-09, BR-10, BR-11 and BR-21.

## 4. UML-02 - Core Domain Class Diagram

![Domain Class Diagram](uml/domain-class.svg)

The conceptual model contains UserAccount, Ticket,
TicketHistoryEntry and supported domain value types.

A ticket belongs to one requester and has at most one
current assignee. Each successfully created ticket has
associated history, including its creation record.

An account may own or be associated with multiple tickets.

The model preserves assignment history through historical
operation records rather than multiple current assignees.

Logical types and operations do not prescribe final C#
signatures or a physical database schema.

The diagram separates ownership, current assignment
and audit-history associations. Relationship multiplicities
are shown explicitly. Conceptual attributes do not prescribe
public setters or implementation-level access modifiers.

## 5. UML-03 - Technician Assignment

![Assignment Sequence Diagram](uml/sequence-assignment.svg)

The interaction models FS-01 and the assignment portion
of EL-SC-02.

The normal outcome is an Assigned ticket with one eligible
technician, an unchanged original response deadline,
an updated concurrency token and a successful history record.

The alternatives cover unauthorized access, unavailable
tickets, invalid state, ineligible technicians, stale
versions, competing updates and persistence failures.

The concurrency and atomicity note is positioned immediately
after the transactional update request and before the
alternative transaction outcomes.

## 6. UML-04 - Ticket Reopening

![Reopening Sequence Diagram](uml/sequence-reopening.svg)

The interaction models FS-02 and the reopening portion
of EL-SC-03.

The validation flow follows the first-failure evaluation
order defined by the reduced decision table in SRS
Section 17.

| Decision Condition | Modeled Validation |
|---|---|
| C1 | Authorized active Requester |
| C2 | Ticket ownership |
| C3 | Resolved state |
| C4 | Valid inclusive reopening period |
| C5 | Active eligible current assignee |
| C6 | Current record version |

Successful reopening returns the ticket to In Progress.

The original creation timestamp, response deadline, initial
response timestamp and prior resolution information remain
preserved as specified by SR-14.

Five contextual notes associate the same-issue condition,
first-failure evaluation order, inclusive reopening period,
CLR-01 and preserved response information with their
corresponding interaction steps.

A concurrent closure or other conflicting update may cause
the operation to be rejected during atomic persistence.

## 7. UML-05 - Ticket State Machine

![Ticket State Machine](uml/ticket-state-machine.svg)

The lifecycle consists of Open, Assigned, In Progress,
Resolved and Closed.

| Transition | Source | Destination |
|---|---|---|
| TR-01 | Successful creation | Open |
| TR-02 | Open | Assigned |
| TR-03 | Assigned | In Progress |
| TR-04 | In Progress | Resolved |
| TR-05 | Resolved | Closed |
| TR-06 | Resolved | In Progress |

Category changes, priority changes and eligible reassignment
are state-preserving operations, not additional lifecycle
transitions.

Closed is terminal. Overdue is an independent derived flag.

Transition-specific guards and effects are positioned near
their corresponding lifecycle transitions. The reopening
transition is visually separated from the main forward flow.

## 8. Requirements and Business Rule Traceability

| Model | System Requirements | Business Rules |
|---|---|---|
| UML-01 | SR-01, SR-02, SR-04-SR-14, SR-18, SR-20-SR-23 | BR-01, BR-04-BR-09, BR-11 |
| UML-02 | SR-03-SR-19 | BR-02-BR-22 |
| UML-03 | SR-02, SR-08, SR-10, SR-18, SR-19, SR-23 | BR-04, BR-05, BR-06, BR-07, BR-11, BR-12, BR-17 |
| UML-04 | SR-02, SR-09, SR-10, SR-14, SR-18, SR-19, SR-23 | BR-05, BR-07, BR-09, BR-11, BR-12, BR-16, BR-17, BR-18 |
| UML-05 | SR-02, SR-04, SR-06-SR-19 | BR-01-BR-22 |

These references identify related requirements and rules.
They do not imply that every acceptance criterion is fully
specified or verified by the corresponding diagram.

The models also support the design intent of NFR-02,
NFR-03 and NFR-05. No measured NFR compliance is claimed.

## 9. Architecture Alignment

The sequence diagrams distinguish Web presentation,
Application use-case coordination, Domain behavior and
Infrastructure persistence.

Account, time and persistence participants represent
logical service abstractions. Infrastructure implementations
are accessed through application-facing interfaces.

The Domain model has no dependency on Razor Pages,
Entity Framework Core or SQLite.

Controlled UTC time and optimistic concurrency remain
design requirements. Ticket changes and corresponding
history records must be persisted atomically.

## 10. Open Clarifications and Limitations

- CLR-01: Resolved-ticket recovery for role-ineligible
  but active assignees remains unresolved.
- CLR-02: No maximum resolution note length is introduced.
- CLR-03: Exact HTTP status and UI error mappings remain open.
- CLR-05: Independent requirements review remains pending.

The use case diagram does not replace the access matrix.
The domain model does not define the physical database.
The sequence diagrams do not constitute executed interactions.
The state machine does not replace operation-specific rules.

## 11. Verification and Review

### 11.1 Verification Checkpoint

Actual verification checkpoint: 2026-12-08.

The author executed the repository inventory and structural
verification procedure on feature/CIHD-14-uml-models.

The reference HEAD was
065bf24bd307592b030803ccccee999f066389c6.

| Verification Activity | Result |
|---|---|
| Required document and model file inventory | Passed (12/12) |
| Superseded PlantUML sources absent | Passed (3/3) |
| SVG XML document validation | Passed (5/5) |
| Draw.io XML and page validation | Passed (3/3) |
| Sequence model structural validation | Passed (2/2) |
| PlantUML export-to-repository SHA-256 comparison | Matched (2/2) |
| Draw.io reviewed file SHA-256 comparison | Matched (6/6) |
| Diagram visual layout review | Accepted by author |
| Requirements consistency review | AI-assisted technical self-review |
| Traceability documentation | Recorded in Sections 3-8 |
| Independent requirements review | Pending |
| Documentation integrity verification | Passed (26/26 unchanged SRS sections) |
| SRS model file references | Passed (10/10) |
| UML documentation model file references | Passed (10/10) |
| Local Release build | Passed on 2026-12-08 (.NET SDK 10.0.404) |
| Automated infrastructure tests | Passed (6/6; 0 failed; 0 skipped) |
| GitHub CI | Pending integration evidence |

These results establish the recorded file inventory,
structural checks and reviewed design representations.
They do not establish successful product implementation
or independently verified requirements compliance.

### 11.2 Final Model Dimensions

| Model | Source Format | SVG Width | SVG Height |
|---|---|---:|---:|
| UML-01 | Draw.io | 786 | 1118 |
| UML-02 | Draw.io | 778 | 1133 |
| UML-03 | PlantUML | 1613 | 1904 |
| UML-04 | PlantUML | 1643 | 2382 |
| UML-05 | Draw.io | 853 | 1262 |

All five final SVG documents were successfully parsed
during the repository verification procedure.

### 11.3 Sequence Diagram Structural Evidence

| Model | Participants | Messages | Break Fragments | Alt Fragments | Notes |
|---|---:|---:|---:|---:|---:|
| UML-03 | 8 | 45 | 5 | 1 | 1 |
| UML-04 | 8 | 53 | 7 | 1 | 5 |

Both sequence diagrams retain three transaction outcomes:
successful persistence, concurrency conflict and
persistence or history-write failure.

### 11.4 Review Findings and Corrective Actions

| Finding ID | Model | Finding | Corrective Action | Status |
|---|---|---|---|---|
| UML-RVF-01 | UML-01 | Actor associations and automated layout reduced readability | Migrated to Draw.io and separated actor groups and relationship routes | Closed by author visual acceptance |
| UML-RVF-02 | UML-02 | Association routes and multiplicity labels overlapped | Migrated to Draw.io and separated relationship paths and labels | Closed by author visual acceptance |
| UML-RVF-03 | UML-05 | Lifecycle layout and transition labels reduced readability | Migrated to Draw.io, separated reopening path and positioned transition-specific explanations | Closed by author visual acceptance |
| UML-RVF-04 | UML-04 | Introductory and summary notes were visually disconnected from relevant steps | Distributed five contextual notes and applied consistent styling | Closed by author visual acceptance |
| UML-RVF-05 | UML-03 | Transaction note was disconnected from the persistence alternatives | Moved note before the transaction alternatives and applied consistent styling | Closed by author visual acceptance |

### 11.5 Non-Blocking Modeling Observations

The following observations remain within the chosen
conceptual modeling scope:

- Successful concurrency-version updates are not represented
  as separate messages in the sequence diagrams.
- Antiforgery validation is represented, but its rejection
  path is not modeled as a separate interaction fragment.
- Preservation of the original creation timestamp during
  reopening is specified by SR-14 and the accompanying
  model documentation rather than a separate message.
- Printed readability of the detailed sequence diagrams
  shall be checked during final report preparation.

These observations do not remove the corresponding
requirements or implementation obligations.

CLR-01 and other existing requirements clarification
records remain open according to the SRS.

No independent reviewer, executed product test or formal
requirements baseline approval is claimed.

### 11.6 Review and Integration Boundary

The model set is prepared for repository integration.
Commit, pull request, CI, merge and Jira completion records
shall be retained when those activities actually occur.

## 12. AI Assistance Record

AI assistance supported:

- Initial PlantUML source preparation.
- Draw.io native XML model preparation.
- Visual layout and relationship routing improvements.
- Sequence diagram note placement and styling.
- Requirements and business-rule traceability analysis.
- PowerShell replacement, rendering and verification procedures.
- Documentation and review-finding preparation.

The project author inspected the rendered diagrams, performed
visual adjustments, selected the final model representations
and executed the local verification procedures.

The project author remains responsible for reviewing,
validating and explaining the adopted models.

AI-assisted technical analysis is not independent stakeholder
feedback, independent human review, implementation evidence
or an executed product-specific TDD cycle.

## 13. References

- [Stakeholder Analysis](stakeholder-analysis.md)
- [Business Rules](business-rules.md)
- [User and System Requirements](user-system-requirements.md)
- [Non-Functional Requirements](non-functional-requirements.md)
- [Solution Architecture](solution-architecture.md)
- [Software Requirements Specification](software-requirements-specification.md)
- Software Engineering Semester Project Guidelines, Section 4.
