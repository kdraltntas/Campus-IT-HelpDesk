# Campus IT Help Desk
## Business Rules Specification

## Controlled change overlay — CR-02

**Effective approved requirements:** CIHD-RB-01 + CR-01 + [CR-02 — Automatic Closure of Unconfirmed Resolved Tickets](requirements-change-log.md#cr-02--automatic-closure-of-unconfirmed-resolved-tickets) ([CIHD-49](https://kadiraltintas.atlassian.net/browse/CIHD-49)). This later delta takes precedence over incompatible initial-baseline and CR-01 statements excluding automatic closure. Earlier versions, approvals, planned dates and evidence remain historical; all unaffected rules (including the CR-01 SLA policy) remain effective. Implementation and verification status are tracked separately in the change log.

| Rule / baseline reference | Effective CR-02 rule |
|---|---|
| BR-07 / BR-09; lifecycle and authorization | Resolved to Closed permits either active owner confirmation or trusted internal automatic closure. System closure requires a valid latest resolution timestamp and elapsed UTC time strictly greater than 72 hours. Other states, missing or future timestamps are excluded. No new state, user role or HTTP command; Closed remains terminal. Manual authorization is unchanged. |
| BR-16 | Reopening remains inclusive 0–72 elapsed hours with existing guards. New resolution starts a new window. Inactive or role-ineligible accounts do not prevent automatic closure. |
| BR-11 | AutoCloseTicket history has null ActorId (System), actual UTC timestamp, Resolved/Closed old/new values. Manual history retains a nonempty user identifier and foreign key. Only AutoCloseTicket permits null actor; database constraint and domain invariant enforce attribution. Prior history retained. |
| BR-12 | Recheck persisted state, version and latest resolution in the write transaction; set ClosedAtUtc to actual operation time and renew version once; atomically persist one audit entry. Rejected, stale or failed attempts leave data unchanged; repeated processing does not duplicate history. |
| BR-17 / BR-18 / BR-21 | Preserve ownership, assignment, classification, creation, resolution, response deadline and initial response; dashboard and details remain authorized read operations. |

Verification: AC-CR-02-01–16 extend the original rule/test mappings. AC-SR-13-06 is superseded; manual closure and reopening decision tables remain applicable to user commands, not the internal scheduler. The worker executes immediately after initialization and then on a 60-second interval when enabled. Eligibility is not a guarantee of execution at exactly 72 hours or during downtime.

---

## Controlled change overlay — CR-01

**Effective approved requirements:** initial baseline CIHD-RB-01 plus [CR-01 — Priority-Based SLA and Escalation Policy](requirements-change-log.md#cr-01--priority-based-sla-and-escalation-policy) (CIHD-48). The original document version, planned dates, initial approval, and baseline content below are retained as historical records. Where the following delta conflicts with the original baseline, the approved CR-01 specification takes precedence; all unaffected requirements remain applicable. Implementation, regression and integration status are tracked separately in the change log.

| Rule / baseline reference | Effective CR-01 rule |
|---|---|
| BR-04; Section 7.2 authorization matrix | Coordinator category and upward/downward priority authority remains Open, Assigned, In Progress. A distinct EscalatePriority operation is granted only to the authenticated active currently assigned Technician in Assigned or In Progress, strictly upward; skipping levels allowed. Requesters, other technicians, same/downward targets and Resolved/Closed classification changes are denied. Category/assignment permissions do not expand. |
| BR-17; response deadline calculation | Creation + applicable elapsed UTC duration: Low 24h, Medium 12h, High 4h, Critical 30min. New tickets remain Medium. An actual priority change before initial response recalculates from original creation; after initial response preserve stored deadline and outcome. Legacy deadlines retained until eligible pre-response priority change. Category-only/no-op, assignment, reassignment and reopening preserve applicable deadline. |
| BR-11 / BR-12 | Actual priority and changed deadline are recorded with old/new values, actor and UTC timestamp; ticket, version and history committed atomically. Revalidate persisted actor role/activity, assignment and original revision. Rejected/failed changes leave data/history unchanged. |
| BR-10 / BR-18 / BR-20 / BR-21 | Strict overdue boundary, at-or-before On Time, later Late, first-response timestamp, derived indicators and dashboard read-only behavior remain unchanged. The applicable stored deadline is the evaluation input. |

Verification deltas: TV-19 distinguishes authorized upward escalation from still-forbidden general technician classification. TV-36 distinguishes pre-response recalculation from post-response preservation. TV-46 expects default Medium creation + 12h. TV-52 evaluates one second after the applicable deadline, not a fixed 24h. TV-06/07/22/35/53 remain applicable; AC-CR-01-01–13 add role, audit, concurrency and legacy cases.

---

| Document Information | Value |
|---|---|
| Document ID | CIHD-DOC-004 |
| Related Work Item | CIHD-4 |
| Version | 1.0 |
| Planned Start Date | 2026-11-12 |
| Planned Completion Date | 2026-11-13 |
| Methodology | Kanban |
| Status | Approved |

## 1. Purpose

This document defines the business rules governing the Campus IT Help Desk system.

The rules are derived from stakeholder analysis, requirements elicitation findings, operational scenarios, project constraints, and technical design decisions.

The primary objective is to establish precise, consistent, measurable, and testable conditions for ticket creation, classification, assignment, authorization, lifecycle management, resolution, closure, reopening, and service deadline monitoring.

The defined rules will provide a foundation for:

- User requirements.
- System requirements.
- Non-functional requirements.
- Software Requirements Specification.
- UML system models.
- Domain model implementation.
- Acceptance criteria.
- Test-Driven Development.
- Unit and integration testing.
- Requirements change management.

## 2. Scope

The business rules apply to the initial Campus IT Help Desk Minimum Viable Product.

The supported operational capabilities include:

- Ticket creation and tracking.
- Ticket classification and priority management.
- Technician assignment and reassignment.
- Role-based authorization.
- Ticket status management.
- Resolution documentation.
- Ticket closure and reopening.
- Initial response deadline monitoring.
- Operational dashboard functionality.
- Ticket history and data integrity.

Priority-dependent SLA policies, additional waiting states, automatic ticket closure, external authentication, real notifications, and advanced reporting remain outside the initial baseline.

## 3. Domain Terminology

| Term | Definition |
|---|---|
| Ticket | A uniquely identified technical support request |
| Requester | An authenticated user who submits technical support requests |
| Ticket Owner | The requester associated with a particular ticket |
| IT Technician | An authorized user responsible for investigating and resolving assigned tickets |
| Help Desk Coordinator | An authorized user responsible for classification, prioritization, assignment, and operational monitoring |
| Active Account | A user account currently permitted to access the application |
| Assignee | The technician currently responsible for a ticket |
| Category | The technical classification of a support request |
| Impact | The operational effect reported by the requester |
| Priority | The operational urgency determined by the coordinator |
| Resolution Note | A textual record describing the technical resolution |
| Initial Response | The first authorized Assigned-to-In Progress transition |
| Response Deadline | The latest permitted time for recording an on-time initial response |
| Currently Overdue | A ticket without an initial response whose response deadline has passed |
| Late Response | An initial response recorded after the applicable response deadline |
| Reopening | Returning an eligible Resolved ticket to In Progress |
| Audit History | Recorded information about significant ticket operations |
| Concurrency Conflict | An attempt to modify a ticket using an outdated record version |
| Controlled Clock | An injectable time source used to make time-dependent behavior deterministic during testing |

## 4. Business Rule Specification Standard

Each formal business rule is assigned a unique BR identifier.

The following attributes are maintained:

- Business rule identifier.
- Mandatory rule statement.
- Requirements source.
- Rationale.
- Relevant requirement candidates.
- Expected verification conditions.

The word shall represents mandatory behavior.

Business rule identifiers will be retained throughout requirements specification, implementation, testing, and change management.

All preliminary business rule candidates from CIHD-DOC-003 are mapped to formal rules.

## 5. Formal Business Rule Register

### 5.1 Ticket Creation and Validation

#### BR-01 – Authenticated Ticket Creation

**Rule**

The system shall permit ticket creation only by authenticated users with active accounts and the Requester role.

The requester identity shall be obtained from the authenticated account rather than a user-supplied identifier.

**Source:** BRC-01, IQ-02, IQ-19.

**Related Requirements:** FRC-01, FRC-02, FRC-14.

**Rationale:** Prevent unauthorized ticket creation and incorrect ticket ownership.

#### BR-02 – Mandatory Ticket Information

**Rule**

Every new ticket shall contain:

- Valid title.
- Valid description.
- Supported category.
- Valid location or remote-support context.
- Supported impact level.

A ticket shall not be created when any mandatory field is missing or invalid.

Validation shall be enforced on the server.

**Source:** BRC-02, IQ-02, IQ-06.

**Related Requirements:** FRC-02, FRC-03.

**Rationale:** Ensure that support requests contain sufficient operational information.

#### BR-03 – Initial Ticket State

**Rule**

Every successfully created ticket shall have:

- A unique ticket identifier.
- Open status.
- Medium priority.
- An authenticated requester as its owner.
- No assigned technician.
- A creation timestamp.
- An initial response deadline.
- No recorded initial response.
- No recorded resolution timestamp.

The requester shall not directly specify the initial ticket status or assigned technician.

**Source:** BRC-03, EL-SC-01.

**Related Requirements:** FRC-02, FRC-04, FRC-15.

**Rationale:** Ensure consistent ticket initialization.

### 5.2 Authorization and Technician Assignment

#### BR-04 – Coordinator-Controlled Operations

**Rule**

Only authenticated active users with the Help Desk Coordinator role shall be permitted to:

- Modify ticket categories.
- Modify ticket priorities.
- Assign eligible technicians.
- Reassign eligible technicians.

Category and priority changes shall be permitted for Open, Assigned, and In Progress tickets.

Resolved and Closed tickets shall not permit category or priority changes.

Technicians and requesters shall not directly modify ticket priorities in the initial MVP.

**Source:** BRC-04, IQ-08, IQ-19.

**Related Requirements:** FRC-06, FRC-07, FRC-14, FRC-18.

**Rationale:** Maintain consistent operational prioritization and assignment authority.

#### BR-05 – Technician Eligibility

**Rule**

A user shall be eligible for technician assignment only when:

- The user account exists.
- The account is active.
- The user has the Technician role.

The system shall reject assignment to inactive accounts, nonexistent users, and users without the Technician role.

Technician eligibility shall be validated when performing an assignment or reassignment.

**Source:** BRC-05, IQ-13.

**Related Requirements:** FRC-07, FRC-14, FRC-18.

**Rationale:** Prevent tickets from being assigned to unavailable or unauthorized users.

#### BR-06 – Single Technician Assignment

**Rule**

A ticket shall have at most one assigned technician at any given time.

Open tickets shall have no assigned technician.

Assigned, In Progress, Resolved, and Closed tickets shall retain one technician reference.

Reassignment shall replace the current technician reference rather than add another simultaneous assignee.

Previous assignments shall remain available in the ticket history.

**Source:** BRC-06, IQ-14.

**Related Requirements:** FRC-07, FRC-13, FRC-17, FRC-18.

**Rationale:** Maintain clear operational ownership and prevent responsibility conflicts.

### 5.3 Ticket Lifecycle and Resolution

#### BR-07 – Controlled Ticket Lifecycle

**Rule**

The system shall permit only the following ticket status transitions:

- Open to Assigned.
- Assigned to In Progress.
- In Progress to Resolved.
- Resolved to Closed.
- Resolved to In Progress.

Every transition shall satisfy the applicable role, ownership, assignment, account status, input validation, timing, and concurrency conditions.

Direct status changes outside the permitted lifecycle shall be rejected.

Closed shall be a terminal state.

**Source:** BRC-07, IQ-04, IQ-07, EL-SC-03.

**Related Requirements:** FRC-09, FRC-14, FRC-17.

**Rationale:** Preserve a consistent and predictable support workflow.

#### BR-08 – Resolution Preconditions

**Rule**

A ticket shall be resolved only when:

- Its current status is In Progress.
- The acting user has an active Technician account.
- The acting user is the current assignee.
- A valid resolution note is provided.
- The ticket record version is current.

After successful resolution, the system shall:

- Store the resolution note.
- Record the resolution timestamp.
- Change the status to Resolved.
- Record the operation in the ticket history.

**Source:** BRC-08, IQ-09, EL-SC-03.

**Related Requirements:** FRC-09, FRC-10, FRC-13.

**Rationale:** Ensure that technical resolutions are authorized and documented.

#### BR-09 – Ticket Closure and Reopening Authority

**Rule**

Only the authenticated active Requester who owns a ticket shall be permitted to close or reopen that ticket.

Closure shall be permitted only from Resolved status.

Reopening shall be permitted only from Resolved status when all reopening conditions are satisfied.

The system shall reject closure or reopening attempts made by other requesters, technicians, or coordinators.

A Closed ticket shall not be reopened.

Requester confirmation is mandatory for closure in the initial MVP.

Automatic closure is excluded from the initial baseline.

**Source:** BRC-09, IQ-04, IQ-05.

**Related Requirements:** FRC-11, FRC-12, FRC-14.

**Rationale:** Separate technical resolution from requester confirmation.

### 5.4 Deadline Monitoring and Data Integrity

#### BR-10 – Overdue Calculation

**Rule**

A ticket shall be classified as currently overdue when both conditions are true:

- No initial response timestamp has been recorded.
- The current time is strictly later than the response deadline.

A ticket shall not be classified as overdue at the exact response deadline.

After a late initial response is recorded, the currently overdue flag shall become false while the historical late-response outcome remains available.

**Source:** BRC-10, IQ-16, IQ-17.

**Related Requirements:** FRC-15, FRC-16.

**Rationale:** Provide an objective and measurable definition of overdue support requests.

#### BR-11 – Ticket Audit History

**Rule**

The system shall record significant successful ticket operations, including:

- Ticket creation.
- Category modification.
- Priority modification.
- Technician assignment.
- Technician reassignment.
- Start of technical work.
- Ticket resolution.
- Ticket closure.
- Ticket reopening.

Each history entry shall contain:

- Unique history entry identifier.
- Related ticket identifier.
- Operation type.
- Responsible user identifier.
- UTC timestamp.
- Relevant previous value.
- Relevant new value.

Previous and new values shall be recorded where applicable.

Previous resolution information shall remain available after reopening.

Ticket history shall not be editable or deletable through ordinary application operations.

**Source:** BRC-11, IQ-01, IQ-03, IQ-19.

**Related Requirements:** FRC-05, FRC-13.

**Rationale:** Support traceability, operational accountability, and historical analysis.

#### BR-12 – Invalid Operation and Concurrency Protection

**Rule**

The system shall reject any operation that violates authentication, authorization, field validation, lifecycle, timing, or concurrency conditions.

A rejected operation shall not modify:

- Ticket status.
- Ticket ownership.
- Ticket priority.
- Assigned technician.
- Ticket timestamps.
- Resolution information.
- Record version.
- Successful-operation history.

Ticket updates and their corresponding history records shall be persisted atomically.

Concurrent conflicting updates shall be controlled using optimistic concurrency.

An update based on an outdated record version shall be rejected.

**Source:** BRC-12, EL-SC-02, EL-SC-03, EL-SC-04.

**Related Requirements:** FRC-14, FRC-17.

**Rationale:** Prevent inconsistent data, conflicting assignments, and lost updates.

### 5.5 Field Validation Rules

#### BR-13 – Ticket Title Validation

**Rule**

A ticket title shall contain at least 5 and at most 100 characters after removing leading and trailing whitespace.

Both boundaries shall be inclusive.

Null, empty, and whitespace-only titles shall be rejected.

**Source:** BRC-13, OQ-01.

**Related Requirements:** FRC-03.

**Rationale:** Ensure concise and meaningful ticket identification.

#### BR-14 – Ticket Description Validation

**Rule**

A ticket description shall contain at least 20 and at most 2000 characters after removing leading and trailing whitespace.

Both boundaries shall be inclusive.

Null, empty, and whitespace-only descriptions shall be rejected.

**Source:** BRC-14, IQ-02, DEC-03.

**Related Requirements:** FRC-03.

**Rationale:** Prevent excessively short or unbounded problem descriptions.

#### BR-15 – Resolution Note Validation

**Rule**

A resolution note shall contain at least 20 non-whitespace characters.

Spaces, tabs, line breaks, and other whitespace characters shall not contribute to the minimum character count.

Null, empty, and whitespace-only resolution notes shall be rejected.

A valid note shall be required for every transition from In Progress to Resolved, including resolution following reopening.

**Source:** BRC-15, IQ-09, DEC-04.

**Related Requirements:** FRC-10.

**Rationale:** Establish a measurable minimum documentation condition.

The minimum length provides a validation threshold but does not independently guarantee the technical correctness of a resolution.

### 5.6 Time-Dependent Business Rules

#### BR-16 – Ticket Reopening Period

**Rule**

A Resolved ticket shall be eligible for reopening only when:

- The acting user is its authenticated active owner with the Requester role.
- A valid latest resolution timestamp exists.
- The current time is not earlier than the latest resolution timestamp.
- The elapsed time since the latest resolution does not exceed 72 hours.
- The current assigned technician is active and eligible.
- The ticket record version is current.

The reopening deadline shall be inclusive.

Reopening exactly 72 elapsed hours after resolution shall be permitted.

Reopening more than 72 elapsed hours after resolution shall be rejected.

A successful reopening shall:

- Change the status to In Progress.
- Preserve the current technician assignment.
- Preserve the original creation timestamp.
- Preserve the original response deadline.
- Preserve the original initial response timestamp.
- Preserve previous resolution information.
- Record the reopening operation in the ticket history.

A subsequent successful resolution shall establish a new resolution timestamp and a new reopening period.

**Source:** BRC-16, IQ-05, OQ-06.

**Related Requirements:** FRC-09, FRC-12, FRC-13, FRC-15.

**Rationale:** Allow requesters to report persistent problems within a predictable and testable time window.

The initial baseline uses 72 elapsed hours rather than three working days.

#### BR-17 – Initial Response Deadline

**Rule**

Every ticket shall receive an initial response deadline calculated as its creation timestamp plus 24 elapsed hours.

The same deadline duration shall apply to Low, Medium, High, and Critical tickets in the initial baseline.

The original deadline shall not be reset by:

- Category modification.
- Priority modification.
- Technician assignment.
- Technician reassignment.
- Ticket reopening.

All timestamps shall be stored and compared using UTC.

**Source:** BRC-17, IQ-16, CHG-CAND-01.

**Related Requirements:** FRC-15.

**Rationale:** Provide a simple, consistent, and testable initial service response policy.

Priority-dependent response deadlines are reserved for subsequent requirements change management.

#### BR-18 – Initial Response Recording

**Rule**

The first authorized Assigned-to-In Progress transition shall establish the ticket's initial response timestamp.

The timestamp shall be recorded only once.

Subsequent lifecycle operations shall not overwrite it.

An initial response shall be classified as on time when its timestamp is earlier than or equal to the response deadline.

An initial response shall be classified as late when its timestamp is later than the response deadline.

**Source:** BRC-18, EL-SC-03, OQ-08.

**Related Requirements:** FRC-09, FRC-15.

**Rationale:** Provide an observable and reliable initial response measurement.

### 5.7 Classification and Operational Information

#### BR-19 – Supported Ticket Categories

**Rule**

Every ticket shall have exactly one supported technical category.

The system shall support the following categories:

- Network & Connectivity.
- Hardware & Peripherals.
- Software & Licensing.
- Account & Access.
- Classroom / AV Systems.
- Other / General.

Unsupported category values shall be rejected.

Only an authorized coordinator may modify the category of an eligible existing ticket.

**Source:** BRC-19, IQ-11, DEC-01.

**Related Requirements:** FRC-03, FRC-06.

**Rationale:** Provide meaningful classification for common university IT support requests.

#### BR-20 – Supported Priority Levels

**Rule**

Every ticket shall have exactly one priority from the following values:

- Low.
- Medium.
- High.
- Critical.

Medium shall be the default priority for newly created tickets.

Only an authorized coordinator may modify the priority of an eligible ticket.

Requester impact information shall assist priority determination but shall not automatically change the ticket priority in the initial MVP.

Unsupported priority values shall be rejected.

**Source:** BRC-20, IQ-12, DEC-02.

**Related Requirements:** FRC-06, FRC-14.

**Rationale:** Support operational urgency classification while preserving consistent decision authority.

#### BR-21 – Independent Overdue Flag

**Rule**

Overdue information shall be represented independently of ticket lifecycle status.

Overdue shall not be introduced as a ticket lifecycle state.

Overdue calculation shall not modify the ticket status, version, assignment, or history.

The system shall calculate currently overdue information using BR-10.

The dashboard shall distinguish lifecycle status from response deadline indicators.

**Source:** BRC-21, IQ-17, DEC-08.

**Related Requirements:** FRC-15, FRC-16.

**Rationale:** Prevent service deadline indicators from interfering with the operational workflow.

#### BR-22 – Location and Impact Information

**Rule**

Every ticket shall contain valid location information and a supported operational impact level.

Location shall contain between 1 and 200 characters inclusive after removing leading and trailing whitespace.

For on-site incidents, location information shall identify the relevant building, faculty, room, classroom, or laboratory when applicable.

For remote support requests, a meaningful remote-support description shall be permitted.

The following impact levels shall be supported:

- Individual.
- Multiple Users.
- Teaching or Service Disruption.

Missing location information and unsupported impact values shall be rejected.

**Source:** BRC-22, IQ-02, IQ-06, DEC-05, DEC-06.

**Related Requirements:** FRC-03, FRC-06.

**Rationale:** Provide sufficient operational context for technician assignment and prioritization.

The 200-character location limit is an initial technical design decision.

## 6. Domain Value Definitions

### 6.1 Ticket Categories

| Category | Description | Example |
|---|---|---|
| Network & Connectivity | Network and connectivity incidents | Eduroam connection failure |
| Hardware & Peripherals | Physical equipment incidents | Printer malfunction |
| Software & Licensing | Software and licensing incidents | MATLAB activation problem |
| Account & Access | Authentication and access incidents | Institutional account access issue |
| Classroom / AV Systems | Classroom technology incidents | Projector failure |
| Other / General | Other technical support requests | General technical inquiry |

Exactly one category shall be selected when a ticket is created.

### 6.2 Ticket Priorities

| Priority | Relative Rank | Description |
|---|---|---|
| Low | 1 | Minor issue with limited operational impact |
| Medium | 2 | Issue affecting normal activities with an available workaround |
| High | 3 | Significant issue preventing important individual activities |
| Critical | 4 | Major service interruption affecting multiple users or active teaching |

The numerical ranks represent relative ordering.

They do not represent different SLA durations in the initial baseline.

### 6.3 Ticket Impact Levels

| Impact | Description |
|---|---|
| Individual | The incident affects one requester |
| Multiple Users | The incident affects several users or a shared resource |
| Teaching or Service Disruption | The incident interrupts active teaching or an important service |

Impact and priority shall remain separate domain concepts.

The requester provides impact information.

The coordinator determines priority.

### 6.4 Initial Validation Parameters

| Parameter | Minimum | Maximum | Validation Method |
|---|---|---|---|
| Ticket Title | 5 | 100 | Character count after trimming |
| Ticket Description | 20 | 2000 | Character count after trimming |
| Ticket Location | 1 | 200 | Character count after trimming |
| Resolution Note | 20 | Not specified by current business rules | Non-whitespace character count |
| Assigned Technicians | 0 | 1 | Current technician reference |
| Ticket Categories | 1 | 1 | Supported category selection |
| Impact Levels | 1 | 1 | Supported impact selection |
| Priority Levels | 1 | 1 | Supported priority selection |

The character-counting implementation shall use consistent .NET string semantics.

Client-side validation may improve usability, but server-side validation shall determine whether an operation is accepted.

## 7. Role-Based Authorization

### 7.1 Application Roles

| Role | Operational Responsibility |
|---|---|
| Requester | Submit tickets, track personal tickets, confirm resolution, and reopen eligible tickets |
| Technician | Investigate assigned tickets, start work, and document resolutions |
| Coordinator | Classify, prioritize, assign, reassign, and monitor tickets |

The IT Department Manager remains an indirect stakeholder and does not require a separate application role or interface in the initial MVP.

The initial system uses one operational role per account.

Multiple-role authorization and role inheritance are deferred.

### 7.2 Authorization Matrix

| Operation | Requester | Technician | Coordinator |
|---|---|---|---|
| Create Ticket | Allowed | Denied | Denied |
| View Own Ticket | Allowed | Assigned only | Allowed |
| View Assigned Ticket | Own only | Allowed | Allowed |
| View Other Requesters' Tickets | Denied | Assigned only | Allowed |
| View All Tickets | Denied | Denied | Allowed |
| Modify Category | Denied | Denied | Allowed in eligible states |
| Modify Priority | Denied | Denied | Allowed in eligible states |
| Assign Technician | Denied | Denied | Allowed |
| Reassign Technician | Denied | Denied | Allowed in eligible states |
| Start Work | Denied | Assigned only | Denied |
| Resolve Ticket | Denied | Assigned only | Denied |
| Close Ticket | Own Resolved ticket only | Denied | Denied |
| Reopen Ticket | Own eligible Resolved ticket only | Denied | Denied |
| View Ticket History | Own only | Assigned only | Allowed |
| View Coordinator Dashboard | Denied | Denied | Allowed |

Every permitted operation remains subject to active account, authentication, validation, lifecycle, timing, and concurrency conditions.

Permissions shall be checked on the server for each protected request.

Hiding a button or navigation element shall not replace authorization checks.

### 7.3 Unauthorized Access Behavior

Unauthenticated access shall be rejected or redirected to authentication as appropriate.

Authenticated users attempting prohibited operations shall receive an authorization error.

Restricted ticket information shall not be disclosed through error messages, direct URLs, or unauthorized requests.

No business data shall be modified by unauthorized operations.

## 8. Technician Assignment and Reassignment

### 8.1 Initial Assignment

Initial assignment shall be permitted only when:

- The acting user is an authorized active coordinator.
- The ticket is in Open status.
- No technician is currently assigned.
- The selected technician exists.
- The selected technician is active.
- The selected technician has the Technician role.
- The ticket record version is current.

A successful assignment shall:

1. Store the selected technician identifier.
2. Change the ticket status to Assigned.
3. Preserve the original response deadline.
4. Record the assignment operation.
5. Update the ticket record version.

### 8.2 Standard Reassignment

Reassignment shall be permitted when:

- The acting user is an authorized active coordinator.
- The ticket is in Assigned or In Progress status.
- The replacement technician is eligible.
- The replacement technician differs from the current assignee.
- The ticket record version is current.

A successful reassignment shall:

- Replace the current technician reference.
- Preserve the existing ticket status.
- Preserve the creation timestamp.
- Preserve the original response deadline.
- Preserve the initial response timestamp.
- Record the previous and replacement technician identifiers.
- Update the ticket record version.

An attempt to reassign the ticket to its current technician shall be rejected as a no-change operation without creating a duplicate history entry.

### 8.3 Inactive Technician Recovery

If an Assigned or In Progress ticket's current technician becomes inactive, the coordinator may assign an eligible replacement through the standard reassignment operation.

If a Resolved ticket's current technician becomes inactive, the coordinator may assign an eligible replacement before requester reopening.

This recovery operation shall preserve:

- Resolved status.
- Resolution note and timestamp.
- Original response deadline.
- Reopening deadline.
- Assignment history.

A Resolved ticket with an eligible active assignee shall not permit ordinary reassignment.

Closed tickets shall not permit reassignment.

The system shall not automatically assign a replacement technician.

### 8.4 Assignment Concurrency

If two coordinators attempt conflicting assignments against the same ticket version, only one update shall succeed.

The other operation shall receive a concurrency conflict result.

The unsuccessful operation shall not overwrite the successful assignment or create an additional successful assignment history entry.

## 9. Ticket State Model

### 9.1 State Definitions

| State | Description |
|---|---|
| Open | A valid ticket has been created but no technician has been assigned |
| Assigned | An eligible technician has been assigned |
| In Progress | The assigned technician has started investigating the problem |
| Resolved | A technical solution has been recorded and requester confirmation is pending |
| Closed | The requester has confirmed resolution and completed the ticket |

### 9.2 Normal Lifecycle

Open → Assigned → In Progress → Resolved → Closed

### 9.3 Alternative Lifecycle

Resolved → In Progress

The alternative transition represents an authorized reopening operation.

### 9.4 State Transition Table

| Transition ID | Current State | Event | Next State | Authorized Actor | Guard Condition |
|---|---|---|---|---|---|
| TR-01 | Initial | Create Ticket | Open | Requester | Valid input and active account |
| TR-02 | Open | Assign Technician | Assigned | Coordinator | Eligible technician selected |
| TR-03 | Assigned | Start Work | In Progress | Assigned Technician | Active account and valid assignment |
| TR-04 | In Progress | Resolve Ticket | Resolved | Assigned Technician | Valid resolution note |
| TR-05 | Resolved | Confirm Resolution | Closed | Ticket Owner | Authorized requester confirmation |
| TR-06 | Resolved | Reopen Ticket | In Progress | Ticket Owner | Valid time window and active eligible assignee |

All operations require applicable server-side authorization.

All updates to existing tickets require a current record version.

### 9.5 State Transition Matrix

| Current State / Target State | Open | Assigned | In Progress | Resolved | Closed |
|---|---|---|---|---|---|
| Open | Invalid | Valid | Invalid | Invalid | Invalid |
| Assigned | Invalid | Invalid | Valid | Invalid | Invalid |
| In Progress | Invalid | Invalid | Invalid | Valid | Invalid |
| Resolved | Invalid | Invalid | Valid | Invalid | Valid |
| Closed | Invalid | Invalid | Invalid | Invalid | Invalid |

Valid transitions remain subject to guard conditions and authorization.

The matrix describes lifecycle transitions only.

Operations that preserve the existing state, such as priority modification or permitted reassignment, are not lifecycle transitions.

### 9.6 State Invariants

| State | Required Conditions |
|---|---|
| Open | Valid ticket data, owner, creation timestamp, deadline, and no assignee |
| Assigned | Valid ticket data and one technician reference; initial response not yet recorded |
| In Progress | One technician reference and a recorded initial response |
| Resolved | One technician reference, valid resolution information, and latest resolution timestamp |
| Closed | One technician reference, resolution information, and recorded closure timestamp |

An existing assignee may become inactive after assignment.

Such account changes do not automatically invalidate the stored ticket state.

However, inactive technicians cannot perform protected operations, and reassignment or recovery may be required.

## 10. Response Deadline and Reopening Calculations

### 10.1 Initial Response Deadline

The initial response deadline shall be calculated as:

ResponseDeadlineUtc = CreatedAtUtc + 24 hours

All four priority levels use the same 24-hour duration in the initial baseline.

### 10.2 Currently Overdue Calculation

A ticket is currently overdue when:

InitialResponseAtUtc is null

AND

CurrentTimeUtc > ResponseDeadlineUtc

Equivalent logical expression:

IsCurrentlyOverdue = (InitialResponseAtUtc == null) AND (CurrentTimeUtc > ResponseDeadlineUtc)

### 10.3 Response Outcome Classification

| Condition | Response Outcome |
|---|---|
| No response and current time is at or before deadline | Awaiting Response |
| No response and current time is after deadline | Overdue |
| Response timestamp is at or before deadline | On Time |
| Response timestamp is after deadline | Late |

Currently overdue and historical late-response classification are separate concepts.

A late response clears the currently overdue condition but remains classified as Late.

### 10.4 Reopening Deadline

The reopening deadline shall be calculated as:

ReopenDeadlineUtc = LatestResolvedAtUtc + 72 hours

The timing condition is satisfied when:

CurrentTimeUtc >= LatestResolvedAtUtc

AND

CurrentTimeUtc <= ReopenDeadlineUtc

The timing condition alone does not authorize reopening.

All conditions defined by BR-16 must also be satisfied.

### 10.5 Time Calculation Examples

| Example | Value |
|---|---|
| Ticket Creation | 2026-11-12 09:00:00 UTC |
| Initial Response Deadline | 2026-11-13 09:00:00 UTC |
| Latest Resolution | 2026-11-13 14:00:00 UTC |
| Reopening Deadline | 2026-11-16 14:00:00 UTC |

These timestamps are illustrative test data, not actual project activity records.

### 10.6 Response Deadline Boundary Conditions

| Test Time Relative to Deadline | Initial Response Recorded | Currently Overdue |
|---|---|---|
| One second before deadline | No | False |
| Exactly at deadline | No | False |
| One second after deadline | No | True |
| After deadline | Yes, recorded before deadline | False |
| After deadline | Yes, recorded exactly at deadline | False |
| After deadline | Yes, recorded after deadline | False |

A recorded response shall be classified separately as On Time or Late.

The comparison operators shall be applied to the full supported timestamp precision, not only to whole seconds.

### 10.7 Reopening Boundary Conditions

| Time Since Latest Resolution | Timing Condition |
|---|---|
| Negative elapsed time | Invalid |
| 0 hours | Valid |
| 71 hours, 59 minutes, 59 seconds | Valid |
| Exactly 72 hours | Valid |
| 72 hours and 1 second | Invalid |
| More than 72 hours | Invalid |

These conditions assume that all other reopening guards are satisfied.

### 10.8 Controlled Clock Requirement

Time-dependent domain logic shall use an injectable clock abstraction.

Production execution shall obtain the current UTC time through the production clock implementation.

Automated tests shall use a controlled clock to evaluate:

- Exact deadlines.
- Times immediately before deadlines.
- Times immediately after deadlines.
- Reopening boundaries.
- Late initial responses.
- Original deadline preservation.

The clock abstraction shall allow deterministic tests without waiting for real time to pass.

## 11. Decision Table – Ticket Reopening

### 11.1 Decision Table Objective

Ticket reopening depends on multiple simultaneous authorization, state, timing, eligibility, and concurrency conditions.

A reduced decision table is used to define the expected result for each relevant condition combination.

### 11.2 Conditions

| Condition ID | Condition |
|---|---|
| C1 | Acting user is authenticated, active, and has the Requester role |
| C2 | Acting user owns the ticket |
| C3 | Ticket status is Resolved |
| C4 | Latest resolution timestamp exists and elapsed time is between 0 and 72 hours inclusive |
| C5 | Current assignee exists and is an active eligible technician |
| C6 | Ticket record version is current |

The table assumes that the target ticket exists.

A nonexistent ticket shall be handled separately as an unavailable resource.

### 11.3 Actions

| Action ID | Action |
|---|---|
| A1 | Reject operation due to authentication or authorization |
| A2 | Reject operation due to invalid lifecycle state |
| A3 | Reject operation due to invalid or expired reopening period |
| A4 | Reject operation and require technician assignment recovery |
| A5 | Reject operation due to concurrency conflict |
| A6 | Permit reopening |
| A7 | Change status to In Progress |
| A8 | Record successful reopening history |

### 11.4 Reduced Decision Table

| Conditions / Actions | R1 | R2 | R3 | R4 | R5 | R6 | R7 |
|---|---|---|---|---|---|---|---|
| C1 – Authorized active Requester | F | T | T | T | T | T | T |
| C2 – Ticket Owner | - | F | T | T | T | T | T |
| C3 – Resolved Status | - | - | F | T | T | T | T |
| C4 – Valid Reopening Period | - | - | - | F | T | T | T |
| C5 – Active Eligible Assignee | - | - | - | - | F | T | T |
| C6 – Current Record Version | - | - | - | - | - | F | T |
| A1 – Reject Authorization | X | X | - | - | - | - | - |
| A2 – Reject Invalid State | - | - | X | - | - | - | - |
| A3 – Reject Reopening Period | - | - | - | X | - | - | - |
| A4 – Require Assignment Recovery | - | - | - | - | X | - | - |
| A5 – Reject Concurrency Conflict | - | - | - | - | - | X | - |
| A6 – Permit Reopening | - | - | - | - | - | - | X |
| A7 – Set In Progress | - | - | - | - | - | - | X |
| A8 – Record History | - | - | - | - | - | - | X |

Legend:

- T: True.
- F: False.
- X: Action performed.
- Dash: Irrelevant condition or action not performed, depending on the table section.

Six Boolean conditions produce 64 theoretical combinations.

The reduced decision table represents seven mutually exclusive rules by using an ordered first-failure evaluation strategy.

The first failed condition determines the rejection outcome.

All conditions must be true for successful reopening.

Authorization conditions shall be evaluated before exposing ticket state, deadline, or assignment information.

An actual concurrent update detected during persistence shall also cause the operation to fail atomically.

### 11.5 Decision Table Verification Cases

| Test ID | Decision Rule | Test Objective | Expected Result |
|---|---|---|---|
| DT-01 | R1 | Unauthenticated, inactive, or incorrect role | Reject authorization |
| DT-02 | R2 | Requester does not own ticket | Reject authorization |
| DT-03 | R3 | Ticket is not Resolved | Reject invalid transition |
| DT-04 | R4 | Reopening period is invalid or expired | Reject reopening |
| DT-05 | R5 | Assigned technician is inactive or ineligible | Reject and require reassignment |
| DT-06 | R6 | Ticket record version is outdated | Reject concurrency conflict |
| DT-07 | R7 | All conditions are satisfied | Reopen ticket successfully |

Every rejection shall preserve the existing ticket data and successful-operation history.

## 12. Dashboard Business Rules

### 12.1 Dashboard Authorization

The operational dashboard shall be accessible only to authenticated active coordinators.

Requesters and technicians shall not receive coordinator-specific dashboard data.

### 12.2 Ticket Status Counts

The dashboard shall display ticket counts for:

- Open.
- Assigned.
- In Progress.
- Resolved.
- Closed.

Each ticket shall contribute to exactly one lifecycle status count.

Empty result sets shall display zero.

### 12.3 Priority Counts

The dashboard shall display ticket counts grouped by:

- Low.
- Medium.
- High.
- Critical.

Each ticket shall contribute to exactly one priority count.

### 12.4 High and Critical Ticket Visibility

The dashboard shall identify unresolved High and Critical tickets.

An unresolved ticket is defined as a ticket in Open, Assigned, or In Progress status.

Critical tickets shall be displayed before High tickets.

Tickets with equal priority shall be ordered by creation timestamp, oldest first.

Ticket identifier shall be used as a stable tie-breaker when necessary.

Resolved and Closed tickets shall not appear in this unresolved-priority list.

### 12.5 Technician Workload

A technician's active workload shall equal the number of tickets currently assigned to that technician in Assigned or In Progress status.

Resolved and Closed tickets shall not contribute to the active workload count.

Inactive technicians with outstanding active assignments shall remain visible to support reassignment decisions.

A technician without active assignments shall have a workload count of zero.

### 12.6 Overdue Ticket Monitoring

The dashboard shall display currently overdue tickets according to BR-10 and BR-21.

Overdue calculations shall use the current clock without modifying ticket lifecycle states.

A ticket with a recorded initial response shall not be included in the currently overdue list, even when its historical response outcome is Late.

### 12.7 Dashboard Data Integrity

Dashboard operations shall be read-only.

Opening or refreshing the dashboard shall not:

- Modify ticket status.
- Change technician assignments.
- Reset response deadlines.
- Create ticket history entries.
- Modify ticket record versions.

Advanced service performance reporting remains outside the initial dashboard scope.

## 13. Concurrency and Transaction Rules

### 13.1 Optimistic Concurrency

Each ticket shall have a concurrency version.

The initial version shall be established when the ticket is created.

Every successful ticket modification shall update the version.

An update request shall include the expected ticket version.

If the expected version differs from the stored version, the operation shall be rejected.

### 13.2 Competing Technician Assignments

**Initial Condition**

Ticket T-001 is Open and has no assigned technician.

Two coordinators obtain the same current ticket version.

**Concurrent Operations**

Coordinator A attempts to assign Technician A.

Coordinator B attempts to assign Technician B.

**Expected Behavior**

Exactly one valid assignment succeeds.

The conflicting operation is rejected.

The ticket has one current assignee and one successful assignment history entry for these competing operations.

### 13.3 Competing Closure and Reopening

**Initial Condition**

A ticket is Resolved and eligible for reopening.

Two requests based on the same ticket version attempt closure and reopening.

**Expected Behavior**

Exactly one operation succeeds.

The other operation is rejected because the original ticket version is no longer current or because the resulting state does not permit the requested operation.

The ticket shall not simultaneously become Closed and In Progress.

### 13.4 Atomic Persistence

Ticket modifications and associated successful-operation history entries shall be persisted within one atomic database operation or transaction.

If persistence fails, the transaction shall be rolled back.

A successful ticket change without its required history record shall not be permitted.

A history record for a ticket change that was not successfully persisted shall not be permitted.

### 13.5 Technical Implementation Direction

The application will use Entity Framework Core and SQLite.

An application-managed concurrency token shall be used to support optimistic concurrency.

A database-generated SQL Server rowversion shall not be assumed to be available in SQLite.

The exact concurrency token implementation and transaction behavior will be verified during development and integration testing.

## 14. Input Validation Boundary Analysis

### 14.1 Ticket Title

| Input Length After Trimming | Expected Result |
|---|---|
| 0 | Invalid |
| 4 | Invalid |
| 5 | Valid |
| 6 | Valid |
| 99 | Valid |
| 100 | Valid |
| 101 | Invalid |

### 14.2 Ticket Description

| Input Length After Trimming | Expected Result |
|---|---|
| 0 | Invalid |
| 19 | Invalid |
| 20 | Valid |
| 21 | Valid |
| 1999 | Valid |
| 2000 | Valid |
| 2001 | Invalid |

### 14.3 Ticket Location

| Input Length After Trimming | Expected Result |
|---|---|
| 0 | Invalid |
| 1 | Valid |
| 2 | Valid |
| 199 | Valid |
| 200 | Valid |
| 201 | Invalid |

### 14.4 Resolution Note

| Non-Whitespace Character Count | Expected Result |
|---|---|
| 0 | Invalid |
| 19 | Invalid |
| 20 | Valid |
| 21 | Valid |

A note containing nineteen non-whitespace characters and additional spaces shall remain invalid.

A note containing twenty non-whitespace characters and additional spaces shall satisfy the minimum length condition.

### 14.5 Equivalence Partitions

| Field | Valid Partition | Invalid Partitions |
|---|---|---|
| Title | 5–100 characters | Missing, 0–4 characters, above 100 characters |
| Description | 20–2000 characters | Missing, 0–19 characters, above 2000 characters |
| Location | 1–200 characters | Missing, 0 characters, above 200 characters |
| Resolution Note | At least 20 non-whitespace characters | Missing, 0–19 non-whitespace characters |
| Category | One supported category | Missing or unsupported value |
| Priority | One supported priority | Missing or unsupported value during priority modification |
| Impact | One supported impact | Missing or unsupported value |
| Technician | Existing active Technician account | Nonexistent account, inactive account, incorrect role |

The validation results assume that other required operation conditions are satisfied.

## 15. Form-Based Operation Specifications

The following rule-intensive operation specifications provide an initial basis for the formal SRS.

### 15.1 FS-01 – Assign Technician

| Attribute | Specification |
|---|---|
| Operation | Assign Technician |
| Primary Actor | Help Desk Coordinator |
| Purpose | Assign an Open ticket to one eligible technician |
| Trigger | Coordinator submits an assignment request |
| Input | Ticket identifier, selected technician identifier, expected record version |
| Preconditions | Active coordinator, existing Open ticket, no existing assignee |
| Validation | Technician exists, account is active, Technician role is present, record version is current |
| Normal Processing | Validate request, assign technician, change status to Assigned, record history, update version |
| Output | Assignment confirmation and updated ticket information |
| Postconditions | Exactly one current assignee; Assigned status; original deadline preserved |
| Failure Conditions | Unauthorized actor, invalid state, ineligible technician, outdated version, persistence failure |
| Failure Outcome | Reject operation and preserve existing ticket data |
| Related Rules | BR-04, BR-05, BR-06, BR-07, BR-11, BR-12, BR-17 |
| Related Requirements | FRC-07, FRC-13, FRC-14, FRC-17 |

### 15.2 FS-02 – Reopen Ticket

| Attribute | Specification |
|---|---|
| Operation | Reopen Ticket |
| Primary Actor | Ticket Owner |
| Purpose | Resume investigation of an unresolved or recurring original problem |
| Trigger | Requester submits a reopening request |
| Input | Ticket identifier and expected record version |
| Preconditions | Active authenticated Requester, ticket ownership, Resolved status |
| Validation | Valid resolution timestamp, elapsed time within 72 hours, eligible current assignee, current record version |
| Normal Processing | Validate request, change status to In Progress, preserve historical information, record reopening, update version |
| Output | Reopening confirmation and updated ticket information |
| Postconditions | In Progress status; original response timestamp and deadline preserved |
| Failure Conditions | Unauthorized user, invalid state, invalid or expired reopening period, inactive assignee, outdated version |
| Failure Outcome | Reject operation and preserve existing ticket data |
| Related Rules | BR-07, BR-09, BR-11, BR-12, BR-16, BR-17, BR-18 |
| Related Requirements | FRC-09, FRC-12, FRC-13, FRC-14, FRC-17 |
| Decision Table | DT – Ticket Reopening |

These specifications will be refined and referenced during formal system requirements specification.

## 16. Error and Exception Handling

| Error ID | Condition | Expected System Behavior |
|---|---|---|
| ERR-01 | Unauthenticated access | Require authentication |
| ERR-02 | Unauthorized operation | Reject without exposing restricted information |
| ERR-03 | Ticket not found or inaccessible | Return an appropriate unavailable-resource result |
| ERR-04 | Invalid ticket input | Display field-specific validation errors |
| ERR-05 | Unsupported category | Reject category value |
| ERR-06 | Unsupported priority | Reject priority value |
| ERR-07 | Ineligible technician | Reject assignment or reassignment |
| ERR-08 | Invalid lifecycle transition | Reject requested transition |
| ERR-09 | Invalid resolution note | Reject resolution |
| ERR-10 | Invalid or expired reopening period | Reject reopening |
| ERR-11 | Inactive or ineligible current assignee | Require coordinator assignment recovery |
| ERR-12 | Outdated record version | Report concurrency conflict and require refreshed information |
| ERR-13 | Persistence failure | Roll back operation and display an appropriate error |
| ERR-14 | Reassignment to the current assignee | Reject no-change operation |
| ERR-15 | Missing or unsupported impact | Reject ticket creation |
| ERR-16 | Invalid location | Reject ticket creation |

Error identifiers define logical application outcomes.

Exact user interface messages and HTTP response mappings will be established during system requirements specification and implementation.

All error outcomes shall preserve data integrity.

## 17. Business Rule Traceability

### 17.1 Preliminary Candidate Mapping

| Preliminary Candidate | Formal Rule | Related Functional Candidates |
|---|---|---|
| BRC-01 | BR-01 | FRC-01, FRC-02, FRC-14 |
| BRC-02 | BR-02 | FRC-02, FRC-03 |
| BRC-03 | BR-03 | FRC-02, FRC-04, FRC-15 |
| BRC-04 | BR-04 | FRC-06, FRC-07, FRC-14, FRC-18 |
| BRC-05 | BR-05 | FRC-07, FRC-14, FRC-18 |
| BRC-06 | BR-06 | FRC-07, FRC-13, FRC-17, FRC-18 |
| BRC-07 | BR-07 | FRC-09, FRC-14, FRC-17 |
| BRC-08 | BR-08 | FRC-09, FRC-10, FRC-13 |
| BRC-09 | BR-09 | FRC-11, FRC-12, FRC-14 |
| BRC-10 | BR-10 | FRC-15, FRC-16 |
| BRC-11 | BR-11 | FRC-05, FRC-13 |
| BRC-12 | BR-12 | FRC-14, FRC-17 |
| BRC-13 | BR-13 | FRC-03 |
| BRC-14 | BR-14 | FRC-03 |
| BRC-15 | BR-15 | FRC-10 |
| BRC-16 | BR-16 | FRC-09, FRC-12, FRC-13, FRC-15 |
| BRC-17 | BR-17 | FRC-15 |
| BRC-18 | BR-18 | FRC-09, FRC-15 |
| BRC-19 | BR-19 | FRC-03, FRC-06 |
| BRC-20 | BR-20 | FRC-06, FRC-14 |
| BRC-21 | BR-21 | FRC-15, FRC-16 |
| BRC-22 | BR-22 | FRC-03, FRC-06 |

All 22 preliminary business rule candidates have been mapped to formal business rules.

### 17.2 Scenario Traceability

| Scenario | Related Business Rules |
|---|---|
| EL-SC-01 – Ticket Creation | BR-01, BR-02, BR-03, BR-04, BR-06, BR-11, BR-12, BR-13, BR-14, BR-17, BR-19, BR-20, BR-22 |
| EL-SC-02 – Prioritization and Assignment | BR-04, BR-05, BR-06, BR-07, BR-11, BR-12, BR-17, BR-19, BR-20 |
| EL-SC-03 – Resolution and Closure | BR-05, BR-06, BR-07, BR-08, BR-09, BR-11, BR-12, BR-15, BR-16, BR-17, BR-18 |
| EL-SC-04 – Invalid Operation | BR-01, BR-04, BR-05, BR-07, BR-09, BR-12 |
| EL-SC-05 – Dashboard and Deadline Monitoring | BR-10, BR-17, BR-18, BR-20, BR-21 |

## 18. Business Rule Verification Plan

### 18.1 Preliminary Verification Cases

| Test ID | Verification Objective | Expected Result | Related Rule |
|---|---|---|---|
| TV-01 | Invalid status transition | Rejected | BR-07 |
| TV-02 | Unauthorized technician assignment | Rejected | BR-04 |
| TV-03 | Assignment to inactive technician | Rejected | BR-05 |
| TV-04 | Resolution note containing 19 non-whitespace characters | Rejected | BR-15 |
| TV-05 | Resolution note containing 20 non-whitespace characters | Length condition satisfied | BR-15 |
| TV-06 | Initial response exactly at deadline | On Time | BR-18 |
| TV-07 | No response immediately after deadline | Currently overdue | BR-10 |
| TV-08 | Reopening exactly after 72 hours | Time condition satisfied | BR-16 |
| TV-09 | Reopening more than 72 hours after resolution | Rejected | BR-16 |
| TV-10 | Concurrent competing assignments | Only one succeeds | BR-06, BR-12 |
| TV-11 | Concurrent closure and reopening | Only one succeeds | BR-07, BR-12 |
| TV-12 | Unauthorized ticket access | Rejected | BR-01, BR-09, BR-12 |
| TV-13 | Description containing 19 characters | Rejected | BR-14 |
| TV-14 | Description containing 20 characters | Length condition satisfied | BR-14 |
| TV-15 | Missing location information | Rejected | BR-22 |
| TV-16 | Missing impact information | Rejected | BR-22 |
| TV-17 | Unsupported category | Rejected | BR-19 |
| TV-18 | Coordinator selects Critical priority | Accepted | BR-20 |
| TV-19 | Technician modifies priority | Rejected | BR-04 |
| TV-20 | Overdue evaluation of Assigned ticket | Assigned status preserved | BR-21 |
| TV-21 | Assignment to user without Technician role | Rejected | BR-05 |
| TV-22 | Reassignment of eligible ticket | Original deadline preserved | BR-17 |
| TV-23 | Title containing 4 characters | Rejected | BR-13 |
| TV-24 | Title containing 5 characters | Length condition satisfied | BR-13 |
| TV-25 | Title containing 100 characters | Length condition satisfied | BR-13 |
| TV-26 | Title containing 101 characters | Rejected | BR-13 |
| TV-27 | Description containing 2000 characters | Length condition satisfied | BR-14 |
| TV-28 | Description containing 2001 characters | Rejected | BR-14 |
| TV-29 | Successful ticket creation | Open, Medium, unique ID, no assignee | BR-03 |
| TV-30 | Resolution by unassigned technician | Rejected | BR-08 |
| TV-31 | Closure by another requester | Rejected | BR-09 |
| TV-32 | Reopening a Closed ticket | Rejected | BR-07, BR-09 |
| TV-33 | Successful technician reassignment | One assignee and assignment history retained | BR-06, BR-11 |
| TV-34 | Invalid operation changes no stored data | Original data preserved | BR-12 |
| TV-35 | Response recorded after deadline | Late response; current overdue flag cleared | BR-10, BR-18 |
| TV-36 | Priority modification | Original response deadline preserved | BR-17 |
| TV-37 | Successful reopening | Original response timestamp preserved | BR-16, BR-18 |
| TV-38 | Reopening with inactive assignee | Rejected until assignment recovery | BR-16 |
| TV-39 | Recovery assignment of Resolved ticket | Resolved status and resolution deadline preserved | BR-05, BR-06 |
| TV-40 | Successful ticket state modification | Required history entry recorded | BR-11 |
| TV-41 | Whitespace-only mandatory field | Rejected | BR-02 |
| TV-42 | Reassignment to current technician | Rejected without duplicate history | BR-06, BR-11 |
| TV-43 | Ticket creation by unauthorized role | Rejected | BR-01 |
| TV-44 | Resolution with valid note by assigned technician | Resolved state and resolution timestamp recorded | BR-08 |
| TV-45 | History persistence failure during ticket update | Entire transaction rolled back | BR-11, BR-12 |
| TV-46 | Newly created ticket response deadline | Creation timestamp plus exactly 24 hours | BR-17 |
| TV-47 | Unsupported priority value | Rejected | BR-20 |
| TV-48 | Location containing 200 characters | Length condition satisfied | BR-22 |
| TV-49 | Location containing 201 characters | Rejected | BR-22 |
| TV-50 | Supported mandatory fields supplied | Input validation conditions satisfied | BR-02 |
| TV-51 | Resolution note with 19 non-whitespace characters and additional spaces | Rejected | BR-15 |
| TV-52 | Initial response at 24 hours and one second | Late response | BR-18 |
| TV-53 | No response exactly at deadline | Not currently overdue | BR-10 |
| TV-54 | Second resolution after reopening | New resolution timestamp and reopening window | BR-16 |
| TV-55 | Unauthorized coordinator dashboard access | Rejected without exposing dashboard data | BR-12, Section 12.1 |
| TV-56 | Technician workload calculation | Count Assigned and In Progress tickets only | Section 12.5 |
| TV-57 | Dashboard priority ordering | Critical before High; oldest first within equal priority | Section 12.4 |
| TV-58 | Dashboard refresh | No ticket mutations or new history entries | BR-21, Section 12.7 |
| TV-59 | Valid initial assignment | Assigned status and eligible technician reference | BR-04–07 |
| TV-60 | Ticket owner confirms resolution | Closed status and closure timestamp recorded | BR-07, BR-09 |

These test cases are preliminary verification specifications.

No automated test execution or implementation result is claimed in this document.

### 18.2 Business Rule Verification Coverage

| Business Rule | Representative Verification Cases |
|---|---|
| BR-01 | TV-12, TV-43 |
| BR-02 | TV-41, TV-50 |
| BR-03 | TV-29 |
| BR-04 | TV-02, TV-19 |
| BR-05 | TV-03, TV-21, TV-39 |
| BR-06 | TV-10, TV-33, TV-42 |
| BR-07 | TV-01, TV-11, TV-32 |
| BR-08 | TV-30, TV-44 |
| BR-09 | TV-31, TV-32, TV-60 |
| BR-10 | TV-07, TV-35, TV-53 |
| BR-11 | TV-33, TV-40, TV-45 |
| BR-12 | TV-10, TV-11, TV-34, TV-45 |
| BR-13 | TV-23–26 |
| BR-14 | TV-13, TV-14, TV-27, TV-28 |
| BR-15 | TV-04, TV-05, TV-51 |
| BR-16 | TV-08, TV-09, TV-38, TV-54 |
| BR-17 | TV-22, TV-36, TV-46 |
| BR-18 | TV-06, TV-35, TV-37, TV-52 |
| BR-19 | TV-17, TV-50 |
| BR-20 | TV-18, TV-29, TV-47 |
| BR-21 | TV-20, TV-58 |
| BR-22 | TV-15, TV-16, TV-48, TV-49 |

All 22 formal business rules have at least one preliminary verification candidate.

The actual test implementation will include additional conditions and combinations where necessary.

### 18.3 Planned TDD Focus Areas

| TDD Area | Representative Business Rules | Verification Focus |
|---|---|---|
| TDD-A01 – Ticket Creation Validation | BR-01, BR-02, BR-03, BR-13, BR-14, BR-19, BR-22 | Equivalence partitioning and boundary value analysis |
| TDD-A02 – Technician Assignment | BR-04, BR-05, BR-06 | Authorization and technician eligibility |
| TDD-A03 – State Transition Management | BR-07, BR-09 | Valid and invalid lifecycle transitions |
| TDD-A04 – Resolution Validation | BR-08, BR-15 | Resolution note and technician authorization |
| TDD-A05 – Ticket Reopening | BR-16 | Decision table and 72-hour boundary |
| TDD-A06 – Response Deadline Management | BR-10, BR-17, BR-18, BR-21 | Controlled clock and deadline boundaries |
| TDD-A07 – Data Integrity | BR-11, BR-12 | Transaction handling and concurrency |

Representative Red–Green–Refactor cycles will be documented during implementation.

Integration tests will verify persistence, server-side authorization, and concurrent operation behavior.

Acceptance tests will verify complete stakeholder-facing workflows.

## 19. Requirements Change Preparation

### 19.1 Initial Baseline Response Policy

The initial response policy applies a uniform 24-hour deadline to all ticket priority levels.

| Priority | Initial Response Deadline |
|---|---|
| Low | 24 hours |
| Medium | 24 hours |
| High | 24 hours |
| Critical | 24 hours |

### 19.2 Future Change Candidate

| Attribute | Value |
|---|---|
| Candidate ID | CHG-CAND-01 |
| Change Title | Priority-Based SLA and Escalation Policy |
| Source | IQ-08, IQ-12, IQ-16, IQ-17 |
| Affected Rules | BR-04, BR-10, BR-17, BR-18, BR-20, BR-21 |
| Potential Impact | Deadline calculation, priority management, dashboard, authorization, and automated tests |
| Current Status | Deferred Change Candidate |

A future change may introduce priority-specific response deadlines and escalation behavior.

The exact policy, including deadline durations and the effect of priority changes on existing deadlines, will be defined through formal requirements change management.

The initial business rule shall first be implemented and verified.

A subsequent approved change will update the affected requirements, business rules, implementation, and regression tests.

No completed requirements change or implementation is claimed at this stage.

## 20. Design Decisions and Assumptions

The following decisions refine the preliminary requirements identified in CIHD-DOC-003.

| Decision ID | Design Decision | Rationale |
|---|---|---|
| BRD-01 | Title and description lengths are calculated after trimming | Consistent input validation |
| BRD-02 | Resolution notes count non-whitespace characters | Prevent whitespace from satisfying the minimum length |
| BRD-03 | Location length is limited to 200 characters | Bounded and sufficient location information |
| BRD-04 | Medium is the default ticket priority | Consistent initialization |
| BRD-05 | Impact does not automatically determine priority | Preserve coordinator decision authority |
| BRD-06 | Deadline and reopening periods use elapsed UTC time | Deterministic and testable timing |
| BRD-07 | Closed is a terminal ticket state | Prevent undefined post-closure transitions |
| BRD-08 | Reassignment preserves the existing lifecycle state | Maintain workflow continuity |
| BRD-09 | Resolved tickets with ineligible assignees support recovery reassignment | Prevent reopening deadlocks |
| BRD-10 | Optimistic concurrency protects conflicting updates | Prevent lost updates |
| BRD-11 | Overdue is a calculated independent flag | Preserve lifecycle consistency |
| BRD-12 | Ticket changes and history records are persisted atomically | Maintain traceable data integrity |
| BRD-13 | One operational role per account is used initially | Simplify authorization |
| BRD-14 | Category and priority changes are limited to unresolved tickets | Preserve completed ticket information |
| BRD-15 | Reassignment to the current assignee is rejected | Prevent duplicate history records |
| BRD-16 | Dashboard workload includes Assigned and In Progress tickets | Measure outstanding technician responsibilities |
| BRD-17 | Critical tickets are displayed before High tickets | Improve operational visibility |
| BRD-18 | Reopening does not reset the first response deadline | Preserve original response performance records |

These decisions are internal project design decisions.

They will be incorporated into the formal requirements baseline and evaluated during independent requirements review.

## 21. Deferred Business Rules

The following capabilities are intentionally excluded from the initial business rule baseline:

- Priority-dependent response deadlines.
- Working-hour and holiday calculations.
- Automatic SLA escalation.
- Technician-controlled priority escalation.
- Pending User lifecycle state.
- Pending Vendor lifecycle state.
- SLA timer pausing.
- Automatic ticket closure.
- Multiple simultaneous assignees.
- Multiple operational roles.
- Institutional LDAP or SSO integration.
- On-behalf ticket creation.
- Ticket attachments and messaging.
- Real notification delivery.
- Advanced service performance reporting.
- User satisfaction ratings.

Deferred capabilities shall require appropriate requirements analysis, scope approval, and updated verification conditions before implementation.

## 22. Business Rules Review

### 22.1 Review Criteria

The business rules document shall be evaluated according to:

- Correctness.
- Completeness.
- Consistency.
- Feasibility.
- Clarity.
- Testability.
- Traceability.

### 22.2 Documentation Checklist

| Review Item | Status |
|---|---|
| All preliminary business rule candidates mapped | Prepared |
| Unique business rule identifiers defined | Prepared |
| Sources and rationales recorded | Prepared |
| Input validation boundaries defined | Prepared |
| Categories, priorities, and impact levels defined | Prepared |
| Role-based authorization matrix prepared | Prepared |
| Ticket lifecycle transitions defined | Prepared |
| Assignment and reassignment rules defined | Prepared |
| Resolution and reopening conditions defined | Prepared |
| Response deadline calculations defined | Prepared |
| Concurrent operation outcomes defined | Prepared |
| Decision table prepared | Prepared |
| Form-based operation specifications prepared | Prepared |
| Verification candidates and traceability prepared | Prepared |
| Documentation self-review | Completed – Passed |

Independent requirements review remains a subsequent activity associated with formal requirements specification.

### 22.3 Document Approval Record

| Attribute | Value |
|---|---|
| Review Type | Documentation Self-Review |
| Reviewer | Kadir Altıntaş |
| Review Date | 2026-11-27 |
| Review Status | Completed |
| Review Result | Passed (15/15) |
| Approved Version | 1.0 |

## 23. Business Rule Summary

| Artifact | Quantity |
|---|---|
| Formal Business Rules | 22 |
| Mapped Preliminary Business Rule Candidates | 22 |
| Ticket Categories | 6 |
| Priority Levels | 4 |
| Impact Levels | 3 |
| Operational Application Roles | 3 |
| Ticket Lifecycle States | 5 |
| Permitted Transitions Between Existing States | 5 |
| Role-Based Authorization Matrices | 1 |
| State Transition Tables | 1 |
| State Transition Matrices | 1 |
| Reduced Decision Tables | 1 |
| Decision Table Rules | 7 |
| Form-Based Operation Specifications | 2 |
| Error and Exception Definitions | 16 |
| Preliminary Verification Candidates | 60 |
| Additional Decision Table Verification Cases | 7 |
| Planned TDD Focus Areas | 7 |
| Recorded Design Decisions | 18 |

Preliminary verification candidates describe expected behavior and future testing activities rather than executed tests.

## 24. Conclusion

This document establishes the initial business rule specification for the Campus IT Help Desk system.

The twenty-two preliminary business rule candidates have been refined into formal, uniquely identified, and testable rules.

The specification defines mandatory ticket information, role-based authorization, technician eligibility, assignment constraints, lifecycle transitions, resolution validation, requester confirmation, time-limited reopening, and service deadline monitoring.

Input validation boundaries, exception handling, concurrency behavior, and transaction integrity have been explicitly documented.

The authorization matrix, state transition model, decision table, and form-based operation specifications provide a structured foundation for formal requirements specification and subsequent development.

The business rules will be linked to system requirements, Jira work items, acceptance criteria, UML diagrams, and automated verification activities.

Any changes introduced after formal baseline approval shall be managed through the project's requirements change management process.

## 25. Revision History and Assistance Record

### 25.1 Revision History

| Version | Description |
|---|---|
| 1.0 | Initial formal business rule specification, authorization matrix, state model, decision table, operation specifications, and verification plan |

### 25.2 Assistance Record

AI assistance was used to organize the business rule specification, refine preliminary rule candidates, identify boundary conditions, prepare the authorization matrix and decision table, and establish preliminary verification cases.

The project author is responsible for checking and adopting the documented rules, verifying their implementation, and explaining the resulting design decisions.

## 26. References

- Software Engineering Semester Project Guidelines – Section 3: Requirements Engineering.
- Software Engineering Semester Project Guidelines – Section 13: Topic 4 – IT Help Desk and Service Request Workflow.
- Campus IT Help Desk – Project Proposal.
- CIHD-DOC-001 – Kanban Workflow Policies and Metrics.
- CIHD-DOC-002 – Stakeholder Identification and Analysis.
- CIHD-DOC-003 – Requirements Elicitation, Version 1.0.
- INT-01 – Stakeholder Interview Record and Requirements Findings, as documented in CIHD-DOC-003.