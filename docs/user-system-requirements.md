# Campus IT Help Desk
## Initial User and System Requirements Specification

## Controlled change overlay — CR-02

**Effective approved requirements:** CIHD-RB-01 + CR-01 + [CR-02 — Automatic Closure of Unconfirmed Resolved Tickets](requirements-change-log.md#cr-02--automatic-closure-of-unconfirmed-resolved-tickets) ([CIHD-49](https://kadiraltintas.atlassian.net/browse/CIHD-49)). This later delta takes precedence over incompatible initial-baseline and CR-01 statements excluding automatic closure. Earlier versions, approvals, planned dates and evidence remain historical; all unaffected rules (including the CR-01 SLA policy) remain effective. Implementation and verification status are tracked separately in the change log.

| Requirement / baseline AC | Effective CR-02 delta |
|---|---|
| UR-03/06/07/08; SR-10/13 | Preserve requester confirmation; add system-only closure of eligible Resolved tickets strictly beyond 72 elapsed hours since latest resolution. Set actual UTC closure time; Closed remains terminal. AC-SR-13-06 now requires strict expiry, internal execution and no premature closure. Other manual closure AC remain effective. |
| SR-14 | Existing inclusive reopening boundary, ownership, account, assignment and version guards remain unchanged. A subsequent resolution establishes a new period. |
| SR-18 | Significant operations include AutoCloseTicket; AC-SR-18-02 identifies a valid responsible user for ordinary operations or System for automatic closure. System actor is represented by null only for AutoCloseTicket. |
| SR-19 | Internal command uses the loaded expected version; state, latest resolution and version revalidated in a serializable transaction. Ticket and exactly one history entry are atomic; failed/conflicting attempts leave no partial mutation. |
| SR-02/05/20/23 | No external automatic closure authority; permitted details show System and closure explanation, dashboard reflects persisted status, existing authorization and read-only behavior retained. |

AC-CR-02-01–16 define measurable verification; see CIHD-49 and the change log. Default worker starts after database initialization, repeats every 60 seconds using TimeProvider, retries on later sweeps and catches up on restart. Maintenance can explicitly disable scheduling; it defaults to enabled. No new NFR threshold or notifications are introduced. Reverify NFR-02/03/05/06 and AT-01–05 without altering their approved thresholds.

---

## Controlled change overlay — CR-01

**Effective approved requirements:** initial baseline CIHD-RB-01 plus [CR-01 — Priority-Based SLA and Escalation Policy](requirements-change-log.md#cr-01--priority-based-sla-and-escalation-policy) (CIHD-48). The original document version, planned dates, initial approval, and baseline content below are retained as historical records. Where the following delta conflicts with the original baseline, the approved CR-01 specification takes precedence; all unaffected requirements remain applicable. Implementation, regression and integration status are tracked separately in the change log.

| Requirement / baseline AC | Effective CR-01 delta |
|---|---|
| UR-02/03/05/08; SR-02 | Distinguish coordinator classification from assigned technician escalation; expose only eligible operations and evaluate against the applicable stored deadline. |
| SR-04; SR-15; AC-SR-15-01/02 | Creation remains Open/Medium with UTC creation + 12h. Priority target table: Low 24h, Medium 12h, High 4h, Critical 30min (elapsed time). |
| SR-07; AC-SR-07-03 | Coordinator may increase/decrease priority in Open/Assigned/In Progress. Active currently assigned technicians may strictly increase priority in Assigned/In Progress only; no category/assignment authority, same/downward priority or invalid-state mutation. |
| SR-07; AC-SR-07-05; SR-15; AC-SR-15-03 | Actual priority changes before first response recalculate from original creation. After first response, stored deadline and outcome freeze. Category-only/no-op, assignment/reassignment/reopening preserve deadline; existing stored legacy deadlines retained until eligible pre-response reprioritization. |
| SR-18/19/23 | Persist old/new priority and changed deadline with actor/time, revalidate live account/assignment and original version, atomic write/rollback, reject stale or unauthorized commands. |
| SR-11/16/17/20/21 | Existing first-response event, strict boundaries, immutable recorded outcome and read-only monitoring retained. |

The revised criteria above replace only incompatible initial-baseline expectations. The 13 additional measurable criteria in CIHD-48 and the change log define verification of CR-01; original stable requirement and AC identifiers are retained. NFR-02/03/05 are reverified without changing thresholds. No calendar, automatic escalation, automatic closure or new status is added.

---

| Document Information | Value |
|---|---|
| Document ID | CIHD-DOC-005 |
| Related Work Item | CIHD-5 |
| Version | 1.0 |
| Planned Start Date | 2026-11-13 |
| Planned Completion Date | 2026-11-14 |
| Methodology | Kanban |
| Status | Approved |

## 1. Purpose

This document defines the initial formal user and system requirements for the Campus IT Help Desk application.

The requirements are derived from stakeholder identification, stakeholder feedback, requirements elicitation, operational scenario analysis, and the approved Business Rules Specification.

The primary objective is to establish a consistent, traceable, feasible, and verifiable requirements specification that supports subsequent system modeling, architecture design, development, and automated verification.

This document provides the foundation for:

- Software Requirements Specification (SRS).
- UML system modeling.
- Domain model design.
- Development backlog preparation.
- Acceptance criteria definition.
- Test-Driven Development.
- Integration and acceptance testing.
- Requirements traceability.
- Requirements change management.

## 2. System Scope

### 2.1 System Overview

Campus IT Help Desk is a standalone web-based technical support request management application designed for a university IT department.

The application centralizes technical support requests and provides controlled operational workflows for requesters, IT technicians, and Help Desk Coordinators.

The system supports ticket submission, classification, prioritization, technician assignment, status management, resolution documentation, requester confirmation, reopening, and response deadline monitoring.

### 2.2 Core Capabilities

The initial Minimum Viable Product consists of five connected capabilities.

| Capability ID | Capability | Description |
|---|---|---|
| CAP-01 | Ticket Creation and Tracking | Authenticated ticket submission and access to personal ticket information |
| CAP-02 | Classification and Prioritization | Controlled categorization, impact assessment, and priority management |
| CAP-03 | Technician Assignment | Assignment and reassignment of eligible technicians |
| CAP-04 | Ticket Lifecycle Management | Controlled status transitions, resolution, closure, and reopening |
| CAP-05 | Service Dashboard and Deadline Monitoring | Operational statistics, technician workloads, and response deadline evaluation |

Authentication, authorization, audit history, validation, and data integrity support all relevant capabilities.

### 2.3 Operational Actors

| Actor ID | Actor | Related Stakeholder | Responsibility |
|---|---|---|---|
| ACT-01 | Requester | STK-01 | Submit, track, close, and reopen personal tickets |
| ACT-02 | IT Technician | STK-02 | Investigate and resolve assigned tickets |
| ACT-03 | Help Desk Coordinator | STK-03 | Classify, prioritize, assign, reassign, and monitor tickets |

The IT Department Manager (STK-04) remains an indirect stakeholder.

A separate management interface is not required within the initial MVP.

### 2.4 Out-of-Scope Capabilities

The following capabilities are excluded from the initial baseline:

- Institutional LDAP and SSO integration.
- Automatic machine diagnosis.
- Real email and SMS notification delivery.
- Ticket messaging and file attachments.
- Automatic ticket closure.
- Pending User and Pending Vendor states.
- Multiple simultaneous technician assignments.
- Multiple operational roles per account.
- Knowledge base functionality.
- External equipment inventory integration.
- Advanced service performance analytics.
- User satisfaction ratings.
- On-behalf ticket creation.
- Automatic technician assignment.

Priority-dependent response deadlines and escalation policies remain recorded as future requirements change candidates.

## 3. Requirements Specification Framework

### 3.1 Requirement Identification

Each requirement has a unique identifier.

| Prefix | Requirement Type |
|---|---|
| UR | User Requirement |
| SR | System Requirement |
| NFR | Non-Functional Requirement |
| BR | Business Rule |
| FRC | Functional Requirement Candidate |
| NFRC | Non-Functional Requirement Candidate |
| AC | Acceptance Criterion |
| TV | Preliminary Verification Candidate |
| FS | Form-Based Specification |

Identifiers shall remain stable throughout requirements engineering, implementation, verification, and change management.

Retired identifiers shall not be reused for unrelated requirements.

### 3.2 Requirements Classification

Requirements are classified using two separate dimensions.

**Specification Level**

| Level | Description |
|---|---|
| User | High-level stakeholder-oriented capability or expectation |
| System | Detailed and verifiable system behavior or constraint |

**Requirement Nature**

| Nature | Description |
|---|---|
| Functional | Defines behavior, operations, or system responses |
| Non-Functional | Defines measurable quality attributes or constraints |

Domain origin is recorded separately from requirement nature.

A domain-derived requirement may be functional or non-functional.

This document primarily defines functional user and system requirements.

Measurable non-functional requirements will be specified in CIHD-6.

### 3.3 Requirement Source Classification

| Source Type | Description |
|---|---|
| Stakeholder-Derived | Based on identified stakeholder needs and recorded feedback |
| Domain-Derived | Based on operational IT help desk policies and domain rules |
| Analysis-Derived | Based on scenarios, exceptions, conflicts, or requirements analysis |
| Technical-Derived | Based on technical constraints and adopted implementation decisions |
| Organizational | Based on project methodology, assignment guidelines, and development practices |

A requirement may have more than one source classification.

### 3.4 Requirements Attributes

Each formal requirement includes the following attributes:

- Requirement identifier.
- Requirement statement.
- Specification level.
- Functional or non-functional nature.
- Source classification.
- Source references.
- Rationale.
- Priority.
- Dependencies.
- Related business rules.
- Status.
- Version.
- Verification method.
- Acceptance criteria.

### 3.5 Requirement Priority

MoSCoW prioritization is used.

| Priority | Description |
|---|---|
| Must Have | Essential for the initial operational workflow |
| Should Have | Important but not essential to the initial release |
| Could Have | Optional enhancement |
| Won't Have for Now | Deferred from the current release scope |

The requirements in this document describe the essential initial workflow and are classified as Must Have.

Detailed development ordering and deferred capability prioritization will be established during CIHD-7.

### 3.6 Requirement Status

| Status | Description |
|---|---|
| Draft | Requirement prepared for review |
| Approved | Requirement accepted for the defined baseline |
| Implemented | Required behavior has been implemented |
| Verified | Implementation has satisfied the specified verification conditions |
| Deferred | Requirement postponed to a future release or change request |
| Changed | Requirement modified through requirements change management |
| Retired | Requirement removed from the active baseline |

All requirements defined in this initial document have Draft status and Version 1.0 unless explicitly stated otherwise.

Document approval does not imply that requirements have been implemented or verified.

Formal baseline approval remains subject to the subsequent SRS review.

### 3.7 Verification Methods

| Method | Description |
|---|---|
| Inspection | Review requirements, design, documentation, or configuration |
| Unit Test | Verify isolated domain behavior |
| Integration Test | Verify interactions involving persistence, authorization, or application components |
| Acceptance Test | Verify stakeholder-facing workflows and expected outcomes |
| Demonstration | Observe required application behavior in a controlled environment |

Verification methods describe planned activities.

No test execution result is claimed in this document.

## 4. User Requirements

### 4.1 UR-01 – Authentication and Secure Access

**Requirement Statement**

Authorized users shall be able to access the system and perform operations appropriate to their assigned operational roles.

| Attribute | Value |
|---|---|
| Requirement ID | UR-01 |
| Specification Level | User |
| Nature | Functional |
| Source Classification | Stakeholder-Derived, Domain-Derived |
| Source | SN-03, SN-12, IQ-19, INT-F16 |
| Rationale | Protect technical support information and prevent unauthorized operations |
| Priority | Must Have |
| Dependencies | None |
| Related Business Rules | BR-01, BR-04, BR-09, BR-12 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Acceptance Test, Integration Test |
| Related System Requirements | SR-01, SR-02, SR-23 |

**Acceptance Criteria**

- AC-UR-01-01: An active user with valid credentials can authenticate.
- AC-UR-01-02: Protected operations are unavailable to unauthenticated users.
- AC-UR-01-03: Users cannot perform operations outside their authorized roles.
- AC-UR-01-04: Users cannot access tickets outside their permitted access scope.

### 4.2 UR-02 – Ticket Creation

**Requirement Statement**

Requesters shall be able to submit technical support tickets containing the information required for operational investigation and prioritization.

| Attribute | Value |
|---|---|
| Requirement ID | UR-02 |
| Specification Level | User |
| Nature | Functional |
| Source Classification | Stakeholder-Derived, Domain-Derived |
| Source | SN-01, IQ-01, IQ-02, INT-F01, INT-F02 |
| Rationale | Centralize technical support requests and collect sufficient problem information |
| Priority | Must Have |
| Dependencies | UR-01 |
| Related Business Rules | BR-01, BR-02, BR-03, BR-13, BR-14, BR-19, BR-22 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Acceptance Test |
| Related System Requirements | SR-03, SR-04, SR-15, SR-18 |

**Acceptance Criteria**

- AC-UR-02-01: An authenticated active requester can submit a ticket containing valid mandatory information.
- AC-UR-02-02: The system provides a unique ticket identifier.
- AC-UR-02-03: The created ticket has Open status and Medium priority.
- AC-UR-02-04: Missing or invalid mandatory information prevents ticket creation.

### 4.3 UR-03 – Ticket Tracking and History

**Requirement Statement**

Requesters shall be able to access their own support tickets and review current status, priority, assignment, response information, and resolution history.

| Attribute | Value |
|---|---|
| Requirement ID | UR-03 |
| Specification Level | User |
| Nature | Functional |
| Source Classification | Stakeholder-Derived |
| Source | SN-02, SN-03, IQ-03, INT-F03 |
| Rationale | Improve transparency and allow requesters to monitor support progress |
| Priority | Must Have |
| Dependencies | UR-01, UR-02 |
| Related Business Rules | BR-09, BR-11, BR-12, BR-21 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Acceptance Test, Integration Test |
| Related System Requirements | SR-02, SR-05, SR-17, SR-18 |

**Acceptance Criteria**

- AC-UR-03-01: A requester can view a list of their own tickets.
- AC-UR-03-02: Ticket details display status, category, priority, impact, assignment, and applicable timestamps.
- AC-UR-03-03: Available resolution notes and successful-operation history are visible.
- AC-UR-03-04: A requester cannot retrieve another requester's ticket through direct navigation or manipulated identifiers.

### 4.4 UR-04 – Technician Assignment and Reassignment

**Requirement Statement**

Help Desk Coordinators shall be able to assign support tickets to eligible technicians and correct existing assignments when operationally necessary.

| Attribute | Value |
|---|---|
| Requirement ID | UR-04 |
| Specification Level | User |
| Nature | Functional |
| Source Classification | Stakeholder-Derived, Domain-Derived |
| Source | SN-08, IQ-13, IQ-14, INT-F09, INT-F12 |
| Rationale | Ensure operational accountability and continuity of technical support |
| Priority | Must Have |
| Dependencies | UR-01, UR-02 |
| Related Business Rules | BR-04, BR-05, BR-06, BR-07, BR-11, BR-12, BR-17 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Acceptance Test, Integration Test |
| Related System Requirements | SR-08, SR-09, SR-18, SR-19 |

**Acceptance Criteria**

- AC-UR-04-01: A coordinator can assign an Open ticket to an active eligible technician.
- AC-UR-04-02: Successful initial assignment changes the ticket status to Assigned.
- AC-UR-04-03: A ticket cannot have multiple simultaneous assignees.
- AC-UR-04-04: The coordinator can reassign eligible tickets.
- AC-UR-04-05: Invalid technician assignments are rejected.
- AC-UR-04-06: Reassignment preserves the original response deadline.

### 4.5 UR-05 – Ticket Classification and Prioritization

**Requirement Statement**

Help Desk Coordinators shall be able to classify and prioritize eligible support tickets according to their technical characteristics and operational impact.

| Attribute | Value |
|---|---|
| Requirement ID | UR-05 |
| Specification Level | User |
| Nature | Functional |
| Source Classification | Stakeholder-Derived, Domain-Derived |
| Source | SN-07, IQ-02, IQ-08, IQ-11, IQ-12 |
| Rationale | Support consistent prioritization and appropriate distribution of technical support work |
| Priority | Must Have |
| Dependencies | UR-01, UR-02 |
| Related Business Rules | BR-04, BR-19, BR-20, BR-22 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Acceptance Test |
| Related System Requirements | SR-03, SR-06, SR-07, SR-18 |

**Acceptance Criteria**

- AC-UR-05-01: Six technical support categories are available.
- AC-UR-05-02: Four priority levels are available.
- AC-UR-05-03: Three operational impact levels are available during ticket creation.
- AC-UR-05-04: A coordinator can modify categories and priorities of eligible tickets.
- AC-UR-05-05: Unauthorized priority modifications are rejected.

### 4.6 UR-06 – Ticket Progress and Resolution

**Requirement Statement**

IT Technicians shall be able to access assigned tickets, record the beginning of technical work, and document successful resolutions through permitted lifecycle operations.

| Attribute | Value |
|---|---|
| Requirement ID | UR-06 |
| Specification Level | User |
| Nature | Functional |
| Source Classification | Stakeholder-Derived, Domain-Derived |
| Source | SN-04, SN-05, SN-06, IQ-06, IQ-07, IQ-09 |
| Rationale | Enable controlled technical investigation and documented resolution |
| Priority | Must Have |
| Dependencies | UR-01, UR-04 |
| Related Business Rules | BR-07, BR-08, BR-11, BR-15, BR-18 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Acceptance Test, Integration Test |
| Related System Requirements | SR-02, SR-05, SR-10, SR-11, SR-12, SR-18 |

**Acceptance Criteria**

- AC-UR-06-01: A technician can access tickets assigned to their account.
- AC-UR-06-02: An authorized technician can start work on an Assigned ticket.
- AC-UR-06-03: A valid resolution note is required before resolving a ticket.
- AC-UR-06-04: Successful resolution changes the ticket status to Resolved.
- AC-UR-06-05: Technicians cannot modify tickets assigned to another technician.

### 4.7 UR-07 – Ticket Closure and Reopening

**Requirement Statement**

Requesters shall be able to confirm successful technical resolutions and reopen eligible tickets when the original problem persists.

| Attribute | Value |
|---|---|
| Requirement ID | UR-07 |
| Specification Level | User |
| Nature | Functional |
| Source Classification | Stakeholder-Derived, Domain-Derived |
| Source | SN-02, IQ-04, IQ-05, INT-F04, INT-F05 |
| Rationale | Separate technical resolution from requester confirmation and support unresolved problems |
| Priority | Must Have |
| Dependencies | UR-01, UR-03, UR-06 |
| Related Business Rules | BR-07, BR-09, BR-11, BR-12, BR-16 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Acceptance Test, Integration Test |
| Related System Requirements | SR-09, SR-10, SR-13, SR-14, SR-18, SR-19 |

**Acceptance Criteria**

- AC-UR-07-01: A requester can close their own Resolved ticket.
- AC-UR-07-02: A requester can reopen an eligible Resolved ticket within 72 elapsed hours.
- AC-UR-07-03: Successful reopening returns the ticket to In Progress.
- AC-UR-07-04: Reopening outside the permitted period is rejected.
- AC-UR-07-05: Closed tickets cannot be reopened.
- AC-UR-07-06: Unauthorized closure and reopening attempts are rejected.

### 4.8 UR-08 – Operational Dashboard and Deadline Monitoring

**Requirement Statement**

Help Desk Coordinators shall be able to monitor ticket status distributions, priority levels, overdue requests, critical incidents, and technician workloads through an operational dashboard.

| Attribute | Value |
|---|---|
| Requirement ID | UR-08 |
| Specification Level | User |
| Nature | Functional |
| Source Classification | Stakeholder-Derived, Domain-Derived |
| Source | SN-09, SN-10, SN-11, IQ-15, IQ-16, IQ-17, IQ-18 |
| Rationale | Improve operational visibility and support timely resource allocation |
| Priority | Must Have |
| Dependencies | UR-01, UR-02, UR-04, UR-05, UR-06 |
| Related Business Rules | BR-10, BR-17, BR-18, BR-20, BR-21 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Acceptance Test, Integration Test |
| Related System Requirements | SR-15, SR-16, SR-17, SR-20, SR-21, SR-22 |

**Acceptance Criteria**

- AC-UR-08-01: Authorized coordinators can access the operational dashboard.
- AC-UR-08-02: The dashboard displays ticket counts grouped by status and priority.
- AC-UR-08-03: Currently overdue tickets are identified automatically.
- AC-UR-08-04: Critical and High unresolved tickets are displayed prominently.
- AC-UR-08-05: Technician workload counts are available.
- AC-UR-08-06: Overdue evaluation does not modify ticket lifecycle status.

## 5. Functional System Requirements

### 5.1 SR-01 – User Authentication

**Requirement Statement**

The system shall authenticate users using local account credentials before permitting access to protected functionality.

Only active accounts with a supported operational role shall be permitted to perform protected operations.

| Attribute | Value |
|---|---|
| Requirement ID | SR-01 |
| Specification Level | System |
| Nature | Functional |
| Source Classification | Stakeholder-Derived, Technical-Derived |
| Source | FRC-01, IQ-19, CON-03 |
| Rationale | Establish authenticated identity before performing protected operations |
| Priority | Must Have |
| Dependencies | Local account data |
| Related User Requirements | UR-01 |
| Related Business Rules | BR-01, BR-04, BR-09 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Integration Test |
| Verification References | TV-43 |

**Acceptance Criteria**

- AC-SR-01-01: Valid credentials for an active supported account permit authentication.
- AC-SR-01-02: Invalid credentials are rejected.
- AC-SR-01-03: Inactive accounts cannot access protected functionality.
- AC-SR-01-04: Unauthenticated requests to protected functionality are rejected or redirected to authentication.

### 5.2 SR-02 – Role and Ticket Relationship Authorization

**Requirement Statement**

The system shall enforce server-side authorization based on the authenticated user's operational role, active account status, ticket ownership, and technician assignment.

The authorization model shall support the Requester, Technician, and Coordinator roles.

| Attribute | Value |
|---|---|
| Requirement ID | SR-02 |
| Specification Level | System |
| Nature | Functional |
| Source Classification | Stakeholder-Derived, Domain-Derived |
| Source | FRC-01, FRC-05, FRC-08, FRC-14, IQ-19 |
| Rationale | Prevent unauthorized access to technical support information and operations |
| Priority | Must Have |
| Dependencies | SR-01 |
| Related User Requirements | UR-01, UR-03, UR-06 |
| Related Business Rules | BR-01, BR-04, BR-05, BR-08, BR-09 |
| Additional Reference | CIHD-DOC-004, Section 7 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Integration Test |
| Verification References | TV-02, TV-12, TV-19, TV-30, TV-31, TV-43 |

**Acceptance Criteria**

- AC-SR-02-01: Requesters can access only their own tickets.
- AC-SR-02-02: Technicians can access only tickets assigned to them.
- AC-SR-02-03: Coordinators can access all operational tickets.
- AC-SR-02-04: Protected modification operations follow the approved authorization matrix.
- AC-SR-02-05: Manipulated request identifiers do not bypass authorization.

### 5.3 SR-03 – Ticket Input Validation

**Requirement Statement**

The system shall validate all mandatory ticket input fields on the server before creating a ticket.

The following validation conditions shall apply:

| Field | Validation Rule |
|---|---|
| Title | 5–100 characters inclusive after trimming |
| Description | 20–2000 characters inclusive after trimming |
| Category | Exactly one supported category |
| Location | 1–200 characters inclusive after trimming |
| Impact | Exactly one supported impact level |

Null, empty, whitespace-only, missing, and unsupported mandatory values shall be rejected as applicable.

| Attribute | Value |
|---|---|
| Requirement ID | SR-03 |
| Specification Level | System |
| Nature | Functional |
| Source Classification | Stakeholder-Derived, Domain-Derived, Technical-Derived |
| Source | FRC-03, IQ-02, IQ-06, DEC-03, DEC-05, DEC-06 |
| Rationale | Ensure sufficient and bounded operational ticket information |
| Priority | Must Have |
| Dependencies | SR-01, SR-02 |
| Related User Requirements | UR-02, UR-05 |
| Related Business Rules | BR-02, BR-13, BR-14, BR-19, BR-22 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Unit Test, Integration Test |
| Verification References | TV-13–17, TV-23–28, TV-41, TV-48–50 |

**Acceptance Criteria**

- AC-SR-03-01: Title lengths of 5 and 100 characters are accepted when other conditions are valid.
- AC-SR-03-02: Title lengths of 4 and 101 characters are rejected.
- AC-SR-03-03: Description lengths of 20 and 2000 characters are accepted.
- AC-SR-03-04: Description lengths of 19 and 2001 characters are rejected.
- AC-SR-03-05: Location lengths of 1 and 200 characters are accepted.
- AC-SR-03-06: Missing location and location lengths above 200 characters are rejected.
- AC-SR-03-07: Missing or unsupported category and impact values are rejected.
- AC-SR-03-08: Rejected input does not create a ticket.

### 5.4 SR-04 – Ticket Creation and Initialization

**Requirement Statement**

The system shall create a uniquely identified ticket after successful authentication, authorization, and input validation.

The newly created ticket shall contain:

- A unique identifier.
- Valid mandatory ticket information.
- The authenticated requester as owner.
- Open status.
- Medium priority.
- No assigned technician.
- A UTC creation timestamp.
- An initial response deadline.
- No recorded initial response.
- No recorded resolution or closure timestamp.
- An initial concurrency version.

The system shall obtain requester identity from the authenticated account.

| Attribute | Value |
|---|---|
| Requirement ID | SR-04 |
| Specification Level | System |
| Nature | Functional |
| Source Classification | Stakeholder-Derived, Domain-Derived |
| Source | FRC-02, FRC-04, EL-SC-01 |
| Rationale | Establish a consistent and traceable initial ticket state |
| Priority | Must Have |
| Dependencies | SR-01, SR-02, SR-03 |
| Related User Requirements | UR-02 |
| Related Business Rules | BR-01, BR-02, BR-03, BR-06, BR-11, BR-17, BR-20 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Unit Test, Integration Test |
| Verification References | TV-29, TV-40, TV-46, TV-50 |

**Acceptance Criteria**

- AC-SR-04-01: A valid submission creates exactly one ticket.
- AC-SR-04-02: Two successfully created tickets have different identifiers.
- AC-SR-04-03: The initial status is Open.
- AC-SR-04-04: The initial priority is Medium.
- AC-SR-04-05: The initial assignee is absent.
- AC-SR-04-06: The owner matches the authenticated requester.
- AC-SR-04-07: The creation timestamp and initial deadline are recorded.
- AC-SR-04-08: A successful creation history entry is persisted.

### 5.5 SR-05 – Ticket Listing and Detail Retrieval

**Requirement Statement**

The system shall provide ticket lists and detail views according to the authenticated user's authorized access scope.

Ticket details shall display applicable information, including:

- Ticket identifier.
- Title and description.
- Category and impact.
- Location.
- Current status and priority.
- Current technician assignment.
- Creation timestamp.
- Initial response deadline and recorded response information.
- Available resolution information.
- Successful-operation history.

| Attribute | Value |
|---|---|
| Requirement ID | SR-05 |
| Specification Level | System |
| Nature | Functional |
| Source Classification | Stakeholder-Derived |
| Source | FRC-05, FRC-08, IQ-03, IQ-06 |
| Rationale | Provide transparent and operationally useful ticket information |
| Priority | Must Have |
| Dependencies | SR-02, SR-04 |
| Related User Requirements | UR-03, UR-06 |
| Related Business Rules | BR-11, BR-12, BR-21 |
| Additional Reference | CIHD-DOC-004, Section 7 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Integration Test, Acceptance Test |
| Verification References | TV-12, TV-40 |

**Acceptance Criteria**

- AC-SR-05-01: A requester list contains only tickets owned by the authenticated requester.
- AC-SR-05-02: A technician list contains only tickets assigned to the authenticated technician.
- AC-SR-05-03: A coordinator can retrieve all operational tickets.
- AC-SR-05-04: Detail views display the latest persisted ticket information.
- AC-SR-05-05: An empty ticket list displays an appropriate empty-state message.

### 5.6 SR-06 – Ticket Category Management

**Requirement Statement**

The system shall support exactly the following six ticket categories:

- Network & Connectivity.
- Hardware & Peripherals.
- Software & Licensing.
- Account & Access.
- Classroom / AV Systems.
- Other / General.

An authorized coordinator shall be permitted to modify the category of tickets in Open, Assigned, or In Progress status.

Category modifications shall not change the current lifecycle status.

| Attribute | Value |
|---|---|
| Requirement ID | SR-06 |
| Specification Level | System |
| Nature | Functional |
| Source Classification | Stakeholder-Derived, Domain-Derived |
| Source | FRC-06, IQ-11, DEC-01 |
| Rationale | Support consistent technical support classification |
| Priority | Must Have |
| Dependencies | SR-02, SR-04 |
| Related User Requirements | UR-05 |
| Related Business Rules | BR-04, BR-11, BR-12, BR-19 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Unit Test, Integration Test |
| Verification References | TV-17, TV-40 |

**Acceptance Criteria**

- AC-SR-06-01: All six supported category values are available.
- AC-SR-06-02: Unsupported category values are rejected.
- AC-SR-06-03: A coordinator can change the category of an eligible unresolved ticket.
- AC-SR-06-04: Category changes to Resolved or Closed tickets are rejected.
- AC-SR-06-05: A successful category change records the previous and new values.

### 5.7 SR-07 – Ticket Priority Management

**Requirement Statement**

The system shall support Low, Medium, High, and Critical priority levels.

Only an authorized coordinator shall be permitted to modify the priority of tickets in Open, Assigned, or In Progress status.

Priority modification shall not change the original response deadline in the initial baseline.

Reported impact shall not automatically determine priority.

| Attribute | Value |
|---|---|
| Requirement ID | SR-07 |
| Specification Level | System |
| Nature | Functional |
| Source Classification | Stakeholder-Derived, Domain-Derived |
| Source | FRC-06, IQ-08, IQ-12, DEC-02 |
| Rationale | Provide controlled operational urgency classification |
| Priority | Must Have |
| Dependencies | SR-02, SR-04 |
| Related User Requirements | UR-05 |
| Related Business Rules | BR-04, BR-11, BR-12, BR-17, BR-20, BR-22 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Unit Test, Integration Test |
| Verification References | TV-18, TV-19, TV-36, TV-47 |

**Acceptance Criteria**

- AC-SR-07-01: Low, Medium, High, and Critical are supported.
- AC-SR-07-02: An authorized coordinator can increase or decrease the priority of an eligible ticket.
- AC-SR-07-03: Technician and requester priority modification attempts are rejected.
- AC-SR-07-04: Unsupported priority values are rejected.
- AC-SR-07-05: Priority changes preserve the original response deadline.
- AC-SR-07-06: Priority modification is rejected for Resolved and Closed tickets.

### 5.8 SR-08 – Initial Technician Assignment

**Requirement Statement**

The system shall allow an authorized coordinator to assign an Open ticket without an existing assignee to exactly one active user with the Technician role.

A successful initial assignment shall change the ticket status to Assigned and record the assignment in ticket history.

The original response deadline shall remain unchanged.

| Attribute | Value |
|---|---|
| Requirement ID | SR-08 |
| Specification Level | System |
| Nature | Functional |
| Source Classification | Stakeholder-Derived, Domain-Derived |
| Source | FRC-07, IQ-13, IQ-14, EL-SC-02 |
| Rationale | Establish a single eligible technician responsible for a ticket |
| Priority | Must Have |
| Dependencies | SR-02, SR-04 |
| Related User Requirements | UR-04 |
| Related Business Rules | BR-04, BR-05, BR-06, BR-07, BR-11, BR-12, BR-17 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Unit Test, Integration Test |
| Verification References | TV-02, TV-03, TV-10, TV-21, TV-59 |
| Form-Based Specification | FS-01 |

**Acceptance Criteria**

- AC-SR-08-01: Valid assignment changes Open to Assigned.
- AC-SR-08-02: The selected technician becomes the only current assignee.
- AC-SR-08-03: Inactive technicians are rejected.
- AC-SR-08-04: Users without the Technician role are rejected.
- AC-SR-08-05: Unauthorized assignment attempts are rejected.
- AC-SR-08-06: Competing assignments cannot establish multiple assignees.
- AC-SR-08-07: The original response deadline is preserved.

### 5.9 SR-09 – Technician Reassignment and Recovery

**Requirement Statement**

The system shall permit authorized coordinators to replace the current assignee of eligible Assigned or In Progress tickets with another active eligible technician.

A Resolved ticket with an inactive assignee shall also permit recovery reassignment before requester reopening.

Successful reassignment shall preserve the existing lifecycle status, creation timestamp, original response deadline, initial response timestamp, and applicable resolution information.

| Attribute | Value |
|---|---|
| Requirement ID | SR-09 |
| Specification Level | System |
| Nature | Functional |
| Source Classification | Stakeholder-Derived, Analysis-Derived |
| Source | FRC-18, INT-F09, EL-SC-02, EL-SC-03 |
| Rationale | Support operational continuity without losing ticket history |
| Priority | Must Have |
| Dependencies | SR-02, SR-08 |
| Related User Requirements | UR-04, UR-07 |
| Related Business Rules | BR-04, BR-05, BR-06, BR-11, BR-12, BR-16, BR-17 |
| Additional Reference | CIHD-DOC-004, Section 8 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Unit Test, Integration Test |
| Verification References | TV-22, TV-33, TV-38, TV-39, TV-42 |

**Acceptance Criteria**

- AC-SR-09-01: A coordinator can reassign an eligible Assigned ticket.
- AC-SR-09-02: A coordinator can reassign an eligible In Progress ticket.
- AC-SR-09-03: A replacement technician must exist, be active, and have the Technician role.
- AC-SR-09-04: Reassignment preserves the existing lifecycle status.
- AC-SR-09-05: Reassignment to the same technician is rejected.
- AC-SR-09-06: A Resolved ticket with an inactive assignee supports recovery reassignment.
- AC-SR-09-07: A Resolved ticket with an eligible active assignee cannot be ordinarily reassigned.
- AC-SR-09-08: Closed tickets cannot be reassigned.
- AC-SR-09-09: Previous and replacement technician identifiers are recorded.

### 5.10 SR-10 – Ticket State Transition Enforcement

**Requirement Statement**

The system shall enforce the approved ticket lifecycle model.

Only the following transitions between existing ticket states shall be permitted.

| Current State | Next State | Authorized Actor |
|---|---|---|
| Open | Assigned | Coordinator |
| Assigned | In Progress | Assigned Technician |
| In Progress | Resolved | Assigned Technician |
| Resolved | Closed | Ticket Owner |
| Resolved | In Progress | Eligible Ticket Owner |

All transitions shall satisfy their applicable guard conditions.

Closed shall be a terminal state.

| Attribute | Value |
|---|---|
| Requirement ID | SR-10 |
| Specification Level | System |
| Nature | Functional |
| Source Classification | Domain-Derived, Stakeholder-Derived |
| Source | FRC-09, IQ-04, IQ-07, EL-SC-03, EL-SC-04 |
| Rationale | Preserve a predictable and controlled operational workflow |
| Priority | Must Have |
| Dependencies | SR-02, SR-04 |
| Related User Requirements | UR-06, UR-07 |
| Related Business Rules | BR-07, BR-08, BR-09, BR-12, BR-16 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Unit Test, Integration Test |
| Verification References | TV-01, TV-11, TV-32, TV-44, TV-59, TV-60 |

**Acceptance Criteria**

- AC-SR-10-01: All five permitted transitions succeed when their guard conditions are satisfied.
- AC-SR-10-02: Direct Open-to-Resolved transitions are rejected.
- AC-SR-10-03: Direct Assigned-to-Closed transitions are rejected.
- AC-SR-10-04: All other prohibited lifecycle transitions are rejected.
- AC-SR-10-05: Closed tickets do not permit further lifecycle transitions.
- AC-SR-10-06: Rejected transitions preserve the original state.

### 5.11 SR-11 – Start Technical Work

**Requirement Statement**

The system shall permit the currently assigned active technician to start work on an Assigned ticket.

A successful operation shall change the ticket status to In Progress.

The first successful start-work operation shall record the initial response timestamp.

| Attribute | Value |
|---|---|
| Requirement ID | SR-11 |
| Specification Level | System |
| Nature | Functional |
| Source Classification | Stakeholder-Derived, Domain-Derived |
| Source | FRC-09, FRC-15, IQ-07, EL-SC-03 |
| Rationale | Record the beginning of technical investigation and initial response |
| Priority | Must Have |
| Dependencies | SR-02, SR-08, SR-10 |
| Related User Requirements | UR-06 |
| Related Business Rules | BR-07, BR-11, BR-12, BR-18 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Unit Test, Integration Test |
| Verification References | TV-01, TV-06, TV-40, TV-52 |

**Acceptance Criteria**

- AC-SR-11-01: The assigned active technician can start work on an Assigned ticket.
- AC-SR-11-02: The resulting status is In Progress.
- AC-SR-11-03: The initial response timestamp is recorded.
- AC-SR-11-04: An unassigned technician cannot start work on the ticket.
- AC-SR-11-05: Start-work attempts from invalid states are rejected.

### 5.12 SR-12 – Ticket Resolution and Resolution Note Validation

**Requirement Statement**

The system shall permit the currently assigned active technician to resolve an In Progress ticket only when a resolution note containing at least 20 non-whitespace characters is provided.

Successful resolution shall store the resolution note, record the latest resolution timestamp, change the ticket status to Resolved, and create the corresponding history entry.

| Attribute | Value |
|---|---|
| Requirement ID | SR-12 |
| Specification Level | System |
| Nature | Functional |
| Source Classification | Stakeholder-Derived, Domain-Derived |
| Source | FRC-09, FRC-10, IQ-09, DEC-04 |
| Rationale | Ensure that technical resolutions are authorized and documented |
| Priority | Must Have |
| Dependencies | SR-02, SR-10, SR-11 |
| Related User Requirements | UR-06 |
| Related Business Rules | BR-07, BR-08, BR-11, BR-12, BR-15 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Unit Test, Integration Test |
| Verification References | TV-04, TV-05, TV-30, TV-44, TV-51, TV-54 |

**Acceptance Criteria**

- AC-SR-12-01: A resolution note containing 19 non-whitespace characters is rejected.
- AC-SR-12-02: A resolution note containing 20 non-whitespace characters satisfies the minimum length condition.
- AC-SR-12-03: Whitespace characters do not contribute to the minimum length.
- AC-SR-12-04: Successful resolution changes the status to Resolved.
- AC-SR-12-05: Successful resolution records the note and resolution timestamp.
- AC-SR-12-06: An unassigned technician cannot resolve the ticket.
- AC-SR-12-07: Resolving a ticket after reopening requires a new valid resolution note.

### 5.13 SR-13 – Requester Confirmation and Ticket Closure

**Requirement Statement**

The system shall permit only the authenticated active requester who owns a Resolved ticket to confirm its resolution and close it.

Successful closure shall change the ticket status to Closed, record the closure timestamp, and preserve previous resolution information.

| Attribute | Value |
|---|---|
| Requirement ID | SR-13 |
| Specification Level | System |
| Nature | Functional |
| Source Classification | Stakeholder-Derived, Domain-Derived |
| Source | FRC-11, IQ-04, INT-F04 |
| Rationale | Ensure that final ticket closure represents requester confirmation |
| Priority | Must Have |
| Dependencies | SR-02, SR-10, SR-12 |
| Related User Requirements | UR-07 |
| Related Business Rules | BR-07, BR-09, BR-11, BR-12 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Unit Test, Integration Test |
| Verification References | TV-11, TV-31, TV-32, TV-60 |

**Acceptance Criteria**

- AC-SR-13-01: The owner of a Resolved ticket can close it.
- AC-SR-13-02: Successful closure sets Closed status and records the closure timestamp.
- AC-SR-13-03: Another requester cannot close the ticket.
- AC-SR-13-04: Technicians and coordinators cannot close tickets on behalf of requesters.
- AC-SR-13-05: Closure from a non-Resolved state is rejected.
- AC-SR-13-06: Resolved tickets are not automatically closed in the initial baseline.

### 5.14 SR-14 – Time-Limited Ticket Reopening

**Requirement Statement**

The system shall permit reopening of a Resolved ticket only when:

- The acting user is authenticated and active.
- The acting user has the Requester role.
- The acting user owns the ticket.
- A valid latest resolution timestamp exists.
- The elapsed time since the latest resolution is between 0 and 72 hours inclusive.
- The current assignee is an active eligible technician.
- The ticket version is current.

Successful reopening shall change the status to In Progress and preserve the original creation timestamp, response deadline, initial response timestamp, and previous resolution information.

| Attribute | Value |
|---|---|
| Requirement ID | SR-14 |
| Specification Level | System |
| Nature | Functional |
| Source Classification | Stakeholder-Derived, Domain-Derived |
| Source | FRC-12, IQ-05, INT-F05, EL-SC-03 |
| Rationale | Allow unresolved problems to be investigated again within a bounded time window |
| Priority | Must Have |
| Dependencies | SR-02, SR-09, SR-10, SR-12 |
| Related User Requirements | UR-07 |
| Related Business Rules | BR-07, BR-09, BR-11, BR-12, BR-16, BR-17, BR-18 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Unit Test, Integration Test |
| Verification References | TV-08, TV-09, TV-11, TV-32, TV-37, TV-38, TV-54 |
| Form-Based Specification | FS-02 |
| Decision Table | CIHD-DOC-004, Section 11 |

**Acceptance Criteria**

- AC-SR-14-01: Reopening immediately after resolution is permitted when all guards are satisfied.
- AC-SR-14-02: Reopening exactly 72 elapsed hours after resolution is permitted.
- AC-SR-14-03: Reopening after the permitted time boundary is rejected.
- AC-SR-14-04: Reopening a Closed ticket is rejected.
- AC-SR-14-05: Reopening by a non-owner is rejected.
- AC-SR-14-06: Reopening with an inactive or ineligible assignee is rejected.
- AC-SR-14-07: Successful reopening changes the status to In Progress.
- AC-SR-14-08: The original response deadline and initial response timestamp remain unchanged.
- AC-SR-14-09: A subsequent resolution establishes a new reopening period.

### 5.15 SR-15 – Initial Response Deadline Calculation

**Requirement Statement**

The system shall calculate the initial response deadline of every new ticket as the UTC creation timestamp plus exactly 24 elapsed hours.

The same initial duration shall apply to all four priority levels.

Category changes, priority changes, assignment, reassignment, and reopening shall not reset the original deadline.

| Attribute | Value |
|---|---|
| Requirement ID | SR-15 |
| Specification Level | System |
| Nature | Functional |
| Source Classification | Domain-Derived, Analysis-Derived, Technical-Derived |
| Source | FRC-15, IQ-16, BRC-17, CHG-CAND-01 |
| Rationale | Establish a measurable and deterministic initial response policy |
| Priority | Must Have |
| Dependencies | SR-04 |
| Related User Requirements | UR-02, UR-08 |
| Related Business Rules | BR-03, BR-17 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Unit Test, Integration Test |
| Verification References | TV-22, TV-36, TV-46 |

**Acceptance Criteria**

- AC-SR-15-01: The deadline equals the creation timestamp plus 24 hours.
- AC-SR-15-02: All four priority levels initially receive the same deadline duration.
- AC-SR-15-03: Priority modification does not reset the deadline.
- AC-SR-15-04: Technician reassignment does not reset the deadline.
- AC-SR-15-05: Reopening does not reset the deadline.

### 5.16 SR-16 – Current Overdue Evaluation

**Requirement Statement**

The system shall classify a ticket as currently overdue when no initial response has been recorded and the current UTC time is strictly later than the response deadline.

Overdue information shall be represented as an independent calculated flag.

The calculation shall not modify ticket lifecycle status, assignment, history, or concurrency version.

| Attribute | Value |
|---|---|
| Requirement ID | SR-16 |
| Specification Level | System |
| Nature | Functional |
| Source Classification | Stakeholder-Derived, Domain-Derived |
| Source | FRC-15, IQ-17, DEC-08 |
| Rationale | Identify delayed initial responses without altering the operational workflow |
| Priority | Must Have |
| Dependencies | SR-15 |
| Related User Requirements | UR-08 |
| Related Business Rules | BR-10, BR-21 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Unit Test, Integration Test |
| Verification References | TV-07, TV-20, TV-35, TV-53, TV-58 |

**Acceptance Criteria**

- AC-SR-16-01: An unanswered ticket is not overdue before its deadline.
- AC-SR-16-02: An unanswered ticket is not overdue at its exact deadline.
- AC-SR-16-03: An unanswered ticket is overdue immediately after its deadline.
- AC-SR-16-04: A recorded initial response clears the currently overdue flag.
- AC-SR-16-05: Overdue evaluation does not modify the current lifecycle state.
- AC-SR-16-06: Overdue evaluation does not persist an unnecessary ticket modification.

### 5.17 SR-17 – Initial Response Outcome Classification

**Requirement Statement**

The system shall retain the first authorized initial response timestamp and classify the recorded response as On Time or Late.

A response timestamp earlier than or equal to the response deadline shall be classified as On Time.

A response timestamp later than the response deadline shall be classified as Late.

When no response exists, the current outcome shall be Awaiting Response or Overdue according to the applicable deadline.

Subsequent ticket operations shall not overwrite the original response timestamp.

| Attribute | Value |
|---|---|
| Requirement ID | SR-17 |
| Specification Level | System |
| Nature | Functional |
| Source Classification | Domain-Derived, Analysis-Derived |
| Source | FRC-15, IQ-16, IQ-17, EL-SC-03 |
| Rationale | Preserve historical response performance information |
| Priority | Must Have |
| Dependencies | SR-11, SR-15, SR-16 |
| Related User Requirements | UR-03, UR-08 |
| Related Business Rules | BR-10, BR-17, BR-18, BR-21 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Unit Test |
| Verification References | TV-06, TV-35, TV-37, TV-52 |

**Acceptance Criteria**

- AC-SR-17-01: A response before the deadline is classified as On Time.
- AC-SR-17-02: A response at the exact deadline is classified as On Time.
- AC-SR-17-03: A response after the deadline is classified as Late.
- AC-SR-17-04: Late-response information remains available after the current overdue flag is cleared.
- AC-SR-17-05: Reopening and reassignment preserve the first recorded response timestamp.

### 5.18 SR-18 – Ticket Audit History

**Requirement Statement**

The system shall maintain a persistent history of significant successful ticket operations.

Recorded operations shall include ticket creation, classification changes, priority changes, assignment, reassignment, start of work, resolution, closure, and reopening.

Each history entry shall contain:

- A unique history identifier.
- The related ticket identifier.
- Operation type.
- Responsible user identifier.
- UTC timestamp.
- Previous and new values where applicable.

History records shall remain available after subsequent ticket operations and shall not be editable or deletable through ordinary application functionality.

| Attribute | Value |
|---|---|
| Requirement ID | SR-18 |
| Specification Level | System |
| Nature | Functional |
| Source Classification | Stakeholder-Derived, Domain-Derived |
| Source | FRC-13, IQ-01, IQ-03, IQ-19 |
| Rationale | Maintain traceability and operational accountability |
| Priority | Must Have |
| Dependencies | SR-02, SR-04 |
| Related User Requirements | UR-02, UR-03, UR-04, UR-05, UR-06, UR-07 |
| Related Business Rules | BR-06, BR-08, BR-11, BR-12, BR-16 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Integration Test, Inspection |
| Verification References | TV-33, TV-40, TV-42, TV-45 |

**Acceptance Criteria**

- AC-SR-18-01: Successful significant operations create corresponding history entries.
- AC-SR-18-02: History entries identify the responsible user and UTC timestamp.
- AC-SR-18-03: Assignment changes record previous and replacement technician identifiers.
- AC-SR-18-04: Previous resolution information remains available after reopening.
- AC-SR-18-05: Rejected operations do not create successful-operation history entries.
- AC-SR-18-06: Ordinary users cannot edit or delete history entries.

### 5.19 SR-19 – Optimistic Concurrency and Atomic Persistence

**Requirement Statement**

The system shall protect existing ticket modifications using optimistic concurrency.

Every existing-ticket modification shall include the expected record version.

A stale version or conflicting update shall cause the operation to be rejected.

Successful ticket modifications and their corresponding audit history entries shall be persisted atomically.

| Attribute | Value |
|---|---|
| Requirement ID | SR-19 |
| Specification Level | System |
| Nature | Functional |
| Source Classification | Analysis-Derived, Technical-Derived |
| Source | FRC-17, EL-SC-02, EL-SC-03, EL-SC-04 |
| Rationale | Prevent lost updates, conflicting assignments, and partial persistence |
| Priority | Must Have |
| Dependencies | SR-04, SR-18 |
| Related User Requirements | UR-04, UR-07 |
| Related Business Rules | BR-06, BR-07, BR-11, BR-12 |
| Additional Reference | CIHD-DOC-004, Section 13 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Integration Test |
| Verification References | TV-10, TV-11, TV-34, TV-45 |

**Acceptance Criteria**

- AC-SR-19-01: Successful ticket modifications update the record version.
- AC-SR-19-02: An operation using a stale record version is rejected.
- AC-SR-19-03: Of two otherwise valid conflicting assignments using the same original version, only one succeeds.
- AC-SR-19-04: Concurrent closure and reopening cannot both succeed against the same original version.
- AC-SR-19-05: Failure to persist a required audit history entry rolls back the associated ticket modification.
- AC-SR-19-06: Failed operations do not overwrite successful concurrent changes.

### 5.20 SR-20 – Operational Dashboard Statistics

**Requirement Statement**

The system shall provide an operational dashboard accessible only to authenticated active coordinators.

The dashboard shall display:

- Ticket counts by lifecycle status.
- Ticket counts by priority.
- Currently overdue ticket count and associated ticket list.

Each ticket shall contribute to exactly one lifecycle status count and one priority count.

Empty result sets shall display zero counts.

Dashboard operations shall be read-only.

| Attribute | Value |
|---|---|
| Requirement ID | SR-20 |
| Specification Level | System |
| Nature | Functional |
| Source Classification | Stakeholder-Derived |
| Source | FRC-16, IQ-15, IQ-17, IQ-18 |
| Rationale | Provide an accurate overview of operational support activity |
| Priority | Must Have |
| Dependencies | SR-02, SR-04, SR-16 |
| Related User Requirements | UR-08 |
| Related Business Rules | BR-10, BR-12, BR-20, BR-21 |
| Additional Reference | CIHD-DOC-004, Section 12 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Integration Test, Acceptance Test |
| Verification References | TV-20, TV-55, TV-58 |

**Acceptance Criteria**

- AC-SR-20-01: An authenticated active coordinator can access the dashboard.
- AC-SR-20-02: Requesters and technicians cannot access coordinator-specific dashboard data.
- AC-SR-20-03: Status counts match the corresponding stored ticket states.
- AC-SR-20-04: Priority counts match the corresponding stored ticket priorities.
- AC-SR-20-05: Currently overdue counts match the approved overdue calculation.
- AC-SR-20-06: Empty data sets produce zero counts.
- AC-SR-20-07: Dashboard refresh does not modify ticket data or create history entries.

### 5.21 SR-21 – High and Critical Ticket Monitoring

**Requirement Statement**

The system shall display unresolved High and Critical tickets on the coordinator dashboard.

Unresolved tickets are tickets in Open, Assigned, or In Progress status.

Critical tickets shall be displayed before High tickets.

Tickets with equal priority shall be ordered by creation timestamp, oldest first.

Ticket identifier shall provide a stable tie-breaker.

| Attribute | Value |
|---|---|
| Requirement ID | SR-21 |
| Specification Level | System |
| Nature | Functional |
| Source Classification | Stakeholder-Derived, Domain-Derived |
| Source | FRC-16, IQ-12, IQ-15, DEC-07 |
| Rationale | Improve visibility of urgent support requests |
| Priority | Must Have |
| Dependencies | SR-07, SR-20 |
| Related User Requirements | UR-08 |
| Related Business Rules | BR-20 |
| Additional Reference | CIHD-DOC-004, Section 12.4 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Unit Test, Integration Test |
| Verification References | TV-57 |

**Acceptance Criteria**

- AC-SR-21-01: Critical unresolved tickets appear before High unresolved tickets.
- AC-SR-21-02: Tickets of equal priority are ordered by creation timestamp.
- AC-SR-21-03: Resolved and Closed tickets do not appear in the unresolved-priority list.
- AC-SR-21-04: Low and Medium tickets do not appear in this specific list.
- AC-SR-21-05: Identical creation timestamps produce deterministic ordering using ticket identifiers.

### 5.22 SR-22 – Technician Workload Monitoring

**Requirement Statement**

The system shall calculate each technician's active workload as the number of currently assigned tickets in Assigned or In Progress status.

Resolved and Closed tickets shall not contribute to active workload.

Inactive technicians with outstanding active assignments shall remain visible to coordinators.

| Attribute | Value |
|---|---|
| Requirement ID | SR-22 |
| Specification Level | System |
| Nature | Functional |
| Source Classification | Stakeholder-Derived, Domain-Derived |
| Source | FRC-16, IQ-15, INT-F13 |
| Rationale | Support balanced work distribution and assignment recovery |
| Priority | Must Have |
| Dependencies | SR-08, SR-09, SR-20 |
| Related User Requirements | UR-08 |
| Related Business Rules | BR-05, BR-06, BR-07 |
| Additional Reference | CIHD-DOC-004, Section 12.5 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Unit Test, Integration Test |
| Verification References | TV-56 |

**Acceptance Criteria**

- AC-SR-22-01: Assigned tickets contribute to their current technician's active workload.
- AC-SR-22-02: In Progress tickets contribute to their current technician's active workload.
- AC-SR-22-03: Resolved and Closed tickets do not contribute to active workload.
- AC-SR-22-04: A technician without active assignments has a workload count of zero.
- AC-SR-22-05: Reassignment updates the workload calculation for the previous and replacement technicians.
- AC-SR-22-06: Inactive technicians with outstanding active assignments remain visible.

### 5.23 SR-23 – Rejection and Exception Handling

**Requirement Statement**

The system shall reject operations that violate authentication, authorization, input validation, technician eligibility, lifecycle, timing, or concurrency conditions.

Rejected operations shall return an appropriate logical error outcome and preserve existing ticket data.

Restricted ticket information shall not be disclosed through unauthorized requests or error messages.

| Attribute | Value |
|---|---|
| Requirement ID | SR-23 |
| Specification Level | System |
| Nature | Functional |
| Source Classification | Analysis-Derived, Domain-Derived |
| Source | FRC-14, FRC-17, EL-SC-04 |
| Rationale | Ensure predictable failure behavior and preserve system integrity |
| Priority | Must Have |
| Dependencies | SR-01, SR-02 |
| Related User Requirements | UR-01 |
| Related Business Rules | BR-01, BR-02, BR-04, BR-05, BR-07, BR-09, BR-12 |
| Additional Reference | CIHD-DOC-004, Section 16 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Unit Test, Integration Test |
| Verification References | TV-01–04, TV-09, TV-12, TV-17, TV-19, TV-21, TV-34, TV-38, TV-41, TV-45, TV-47 |

**Acceptance Criteria**

- AC-SR-23-01: Unauthorized operations return an authorization failure.
- AC-SR-23-02: Invalid mandatory input produces an appropriate validation failure.
- AC-SR-23-03: Invalid lifecycle transitions are rejected.
- AC-SR-23-04: Expired reopening requests are rejected.
- AC-SR-23-05: Stale updates return a concurrency conflict.
- AC-SR-23-06: Rejected operations preserve existing ticket fields, timestamps, assignment, and successful-operation history.
- AC-SR-23-07: Unauthorized responses do not disclose restricted ticket information.
- AC-SR-23-08: Persistence failures do not leave partially completed ticket operations.

## 6. Non-Functional Requirements Preparation

Six non-functional requirement candidates were identified during requirements elicitation.

| Candidate ID | Quality Attribute | Related System Requirements |
|---|---|---|
| NFRC-01 | Performance | SR-03, SR-04, SR-05, SR-20, SR-21, SR-22 |
| NFRC-02 | Security | SR-01, SR-02, SR-23 |
| NFRC-03 | Reliability and Data Integrity | SR-18, SR-19, SR-23 |
| NFRC-04 | Usability | SR-03, SR-04, SR-05, SR-20 |
| NFRC-05 | Maintainability and Testability | SR-03, SR-10, SR-12, SR-14, SR-15, SR-16, SR-17 |
| NFRC-06 | Portability and Deployability | Application-wide |

Measurable thresholds, workload conditions, measurement environments, verification procedures, and formal NFR identifiers will be established during CIHD-6.

Functional authorization requirements specify what the system shall do.

Non-functional security requirements specify measurable security expectations and verification conditions.

Requirements may overlap in subject matter while remaining classified according to their specification level and nature.

## 7. Operational Data Requirements

### 7.1 User Information

The initial domain model shall support the following user information.

| Data Element | Description |
|---|---|
| User Identifier | Unique account identifier |
| Display Name | User's displayed name |
| Authentication Information | Information required by the local authentication mechanism |
| Operational Role | Requester, Technician, or Coordinator |
| Is Active | Indicates whether the account may perform protected operations |

Authentication secrets shall not be exposed through ordinary application views.

Detailed authentication security requirements will be defined during CIHD-6.

### 7.2 Ticket Information

| Data Element | Description |
|---|---|
| Ticket ID | Unique support ticket identifier |
| Requester ID | Identifier of the ticket owner |
| Title | Validated short problem title |
| Description | Validated detailed problem information |
| Category | Supported technical category |
| Location | Physical location or remote-support context |
| Impact | Supported operational impact value |
| Priority | Low, Medium, High, or Critical |
| Status | Current ticket lifecycle state |
| Technician ID | Current assigned technician identifier, when applicable |
| CreatedAtUtc | UTC creation timestamp |
| ResponseDeadlineUtc | Original initial response deadline |
| InitialResponseAtUtc | First qualifying response timestamp, when recorded |
| ResolutionNote | Latest recorded technical resolution note |
| LatestResolvedAtUtc | Latest successful resolution timestamp |
| ClosedAtUtc | Successful closure timestamp, when applicable |
| Version | Application-managed concurrency token |

The following information shall be derived from stored values rather than treated as independent lifecycle states:

- Currently overdue flag.
- Response outcome classification.
- Reopening deadline.
- Technician active workload.

The physical database schema and relationships will be established during architecture and domain modeling.

### 7.3 Ticket History Information

| Data Element | Description |
|---|---|
| History ID | Unique history entry identifier |
| Ticket ID | Related ticket identifier |
| Actor ID | User responsible for the operation |
| Operation Type | Type of successful ticket operation |
| TimestampUtc | Time of the recorded operation |
| Previous Value | Relevant previous information, when applicable |
| New Value | Relevant new information, when applicable |

Ticket history shall remain associated with the relevant ticket.

Previous resolutions and assignments shall remain traceable after later operations.

## 8. Operational Value Sets

### 8.1 Application Roles

| Role | Primary Responsibility |
|---|---|
| Requester | Create, track, close, and reopen personal tickets |
| Technician | Investigate and resolve assigned tickets |
| Coordinator | Manage classification, prioritization, assignment, and monitoring |

### 8.2 Supported Categories

| Value ID | Category |
|---|---|
| CAT-01 | Network & Connectivity |
| CAT-02 | Hardware & Peripherals |
| CAT-03 | Software & Licensing |
| CAT-04 | Account & Access |
| CAT-05 | Classroom / AV Systems |
| CAT-06 | Other / General |

### 8.3 Supported Priorities

| Value ID | Priority | Relative Rank | Initial Response Deadline |
|---|---|---|---|
| PRI-01 | Low | 1 | 24 hours |
| PRI-02 | Medium | 2 | 24 hours |
| PRI-03 | High | 3 | 24 hours |
| PRI-04 | Critical | 4 | 24 hours |

Medium is the default priority for newly created tickets.

Priority-dependent deadlines remain a future change candidate.

### 8.4 Supported Impact Levels

| Value ID | Impact |
|---|---|
| IMP-01 | Individual |
| IMP-02 | Multiple Users |
| IMP-03 | Teaching or Service Disruption |

### 8.5 Supported Ticket States

| State ID | State |
|---|---|
| STA-01 | Open |
| STA-02 | Assigned |
| STA-03 | In Progress |
| STA-04 | Resolved |
| STA-05 | Closed |

These value identifiers are documentation references.

The exact internal enumeration values and database representations will be established during implementation.

## 9. Authorization and Lifecycle References

### 9.1 Authorization Matrix Reference

The authoritative authorization matrix is defined in CIHD-DOC-004, Section 7.2.

A summarized operational permission matrix is provided below.

| Operation | Requester | Technician | Coordinator |
|---|---|---|---|
| Create Ticket | Allowed | Denied | Denied |
| View Ticket | Own only | Assigned only | All |
| Modify Category | Denied | Denied | Eligible tickets |
| Modify Priority | Denied | Denied | Eligible tickets |
| Assign Technician | Denied | Denied | Eligible tickets |
| Reassign Technician | Denied | Denied | Eligible tickets |
| Start Work | Denied | Assigned only | Denied |
| Resolve Ticket | Denied | Assigned only | Denied |
| Close Ticket | Own eligible ticket | Denied | Denied |
| Reopen Ticket | Own eligible ticket | Denied | Denied |
| View Ticket History | Own only | Assigned only | All |
| Access Coordinator Dashboard | Denied | Denied | Allowed |

Every permitted operation remains subject to the relevant guard conditions.

### 9.2 Lifecycle Reference

The authoritative state transition table and matrix are defined in CIHD-DOC-004, Sections 9.4 and 9.5.

The normal lifecycle is:

Open → Assigned → In Progress → Resolved → Closed

The permitted alternative transition is:

Resolved → In Progress

The alternative transition represents eligible requester reopening.

Overdue is not a lifecycle state.

### 9.3 Timing Reference

| Parameter | Initial Value |
|---|---|
| Initial Response Duration | 24 elapsed hours |
| Reopening Duration | 72 elapsed hours |
| Timestamp Standard | UTC |
| Response Deadline Boundary | Inclusive for on-time responses |
| Reopening Deadline Boundary | Inclusive |
| Time Verification | Controlled clock |

Detailed timing calculations and examples are provided in CIHD-DOC-004, Section 10.

## 10. Form-Based Requirements Specifications

### 10.1 FS-01 – Assign Technician

| Attribute | Specification |
|---|---|
| Function | Assign Technician |
| Primary Actor | Help Desk Coordinator |
| Related User Requirement | UR-04 |
| Related System Requirement | SR-08 |
| Description | Assign an Open ticket to one eligible technician |
| Input | Ticket identifier, technician identifier, expected record version |
| Source | Coordinator assignment request |
| Preconditions | Authenticated active coordinator, existing Open ticket, no current assignee |
| Processing | Validate authorization, technician eligibility, ticket state, and concurrency version |
| Output | Assignment confirmation and updated ticket details |
| Destination | Coordinator and authorized assigned technician |
| Postconditions | Assigned status, one technician reference, preserved original deadline, recorded history |
| Side Effects | Ticket version updated and technician workload calculation affected |
| Exceptions | Unauthorized actor, invalid state, ineligible technician, stale version, persistence failure |
| Failure Outcome | Reject operation and preserve existing ticket data |
| Related Business Rules | BR-04, BR-05, BR-06, BR-07, BR-11, BR-12, BR-17 |
| Verification | TV-02, TV-03, TV-10, TV-21, TV-59 |

Detailed processing and guard conditions are defined in CIHD-DOC-004, Section 15.1.

### 10.2 FS-02 – Reopen Ticket

| Attribute | Specification |
|---|---|
| Function | Reopen Ticket |
| Primary Actor | Ticket Owner |
| Related User Requirement | UR-07 |
| Related System Requirement | SR-14 |
| Description | Resume technical investigation of an unresolved or recurring original problem |
| Input | Ticket identifier and expected record version |
| Source | Requester reopening request |
| Preconditions | Authenticated active requester, ticket ownership, Resolved status |
| Processing | Validate reopening period, active eligible technician, and concurrency version |
| Output | Reopening confirmation and updated ticket details |
| Destination | Ticket owner and assigned technician |
| Postconditions | In Progress status, preserved original deadline and response timestamp, recorded history |
| Side Effects | Ticket version updated and technician active workload affected |
| Exceptions | Unauthorized actor, invalid state, expired period, ineligible assignee, stale version |
| Failure Outcome | Reject operation and preserve existing ticket data |
| Related Business Rules | BR-07, BR-09, BR-11, BR-12, BR-16, BR-17, BR-18 |
| Verification | TV-08, TV-09, TV-11, TV-37, TV-38, TV-54 |

Detailed operation conditions are defined in CIHD-DOC-004, Section 15.2.

## 11. Decision Table Reference

### 11.1 DT-01 – Ticket Reopening

Ticket reopening depends on six Boolean conditions.

| Condition ID | Condition |
|---|---|
| C1 | Acting user is an authenticated active Requester |
| C2 | Acting user owns the ticket |
| C3 | Ticket is Resolved |
| C4 | Reopening time is within the valid 72-hour period |
| C5 | Current assignee is an active eligible technician |
| C6 | Ticket record version is current |

C4 includes the existence of a valid latest resolution timestamp and a non-negative elapsed time.

### 11.2 Reduced Decision Table

| Conditions | R1 | R2 | R3 | R4 | R5 | R6 | R7 |
|---|---|---|---|---|---|---|---|
| C1 | F | T | T | T | T | T | T |
| C2 | - | F | T | T | T | T | T |
| C3 | - | - | F | T | T | T | T |
| C4 | - | - | - | F | T | T | T |
| C5 | - | - | - | - | F | T | T |
| C6 | - | - | - | - | - | F | T |
| **Expected Outcome** | Authorization failure | Authorization failure | Invalid state | Invalid time window | Assignment recovery required | Concurrency conflict | Reopen successfully |

Legend:

- T: True.
- F: False.
- Dash: Irrelevant to the selected rule.

The table uses an ordered first-failure evaluation strategy.

All conditions must be satisfied for successful reopening.

Authorization conditions shall be evaluated before restricted ticket details are exposed.

A successful reopening shall change the status to In Progress, update the concurrency version, preserve historical information, and create the required audit history entry.

The complete action matrix and representative decision table tests are maintained in CIHD-DOC-004, Section 11.

## 12. Operational Scenario Traceability

The five detailed operational scenarios are maintained in CIHD-DOC-003, Section 5.

| Scenario ID | Scenario | Related User Requirements | Related System Requirements |
|---|---|---|---|
| EL-SC-01 | Successful Ticket Creation | UR-01, UR-02, UR-03 | SR-01–05, SR-15, SR-18, SR-23 |
| EL-SC-02 | Ticket Prioritization and Assignment | UR-04, UR-05 | SR-06–09, SR-10, SR-18, SR-19, SR-23 |
| EL-SC-03 | Ticket Resolution and Closure | UR-06, UR-07 | SR-09–14, SR-17–19, SR-23 |
| EL-SC-04 | Invalid or Unauthorized Operation | UR-01 | SR-01, SR-02, SR-10, SR-19, SR-23 |
| EL-SC-05 | Service Dashboard and Deadline Monitoring | UR-08 | SR-15–17, SR-20–22 |

The existing scenario specifications include preconditions, normal flows, alternative flows, exceptions, concurrent activities where relevant, and expected final states.

The requirements in this document refine the expected behavior identified through those scenarios.

## 13. User-to-System Requirements Traceability

| User Requirement | Related System Requirements |
|---|---|
| UR-01 – Authentication and Secure Access | SR-01, SR-02, SR-23 |
| UR-02 – Ticket Creation | SR-03, SR-04, SR-15, SR-18 |
| UR-03 – Ticket Tracking and History | SR-02, SR-05, SR-17, SR-18 |
| UR-04 – Technician Assignment and Reassignment | SR-08, SR-09, SR-18, SR-19 |
| UR-05 – Ticket Classification and Prioritization | SR-03, SR-06, SR-07, SR-18 |
| UR-06 – Ticket Progress and Resolution | SR-02, SR-05, SR-10, SR-11, SR-12, SR-18 |
| UR-07 – Ticket Closure and Reopening | SR-09, SR-10, SR-13, SR-14, SR-18, SR-19 |
| UR-08 – Operational Dashboard and Deadline Monitoring | SR-15, SR-16, SR-17, SR-20, SR-21, SR-22 |

All eight user requirements are supported by at least one detailed system requirement.

All twenty-three system requirements are connected to at least one user requirement.

Cross-cutting requirements such as authorization, audit history, concurrency control, and error handling also constrain applicable operations outside their direct parent requirement mappings.

## 14. Functional Requirement Candidate Traceability

| Candidate ID | Candidate Description | Formal System Requirements |
|---|---|---|
| FRC-01 | User authentication | SR-01, SR-02 |
| FRC-02 | Ticket creation | SR-03, SR-04 |
| FRC-03 | Mandatory input validation | SR-03 |
| FRC-04 | Unique ticket identification | SR-04 |
| FRC-05 | Requester ticket access and history | SR-02, SR-05, SR-18 |
| FRC-06 | Category and priority management | SR-06, SR-07 |
| FRC-07 | Technician assignment | SR-08 |
| FRC-08 | Technician access to assigned tickets | SR-02, SR-05 |
| FRC-09 | Controlled lifecycle transitions | SR-10–14 |
| FRC-10 | Resolution note validation | SR-12 |
| FRC-11 | Requester ticket closure | SR-13 |
| FRC-12 | Eligible ticket reopening | SR-14 |
| FRC-13 | Significant operation history | SR-18 |
| FRC-14 | Unauthorized operation rejection | SR-02, SR-23 |
| FRC-15 | Response deadline and overdue monitoring | SR-11, SR-15, SR-16, SR-17 |
| FRC-16 | Operational dashboard | SR-20, SR-21, SR-22 |
| FRC-17 | Data integrity and conflict protection | SR-19, SR-23 |
| FRC-18 | Technician reassignment | SR-09 |

All eighteen functional requirement candidates have been mapped to formal system requirements.

## 15. Business Rule Traceability Matrix

| Business Rule | Rule Description | Related System Requirements |
|---|---|---|
| BR-01 | Authenticated ticket creation | SR-01, SR-02, SR-04 |
| BR-02 | Mandatory ticket information | SR-03, SR-04, SR-23 |
| BR-03 | Initial ticket state | SR-04, SR-15 |
| BR-04 | Coordinator-controlled operations | SR-02, SR-06–09, SR-23 |
| BR-05 | Technician eligibility | SR-02, SR-08, SR-09, SR-22, SR-23 |
| BR-06 | Single technician assignment | SR-04, SR-08, SR-09, SR-18, SR-19, SR-22 |
| BR-07 | Controlled ticket lifecycle | SR-08, SR-10–14, SR-19, SR-22, SR-23 |
| BR-08 | Resolution preconditions | SR-02, SR-10, SR-12, SR-18 |
| BR-09 | Closure and reopening authority | SR-01, SR-02, SR-05, SR-10, SR-13, SR-14, SR-23 |
| BR-10 | Overdue calculation | SR-16, SR-17, SR-20 |
| BR-11 | Ticket audit history | SR-04–09, SR-11–14, SR-18, SR-19 |
| BR-12 | Invalid operation and concurrency protection | SR-05–14, SR-18–20, SR-23 |
| BR-13 | Ticket title validation | SR-03 |
| BR-14 | Ticket description validation | SR-03 |
| BR-15 | Resolution note validation | SR-12 |
| BR-16 | Ticket reopening period | SR-09, SR-10, SR-14, SR-18 |
| BR-17 | Initial response deadline | SR-04, SR-07–09, SR-14, SR-15, SR-17 |
| BR-18 | Initial response recording | SR-11, SR-14, SR-17 |
| BR-19 | Supported categories | SR-03, SR-06 |
| BR-20 | Supported priorities | SR-04, SR-07, SR-20, SR-21 |
| BR-21 | Independent overdue flag | SR-05, SR-16, SR-17, SR-20 |
| BR-22 | Location and impact information | SR-03, SR-07 |

All twenty-two formal business rules are represented in the system requirements.

Business rules remain the authoritative source of detailed domain constraints.

System requirements shall not introduce conflicting behavior without a documented requirements or design decision.

## 16. Stakeholder-to-Requirement Traceability

| Stakeholder Need | Description | User Requirements | System Requirements |
|---|---|---|---|
| SN-01 | Simple technical support submission | UR-02 | SR-03, SR-04 |
| SN-02 | Access to ticket status and history | UR-03, UR-07 | SR-05, SR-13, SR-14, SR-18 |
| SN-03 | Protection of personal support information | UR-01, UR-03 | SR-01, SR-02, SR-23 |
| SN-04 | Access to assigned support requests | UR-06 | SR-02, SR-05 |
| SN-05 | Controlled status updates | UR-06 | SR-10, SR-11, SR-12 |
| SN-06 | Resolution documentation | UR-06 | SR-12, SR-18 |
| SN-07 | Classification and priority management | UR-05 | SR-06, SR-07 |
| SN-08 | Assignment to active technicians | UR-04 | SR-08, SR-09 |
| SN-09 | Workload and deadline monitoring | UR-08 | SR-15, SR-16, SR-20, SR-21, SR-22 |
| SN-10 | Service performance information | UR-08 | SR-17, SR-20, SR-21, SR-22 |
| SN-11 | Consistent service-level policies | UR-08 | SR-15, SR-16, SR-17 |
| SN-12 | Reliable, secure, and traceable behavior | UR-01, UR-03, UR-04 | SR-01, SR-02, SR-18, SR-19, SR-23 |

All twelve previously identified stakeholder needs have been mapped to the formal requirements.

Additional measurable quality requirements will be connected to relevant stakeholder needs during CIHD-6.

## 17. Requirements Dependencies

### 17.1 Capability Dependencies

| Capability | Required Foundation | Dependent Functionality |
|---|---|---|
| Authentication and Authorization | Local account data | All protected operations |
| Ticket Creation | Authentication and validation | Tracking, classification, assignment |
| Classification and Priority | Existing ticket records | Operational prioritization |
| Technician Assignment | Existing tickets and eligible technicians | Start work, resolution |
| Lifecycle Management | Valid ticket state and authorization | Resolution, closure, reopening |
| Response Monitoring | Creation and initial response timestamps | Dashboard and service statistics |
| Audit History | Identifiable users and ticket operations | Traceability and operational review |
| Concurrency Protection | Persistent ticket versions | Safe ticket modifications |

### 17.2 Cross-Cutting Requirements

The following system requirements apply across relevant operations:

| Requirement | Application Scope |
|---|---|
| SR-01 | Authentication before protected access |
| SR-02 | Authorization for all protected reads and modifications |
| SR-18 | Audit history for significant successful operations |
| SR-19 | Concurrency and atomic persistence for existing-ticket modifications |
| SR-23 | Validation, rejection, and failure handling |

These requirements shall be implemented as part of the relevant development increments.

They shall not be deferred until a separate final security or testing phase.

### 17.3 Dependency Interpretation

A dependency identifies functionality, data, or behavior required by another requirement.

Dependencies do not require all supporting functionality to be implemented as separate completed work items before test-first development begins.

Shared requirements may be developed incrementally alongside the first operation that requires them.

For example, ticket creation, initial deadline calculation, and creation history may be delivered within the same development increment.

## 18. Requirements Verification Matrix

| System Requirement | Primary Verification Method | Representative Verification Focus |
|---|---|---|
| SR-01 | Integration Test | Valid credentials, inactive accounts, unauthenticated access |
| SR-02 | Integration Test | Role and ticket ownership authorization |
| SR-03 | Unit Test | Field validation boundaries and invalid partitions |
| SR-04 | Integration Test | Successful creation and initial ticket values |
| SR-05 | Integration Test | Authorized list and detail retrieval |
| SR-06 | Unit Test | Supported categories and category modification |
| SR-07 | Unit Test | Priority values, permissions, deadline preservation |
| SR-08 | Unit Test | Technician eligibility and initial assignment |
| SR-09 | Unit Test | Reassignment and inactive technician recovery |
| SR-10 | Unit Test | Valid and invalid state transitions |
| SR-11 | Unit Test | Start-work guards and initial response recording |
| SR-12 | Unit Test | Resolution note validation and resolution guards |
| SR-13 | Unit Test | Requester confirmation and closure authority |
| SR-14 | Unit Test | Reopening decision table and time boundaries |
| SR-15 | Unit Test | Exact deadline calculation and preservation |
| SR-16 | Unit Test | Current overdue boundary behavior |
| SR-17 | Unit Test | On-time and late-response classification |
| SR-18 | Integration Test | Persistent and accurate operation history |
| SR-19 | Integration Test | Competing modifications and transaction rollback |
| SR-20 | Integration Test | Dashboard authorization and aggregate counts |
| SR-21 | Unit Test | Urgent ticket filtering and ordering |
| SR-22 | Unit Test | Active technician workload calculation |
| SR-23 | Integration Test | Invalid request handling and preservation of stored data |

All twenty-three system requirements have at least one planned verification method.

The primary verification method does not exclude additional integration or acceptance testing.

Domain behavior shall be developed using TDD where appropriate.

Security-sensitive behavior shall also be verified through application-level integration tests.

Actual verification results will be recorded during development.

## 19. Acceptance Test Candidates

### 19.1 AT-01 – Complete Ticket Submission Workflow

**Related Requirements:** UR-01, UR-02, UR-03, SR-01–05, SR-15, SR-18.

**Given**

An active requester has authenticated successfully.

**When**

The requester submits a ticket containing a valid title, description, category, location, and impact level.

**Then**

The system creates one uniquely identified ticket with Open status and Medium priority.

The ticket belongs to the authenticated requester, has no assigned technician, and has an initial response deadline of 24 elapsed hours.

The requester can retrieve the ticket through their personal ticket list.

### 19.2 AT-02 – Complete Technician Assignment and Resolution Workflow

**Related Requirements:** UR-04, UR-05, UR-06, SR-06–12, SR-18.

**Given**

An Open ticket exists and an active eligible technician is available.

**When**

The coordinator assigns the technician and selects an appropriate priority.

The assigned technician starts technical work and subsequently submits a valid resolution note.

**Then**

The ticket progresses through Assigned and In Progress to Resolved.

The original response deadline remains unchanged.

The initial response timestamp, latest resolution timestamp, technician assignment, and significant operation history are recorded.

### 19.3 AT-03 – Requester Closure and Reopening Workflow

**Related Requirements:** UR-07, SR-13, SR-14, SR-17, SR-18.

**Given**

A requester owns a Resolved ticket with an active eligible assignee.

**When**

The requester reopens the ticket within the valid 72-hour period.

**Then**

The ticket returns to In Progress while preserving the original response deadline and response timestamp.

**And When**

The assigned technician resolves the ticket again using a valid resolution note and the requester confirms the new resolution.

**Then**

The ticket reaches Closed status and records a closure timestamp.

### 19.4 AT-04 – Operational Dashboard Workflow

**Related Requirements:** UR-08, SR-15–17, SR-20–22.

**Given**

The system contains tickets with different lifecycle states, priorities, technician assignments, and initial response outcomes.

**When**

An authorized coordinator opens the operational dashboard.

**Then**

The dashboard displays accurate status and priority counts.

Currently overdue tickets are identified independently of lifecycle status.

Unresolved Critical tickets appear before unresolved High tickets.

Technician workload counts include Assigned and In Progress tickets only.

Dashboard access does not modify stored ticket information.

### 19.5 AT-05 – Unauthorized Operation Rejection

**Related Requirements:** UR-01, SR-02, SR-19, SR-23.

**Given**

Two different requesters own separate tickets.

**When**

The first requester attempts to access or modify the second requester's ticket using a manipulated ticket identifier.

**Then**

The system rejects the unauthorized operation.

Restricted ticket information is not disclosed.

The second requester's ticket data and successful-operation history remain unchanged.

These acceptance tests are initial test specifications.

They will be refined into executable tests or documented acceptance procedures during development.

## 20. Organizational Development Requirements

Organizational development requirements are defined separately from user-visible functionality.

| Requirement ID | Development Requirement | Source | Verification Method |
|---|---|---|---|
| ODR-01 | The project shall use the defined Kanban workflow and WIP limits. | CIHD-DOC-001 | Jira board and process records |
| ODR-02 | Core domain behavior shall be developed using TDD. | Course guidelines | Attributable Red–Green–Refactor evidence |
| ODR-03 | Source code shall be maintained using Git version control. | Course guidelines | Repository history |
| ODR-04 | Automated build and test verification shall be configured through continuous integration. | Course guidelines | CI workflow and actual run results |
| ODR-05 | Application deployment shall be reproducible using Docker. | CON-06, course guidelines | Deployment guide and successful execution evidence |
| ODR-06 | The project shall maintain traceability between requirements, development work items, and tests. | Course guidelines | Traceability matrix and linked work items |
| ODR-07 | Requirements changes shall be recorded after baseline approval. | Course guidelines | Requirements change log |
| ODR-08 | Applicable implementation changes shall undergo recorded review. | Course guidelines, CIHD-DOC-001 | Review records and linked changes |

**Shared Attributes**

- Specification Level: System development constraints.
- Classification: Organizational process requirements.
- Nature: Development and verification constraints, not user-visible product functions.
- Priority: Mandatory.
- Status: Planned.
- Version: 1.0.
- Dependencies: Applicable project infrastructure and development activities.
- Rationale: Maintain reproducible, traceable, and verifiable software engineering practices.

These organizational requirements are not counted as additional functional system requirements.

## 21. Requirements Change Preparation

### 21.1 Initial Baseline

The initial baseline maintains a uniform 24-hour response deadline.

The requirements in this document preserve the initial rule defined in BR-17.

| Priority | Initial Deadline |
|---|---|
| Low | 24 hours |
| Medium | 24 hours |
| High | 24 hours |
| Critical | 24 hours |

### 21.2 Future Change Candidate

| Attribute | Value |
|---|---|
| Candidate ID | CHG-CAND-01 |
| Title | Priority-Based SLA and Escalation Policy |
| Request Source | IQ-08, IQ-12, IQ-16, IQ-17 |
| Initial Behavior | Uniform 24-hour initial response deadline |
| Proposed Future Behavior | Priority-specific deadlines and explicit escalation conditions |
| Potentially Affected User Requirements | UR-05, UR-08 |
| Potentially Affected System Requirements | SR-07, SR-15, SR-16, SR-17, SR-20, SR-21 |
| Potentially Affected Business Rules | BR-04, BR-10, BR-17, BR-18, BR-20, BR-21 |
| Potentially Affected Tests | TV-06, TV-07, TV-18, TV-35, TV-36, TV-46, TV-52, TV-53 |
| Status | Deferred Change Candidate |

The exact priority-specific durations and escalation behavior shall be evaluated through formal requirements change management.

The initial response rule shall first be implemented and verified.

Any subsequent approved modification shall update the affected requirements, business rules, implementation, acceptance criteria, and regression tests.

No completed requirements change is claimed at this stage.

### 21.3 Deferred Requirements

The deferred requirement register is maintained in CIHD-DOC-003, Section 4.3.

Deferred requirements shall not be implemented without appropriate prioritization and scope evaluation.

Changes to the initial approved baseline shall be recorded using the project requirements change management process.

## 22. Assumptions and Constraints

| ID | Assumption or Constraint | Impact |
|---|---|---|
| RAS-01 | Local authentication is sufficient for the initial MVP. | External identity integration is excluded. |
| RAS-02 | Each account has one operational role. | Authorization rules remain manageable. |
| RAS-03 | Synthetic data will be used. | No production university data is required. |
| RAS-04 | A ticket has at most one current assignee. | Assignment ownership remains unambiguous. |
| RAS-05 | Reopening uses elapsed hours rather than working days. | Timing rules remain deterministic. |
| RAS-06 | Initial response is represented by the first authorized start-work operation. | Response measurement is observable without an external messaging service. |
| RAS-07 | Requester confirmation is required for closure. | Automatic closure is excluded. |
| RAS-08 | The system uses ASP.NET Core, Razor Pages, EF Core, and SQLite. | Technical design must remain compatible with the selected stack. |
| RAS-09 | Time-dependent behavior uses a controlled clock abstraction. | Deadline and reopening tests can be executed deterministically. |
| RAS-10 | Ticket concurrency uses an application-managed version token. | Conflicting updates can be detected using SQLite-compatible mechanisms. |
| RAS-11 | Coordinators receive operational dashboard information. | A separate manager interface is unnecessary for the initial release. |
| RAS-12 | Advanced operational capabilities may be deferred. | Development remains feasible within the semester schedule. |

The approved Business Rules Specification remains authoritative for detailed domain rules.

## 23. Requirements Consistency and Clarification Register

### 23.1 Consistency Decisions

| Decision ID | Evaluation Area | Resolution |
|---|---|---|
| RCD-01 | Overdue status | Overdue is a derived flag, not a ticket lifecycle state. |
| RCD-02 | Impact and priority | Impact is reported by the requester; priority is controlled by the coordinator. |
| RCD-03 | Deadline preservation | Assignment, reassignment, priority modification, and reopening do not reset the initial deadline. |
| RCD-04 | Resolution and closure | Resolution is a technician operation; closure is a requester operation. |
| RCD-05 | Repeated resolution | Each successful resolution establishes a new latest resolution timestamp. |
| RCD-06 | Reassignment | Reassignment preserves the current lifecycle state and ticket history. |
| RCD-07 | Concurrent changes | Optimistic concurrency prevents conflicting modifications based on stale data. |
| RCD-08 | Historical information | Reopening does not remove previous resolution information. |
| RCD-09 | Technician workload | Only Assigned and In Progress tickets contribute to active workload. |
| RCD-10 | Development and product requirements | Organizational development requirements are maintained separately from user-visible functionality. |

### 23.2 Remaining Clarifications

The following items shall be reviewed before the formal requirements baseline is approved.

| Clarification ID | Issue | Current Treatment |
|---|---|---|
| CLR-01 | Inactive or role-ineligible assignee recovery | BR-16 rejects reopening with any ineligible assignee, while the explicit Resolved-ticket recovery procedure currently addresses inactive assignees. Confirm whether recovery also applies after Technician role removal. |
| CLR-02 | Resolution note maximum length | The minimum is 20 non-whitespace characters. The approved business rules do not specify a domain maximum. Evaluate an appropriate technical request-size constraint separately. |
| CLR-03 | Exact error presentation | Logical error outcomes are specified. User interface messages and HTTP behavior will be refined during design and implementation. |
| CLR-04 | Measurable quality requirements | Performance, security, reliability, usability, maintainability, and deployment measures will be established during CIHD-6. |
| CLR-05 | Formal requirements approval | Independent review of the integrated SRS remains outstanding. |

These clarification items shall not be silently resolved through implementation assumptions.

Any adopted clarification that changes an existing rule shall be reflected in the relevant requirements and business rule documents.

## 24. Requirements Review and Validation

### 24.1 Review Criteria

The requirements shall be evaluated according to:

- Correctness.
- Completeness.
- Consistency.
- Feasibility.
- Clarity.
- Testability.
- Traceability.
- Stakeholder relevance.

### 24.2 Initial Requirements Evaluation

| Evaluation Criterion | Initial Assessment |
|---|---|
| Correctness | Requirements are linked to stakeholder needs, elicitation findings, and business rules. |
| Completeness | The five initial operational capabilities are represented by formal requirements. |
| Consistency | Core authorization, lifecycle, assignment, and deadline rules are aligned. Remaining clarification items are explicitly recorded. |
| Feasibility | Scope is limited to the selected standalone web application and supporting infrastructure. |
| Clarity | Requirement statements use mandatory language and defined domain terminology. |
| Testability | Acceptance criteria and planned verification methods are provided. |
| Traceability | Stakeholder needs, user requirements, system requirements, functional candidates, and business rules are connected. |
| Stakeholder Relevance | Initial capabilities address the operational needs identified during requirements elicitation. |

### 24.3 Documentation Review Checklist

| Review Item | Status |
|---|---|
| At least six user requirements defined | Prepared |
| At least twelve system requirements defined | Prepared |
| Unique requirement identifiers assigned | Prepared |
| Clear mandatory requirement statements provided | Prepared |
| Specification level and nature classified | Prepared |
| Requirement source classifications recorded | Prepared |
| Rationales and priorities documented | Prepared |
| Dependencies documented | Prepared |
| Requirement statuses and versions recorded | Prepared |
| Verification methods and acceptance criteria defined | Prepared |
| All functional requirement candidates mapped | Prepared |
| All formal business rules mapped | Prepared |
| Stakeholder-to-requirement traceability established | Prepared |
| User-to-system requirement traceability established | Prepared |
| Form-based operation specifications included | Prepared |
| Decision table included | Prepared |
| Deferred requirements preserved | Prepared |
| Documentation self-review | Completed – Passed |

### 24.4 Document Approval Record

| Attribute | Value |
|---|---|
| Review Type | Documentation Self-Review |
| Reviewer | Kadir Altıntaş |
| Review Date | 2026-11-27 |
| Review Status | Completed |
| Review Result | Passed (15/15) |
| Approved Document Version | 1.0 |
| Formal SRS Baseline Approval | Pending subsequent independent review |

### 24.5 Independent Requirements Review

An independent review shall be performed after the formal requirements specification and associated UML models have been prepared.

The review shall evaluate the integrated requirements, assumptions, business rules, acceptance criteria, non-functional requirements, and system models.

The following information shall be recorded:

- Actual reviewer and represented role.
- Review date.
- Reviewed document version.
- Identified issues.
- Recommendations.
- Resulting decisions.
- Required corrections.
- Follow-up status.

The resulting review evidence will support formal baseline approval.

## 25. Requirements Specification Summary

| Artifact | Quantity |
|---|---|
| Core Operational Capabilities | 5 |
| Operational Application Roles | 3 |
| Formal User Requirements | 8 |
| Formal Functional System Requirements | 23 |
| Mapped Functional Requirement Candidates | 18 |
| Mapped Business Rules | 22 |
| Mapped Stakeholder Needs | 12 |
| System Requirements with Planned Verification Methods | 23 |
| Form-Based Requirements Specifications | 2 |
| Reduced Decision Tables | 1 |
| Decision Table Rules | 7 |
| Referenced Detailed Operational Scenarios | 5 |
| Acceptance Test Candidates | 5 |
| Organizational Development Requirements | 8 |
| Non-Functional Requirement Candidates | 6 |
| Requirements Clarification Items | 5 |
| Deferred Requirements Change Candidates | 1 |

All stated test quantities represent planned verification specifications.

Actual implementation, test execution, coverage, and acceptance results will be recorded during subsequent development activities.

## 26. Conclusion

This document establishes the initial formal user and system requirements specification for Campus IT Help Desk.

Eight user requirements and twenty-three functional system requirements have been defined.

All eighteen functional requirement candidates, twenty-two business rules, and twelve stakeholder needs have been mapped to formal requirements.

The specification defines authentication, authorization, ticket creation, classification, prioritization, assignment, lifecycle management, resolution, closure, reopening, response deadline monitoring, audit history, concurrency control, and operational dashboard behavior.

Requirement sources, rationales, classifications, priorities, dependencies, versions, statuses, verification methods, and acceptance criteria have been documented.

Two form-based requirements specifications and one reduced decision table provide detailed descriptions of rule-intensive operations.

The resulting requirements provide a structured foundation for measurable non-functional requirements, formal SRS preparation, UML modeling, development backlog preparation, and test-driven implementation.

Independent requirements review and formal baseline approval remain subsequent project activities.

## 27. Revision History and Assistance Record

### 27.1 Revision History

| Version | Description |
|---|---|
| 1.0 | Initial formal user and system requirements specification, acceptance criteria, form-based specifications, decision table, traceability matrices, and verification plan |

### 27.2 Assistance Record

AI assistance was used to organize the formal requirements specification, derive system requirements from approved business rules, prepare acceptance criteria, establish traceability matrices, identify clarification items, and structure the planned verification activities.

The project author is responsible for reviewing and adopting the documented requirements, resolving outstanding clarifications, verifying implementation behavior, and explaining the resulting decisions.

## 28. References

- Software Engineering Semester Project Guidelines – Section 3: Requirements Engineering.
- Software Engineering Semester Project Guidelines – Section 13: Topic 4 – IT Help Desk and Service Request Workflow.
- Software Engineering Semester Project Guidelines – Section 14: Responsible Use of Assistance.
- Campus IT Help Desk – Project Proposal.
- CIHD-DOC-001 – Kanban Workflow Policies and Metrics.
- CIHD-DOC-002 – Stakeholder Identification and Analysis.
- CIHD-DOC-003 – Requirements Elicitation, Version 1.0.
- CIHD-DOC-004 – Business Rules Specification, Version 1.0.