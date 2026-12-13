# Campus IT Help Desk
## Requirements Prioritization and Initial Product Backlog

## Controlled change overlay — CR-02

**Effective approved requirements:** CIHD-RB-01 + CR-01 + [CR-02 — Automatic Closure of Unconfirmed Resolved Tickets](requirements-change-log.md#cr-02--automatic-closure-of-unconfirmed-resolved-tickets) ([CIHD-49](https://kadiraltintas.atlassian.net/browse/CIHD-49)). This later delta takes precedence over incompatible initial-baseline and CR-01 statements excluding automatic closure. Earlier versions, approvals, planned dates and evidence remain historical; all unaffected rules (including the CR-01 SLA policy) remain effective. Implementation and verification status are tracked separately in the change log.

| Post-baseline work item | Value |
|---|---|
| Change | CR-02 / CHG-CAND-02 / DEF-06 |
| Story | CIHD-49 — Implement Automatic Closure of Unconfirmed Resolved Tickets |
| Parent / increment | CIHD-20 / INC-05 |
| Priority | Must Have (High); originally Could Have |
| Estimated effort | 5 story points (planning estimate) |
| Dependencies | CIHD-32, CIHD-33, CIHD-48 completed |
| Acceptance criteria | AC-CR-02-01–16; see change log and CIHD-49 |
| Planned dates | No separate allocation; existing planned dates unchanged |

US-10 manual closure and US-11 reopening retain their authorization and lifecycle criteria; initial no-automatic-closure expectations apply only to the historical baseline. CR-02 adds an internal closure path, migration and worker verification. Original story completion records and acceptance evidence are preserved; CIHD-49 is the distinct authorized change item under Section 22. No new stories or schedule changes are inferred.

---

## Controlled change overlay — CR-01

**Effective approved requirements:** initial baseline CIHD-RB-01 plus [CR-01 — Priority-Based SLA and Escalation Policy](requirements-change-log.md#cr-01--priority-based-sla-and-escalation-policy) (CIHD-48). The original document version, planned dates, initial approval, and baseline content below are retained as historical records. Where the following delta conflicts with the original baseline, the approved CR-01 specification takes precedence; all unaffected requirements remain applicable. Implementation, regression and integration status are tracked separately in the change log.

| Post-baseline work item | Value |
|---|---|
| Change | CR-01; CHG-CAND-01; DEF-02 / DEF-05 |
| Story | [CIHD-48](https://kadiraltintas.atlassian.net/browse/CIHD-48) — CR-01 — Implement Priority-Based SLA and Controlled Escalation |
| Priority / increment | Must Have (High) / INC-05 |
| Estimated effort | 5 story points (planning estimate) |
| Dependencies | Initial MVP; CIHD-16, CIHD-24–30, CIHD-33–36 completed |
| Acceptance criteria | AC-CR-01-01–13; see change log and CIHD-48 |
| Planned dates | No separate dates allocated; existing planned dates unchanged |

AC-US-03-10 and AC-US-12-01 now expect default Medium creation + 12h (priority-specific target table in CR-01). AC-US-12-09 preserves deadlines for assignment, reassignment, reopening, category-only/no-op and post-response reprioritization; actual pre-response priority changes recalculate from creation. US-02 and US-07 authorization expectations distinguish coordinator classification from controlled upward technician escalation. Original completed stories, dates, estimates and evidence remain historical; CIHD-48 is the distinct authorized change item. The change register is [requirements-change-log.md](requirements-change-log.md), applying Section 22. No backlog duplication or implicit approval of CHG-CAND-02 is introduced.

---

| Document Information | Value |
|---|---|
| Document ID | CIHD-DOC-007 |
| Related Work Item | CIHD-7 |
| Version | 1.0 |
| Planned Start Date | 2026-11-15 |
| Planned Completion Date | 2026-11-15 |
| Methodology | Kanban |
| Status | Approved |

## 1. Purpose

This document establishes the initial prioritized product backlog and development plan for the Campus IT Help Desk application.

The backlog is derived from stakeholder needs, requirements elicitation findings, business rules, functional system requirements, non-functional requirements, and organizational project constraints.

The primary objective is to transform the defined requirements into manageable, traceable, and verifiable development work items.

This document supports:

- Requirements prioritization.
- Product scope management.
- User story definition.
- Acceptance criteria preparation.
- Development dependency management.
- Preliminary effort estimation.
- Incremental delivery.
- Kanban workflow management.
- Test-Driven Development.
- Requirements change management.
- Requirements-to-implementation traceability.

The product backlog remains a living artifact and will be refined throughout the project.

## 2. Requirements Baseline Inputs

The initial product backlog is based on the following requirements engineering artifacts.

| Artifact | Document Reference | Quantity |
|---|---|---|
| Stakeholder Roles | CIHD-DOC-002 | 4 |
| Stakeholder Needs | CIHD-DOC-002 | 12 |
| Requirements Findings | CIHD-DOC-003 | 17 |
| Functional Requirement Candidates | CIHD-DOC-003 | 18 |
| Non-Functional Requirement Candidates | CIHD-DOC-003 | 6 |
| Formal Business Rules | CIHD-DOC-004 | 22 |
| User Requirements | CIHD-DOC-005 | 8 |
| Functional System Requirements | CIHD-DOC-005 | 23 |
| Organizational Development Requirements | CIHD-DOC-005 | 8 |
| Formal Non-Functional Requirements | CIHD-DOC-006 | 6 |

The initial requirements documents provide the current technical direction.

Formal requirements baseline approval remains subject to independent review of the integrated Software Requirements Specification.

## 3. Requirements Prioritization Strategy

### 3.1 MoSCoW Prioritization

The project uses the MoSCoW technique to classify requirements according to their importance and relationship to the initial release scope.

| Priority | Definition |
|---|---|
| Must Have | Essential functionality or quality condition required for the initial usable product |
| Should Have | Important functionality that provides operational value but may be delivered after the initial increment |
| Could Have | Optional functionality that may be implemented if sufficient development capacity remains |
| Won't Have for Now | Functionality explicitly excluded from the current initial release scope |

Must Have requirements shall not be removed without documented requirements review or change management.

Should Have and Could Have requirements shall not prevent the initial core workflow from being delivered.

Won't Have for Now requirements shall remain traceable through the deferred requirements register.

### 3.2 Prioritization Criteria

Requirements are evaluated using the following criteria.

| Criterion | Description |
|---|---|
| Stakeholder Value | Contribution to identified stakeholder needs |
| Operational Importance | Importance to the university IT support workflow |
| Requirement Dependencies | Whether the requirement enables other essential capabilities |
| Implementation Complexity | Relative technical effort required |
| Verification Complexity | Effort required to establish adequate verification evidence |
| Risk Reduction | Contribution to security, reliability, and implementation risk reduction |
| Schedule Feasibility | Compatibility with the available project schedule |
| Scope Consistency | Alignment with the defined MVP boundaries |

The prioritization process shall consider both stakeholder value and implementation feasibility.

High stakeholder value does not automatically require immediate implementation when substantial dependencies or scope limitations exist.

### 3.3 Priority and Backlog Ordering

MoSCoW priority and backlog ordering represent different concepts.

MoSCoW priority describes the importance of a requirement to the release.

Backlog ordering determines the sequence in which work items should be selected for development.

Multiple Must Have requirements may have different implementation orders because of technical dependencies.

Jira priority values shall be used to support operational work item management.

The MoSCoW classification shall remain explicitly documented in each applicable development work item.

## 4. User Requirements Prioritization

| User Requirement | Capability | Stakeholder Value | MoSCoW Priority | Rationale |
|---|---|---|---|---|
| UR-01 | Authentication and Secure Access | High | Must Have | Required for all protected functionality |
| UR-02 | Ticket Creation | High | Must Have | Establishes the primary requester workflow |
| UR-03 | Ticket Tracking and History | High | Must Have | Provides transparency and traceability |
| UR-04 | Technician Assignment and Reassignment | High | Must Have | Establishes operational responsibility |
| UR-05 | Ticket Classification and Prioritization | High | Must Have | Supports controlled technical support management |
| UR-06 | Ticket Progress and Resolution | High | Must Have | Provides the core technician workflow |
| UR-07 | Ticket Closure and Reopening | High | Must Have | Supports requester confirmation and persistent problems |
| UR-08 | Operational Dashboard and Deadline Monitoring | High | Must Have | Provides service visibility and operational monitoring |

All eight formal user requirements are included in the initial product baseline.

The user requirements describe the minimum complete operational workflow rather than optional product enhancements.

## 5. Functional System Requirements Prioritization

| Requirement | Description | MoSCoW Priority | Planned Increment |
|---|---|---|---|
| SR-01 | User Authentication | Must Have | INC-01 |
| SR-02 | Role and Ticket Relationship Authorization | Must Have | INC-01 onward |
| SR-03 | Ticket Input Validation | Must Have | INC-01 |
| SR-04 | Ticket Creation and Initialization | Must Have | INC-01 |
| SR-05 | Ticket Listing and Detail Retrieval | Must Have | INC-01 |
| SR-06 | Ticket Category Management | Must Have | INC-02 |
| SR-07 | Ticket Priority Management | Must Have | INC-02 |
| SR-08 | Initial Technician Assignment | Must Have | INC-02 |
| SR-09 | Technician Reassignment and Recovery | Must Have | INC-02 |
| SR-10 | Ticket State Transition Enforcement | Must Have | INC-02 and INC-03 |
| SR-11 | Start Technical Work | Must Have | INC-03 |
| SR-12 | Ticket Resolution and Resolution Note Validation | Must Have | INC-03 |
| SR-13 | Requester Confirmation and Ticket Closure | Must Have | INC-03 |
| SR-14 | Time-Limited Ticket Reopening | Must Have | INC-03 |
| SR-15 | Initial Response Deadline Calculation | Must Have | INC-01 and INC-04 |
| SR-16 | Current Overdue Evaluation | Must Have | INC-04 |
| SR-17 | Initial Response Outcome Classification | Must Have | INC-03 and INC-04 |
| SR-18 | Ticket Audit History | Must Have | INC-01 onward |
| SR-19 | Optimistic Concurrency and Atomic Persistence | Must Have | INC-01 onward |
| SR-20 | Operational Dashboard Statistics | Must Have | INC-04 |
| SR-21 | High and Critical Ticket Monitoring | Must Have | INC-04 |
| SR-22 | Technician Workload Monitoring | Must Have | INC-04 |
| SR-23 | Rejection and Exception Handling | Must Have | INC-01 onward |

Authentication, authorization, audit history, concurrency protection, and exception handling are cross-cutting requirements.

These requirements shall be implemented incrementally alongside the product operations that depend on them.

Initial response deadline calculation shall be available during ticket creation, even though the complete response monitoring capability is delivered later.

## 6. Non-Functional Requirements Prioritization

| Requirement | Quality Attribute | MoSCoW Priority | Acceptance Target |
|---|---|---|---|
| NFR-01 | Performance | Must Have | p95 response time at most 2000 ms under the defined reference workload |
| NFR-02 | Security | Must Have | All defined security verification scenarios pass |
| NFR-03 | Reliability | Must Have | Zero data integrity violations in defined reliability scenarios |
| NFR-04 | Usability | Must Have | At least 90% successful usability task completion |
| NFR-05 | Maintainability | Must Have | At least 80% core business logic line coverage |
| NFR-06 | Portability | Must Have | Two successful clean Docker deployments and successful smoke tests |

Non-functional requirements shall influence architecture, implementation, and verification throughout development.

Their detailed measurement procedures and acceptance thresholds are maintained in CIHD-DOC-006.

## 7. Deferred Requirements Prioritization

### 7.1 Deferred Feature Register

| Deferred ID | Feature | Initial Priority | Decision Rationale |
|---|---|---|---|
| DEF-01 | Institutional LDAP and SSO Integration | Won't Have for Now | External university identity infrastructure required |
| DEF-02 | Priority-Dependent SLA Policy | Should Have | High operational value; scheduled for controlled incremental refinement |
| DEF-03 | Working-Hour and Holiday Calculations | Won't Have for Now | Additional calendar and timing complexity |
| DEF-04 | Pending User and Pending Vendor States | Could Have | Requires additional state transitions and timing rules |
| DEF-05 | Technician-Controlled Priority Escalation | Should Have | Requires explicit authorization and escalation rules |
| DEF-06 | Automatic Ticket Closure | Could Have | Requires additional timing and lifecycle behavior |
| DEF-07 | Email and Application Notifications | Could Have | Requires additional event handling and notification infrastructure |
| DEF-08 | File Attachments and Ticket Messaging | Won't Have for Now | Additional storage, security, and communication requirements |
| DEF-09 | Self-Service Knowledge Base | Could Have | Separate content management functionality |
| DEF-10 | Advanced Service Performance Reporting | Could Have | Beyond the initial operational dashboard |
| DEF-11 | Linked Tickets, Subtasks, and Collaborators | Won't Have for Now | Additional relationships and access control complexity |
| DEF-12 | Equipment Inventory Integration | Won't Have for Now | Separate operational domain |
| DEF-13 | User Satisfaction Ratings | Could Have | Useful but nonessential to the core workflow |
| DEF-14 | On-Behalf Ticket Creation | Could Have | Requires additional authorization and requester identity rules |
| DEF-15 | Expanded Technician Ticket Visibility | Won't Have for Now | Requires team-based access policies |
| DEF-16 | Technical Subcategories and Automatic Routing | Could Have | Additional classification and assignment complexity |
| DEF-17 | Multiple Operational Roles | Won't Have for Now | Additional identity and authorization complexity |
| DEF-18 | Internal Notes and Cross-Ticket Device History | Won't Have for Now | Additional privacy and information access rules |
| DEF-19 | Predefined Resolution Categories | Could Have | Additional classification and reporting functionality |
| DEF-20 | Estimated Resolution Times and At-Risk Warnings | Could Have | Requires additional service policies and timing calculations |

These classifications describe potential future value.

All twenty entries remain outside the initial implementation scope unless explicitly selected through requirements review or change management.

### 7.2 Planned Requirements Evolution

The following candidate is identified for a potential controlled change after implementation of the initial response policy.

| Attribute | Value |
|---|---|
| Candidate ID | CHG-CAND-01 |
| Title | Priority-Based SLA and Escalation Policy |
| Source | IQ-08, IQ-12, IQ-16, IQ-17 |
| Related Deferred Requirements | DEF-02, DEF-05 |
| Initial Implementation | Uniform 24-hour initial response deadline |
| Potential Changed Implementation | Priority-specific response targets and explicitly authorized escalation behavior |
| Priority | Should Have |
| Status | Deferred Change Candidate |

The priority-dependent response policy was identified during requirements elicitation.

Its deferred delivery shall not be represented as a newly discovered stakeholder request.

If adopted after the initial baseline, the project shall record a genuine scope or rule change, analyze the impact on implemented behavior, and update the affected tests.

### 7.3 Additional Requirements Change Candidate

| Attribute | Value |
|---|---|
| Candidate ID | CHG-CAND-02 |
| Title | Automatic Closure of Unconfirmed Resolved Tickets |
| Source | IQ-04, DEF-06 |
| Initial Implementation | Closure requires requester confirmation |
| Potential Changed Implementation | Automatic closure under explicitly defined timing and lifecycle conditions |
| Potential Impact | Ticket lifecycle, reopening rules, authorization, audit history, and tests |
| Priority | Could Have |
| Status | Candidate – Not Approved |

The second change candidate is preserved for subsequent evaluation.

Its timing, authorization, and interaction with the reopening period must be clarified before approval.

Neither candidate constitutes a completed requirements change.

Actual change requests, decisions, implementations, and verification results shall be recorded during the corresponding project activities.

## 8. Product Backlog Structure

### 8.1 Backlog Item Types

| Item Type | Purpose |
|---|---|
| Epic | Groups related product capabilities or supporting technical activities |
| User Story | Describes a stakeholder-facing capability and its acceptance criteria |
| Task | Describes technical, verification, infrastructure, or documentation work |
| Bug | Records an observed defect requiring investigation and correction |
| Subtask | Breaks a larger work item into smaller implementation activities |

User stories shall represent stakeholder-facing behavior.

Infrastructure and verification activities shall generally be represented as technical tasks.

Actual defects shall be recorded as Bugs when discovered.

### 8.2 Backlog Identification

| Prefix | Backlog Item Type |
|---|---|
| EP | Product Epic |
| US | User Story |
| QT | Quality and Technical Task |
| INC | Development Increment |
| CHG-CAND | Requirements Change Candidate |

These identifiers are documentation-level references.

Jira work item keys will be assigned automatically when the corresponding items are created.

The documentation identifiers shall be mapped to their actual Jira keys after creation.

No future Jira issue number shall be assumed or recorded as an existing work item.

### 8.3 User Story Template

Each user story shall contain:

- Unique story identifier.
- Story title.
- Related epic.
- Stakeholder-oriented story statement.
- MoSCoW priority.
- Preliminary effort estimate.
- Planned development increment.
- User requirement references.
- System requirement references.
- Relevant non-functional requirements.
- Business rule references.
- Dependencies.
- Acceptance criteria.
- Verification direction.

User stories shall use the following format:

As a stakeholder, I want a capability, so that I obtain a meaningful benefit.

Acceptance criteria shall define observable behavior and expected outcomes.

## 9. Product Epics

| Epic ID | Epic Title | Description | Related Requirements |
|---|---|---|---|
| EP-01 | Authentication and Authorization | Local authentication, account status, operational roles, and access control | UR-01, SR-01, SR-02, SR-23 |
| EP-02 | Ticket Creation and Tracking | Validated ticket creation, initialization, personal ticket lists, and ticket details | UR-02, UR-03, SR-03–05, SR-18 |
| EP-03 | Classification and Technician Assignment | Category management, priority management, assignment, and reassignment | UR-04, UR-05, SR-06–09 |
| EP-04 | Ticket Lifecycle Management | Start work, resolution, requester closure, and time-limited reopening | UR-06, UR-07, SR-10–14 |
| EP-05 | SLA and Operational Dashboard | Response deadlines, response outcomes, overdue flags, and operational statistics | UR-08, SR-15–17, SR-20–22 |
| EP-06 | Quality Assurance and Deployment | Performance, security, reliability, usability, coverage, and reproducible deployment | NFR-01–06 |

Authentication, audit history, concurrency control, exception handling, and quality requirements apply across relevant epics.

The separation of quality activities into EP-06 does not defer testing until the end of the project.

## 10. Product User Stories

### 10.1 US-01 – Authenticate with Local Credentials

**User Story**

As a registered user, I want to authenticate using my local account credentials so that I can securely access the application.

| Attribute | Value |
|---|---|
| Story ID | US-01 |
| Epic | EP-01 |
| Priority | Must Have |
| Preliminary Story Points | 3 |
| Planned Increment | INC-01 |
| User Requirements | UR-01 |
| System Requirements | SR-01 |
| Non-Functional Requirements | NFR-02 |
| Business Rules | BR-01 |
| Dependencies | Project foundation and local account configuration |
| Status | Planned |

**Acceptance Criteria**

- AC-US-01-01: An active user with valid credentials can authenticate.
- AC-US-01-02: Invalid credentials are rejected.
- AC-US-01-03: Inactive accounts cannot access protected functionality.
- AC-US-01-04: Unauthenticated users cannot access protected pages.
- AC-US-01-05: Logging out terminates the active application session.
- AC-US-01-06: Passwords are not stored in plaintext.

**Verification**

Authentication integration tests and security configuration inspection.

### 10.2 US-02 – Access Role-Appropriate Functionality

**User Story**

As an authenticated user, I want access to functionality and ticket information appropriate to my assigned role so that sensitive information and operational actions remain protected.

| Attribute | Value |
|---|---|
| Story ID | US-02 |
| Epic | EP-01 |
| Priority | Must Have |
| Preliminary Story Points | 5 |
| Planned Increment | INC-01 onward |
| User Requirements | UR-01, UR-03, UR-06 |
| System Requirements | SR-02, SR-23 |
| Non-Functional Requirements | NFR-02, NFR-03 |
| Business Rules | BR-01, BR-04, BR-05, BR-08, BR-09, BR-12 |
| Dependencies | US-01 |
| Status | Planned |

**Acceptance Criteria**

- AC-US-02-01: Requesters can access only their own tickets.
- AC-US-02-02: Technicians can access only tickets assigned to them.
- AC-US-02-03: Coordinators can access all operational tickets.
- AC-US-02-04: Protected operations enforce the documented authorization matrix.
- AC-US-02-05: Manipulated request identifiers and form parameters cannot bypass authorization.
- AC-US-02-06: Unauthorized operations do not modify existing ticket information.
- AC-US-02-07: Unauthorized responses do not expose restricted ticket information.

**Verification**

Role-based authorization integration tests, ticket ownership tests, and invalid-operation verification.

Authorization checks for individual operations shall be delivered and verified as those operations are implemented.

### 10.3 US-03 – Create a Technical Support Ticket

**User Story**

As a requester, I want to submit a technical support ticket containing relevant problem information so that the IT department can investigate and resolve my issue.

| Attribute | Value |
|---|---|
| Story ID | US-03 |
| Epic | EP-02 |
| Priority | Must Have |
| Preliminary Story Points | 5 |
| Planned Increment | INC-01 |
| User Requirements | UR-02 |
| System Requirements | SR-03, SR-04, SR-15, SR-18, SR-19, SR-23 |
| Non-Functional Requirements | NFR-01, NFR-02, NFR-03, NFR-04, NFR-05 |
| Business Rules | BR-01–03, BR-06, BR-11–14, BR-17, BR-19, BR-20, BR-22 |
| Dependencies | US-01, initial US-02 authorization behavior |
| Status | Planned |

**Acceptance Criteria**

- AC-US-03-01: An authenticated active requester can submit a valid ticket.
- AC-US-03-02: Title length must be between 5 and 100 characters after trimming.
- AC-US-03-03: Description length must be between 20 and 2000 characters after trimming.
- AC-US-03-04: A supported category and impact level must be selected.
- AC-US-03-05: Location information must contain between 1 and 200 characters after trimming.
- AC-US-03-06: Invalid or missing mandatory information prevents ticket creation.
- AC-US-03-07: A successful submission generates a unique ticket identifier.
- AC-US-03-08: The created ticket has Open status, Medium priority, and no assignee.
- AC-US-03-09: Ticket ownership matches the authenticated requester.
- AC-US-03-10: The response deadline equals the creation timestamp plus 24 elapsed hours.
- AC-US-03-11: Ticket creation and its history entry are persisted atomically.

**Verification**

TDD unit tests, boundary value analysis, integration tests, and AT-01.

### 10.4 US-04 – Track Ticket Details and History

**User Story**

As a requester, technician, or coordinator, I want to view tickets within my authorized access scope so that I can monitor support progress and relevant historical information.

| Attribute | Value |
|---|---|
| Story ID | US-04 |
| Epic | EP-02 |
| Priority | Must Have |
| Preliminary Story Points | 3 |
| Planned Increment | INC-01 onward |
| User Requirements | UR-03, UR-06 |
| System Requirements | SR-02, SR-05, SR-17, SR-18 |
| Non-Functional Requirements | NFR-01, NFR-02, NFR-04 |
| Business Rules | BR-09, BR-11, BR-12, BR-21 |
| Dependencies | US-01, US-02, US-03 |
| Status | Planned |

**Acceptance Criteria**

- AC-US-04-01: Requesters can list only their own tickets.
- AC-US-04-02: Technicians can list tickets assigned to them.
- AC-US-04-03: Coordinators can retrieve all operational tickets.
- AC-US-04-04: Ticket details display the latest authorized ticket information.
- AC-US-04-05: Available resolution notes and successful-operation history are displayed.
- AC-US-04-06: Empty ticket lists display an understandable empty-state message.
- AC-US-04-07: Unauthorized direct access to ticket details is rejected.

**Verification**

Integration tests, authorized resource retrieval tests, and AT-01.

### 10.5 US-05 – Classify and Prioritize Tickets

**User Story**

As a Help Desk Coordinator, I want to modify ticket categories and priorities so that technical support requests can be managed according to their operational characteristics and urgency.

| Attribute | Value |
|---|---|
| Story ID | US-05 |
| Epic | EP-03 |
| Priority | Must Have |
| Preliminary Story Points | 3 |
| Planned Increment | INC-02 |
| User Requirements | UR-05 |
| System Requirements | SR-06, SR-07, SR-18, SR-19, SR-23 |
| Non-Functional Requirements | NFR-02, NFR-03, NFR-05 |
| Business Rules | BR-04, BR-11, BR-12, BR-17, BR-19, BR-20, BR-22 |
| Dependencies | US-02, US-03, US-04 |
| Status | Planned |

**Acceptance Criteria**

- AC-US-05-01: Six supported ticket categories are available.
- AC-US-05-02: Low, Medium, High, and Critical priorities are available.
- AC-US-05-03: Authorized coordinators can modify categories and priorities of eligible unresolved tickets.
- AC-US-05-04: Requesters and technicians cannot modify ticket priorities.
- AC-US-05-05: Unsupported classification values are rejected.
- AC-US-05-06: Resolved and Closed tickets do not permit category or priority modification.
- AC-US-05-07: Successful modifications preserve the original response deadline.
- AC-US-05-08: Significant changes are recorded in the ticket history.

**Verification**

Unit tests, authorization integration tests, and AT-02.

### 10.6 US-06 – Assign an Eligible Technician

**User Story**

As a Help Desk Coordinator, I want to assign an Open ticket to an eligible technician so that the ticket has a clearly identified technical owner.

| Attribute | Value |
|---|---|
| Story ID | US-06 |
| Epic | EP-03 |
| Priority | Must Have |
| Preliminary Story Points | 5 |
| Planned Increment | INC-02 |
| User Requirements | UR-04 |
| System Requirements | SR-08, SR-10, SR-18, SR-19, SR-23 |
| Non-Functional Requirements | NFR-02, NFR-03, NFR-04, NFR-05 |
| Business Rules | BR-04–07, BR-11, BR-12, BR-17 |
| Dependencies | US-02, US-03, US-04 |
| Status | Planned |

**Acceptance Criteria**

- AC-US-06-01: An authorized coordinator can assign an Open ticket to an eligible technician.
- AC-US-06-02: The selected technician must exist, be active, and have the Technician role.
- AC-US-06-03: A successful initial assignment changes Open status to Assigned.
- AC-US-06-04: A ticket has exactly one current assignee after successful assignment.
- AC-US-06-05: Invalid and unauthorized assignment requests are rejected.
- AC-US-06-06: Competing assignments using the same original record version cannot both succeed.
- AC-US-06-07: Assignment preserves the original response deadline.
- AC-US-06-08: The successful assignment is recorded in ticket history.

**Verification**

TDD assignment tests, authorization tests, SQLite concurrency tests, FS-01, and AT-02.

### 10.7 US-07 – Reassign Tickets and Recover Inactive Assignments

**User Story**

As a Help Desk Coordinator, I want to replace an existing technician assignment when operationally necessary so that support requests remain assigned to eligible personnel.

| Attribute | Value |
|---|---|
| Story ID | US-07 |
| Epic | EP-03 |
| Priority | Must Have |
| Preliminary Story Points | 5 |
| Planned Increment | INC-02 |
| User Requirements | UR-04, UR-07 |
| System Requirements | SR-09, SR-18, SR-19, SR-23 |
| Non-Functional Requirements | NFR-02, NFR-03, NFR-05 |
| Business Rules | BR-04–06, BR-11, BR-12, BR-16, BR-17 |
| Dependencies | US-06 |
| Status | Planned |

**Acceptance Criteria**

- AC-US-07-01: Assigned and In Progress tickets can be reassigned by an authorized coordinator.
- AC-US-07-02: The replacement technician must be eligible.
- AC-US-07-03: Reassignment to the same technician is rejected.
- AC-US-07-04: Reassignment preserves the existing lifecycle state.
- AC-US-07-05: Previous and replacement technician identifiers are recorded.
- AC-US-07-06: The original response deadline and response timestamp remain unchanged.
- AC-US-07-07: A Resolved ticket with an inactive assignee supports recovery reassignment.
- AC-US-07-08: Closed tickets cannot be reassigned.
- AC-US-07-09: Stale reassignment requests are rejected.

**Verification**

Unit tests, assignment recovery integration tests, and concurrency tests.

The remaining clarification concerning Technician role removal shall be resolved during formal SRS review.

### 10.8 US-08 – Start Technical Work

**User Story**

As an assigned IT Technician, I want to start work on my assigned ticket so that its progress and initial response are recorded.

| Attribute | Value |
|---|---|
| Story ID | US-08 |
| Epic | EP-04 |
| Priority | Must Have |
| Preliminary Story Points | 3 |
| Planned Increment | INC-03 |
| User Requirements | UR-06 |
| System Requirements | SR-10, SR-11, SR-17, SR-18, SR-19, SR-23 |
| Non-Functional Requirements | NFR-02, NFR-03, NFR-05 |
| Business Rules | BR-07, BR-11, BR-12, BR-18 |
| Dependencies | US-06 |
| Status | Planned |

**Acceptance Criteria**

- AC-US-08-01: The currently assigned active technician can start work on an Assigned ticket.
- AC-US-08-02: The ticket status changes to In Progress.
- AC-US-08-03: The first initial response timestamp is recorded.
- AC-US-08-04: Unassigned technicians cannot start work on the ticket.
- AC-US-08-05: Invalid lifecycle transitions are rejected.
- AC-US-08-06: The start-work operation is recorded in ticket history.
- AC-US-08-07: The original response deadline is preserved.

**Verification**

State transition tests, controlled-clock unit tests, authorization integration tests, and AT-02.

### 10.9 US-09 – Resolve Tickets with Valid Resolution Notes

**User Story**

As an assigned IT Technician, I want to document and resolve a technical support ticket so that the requester can review the provided solution.

| Attribute | Value |
|---|---|
| Story ID | US-09 |
| Epic | EP-04 |
| Priority | Must Have |
| Preliminary Story Points | 3 |
| Planned Increment | INC-03 |
| User Requirements | UR-06 |
| System Requirements | SR-10, SR-12, SR-18, SR-19, SR-23 |
| Non-Functional Requirements | NFR-02, NFR-03, NFR-04, NFR-05 |
| Business Rules | BR-07, BR-08, BR-11, BR-12, BR-15 |
| Dependencies | US-08 |
| Status | Planned |

**Acceptance Criteria**

- AC-US-09-01: Only the currently assigned active technician can resolve an In Progress ticket.
- AC-US-09-02: A resolution note containing fewer than 20 non-whitespace characters is rejected.
- AC-US-09-03: A resolution note containing at least 20 non-whitespace characters satisfies the minimum length condition.
- AC-US-09-04: Whitespace does not contribute to the minimum resolution note length.
- AC-US-09-05: Successful resolution changes the ticket status to Resolved.
- AC-US-09-06: Resolution information and the latest resolution timestamp are stored.
- AC-US-09-07: Invalid resolution attempts preserve the original ticket state and history.

**Verification**

TDD boundary tests, state transition tests, authorization tests, and AT-02.

### 10.10 US-10 – Confirm Resolution and Close Tickets

**User Story**

As a requester, I want to confirm the successful resolution of my ticket so that the support request can be formally completed.

| Attribute | Value |
|---|---|
| Story ID | US-10 |
| Epic | EP-04 |
| Priority | Must Have |
| Preliminary Story Points | 2 |
| Planned Increment | INC-03 |
| User Requirements | UR-07 |
| System Requirements | SR-10, SR-13, SR-18, SR-19, SR-23 |
| Non-Functional Requirements | NFR-02, NFR-03, NFR-04 |
| Business Rules | BR-07, BR-09, BR-11, BR-12 |
| Dependencies | US-09 |
| Status | Planned |

**Acceptance Criteria**

- AC-US-10-01: Only the authenticated active ticket owner can close a Resolved ticket.
- AC-US-10-02: Successful closure changes the ticket status to Closed.
- AC-US-10-03: The closure timestamp is recorded.
- AC-US-10-04: Existing resolution information is preserved.
- AC-US-10-05: Technicians and coordinators cannot close tickets on behalf of requesters.
- AC-US-10-06: Closure from unsupported lifecycle states is rejected.
- AC-US-10-07: Closed tickets cannot undergo further lifecycle transitions.

**Verification**

State transition unit tests, ownership integration tests, and AT-03.

### 10.11 US-11 – Reopen Eligible Resolved Tickets

**User Story**

As a requester, I want to reopen an eligible resolved ticket when my original technical problem persists so that further investigation can continue without creating an unrelated support request.

| Attribute | Value |
|---|---|
| Story ID | US-11 |
| Epic | EP-04 |
| Priority | Must Have |
| Preliminary Story Points | 5 |
| Planned Increment | INC-03 |
| User Requirements | UR-07 |
| System Requirements | SR-10, SR-14, SR-18, SR-19, SR-23 |
| Non-Functional Requirements | NFR-02, NFR-03, NFR-04, NFR-05 |
| Business Rules | BR-07, BR-09, BR-11, BR-12, BR-16–18 |
| Dependencies | US-07, US-09, US-10 |
| Status | Planned |

**Acceptance Criteria**

- AC-US-11-01: Only the authenticated active ticket owner can request reopening.
- AC-US-11-02: Reopening requires Resolved status.
- AC-US-11-03: The elapsed time must be between zero and 72 hours inclusive.
- AC-US-11-04: Reopening exactly at the 72-hour boundary is permitted when all other conditions are valid.
- AC-US-11-05: Reopening after the permitted boundary is rejected.
- AC-US-11-06: The current assignee must be active and eligible.
- AC-US-11-07: Successful reopening changes the ticket status to In Progress.
- AC-US-11-08: Original response information and previous resolution history are preserved.
- AC-US-11-09: Concurrent closure and reopening cannot both succeed.
- AC-US-11-10: Closed tickets cannot be reopened.

**Verification**

TDD time-boundary tests, reduced decision table tests, ownership integration tests, FS-02, and AT-03.

### 10.12 US-12 – Calculate Response Deadlines and Overdue Information

**User Story**

As a Help Desk Coordinator, I want the system to evaluate initial response deadlines and overdue requests so that delayed support requests can be identified consistently.

| Attribute | Value |
|---|---|
| Story ID | US-12 |
| Epic | EP-05 |
| Priority | Must Have |
| Preliminary Story Points | 3 |
| Planned Increment | INC-04 |
| User Requirements | UR-03, UR-08 |
| System Requirements | SR-15, SR-16, SR-17 |
| Non-Functional Requirements | NFR-03, NFR-05 |
| Business Rules | BR-10, BR-17, BR-18, BR-21 |
| Dependencies | US-03, US-08, US-11 |
| Status | Planned |

**Acceptance Criteria**

- AC-US-12-01: The initial response deadline equals the ticket creation timestamp plus 24 elapsed hours.
- AC-US-12-02: An unanswered ticket is not overdue at the exact deadline.
- AC-US-12-03: An unanswered ticket becomes overdue strictly after the deadline.
- AC-US-12-04: A response at or before the deadline is classified as On Time.
- AC-US-12-05: A response after the deadline is classified as Late.
- AC-US-12-06: A recorded response clears the current overdue flag.
- AC-US-12-07: Historical late-response information remains available.
- AC-US-12-08: Overdue evaluation does not change ticket lifecycle status.
- AC-US-12-09: Assignment, reassignment, priority modification, and reopening preserve the original deadline.

**Verification**

Controlled-clock TDD tests, boundary value analysis, response outcome tests, and AT-04.

Deadline initialization shall be implemented in US-03, and initial response recording shall be implemented in US-08.

This story completes the response classification and monitoring capability without requiring those earlier stories to wait for INC-04.

### 10.13 US-13 – View Operational Ticket Statistics

**User Story**

As a Help Desk Coordinator, I want to view ticket status, priority, and overdue statistics so that I can monitor current technical support activities.

| Attribute | Value |
|---|---|
| Story ID | US-13 |
| Epic | EP-05 |
| Priority | Must Have |
| Preliminary Story Points | 3 |
| Planned Increment | INC-04 |
| User Requirements | UR-08 |
| System Requirements | SR-16, SR-20 |
| Non-Functional Requirements | NFR-01, NFR-02, NFR-04 |
| Business Rules | BR-10, BR-12, BR-20, BR-21 |
| Dependencies | US-04, US-05, US-12 |
| Status | Planned |

**Acceptance Criteria**

- AC-US-13-01: Only authenticated active coordinators can access the operational dashboard.
- AC-US-13-02: The dashboard displays counts for all five ticket lifecycle states.
- AC-US-13-03: The dashboard displays counts for all four priority levels.
- AC-US-13-04: Currently overdue tickets and their count are displayed.
- AC-US-13-05: Empty result sets display zero counts.
- AC-US-13-06: Displayed counts match the corresponding stored and calculated ticket information.
- AC-US-13-07: Dashboard retrieval does not modify ticket data or history.

**Verification**

Dashboard integration tests, aggregate count tests, authorization tests, and AT-04.

### 10.14 US-14 – Monitor Critical Tickets and Technician Workloads

**User Story**

As a Help Desk Coordinator, I want to identify urgent unresolved tickets and technician workloads so that operational resources can be allocated appropriately.

| Attribute | Value |
|---|---|
| Story ID | US-14 |
| Epic | EP-05 |
| Priority | Must Have |
| Preliminary Story Points | 5 |
| Planned Increment | INC-04 |
| User Requirements | UR-08 |
| System Requirements | SR-21, SR-22 |
| Non-Functional Requirements | NFR-01, NFR-02, NFR-04, NFR-05 |
| Business Rules | BR-05, BR-06, BR-07, BR-20 |
| Dependencies | US-05, US-06, US-07, US-13 |
| Status | Planned |

**Acceptance Criteria**

- AC-US-14-01: The dashboard identifies unresolved High and Critical tickets.
- AC-US-14-02: Critical tickets appear before High tickets.
- AC-US-14-03: Tickets of equal priority are ordered oldest first.
- AC-US-14-04: Ticket identifiers provide a stable ordering tie-breaker.
- AC-US-14-05: Resolved and Closed tickets are excluded from the unresolved-priority list.
- AC-US-14-06: Technician workloads include Assigned and In Progress tickets only.
- AC-US-14-07: Technicians without active assignments have a workload count of zero.
- AC-US-14-08: Inactive technicians with outstanding active assignments remain visible.
- AC-US-14-09: Reassignment updates the workload of the affected technicians.

**Verification**

Filtering and ordering unit tests, workload calculation tests, dashboard integration tests, and AT-04.

## 11. Quality and Technical Backlog Tasks

### 11.1 QT-01 – Verify Performance Requirements

| Attribute | Value |
|---|---|
| Task ID | QT-01 |
| Epic | EP-06 |
| Priority | Must Have |
| Preliminary Effort Points | 5 |
| Related Requirement | NFR-01 |
| Verification Reference | NVT-01 |
| Planned Increment | INC-05 |
| Dependencies | Representative application workflows and dashboard |
| Status | Planned |

**Scope**

- Prepare the reference synthetic dataset.
- Configure the documented performance environment.
- Implement representative HTTP load-testing scenarios.
- Execute the defined concurrent workload.
- Analyze response-time and request failure measurements.
- Record reproducible performance evidence.

**Acceptance Criteria**

- The reference dataset contains approximately 1000 tickets, 50 accounts, and 5000 history entries.
- Twenty concurrent virtual users execute the specified workload.
- Three independent qualifying performance runs are completed.
- Each measured operation group satisfies the p95 threshold of 2000 milliseconds.
- Unexpected request failure rate remains below 1%.
- Workload distribution, sample counts, pacing, environment, and actual results are recorded.

The complete measurement procedure is maintained in CIHD-DOC-006, Section 5.1.

### 11.2 QT-02 – Verify Security Requirements

| Attribute | Value |
|---|---|
| Task ID | QT-02 |
| Epic | EP-06 |
| Priority | Must Have |
| Preliminary Effort Points | 5 |
| Related Requirement | NFR-02 |
| Verification Reference | NVT-02 |
| Planned Increment | INC-01 through INC-05 |
| Dependencies | Applicable authentication and protected operations |
| Status | Planned |

**Scope**

- Implement authentication integration tests.
- Verify role-based authorization.
- Verify ticket ownership restrictions.
- Verify anti-forgery protection.
- Inspect password storage and authentication configuration.
- Verify safe presentation of user-supplied text.
- Execute security regression tests.

**Acceptance Criteria**

- All applicable SEC-01–SEC-18 scenarios are implemented or verified using the specified methods.
- All applicable authorization matrix entries are evaluated.
- All defined security verification scenarios pass.
- No tested unauthorized operation successfully modifies protected data.
- No tested unauthorized request exposes restricted ticket information.
- Security verification evidence is retained.

Security testing shall be performed alongside applicable development stories.

### 11.3 QT-03 – Verify Reliability and Concurrency

| Attribute | Value |
|---|---|
| Task ID | QT-03 |
| Epic | EP-06 |
| Priority | Must Have |
| Preliminary Effort Points | 3 |
| Related Requirement | NFR-03 |
| Verification Reference | NVT-03 |
| Planned Increment | INC-02 through INC-05 |
| Dependencies | Persistent ticket data, history, and concurrency protection |
| Status | Planned |

**Scope**

- Verify SQLite persistence.
- Verify concurrent technician assignment.
- Verify concurrent closure and reopening.
- Verify stale update rejection.
- Verify transaction rollback.
- Verify persistence following application restart.

**Acceptance Criteria**

- REL-01–REL-08 are executed using the defined verification procedures.
- Each reliability scenario is repeated at least ten times.
- No tested operation produces a data integrity violation.
- No competing stale update overwrites a successful modification.
- No failed operation leaves partial ticket and history data.
- Actual integration test results are recorded.

### 11.4 QT-04 – Conduct Usability Evaluation

| Attribute | Value |
|---|---|
| Task ID | QT-04 |
| Epic | EP-06 |
| Priority | Must Have |
| Preliminary Effort Points | 3 |
| Related Requirement | NFR-04 |
| Verification Reference | NVT-04 |
| Planned Increment | INC-05 |
| Dependencies | Completed representative user interfaces |
| Status | Planned |

**Scope**

- Arrange representative participants.
- Prepare synthetic accounts and task-specific fixtures.
- Conduct the defined usability tasks.
- Record task completion times and observations.
- Identify usability issues and corrective actions.

**Acceptance Criteria**

- At least three actual participants are involved.
- At least fifteen task attempts are recorded.
- At least 90% of attempts are successful.
- Required task time limits are evaluated.
- Participant roles, actual evaluation dates, and outcomes are recorded.
- Identified usability issues and corrective actions remain traceable.

The complete UX-01–UX-15 task register is maintained in CIHD-DOC-006.

### 11.5 QT-05 – Verify Maintainability and Test Coverage

| Attribute | Value |
|---|---|
| Task ID | QT-05 |
| Epic | EP-06 |
| Priority | Must Have |
| Preliminary Effort Points | 3 |
| Related Requirement | NFR-05 |
| Verification Reference | NVT-05 |
| Planned Increment | INC-01 through INC-05 |
| Dependencies | Core business logic and automated test infrastructure |
| Status | Planned |

**Scope**

- Maintain independently testable domain behavior.
- Document the core business logic coverage scope.
- Configure automated coverage collection.
- Review test assertions and behavioral coverage.
- Preserve representative Red–Green–Refactor evidence.
- Integrate applicable automated verification into CI.

**Acceptance Criteria**

- Core business logic line coverage is at least 80%.
- All required core unit tests pass.
- The coverage scope and exclusions are documented.
- Core domain logic has no direct Razor Pages presentation dependencies.
- Time-dependent domain tests use a controlled clock.
- All twenty-two business rules remain mapped to verification cases.
- Coverage results are reproducible using documented commands.

### 11.6 QT-06 – Configure and Verify Reproducible Deployment

| Attribute | Value |
|---|---|
| Task ID | QT-06 |
| Epic | EP-06 |
| Priority | Must Have |
| Preliminary Effort Points | 5 |
| Related Requirement | NFR-06 |
| Verification Reference | NVT-06 |
| Planned Increment | INC-05 |
| Dependencies | Release candidate and persistent SQLite configuration |
| Status | Planned |

**Scope**

- Prepare Dockerfile configuration.
- Prepare Docker Compose configuration.
- Configure persistent SQLite storage.
- Document application configuration and startup.
- Execute independent clean deployment attempts.
- Verify readiness and smoke tests.
- Verify persistence after ordinary container restart.

**Acceptance Criteria**

- Two independent clean deployment attempts succeed.
- Application readiness is achieved within 60 seconds after container startup.
- All seven deployment smoke tests pass during each clean deployment.
- No manual source code modifications are required for ordinary deployment.
- Container execution does not require the host .NET SDK.
- Previously committed ticket information survives ordinary container restart.
- Deployment procedures and actual execution evidence are documented.

## 12. Initial Product Backlog Register

| Order | Item ID | Work Item | Type | Epic | Estimate | Planned Increment |
|---:|---|---|---|---|---:|---|
| 1 | US-01 | Authenticate with Local Credentials | Story | EP-01 | 3 | INC-01 |
| 2 | US-02 | Access Role-Appropriate Functionality | Story | EP-01 | 5 | INC-01 onward |
| 3 | US-03 | Create a Technical Support Ticket | Story | EP-02 | 5 | INC-01 |
| 4 | US-04 | Track Ticket Details and History | Story | EP-02 | 3 | INC-01 onward |
| 5 | US-05 | Classify and Prioritize Tickets | Story | EP-03 | 3 | INC-02 |
| 6 | US-06 | Assign an Eligible Technician | Story | EP-03 | 5 | INC-02 |
| 7 | US-07 | Reassign Tickets and Recover Inactive Assignments | Story | EP-03 | 5 | INC-02 |
| 8 | US-08 | Start Technical Work | Story | EP-04 | 3 | INC-03 |
| 9 | US-09 | Resolve Tickets with Valid Resolution Notes | Story | EP-04 | 3 | INC-03 |
| 10 | US-10 | Confirm Resolution and Close Tickets | Story | EP-04 | 2 | INC-03 |
| 11 | US-11 | Reopen Eligible Resolved Tickets | Story | EP-04 | 5 | INC-03 |
| 12 | US-12 | Calculate Response Deadlines and Overdue Information | Story | EP-05 | 3 | INC-04 |
| 13 | US-13 | View Operational Ticket Statistics | Story | EP-05 | 3 | INC-04 |
| 14 | US-14 | Monitor Critical Tickets and Technician Workloads | Story | EP-05 | 5 | INC-04 |
| Continuous | QT-02 | Verify Security Requirements | Task | EP-06 | 5 | INC-01–05 |
| Continuous | QT-03 | Verify Reliability and Concurrency | Task | EP-06 | 3 | INC-02–05 |
| Continuous | QT-05 | Verify Maintainability and Test Coverage | Task | EP-06 | 3 | INC-01–05 |
| Release | QT-01 | Verify Performance Requirements | Task | EP-06 | 5 | INC-05 |
| Release | QT-04 | Conduct Usability Evaluation | Task | EP-06 | 3 | INC-05 |
| Release | QT-06 | Configure and Verify Reproducible Deployment | Task | EP-06 | 5 | INC-05 |

All twenty initial backlog items are classified as Must Have.

Continuous quality activities shall be divided into manageable work items or subtasks when necessary.

Final quality tasks consolidate verification evidence and execute remaining acceptance procedures rather than postponing all testing.

## 13. Preliminary Effort Estimation

### 13.1 Estimation Method

The project uses relative effort estimation based on a Fibonacci-style sequence.

| Estimate | Interpretation |
|---:|---|
| 1 | Very small and clearly understood activity |
| 2 | Small activity with limited complexity |
| 3 | Moderate activity with understood requirements |
| 5 | Significant activity involving multiple conditions or components |
| 8 | Complex activity requiring substantial development or investigation |
| 13 | Large or uncertain activity that should normally be decomposed |

Estimation shall consider:

- Implementation complexity.
- Requirement uncertainty.
- Number of business rules.
- Verification effort.
- Persistence and authorization dependencies.
- Integration risk.

Effort points do not represent hours, days, or actual time spent.

Kanban does not require story point estimation. Relative estimation is used in this project to support backlog analysis and work item decomposition.

### 13.2 Epic Effort Summary

| Epic | User Stories / Technical Tasks | Preliminary Effort Points |
|---|---:|---:|
| EP-01 | 2 | 8 |
| EP-02 | 2 | 8 |
| EP-03 | 3 | 13 |
| EP-04 | 4 | 13 |
| EP-05 | 3 | 11 |
| EP-06 | 6 | 24 |
| Total | 20 | 77 |

The initial product stories contain 53 story points.

The six quality tasks contain 24 additional relative effort points.

Quality work performed within product stories shall not be counted again as separate completed effort.

These estimates exclude project foundation, documentation, UML modeling, reporting, and unapproved requirements changes.

### 13.3 Estimation Refinement

Initial estimates shall be reviewed when work items approach the Ready state.

Large or uncertain work items should be decomposed into smaller deliverable activities.

Estimates may change when new technical information becomes available.

Significant estimation changes shall be recorded with an explanation.

Actual cycle time and throughput shall be collected using Jira workflow history according to CIHD-DOC-001.

No historical velocity or completed effort is claimed at this planning stage.

## 14. Development Dependencies

### 14.1 Story Dependency Register

| Work Item | Required Predecessors |
|---|---|
| US-01 | Project foundation |
| US-02 | US-01 |
| US-03 | US-01 and applicable initial US-02 authorization behavior |
| US-04 | US-01, US-02, US-03 |
| US-05 | US-02, US-03, US-04 |
| US-06 | US-02, US-03, US-04 |
| US-07 | US-06 |
| US-08 | US-06 |
| US-09 | US-08 |
| US-10 | US-09 |
| US-11 | US-07, US-09, US-10 |
| US-12 | US-03, US-08, US-11 |
| US-13 | US-04, US-05, US-12 |
| US-14 | US-05, US-06, US-07, US-13 |

### 14.2 Dependency Interpretation

The dependencies establish a preferred implementation order.

Cross-cutting requirements may be delivered incrementally.

For example:

- Ticket creation shall initialize the response deadline before the complete dashboard is available.
- Authorization rules shall be implemented alongside each protected operation.
- Audit history shall be implemented with each significant ticket modification.
- Concurrency protection shall be established before relevant competing modifications are permitted.
- Technician ticket views may be extended when assignment functionality becomes available.

A dependency does not require every future extension of a shared capability to be completed before dependent work begins.

Cross-cutting stories and continuous quality tasks shall be decomposed into increment-specific work items when necessary. Each resulting work item shall have independent acceptance criteria and shall satisfy the applicable Definition of Done before closure. Long-running parent items shall not occupy an active Kanban column throughout multiple increments.

### 14.3 Foundation Dependencies

The following project foundation activities shall be completed before the initial product implementation:

- Git repository initialization.
- GitHub remote repository configuration.
- Initial .NET solution structure.
- Automated test project configuration.
- Initial CI build and test workflow.
- Formal SRS and UML preparation.
- Resolution of blocking requirements clarifications.
- Independent requirements review and baseline approval.

The foundation activities shall be tracked using separate Jira technical and documentation tasks.

## 15. Incremental Development Plan

### 15.1 INC-00 – Project Foundation

**Objective**

Establish reproducible development infrastructure and the formal requirements baseline.

**Planned Deliverables**

- Initialized Git repository.
- GitHub remote repository.
- .NET application solution.
- Unit and integration test projects.
- Initial GitHub Actions workflow.
- Initial successful build and test execution.
- Formal SRS document.
- Required UML models.
- Independent requirements review record.
- Approved initial requirements baseline.

**Completion Conditions**

The project can be built from source, automated tests can execute, CI is operational, and implementation requirements are sufficiently defined.

### 15.2 INC-01 – Authentication and Ticket Creation

| Attribute | Value |
|---|---|
| Related Stories | US-01–US-04 |
| Related Quality Tasks | QT-02, QT-05 |
| Preliminary Story Points | 16 |

**Deliverables**

- Local authentication.
- Initial server-side authorization.
- Ticket domain model.
- Mandatory ticket input validation.
- Persistent ticket creation.
- Initial ticket state and response deadline.
- Ticket list and detail functionality.
- Initial ticket history and transaction behavior.

**Acceptance Objective**

An authorized requester can create a valid support ticket and retrieve it within their permitted access scope.

### 15.3 INC-02 – Classification and Technician Assignment

| Attribute | Value |
|---|---|
| Related Stories | US-05–US-07 |
| Related Quality Tasks | QT-02, QT-03, QT-05 |
| Preliminary Story Points | 13 |

**Deliverables**

- Six technical support categories.
- Four priority levels.
- Coordinator classification operations.
- Technician eligibility validation.
- Initial technician assignment.
- Technician reassignment and recovery.
- Assignment history.
- Optimistic concurrency protection.

**Acceptance Objective**

An authorized coordinator can classify and assign tickets to eligible technicians while preserving assignment uniqueness and ticket integrity.

### 15.4 INC-03 – Ticket Lifecycle Management

| Attribute | Value |
|---|---|
| Related Stories | US-08–US-11 |
| Related Quality Tasks | QT-02, QT-03, QT-05 |
| Preliminary Story Points | 13 |

**Deliverables**

- Start-work operation.
- Initial response timestamp.
- Resolution note validation.
- Resolution operation.
- Requester confirmation and closure.
- Time-limited reopening.
- State transition enforcement.
- Lifecycle history.
- Concurrent lifecycle operation protection.

**Acceptance Objective**

A support ticket can progress through its complete authorized lifecycle, including eligible reopening.

### 15.5 INC-04 – SLA and Operational Dashboard

| Attribute | Value |
|---|---|
| Related Stories | US-12–US-14 |
| Related Quality Tasks | QT-02, QT-03, QT-05 |
| Preliminary Story Points | 11 |

**Deliverables**

- Uniform initial response policy.
- Overdue flag calculation.
- Historical response outcome classification.
- Ticket counts by status and priority.
- High and Critical ticket monitoring.
- Technician workload calculation.
- Read-only coordinator dashboard.

**Acceptance Objective**

Authorized coordinators can monitor the operational support workload and identify delayed initial responses without modifying ticket lifecycle states.

### 15.6 INC-05 – Requirements Evolution, Quality Verification, and Release

| Attribute | Value |
|---|---|
| Related Quality Tasks | QT-01–QT-06 |
| Related Change Candidates | CHG-CAND-01, CHG-CAND-02, if approved |
| Release Scope | Approved initial capabilities and approved subsequent changes |

**Deliverables**

- Documented requirements change decisions.
- Updated business rules and affected requirements.
- Implementation and regression verification for approved changes.
- Security regression results.
- Reliability and concurrency verification.
- Performance measurement results.
- Usability evaluation records.
- Core business logic coverage report.
- Reproducible Docker deployment.
- Acceptance test evidence.
- Final release candidate.

**Acceptance Objective**

The release candidate satisfies applicable approved functional and non-functional requirements and can be reproduced using the documented deployment procedure.

## 16. Planned Project Calendar

The following calendar preserves the original six-week project planning baseline.

| Week | Planned Date Range | Planned Focus |
|---|---|---|
| Week 1 | 2026-11-09 to 2026-11-15 | Proposal, Kanban setup, initial requirements engineering, and planned initial CI milestone |
| Week 2 | 2026-11-16 to 2026-11-22 | Project foundation, SRS, UML, requirements review, and initial development |
| Week 3 | 2026-11-23 to 2026-11-29 | Ticket creation, classification, assignment, and progress reporting |
| Week 4 | 2026-11-30 to 2026-12-06 | Ticket lifecycle and operational dashboard development |
| Week 5 | 2026-12-07 to 2026-12-13 | Requirements changes, integration verification, and quality improvement |
| Week 6 | 2026-12-14 to 2026-12-20 | Release verification, deployment, process evaluation, and final documentation |

The original schedule represents planned activities rather than actual completion records.

Actual work item timestamps, Git commits, CI executions, tests, and deliverables shall retain their real execution dates.

Any milestone not achieved within its original planned period shall be recorded as a schedule variance.

The remaining implementation schedule shall be reviewed after project foundation activities are completed.

Additional time before the course submission deadline may be used for verification, corrections, and final submission preparation.

## 17. Requirements-to-Backlog Traceability

### 17.1 User Requirement Mapping

| User Requirement | Related Backlog Items |
|---|---|
| UR-01 | US-01, US-02 |
| UR-02 | US-03 |
| UR-03 | US-02, US-04, US-12 |
| UR-04 | US-06, US-07 |
| UR-05 | US-05 |
| UR-06 | US-02, US-04, US-08, US-09 |
| UR-07 | US-07, US-10, US-11 |
| UR-08 | US-12, US-13, US-14 |

All eight user requirements are mapped to planned product development work items.

### 17.2 Functional System Requirement Mapping

| System Requirement | Related Backlog Items |
|---|---|
| SR-01 | US-01 |
| SR-02 | US-02, US-04 |
| SR-03 | US-03 |
| SR-04 | US-03 |
| SR-05 | US-04 |
| SR-06 | US-05 |
| SR-07 | US-05 |
| SR-08 | US-06 |
| SR-09 | US-07 |
| SR-10 | US-06, US-08–US-11 |
| SR-11 | US-08 |
| SR-12 | US-09 |
| SR-13 | US-10 |
| SR-14 | US-11 |
| SR-15 | US-03, US-12 |
| SR-16 | US-12, US-13 |
| SR-17 | US-04, US-08, US-12 |
| SR-18 | US-03–US-11 |
| SR-19 | US-03, US-05–US-11 |
| SR-20 | US-13 |
| SR-21 | US-14 |
| SR-22 | US-14 |
| SR-23 | US-02, US-03, US-05–US-11 |

All twenty-three functional system requirements are mapped to planned implementation work items.

### 17.3 Non-Functional Requirement Mapping

| Non-Functional Requirement | Primary Quality Task | Representative Product Stories |
|---|---|---|
| NFR-01 | QT-01 | US-03, US-04, US-13, US-14 |
| NFR-02 | QT-02 | US-01–US-11, US-13, US-14 |
| NFR-03 | QT-03 | US-03, US-05–US-12 |
| NFR-04 | QT-04 | US-03, US-04, US-06, US-09–US-11, US-13, US-14 |
| NFR-05 | QT-05 | US-03, US-05–US-09, US-11, US-12, US-14 |
| NFR-06 | QT-06 | Application-wide |

All six non-functional requirements have planned implementation and verification activities.

### 17.4 Business Rule Mapping

| Business Rule | Related Backlog Items |
|---|---|
| BR-01 | US-01, US-02, US-03 |
| BR-02 | US-03 |
| BR-03 | US-03 |
| BR-04 | US-02, US-05, US-06, US-07 |
| BR-05 | US-02, US-06, US-07, US-14 |
| BR-06 | US-03, US-06, US-07, US-14 |
| BR-07 | US-06, US-08–US-11, US-14 |
| BR-08 | US-02, US-09 |
| BR-09 | US-02, US-04, US-10, US-11 |
| BR-10 | US-12, US-13 |
| BR-11 | US-03–US-11 |
| BR-12 | US-02–US-11, US-13 |
| BR-13 | US-03 |
| BR-14 | US-03 |
| BR-15 | US-09 |
| BR-16 | US-07, US-11 |
| BR-17 | US-03, US-05–US-07, US-11, US-12 |
| BR-18 | US-08, US-11, US-12 |
| BR-19 | US-03, US-05 |
| BR-20 | US-03, US-05, US-13, US-14 |
| BR-21 | US-04, US-12, US-13 |
| BR-22 | US-03, US-05 |

All twenty-two formal business rules are mapped to planned implementation activities.

The original business rule verification mappings remain maintained in CIHD-DOC-004.

## 18. Acceptance Test Planning

| Acceptance Test | Scenario | Related Stories |
|---|---|---|
| AT-01 | Complete Ticket Submission Workflow | US-01–US-04 |
| AT-02 | Complete Technician Assignment and Resolution Workflow | US-05, US-06, US-08, US-09 |
| AT-03 | Requester Closure and Reopening Workflow | US-07, US-09–US-11 |
| AT-04 | Operational Dashboard Workflow | US-12–US-14 |
| AT-05 | Unauthorized Operation Rejection | US-02 and applicable protected operations |

The detailed acceptance test specifications are maintained in CIHD-DOC-005, Section 19.

Acceptance tests shall be executed when their required capabilities are available.

Actual results, failures, corrective actions, and final outcomes shall be recorded.

## 19. Test-Driven Development Planning

### 19.1 Representative TDD Cycles

The following activities are selected as initial candidates for documented Red–Green–Refactor cycles.

| TDD Cycle | Related Story | Business Logic | Related Rules |
|---|---|---|---|
| TDD-01 | US-03 | Ticket field validation and boundary conditions | BR-02, BR-13, BR-14, BR-22 |
| TDD-02 | US-06 | Technician eligibility and assignment | BR-04, BR-05, BR-06 |
| TDD-03 | US-08 | Controlled start-work state transition | BR-07, BR-18 |
| TDD-04 | US-09 | Resolution note validation | BR-08, BR-15 |
| TDD-05 | US-11 | Time-limited ticket reopening | BR-09, BR-16 |
| TDD-06 | US-12 | Response deadline and overdue calculation | BR-10, BR-17, BR-18, BR-21 |

These are planned TDD activities rather than completed TDD cycles.

Each documented cycle shall include:

- Related requirement and Jira work item.
- Initial failing test.
- Failure output demonstrating the Red stage.
- Minimal implementation satisfying the test.
- Successful test output demonstrating the Green stage.
- Appropriate refactoring and regression verification.
- Actual Git commit or other attributable development evidence.

### 19.2 Continuous Verification

Automated tests shall be executed throughout development.

Unit tests shall verify isolated business rules.

Integration tests shall verify application component interactions, authorization, persistence, and concurrency behavior.

Acceptance tests shall verify stakeholder-facing operational scenarios.

Test design shall use appropriate techniques, including:

- Equivalence Partitioning.
- Boundary Value Analysis.
- Decision Table Testing.
- State Transition Testing.
- Authorization Testing.
- Concurrency Testing.

Actual test execution and coverage results shall remain separate from planned verification specifications.

## 20. Kanban Backlog Management

### 20.1 Workflow

The established Jira Kanban workflow shall be used.

Backlog → Ready → In Progress → Review → Done

The authoritative workflow definition is maintained in CIHD-DOC-001.

### 20.2 Work-in-Progress Limits

| Column | Maximum Work Items |
|---|---:|
| Backlog | Unlimited |
| Ready | 3 |
| In Progress | 1 |
| Review | 1 |
| Done | Unlimited |

The WIP limit applies to active work items according to the established Kanban policies.

Blocked work items shall remain visible and count toward the applicable WIP limit.

Epics shall serve as grouping containers rather than additional counted implementation work items.

Parent work items and subtasks shall not be double-counted in throughput measurements.

### 20.3 Backlog Selection

Work items shall be selected according to:

- Requirement priority.
- Implementation dependencies.
- Stakeholder value.
- Technical risk.
- Availability of verification conditions.
- Remaining development capacity.
- Current WIP limits.

Only work items satisfying the applicable Definition of Ready shall enter the Ready column.

### 20.4 Definition of Ready

A development work item is ready when:

- Its objective and scope are sufficiently clear.
- Its requirement references are available.
- Acceptance criteria are defined.
- Important dependencies are identified.
- Blocking requirements ambiguities have been resolved.
- The work item has an appropriate estimate.
- Required test conditions are understood.
- Relevant technical prerequisites are available.
- The work item fits the current implementation plan.
- The Ready column has available WIP capacity.

### 20.5 Definition of Done

A development work item is done when:

- Required functionality is implemented.
- Applicable acceptance criteria are satisfied.
- Relevant unit tests pass.
- Relevant integration tests pass.
- Applicable TDD evidence is recorded.
- Relevant requirements and business rules remain traceable.
- Code changes are recorded in Git.
- Applicable review activities are completed and recorded.
- Required CI verification succeeds.
- Relevant documentation is updated.
- Required implementation and verification evidence is linked.
- No unresolved blocking defect prevents completion.

Documentation-only work items shall use the applicable documentation review criteria.

Nonapplicable implementation and automated verification criteria shall be explicitly identified.

The project-specific policies defined in CIHD-DOC-001 remain authoritative.

### 20.6 Blocked Work Items

When an active item becomes blocked, the following information shall be recorded:

- Blocking reason.
- Actual date or time when the blocker was identified.
- Required resolution action.
- Responsible party or operational role.
- Current status.
- Resolution date when available.

Blocked work items shall not be silently removed from WIP calculations.

### 20.7 Defect Management

Observed implementation defects shall be recorded as Bug work items.

Each defect record shall contain:

- Defect description.
- Related requirement or business rule.
- Steps to reproduce.
- Expected behavior.
- Actual behavior.
- Severity or priority.
- Relevant evidence.
- Corrective action.
- Regression verification.

Defects discovered after a completed work item shall be tracked using a new linked Bug rather than altering the original completion history.

## 21. Backlog Refinement

### 21.1 Refinement Activities

Backlog refinement shall occur when:

- A development increment is being prepared.
- New stakeholder feedback becomes available.
- Requirements changes are proposed.
- Technical risks or dependencies are identified.
- Defects expose missing acceptance conditions.
- Estimates require adjustment.
- A work item approaches the Ready state.

Refinement may include:

- Clarifying requirements.
- Splitting large work items.
- Updating acceptance criteria.
- Reviewing dependencies.
- Revising estimates.
- Reordering backlog items.
- Recording deferred functionality.
- Updating traceability references.

### 21.2 Story Quality Evaluation

User stories shall be evaluated using the INVEST characteristics.

| Characteristic | Interpretation |
|---|---|
| Independent | Dependencies are minimized where practical |
| Negotiable | Implementation details may be refined before development |
| Valuable | The story provides identifiable stakeholder value |
| Estimable | Sufficient information exists for relative effort estimation |
| Small | The story can be completed within a manageable work interval |
| Testable | Observable acceptance criteria can be verified |

Stories with substantial uncertainty or excessive complexity shall be refined before development.

### 21.3 Refinement Record

| Attribute | Description |
|---|---|
| Refinement ID | Unique refinement record identifier |
| Date | Actual refinement date |
| Work Item | Affected story or task |
| Previous Definition | Previous scope, estimate, or acceptance criteria |
| Revised Definition | Updated work item information |
| Rationale | Reason for refinement |
| Requirement Impact | Affected requirement or business rule identifiers |
| Decision | Accepted, deferred, rejected, or further clarification required |

Significant refinements shall remain traceable to the relevant Jira work items.

## 22. Requirements Change Management

### 22.1 Change Process

After formal baseline approval, changes to approved requirements shall follow a controlled process.

1. Identify and document the proposed change.
2. Record the actual source and rationale.
3. Identify affected stakeholder needs.
4. Identify affected requirements and business rules.
5. Analyze architecture and implementation impact.
6. Analyze acceptance criteria and verification impact.
7. Evaluate schedule, effort, and scope implications.
8. Record the approval, rejection, or deferral decision.
9. Update the relevant requirements documents.
10. Create or update the associated Jira work item.
11. Implement the approved change.
12. Execute affected regression tests.
13. Record the resulting implementation and verification evidence.

### 22.2 Requirements Change Record Template

| Attribute | Value |
|---|---|
| Change Request ID | Assigned when the request is recorded |
| Request Date | Actual request date |
| Request Source | Actual source of the proposed change |
| Related Candidate | Existing candidate identifier, where applicable |
| Previous Requirement | Existing approved requirement statement |
| Proposed Requirement | Revised requirement statement |
| Rationale | Reason for the proposed modification |
| Affected Requirements | Applicable UR, SR, and NFR identifiers |
| Affected Business Rules | Applicable BR identifiers |
| Implementation Impact | Affected components and behavior |
| Verification Impact | Affected tests and acceptance criteria |
| Estimated Effort | Relative change effort |
| Decision | Accepted, rejected, or deferred |
| Decision Date | Actual decision date |
| Related Jira Item | Actual work item key |
| Implementation Evidence | Actual commit or review references |
| Verification Result | Actual regression verification outcome |

### 22.3 Baseline and Version Management

Changes occurring before formal baseline approval shall be treated as requirements refinements.

Changes occurring after formal baseline approval shall be recorded through the requirements change process.

Previously implemented requirements shall retain traceability to their historical versions.

The initial planned response policy shall be preserved in the baseline and corresponding tests before an approved priority-based policy replaces it.

No change candidate shall be represented as implemented or verified before the corresponding work is performed.

## 23. Project Process and Evidence Backlog

The following project activities support the product backlog but are not counted as additional product user stories.

| Activity | Related Organizational Requirement | Expected Evidence |
|---|---|---|
| Git and GitHub Initialization | ODR-03 | Repository configuration and initial commit |
| Continuous Integration Setup | ODR-04 | Workflow configuration and actual run results |
| Formal SRS Preparation | ODR-06 | Requirements specification and traceability |
| UML Modeling | Requirements engineering deliverables | Required UML diagrams and editable model sources |
| Independent Requirements Review | Requirements validation | Actual reviewer findings and resulting decisions |
| TDD Documentation | ODR-02 | Red–Green–Refactor evidence |
| Code Review | ODR-08 | Review records and corresponding changes |
| Requirements Change Management | ODR-07 | Change requests and regression verification |
| Mid-Project Progress Report | Project management | Actual progress, issues, and planned actions |
| Kanban Metrics Collection | ODR-01 | Actual WIP, throughput, cycle time, and work item age |
| Defect Analysis | Verification and improvement | Observed defects, root causes, and regression tests |
| Process Improvement | Project management | Identified improvements and actual evaluation |
| Deployment Documentation | ODR-05 | Docker deployment instructions and execution evidence |
| Final Report and Demonstration | Final delivery | Release, report, demonstration, and evidence index |

These activities shall receive actual Jira work item keys when created.

Progress records shall represent completed activities rather than planned accomplishments.

## 24. Jira Work Item Mapping

### 24.1 Existing Requirements Engineering Work Items

| Jira Key | Work Item |
|---|---|
| CIHD-1 | Define Kanban Workflow Policies and Metrics |
| CIHD-2 | Stakeholder Identification and Analysis |
| CIHD-3 | Requirements Elicitation |
| CIHD-4 | Define Business Rules |
| CIHD-5 | Define Initial User and System Requirements |
| CIHD-6 | Define Non-Functional Requirements |
| CIHD-7 | Requirements Prioritization and Initial Backlog |

### 24.2 Planned Epic Mapping

| Epic ID | Epic Title | Jira Key |
|---|---|---|
| EP-01 | Authentication and Authorization | CIHD-17 |
| EP-02 | Ticket Creation and Tracking | CIHD-18 |
| EP-03 | Classification and Technician Assignment | CIHD-19 |
| EP-04 | Ticket Lifecycle Management | CIHD-20 |
| EP-05 | SLA and Operational Dashboard | CIHD-21 |
| EP-06 | Quality Assurance and Deployment | CIHD-22 |

### 24.3 Planned Development Item Mapping

| Backlog ID | Jira Key | Initial Status |
|---|---|---|
| US-01 | CIHD-23 | Backlog |
| US-02 | CIHD-24 | Backlog |
| US-03 | CIHD-25 | Backlog |
| US-04 | CIHD-26 | Backlog |
| US-05 | CIHD-27 | Backlog |
| US-06 | CIHD-28 | Backlog |
| US-07 | CIHD-29 | Backlog |
| US-08 | CIHD-30 | Backlog |
| US-09 | CIHD-31 | Backlog |
| US-10 | CIHD-32 | Backlog |
| US-11 | CIHD-33 | Backlog |
| US-12 | CIHD-34 | Backlog |
| US-13 | CIHD-35 | Backlog |
| US-14 | CIHD-36 | Backlog |
| QT-01 | CIHD-37 | Backlog |
| QT-02 | CIHD-38 | Backlog |
| QT-03 | CIHD-39 | Backlog |
| QT-04 | CIHD-40 | Backlog |
| QT-05 | CIHD-41 | Backlog |
| QT-06 | CIHD-42 | Backlog |

The initial product backlog is established in this document.

The corresponding Jira items have been created. Initial Status records the status at creation, not the current operational status. Detailed planned dates are recorded in Jira without replacing the original weekly planning baseline.

Once created, Jira shall serve as the operational source for work item statuses, priorities, assignments, workflow history, and implementation progress.

### 24.4 Jira Work Item Configuration

Each product work item should include:

- Title.
- Work item type.
- Related epic.
- Description.
- Backlog identifier.
- MoSCoW priority.
- Acceptance criteria.
- Requirement references.
- Business rule references.
- Dependencies.
- Preliminary effort estimate.
- Relevant labels.
- Responsible project account.

Recommended labels include:

- authentication
- authorization
- ticket-management
- validation
- assignment
- lifecycle
- sla
- dashboard
- tdd
- testing
- security
- reliability
- performance
- usability
- deployment

Jira issue links shall be used to represent relevant dependencies and traceability relationships.

### 24.5 Incremental Authorization Work Item

| Backlog ID | Jira Key | Parent | Scope |
|---|---|---|---|
| US-02A | CIHD-43 | CIHD-24 / US-02 | Initial server-side authorization foundation |

The decomposition follows Section 14.2. The original
US-02 acceptance criteria, five-point estimate, requirements,
and planned dates remain unchanged.

The subtask has independent acceptance criteria and does
not add effort points to the original estimate.

US-02 remains an aggregate cross-cutting story until its
original acceptance criteria are verified against actual
implemented operations. The relevant downstream work items
shall enforce and test resource-specific authorization,
identifier manipulation, non-mutation, and confidentiality.

Parent and child work items shall not be counted twice in
delivery metrics.

## 25. Backlog Risks and Mitigation

| Risk ID | Risk | Likelihood | Impact | Mitigation |
|---|---|---|---|---|
| BKR-01 | Requirements expansion exceeds available development capacity | Medium | High | Maintain explicit MVP boundaries and deferred requirement register |
| BKR-02 | Original schedule milestones are missed | High | High | Record schedule variance and revise remaining delivery forecasts |
| BKR-03 | Authorization is implemented inconsistently across stories | Medium | High | Implement cross-cutting access checks and authorization integration tests |
| BKR-04 | State transition complexity introduces defects | Medium | High | Use state transition models and TDD |
| BKR-05 | SQLite concurrency causes unexpected update failures | Medium | High | Use optimistic concurrency and controlled integration tests |
| BKR-06 | Quality verification is postponed until release | Medium | High | Perform iterative testing alongside product development |
| BKR-07 | Large work items exceed manageable Kanban flow | Medium | Medium | Refine estimates and split complex work items |
| BKR-08 | Usability participants are unavailable | Medium | Medium | Arrange participants before final acceptance |
| BKR-09 | Requirements changes invalidate existing behavior | Medium | High | Maintain traceability and regression tests |
| BKR-10 | Documentation and implementation become inconsistent | Medium | High | Update requirements and evidence references within the Definition of Done |

These entries represent initial planning risk assessments.

Actual risk occurrences and resulting corrective actions shall be documented separately.

## 26. Backlog Review and Validation

### 26.1 Review Criteria

The initial backlog shall be evaluated according to:

- Completeness.
- Requirements coverage.
- Stakeholder value.
- Priority consistency.
- Dependency consistency.
- Implementation feasibility.
- Acceptance criteria quality.
- Verification readiness.
- Kanban workflow compatibility.
- Scope consistency.

### 26.2 Documentation Review Checklist

| Review Item | Status |
|---|---|
| MoSCoW prioritization documented | Prepared |
| All eight user requirements prioritized | Prepared |
| All twenty-three system requirements mapped | Prepared |
| All six non-functional requirements mapped | Prepared |
| All twenty-two business rules mapped | Prepared |
| Product epics defined | Prepared |
| User stories and acceptance criteria defined | Prepared |
| Quality and technical tasks defined | Prepared |
| Preliminary effort estimates documented | Prepared |
| Development dependencies documented | Prepared |
| Incremental delivery plan defined | Prepared |
| Deferred requirements preserved | Prepared |
| Future change candidates preserved | Prepared |
| Backlog refinement procedure defined | Prepared |
| Requirements change procedure defined | Prepared |
| Kanban policies and WIP limits preserved | Prepared |
| Jira mapping structure prepared | Prepared |
| Documentation self-review | Completed – Passed |

### 26.3 Document Approval Record

| Attribute | Value |
|---|---|
| Review Type | Documentation Self-Review |
| Reviewer | Kadir Altıntaş |
| Review Date | 2026-11-27 |
| Review Status | Completed |
| Review Result | Passed (14/14) |
| Approved Document Version | 1.0 |
| Initial Product Backlog Status | Defined and reviewed |
| Jira Product Backlog Population | Pending |
| Formal SRS Baseline Approval | Pending subsequent independent review |

## 27. Initial Product Backlog Summary

| Artifact | Quantity |
|---|---:|
| Prioritized User Requirements | 8 |
| Mapped Functional System Requirements | 23 |
| Mapped Non-Functional Requirements | 6 |
| Mapped Business Rules | 22 |
| Product Epics | 6 |
| Product User Stories | 14 |
| Quality and Technical Tasks | 6 |
| Initial Product Backlog Items | 20 |
| Preliminary Product Story Points | 53 |
| Additional Quality Effort Points | 24 |
| Total Preliminary Relative Effort Points | 77 |
| Development Increments Including Foundation | 6 |
| Deferred Requirements | 20 |
| Future Requirements Change Candidates | 2 |
| Acceptance Test Candidates | 5 |
| Planned Representative TDD Cycles | 6 |
| Identified Backlog Risks | 10 |

All backlog estimates represent preliminary relative planning values.

All planned implementation and verification activities remain subject to actual execution and evidence collection.

## 28. Conclusion

This document establishes the initial prioritized product backlog for Campus IT Help Desk.

Eight user requirements, twenty-three functional system requirements, six non-functional requirements, and twenty-two business rules have been mapped to planned development and verification activities.

The backlog contains six product epics, fourteen user stories, and six quality and technical tasks.

Each user story includes stakeholder-oriented functionality, requirement references, business rule references, dependencies, preliminary effort estimates, and observable acceptance criteria.

The MoSCoW prioritization strategy preserves essential MVP functionality while recording deferred requirements and future change candidates.

The incremental development plan establishes a preferred implementation order covering project foundation, authentication, ticket creation, classification, assignment, lifecycle management, operational monitoring, requirements evolution, quality verification, and release.

Kanban workflow policies, WIP limits, backlog refinement procedures, and requirements change management remain consistent with the established project process.

The resulting backlog provides the foundation for Jira development work item creation, GitHub and CI setup, formal system specification, and test-driven implementation.

## 29. Revision History and Assistance Record

### 29.1 Revision History

| Version | Description |
|---|---|
| 1.0 | Initial requirements prioritization, product epics, user stories, technical tasks, effort estimates, development increments, traceability matrices, and backlog management procedures |

### 29.2 Assistance Record

AI assistance was used to organize the product backlog, derive user stories from formal requirements, prepare acceptance criteria, propose relative effort estimates, identify development dependencies, and establish traceability matrices.

The proposed effort estimates and development ordering represent initial planning decisions.

The project author is responsible for reviewing and adopting these decisions, creating actual Jira work items, performing implementation activities, and recording actual development and verification evidence.

## 30. References

- Software Engineering Semester Project Guidelines – Requirements Engineering.
- Software Engineering Semester Project Guidelines – Project Management and Development Process.
- Software Engineering Semester Project Guidelines – Topic 4: IT Help Desk and Service Request Workflow.
- Software Engineering Semester Project Guidelines – Responsible Use of Assistance.
- Campus IT Help Desk – Project Proposal.
- CIHD-DOC-001 – Kanban Workflow Policies and Metrics.
- CIHD-DOC-002 – Stakeholder Identification and Analysis.
- CIHD-DOC-003 – Requirements Elicitation, Version 1.0.
- CIHD-DOC-004 – Business Rules Specification, Version 1.0.
- CIHD-DOC-005 – Initial User and System Requirements Specification, Version 1.0.
- CIHD-DOC-006 – Non-Functional Requirements Specification, Version 1.0.
