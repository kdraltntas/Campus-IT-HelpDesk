# Campus IT Help Desk
## Software Requirements Specification (SRS)

## Controlled change overlay — CR-02

**Effective approved requirements:** CIHD-RB-01 + CR-01 + [CR-02 — Automatic Closure of Unconfirmed Resolved Tickets](requirements-change-log.md#cr-02--automatic-closure-of-unconfirmed-resolved-tickets) ([CIHD-49](https://kadiraltintas.atlassian.net/browse/CIHD-49)). This later delta takes precedence over incompatible initial-baseline and CR-01 statements excluding automatic closure. Earlier versions, approvals, planned dates and evidence remain historical; all unaffected rules (including the CR-01 SLA policy) remain effective. Implementation and verification status are tracked separately in the change log.

**Post-baseline SRS revision: CIHD-DOC-013 v1.1 + CR-01 + CR-02.** Apply this normative change and DOC-004/005/007 overlays to incompatible baseline statements, including SR-10/13/18, BR-07/09/11, RAS-07, authorization, lifecycle, audit, verification and deferred-scope descriptions.

| Effective requirement | Change and verification |
|---|---|
| SR-10/13/14; BR-07/09/16 | Manual TR-05 and TR-06 unchanged; TR-07 (internal automatic closure) permits Resolved to Closed strictly beyond latest resolution +72h elapsed UTC. Other states/missing/future timestamps excluded. At equality reopening remains eligible subject to existing guards. Subsequent resolution resets the period. AC-CR-02-01–05/08/09. |
| SR-18/19; BR-11/12 | Actual UTC closure timestamp, one version renewal, one AutoCloseTicket history entry with null ActorId (System) and Resolved/Closed values. Preserve all unrelated data and prior history. Versioned migration preserves existing records and FK, enforces actor/operation constraint; transactional revalidation, rollback and idempotence. AC-CR-02-06/07/10–12/16. |
| SR-02/05/20/23 | Trusted scoped service/store, hosted worker with injected clock; no user-facing automatic-close route or role. First sweep after initialization, default enabled, 60-second timer, subsequent-sweep retry and restart catch-up. Authorized details and persisted dashboard state; reads never trigger mutation. AC-CR-02-13–15. |

AC-SR-13-06 is explicitly replaced by the strict-expiry internal closure criterion; AC-SR-18-02 includes System attribution. Existing manual closure/reopening AC remain required. AT-01–05, controlled-clock domain cases, SQLite migration/atomicity/concurrency and hosted worker/HTTP tests verify the change. The scheduler is not a hard real-time deadline; no execution while stopped is promised. CR-01 SLA and NFR thresholds are unchanged. Rollback to the old schema requires a verified pre-upgrade backup, since the old model cannot represent system audit rows. See current UML-01/02/05 and unchanged UML-03/04. No independent verification or deployment claim is implied.

---

## Controlled change overlay — CR-01

**Effective approved requirements:** initial baseline CIHD-RB-01 plus [CR-01 — Priority-Based SLA and Escalation Policy](requirements-change-log.md#cr-01--priority-based-sla-and-escalation-policy) (CIHD-48). The original document version, planned dates, initial approval, and baseline content below are retained as historical records. Where the following delta conflicts with the original baseline, the approved CR-01 specification takes precedence; all unaffected requirements remain applicable. Implementation, regression and integration status are tracked separately in the change log.

**Post-baseline SRS revision: CIHD-DOC-013 v1.1 + CR-01.** The normative change specification in the change log governs all conflicting initial-baseline statements in this SRS (authorization, functional requirements, priority values, deadlines, business rules, workflow models and test expectations). The original v1.1 sections remain traceable to CIHD-RB-01.

| Effective requirement | Change and verification |
|---|---|
| SR-02/07; BR-04; UC11/UC15 | Coordinator classification remains bidirectional in Open, Assigned, In Progress. UC15 adds only active assigned Technician upward escalation in Assigned/In Progress. No technician category/assignment authority. AC-CR-01-05–07. |
| SR-04/15; BR-17 | Low 24h, Medium 12h (default), High 4h, Critical 30min. Original creation + duration, UTC elapsed time. Actual authorized pre-response reprioritization recalculates; after response freeze stored deadline and historical outcome. Category-only/no-op and lifecycle changes preserve deadline. Legacy deadlines preserved until eligible reprioritization. AC-CR-01-01–04/09/13. |
| SR-11/16/17; BR-10/18 | Strictly after applicable deadline is Overdue if unanswered; response at/before deadline On Time, after Late. First response recorded once. AC-CR-01-08. |
| SR-18/19/23; BR-11/12 | Audit actual priority and changed deadline atomically with actor, timestamp and renewed version. Live role/activity/assignment and original state/version validated; rejection and write failure leave data/history unchanged. AC-CR-01-10/11. |
| SR-20/21; BR-20/21 | Authorized details and dashboard use applicable stored deadline and derived outcomes. AC-CR-01-12. |

Apply the revised AC-SR-07-03/05, AC-SR-15-01–03, AC-US-03-10 and AC-US-12-01/09 and TV-19/36/46/52 from the controlled deltas in DOC-004/005/007. AT-04 preserves dashboard ordering, counts, exact-boundary and read-only assertions with priority-specific fixture durations. AT-01–05 remain required regressions. See [UML system models](uml-system-models.md) for updated UML-01/02/05 and unchanged assignment/reopening sequence models. No new state, schema, dependency, NFR threshold, deployment claim or CR-02 behavior is introduced.

---

| Document Information | Value |
|---|---|
| Document ID | CIHD-DOC-013 |
| Related Work Item | CIHD-13 |
| UML Integration Work Item | CIHD-14 |
| Version | 1.1 |
| Planned Start Date | 2026-11-23 |
| Planned Completion Date | 2026-11-24 |
| Methodology | Kanban |
| Product | Campus IT Help Desk |
| Document Type | Software Requirements Specification |
| Status | Draft |

## 1. Introduction

### 1.1 Purpose

This Software Requirements Specification (SRS) defines the functional requirements, non-functional requirements, business rules, operational constraints, interfaces, and verification expectations of the Campus IT Help Desk application.

The purpose of this document is to establish a consistent, traceable, verifiable, and maintainable requirements specification that supports system modeling, software design, implementation, testing, deployment, and requirements change management.

The SRS consolidates the existing requirements engineering artifacts without introducing unauthorized modifications to established requirements or business rules.

The specification provides a common reference for:

- Stakeholder requirements validation.
- Product scope management.
- UML system modeling.
- Software architecture and detailed design.
- Product backlog refinement.
- Test-Driven Development.
- Automated verification.
- Acceptance testing.
- Requirements traceability.
- Requirements change management.

### 1.2 Intended Audience

| Audience | Intended Use |
|---|---|
| Client Representative | Review operational requirements and expected system behavior |
| Project Coordinator | Manage requirements, priorities, scope, and traceability |
| Software Developer | Design and implement the specified application behavior |
| QA and DevOps Engineer | Define verification activities and evaluate quality requirements |
| Independent Reviewer | Evaluate requirements quality, consistency, and completeness |
| Course Instructor | Assess requirements engineering and project evidence |

### 1.3 Document Conventions

The following terminology is used throughout this specification:

- Shall indicates a mandatory requirement.
- Should indicates a recommended behavior or practice.
- May indicates an optional or permitted behavior.

Established requirement identifiers shall remain stable throughout the project.

Requirement statements, acceptance criteria, verification conditions, and business rules shall not be modified without an explicitly documented decision and appropriate requirements change management.

### 1.4 Document Organization

The specification follows an educational SRS structure adapted to the Software Engineering Semester Project Guidelines.

It includes stakeholder descriptions, system scope, terminology, functional requirements, non-functional requirements, external interfaces, operational models, verification expectations, assumptions, constraints, and requirements management information.

ISO/IEC/IEEE 29148:2018 is used as a requirements engineering reference rather than a claim of formal standards compliance or certification.

### 1.5 Document Status

This document represents the initial integrated SRS draft.

The existing requirements engineering documents provide the authoritative source definitions for individual requirements and business rules.

Formal requirements baseline approval remains subject to requirements validation, completion of the required UML models, and independent review.

Document preparation does not establish product implementation, verification, or client acceptance.

### 1.6 Reference Baseline

The initial SRS is derived from the version-controlled project documentation available at the following repository revision:

| Attribute | Value |
|---|---|
| Repository | Campus-IT-HelpDesk |
| Source Branch | main |
| Source Revision | 08e77bceef85677e27884875eb2db0f24b300f94 |

| Document ID | Reference Document | Version |
|---|---|---|
| CIHD-DOC-001 | [Kanban Workflow Policies and Metrics](kanban-policies.md) | 1.0 |
| CIHD-DOC-002 | [Stakeholder Identification and Analysis](stakeholder-analysis.md) | 1.0 |
| CIHD-DOC-003 | [Requirements Elicitation](requirements-elicitation.md) | 1.0 |
| CIHD-DOC-004 | [Business Rules Specification](business-rules.md) | 1.0 |
| CIHD-DOC-005 | [User and System Requirements](user-system-requirements.md) | 1.0 |
| CIHD-DOC-006 | [Non-Functional Requirements](non-functional-requirements.md) | 1.0 |
| CIHD-DOC-007 | [Requirements Prioritization and Initial Product Backlog](requirements-prioritization-and-backlog.md) | 1.0 |
| CIHD-DOC-009 | [Solution Architecture](solution-architecture.md) | 1.0 |
| CIHD-DOC-012 | [Branching and Pull Request Policies](branching-and-pull-request-policies.md) | 1.0 |

The original Software Engineering Semester Project Guidelines remain authoritative for academic deliverables and assessment requirements.

Any inconsistency between this specification and an existing approved source document shall be identified, evaluated, and resolved explicitly before the affected requirement is approved or implemented.

## 2. System Scope and Product Overview

### 2.1 Product Identification

| Attribute | Value |
|---|---|
| Product Name | Campus IT Help Desk |
| Project Topic | Topic 4 - IT Help Desk and Service Request Workflow |
| Product Type | Web-based technical support request management application |
| Business Domain | University IT Support and Service Request Management |
| Intended Client | University IT Department |
| Client Type | Simulated organizational client |
| Development Methodology | Kanban |

### 2.2 Problem Definition

The project addresses the need for centralized, controlled, and traceable management of technical support requests within a university environment.

Without a structured support request management process, operational risks may include:

- Incomplete support request information.
- Unclear responsibility for technical issues.
- Inconsistent ticket classification and prioritization.
- Limited visibility of ticket progress.
- Uncontrolled ticket status changes.
- Insufficient resolution documentation.
- Difficulty monitoring response deadlines.
- Limited operational traceability.

The proposed application addresses these risks through a centralized ticket management workflow.

### 2.3 Product Objectives

The application aims to:

- Simplify technical support request submission.
- Provide authorized access to ticket information.
- Support consistent ticket classification and prioritization.
- Establish clear technician assignment responsibility.
- Enforce controlled ticket lifecycle transitions.
- Preserve resolution and operational history.
- Support requester confirmation and eligible reopening.
- Provide operational visibility through deadline monitoring and dashboard information.

These objectives are supported by the functional requirements and measurable quality requirements defined in subsequent sections.

### 2.4 Minimum Viable Product

The initial Minimum Viable Product consists of five connected operational capabilities.

| Capability ID | Capability | Description |
|---|---|---|
| CAP-01 | Ticket Creation and Tracking | Authenticated ticket submission and access to personal ticket information |
| CAP-02 | Classification and Prioritization | Controlled categorization, impact assessment, and priority management |
| CAP-03 | Technician Assignment | Assignment and reassignment of eligible technicians |
| CAP-04 | Ticket Lifecycle Management | Controlled status transitions, resolution, closure, and reopening |
| CAP-05 | Service Dashboard and Deadline Monitoring | Operational statistics, technician workloads, and response deadline evaluation |

Authentication, authorization, input validation, audit history, concurrency protection, and data integrity support all relevant capabilities.

### 2.5 System Boundary

The application boundary includes:

- Local user authentication.
- Role-based and ticket relationship-based authorization.
- Ticket submission and retrieval.
- Ticket classification and prioritization.
- Technician assignment and reassignment.
- Ticket lifecycle management.
- Resolution documentation.
- Ticket closure and reopening.
- Initial response deadline calculation.
- Overdue and initial response outcome evaluation.
- Operational dashboard information.
- Ticket audit history.
- Persistent application data management.

External institutional systems are not required for the initial MVP.

The application shall operate using synthetic data and local application accounts.

### 2.6 Scope Exclusions

The initial product scope excludes:

- Institutional LDAP and Single Sign-On integration.
- Automatic machine diagnosis.
- External email and SMS notification delivery.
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
- Business-hour calendar calculations.
- Priority-dependent response deadlines and escalation policies.

The complete deferred capability register remains maintained in CIHD-DOC-003 and CIHD-DOC-007.

Deferred capabilities shall not be interpreted as approved implementation requirements for the initial product baseline.

## 3. Stakeholders and Operational Actors

### 3.1 Client Identification

| Attribute | Description |
|---|---|
| Client | University IT Department |
| Client Type | Simulated organizational client |
| Primary Client Representative | Help Desk Coordinator |
| Business Domain | IT Support and Service Request Management |
| Primary Objective | Efficient, traceable, and reliable management of technical support requests |

The Help Desk Coordinator represents operational client needs concerning ticket classification, prioritization, assignment, and workflow management.

The IT Department Manager represents higher-level organizational objectives and service performance expectations.

### 3.2 Stakeholder Register

| Stakeholder ID | Stakeholder | Classification | Primary Objective |
|---|---|---|---|
| STK-01 | Requester (Student or Staff) | Direct | Submit and monitor technical support requests securely |
| STK-02 | IT Technician | Direct | Investigate and resolve assigned technical issues |
| STK-03 | Help Desk Coordinator | Direct | Manage ticket priorities, assignments, workloads, and deadlines |
| STK-04 | IT Department Manager | Indirect | Evaluate service performance and operational policies |

### 3.3 Operational Actors

| Actor ID | Actor | Related Stakeholder | Responsibility |
|---|---|---|---|
| ACT-01 | Requester | STK-01 | Submit, track, close, and reopen personal tickets |
| ACT-02 | IT Technician | STK-02 | Investigate and resolve assigned tickets |
| ACT-03 | Help Desk Coordinator | STK-03 | Classify, prioritize, assign, reassign, and monitor tickets |

The IT Department Manager remains an indirect stakeholder.

A separate application role or management interface is not required for STK-04 within the initial MVP.

### 3.4 Stakeholder Needs

| Need ID | Stakeholder | Identified Need |
|---|---|---|
| SN-01 | Requester | Simple technical support ticket submission |
| SN-02 | Requester | Access to personal ticket status and history |
| SN-03 | Requester | Secure access to personal support information |
| SN-04 | IT Technician | Access to assigned support tickets |
| SN-05 | IT Technician | Controlled ticket status updates |
| SN-06 | IT Technician | Resolution documentation |
| SN-07 | Help Desk Coordinator | Ticket classification and prioritization |
| SN-08 | Help Desk Coordinator | Assignment of tickets to active technicians |
| SN-09 | Help Desk Coordinator | Monitoring of operational workload and deadlines |
| SN-10 | IT Department Manager | Reliable service performance information |
| SN-11 | IT Department Manager | Consistent response and service-level policies |
| SN-12 | All Stakeholders | Reliable, secure, and traceable system behavior |

Stakeholder need identifiers are retained from CIHD-DOC-002.

### 3.5 Stakeholder Decision Authority

| Decision Area | Responsible Stakeholder |
|---|---|
| Ticket submission | Requester |
| Ticket category management | Help Desk Coordinator |
| Ticket priority management | Help Desk Coordinator |
| Technician assignment | Help Desk Coordinator |
| Technical investigation | IT Technician |
| Resolution documentation | IT Technician |
| Resolution confirmation | Requester |
| Service-level policy definition | IT Department Manager |
| Operational requirements validation | Help Desk Coordinator |

Operational permissions remain subject to the applicable authorization requirements, ticket relationships, lifecycle states, and business rules.

### 3.6 Stakeholder Conflicts

| Conflict ID | Conflict | Adopted Requirements Direction |
|---|---|---|
| CF-01 | Response Speed vs. Technician Capacity | Provide deadline and workload visibility while retaining controlled technician assignments |
| CF-02 | Information Visibility vs. Privacy | Restrict ticket information according to user roles and ticket relationships |
| CF-03 | Resolution Speed vs. Resolution Quality | Require valid resolution documentation before resolving a ticket |
| CF-04 | Administrative Flexibility vs. Workflow Consistency | Enforce explicit transition, authorization, and assignment rules |

Detailed conflict analysis and decision rationale remain maintained in CIHD-DOC-002 and CIHD-DOC-003.

### 3.7 Stakeholder Communication

| Stakeholder | Communication Method | Planned Frequency |
|---|---|---|
| Requester | Interview and prototype feedback | During requirements elicitation and acceptance evaluation |
| IT Technician | Interview and scenario evaluation | During requirements analysis and workflow development |
| Help Desk Coordinator | Requirements review and product demonstration | Weekly, when available |
| IT Department Manager | Progress summary and policy review | Major project checkpoints |

This table defines planned communication activities rather than completed interaction records.

Actual interactions, findings, decisions, and resulting requirements shall be supported by corresponding evidence.

## 4. Glossary and Domain Terminology

### 4.1 Domain Terminology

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

Domain terminology is retained from CIHD-DOC-004.

### 4.2 Project Abbreviations

| Abbreviation | Meaning |
|---|---|
| SRS | Software Requirements Specification |
| MVP | Minimum Viable Product |
| UML | Unified Modeling Language |
| SLA | Service Level Agreement |
| UR | User Requirement |
| SR | System Requirement |
| NFR | Non-Functional Requirement |
| BR | Business Rule |
| AC | Acceptance Criterion |
| FRC | Functional Requirement Candidate |
| NFRC | Non-Functional Requirement Candidate |
| FS | Form-Based Specification |
| DT | Decision Table |
| TV | Preliminary Verification Candidate |
| AT | Acceptance Test |
| NVT | Non-Functional Verification Test |
| ODR | Organizational Development Requirement |
| RTM | Requirements Traceability Matrix |
| ADR | Architectural Decision Record |
| TDD | Test-Driven Development |
| CI | Continuous Integration |
| CD | Continuous Delivery or Continuous Deployment |
| WIP | Work in Progress |
| DoR | Definition of Ready |
| DoD | Definition of Done |
| RBAC | Role-Based Access Control |
| UTC | Coordinated Universal Time |
| ORM | Object-Relational Mapping |
| EF Core | Entity Framework Core |
| HTTPS | Hypertext Transfer Protocol Secure |
| SSO | Single Sign-On |
| LDAP | Lightweight Directory Access Protocol |

## 5. Overall System Description

### 5.1 Product Perspective

Campus IT Help Desk is designed as a standalone web-based application for centralized technical support request management.

Users interact with the application through a web browser.

The application coordinates authenticated access, operational ticket workflows, business rule enforcement, persistent data management, and operational monitoring within a single deployable system.

External institutional identity services, messaging providers, and equipment inventory systems are excluded from the initial MVP.

### 5.2 Operational Workflow

The normal operational workflow consists of the following activities:

1. A requester authenticates using a local application account.
2. The requester submits a technical support ticket containing valid mandatory information.
3. The system initializes the ticket and calculates its initial response deadline.
4. The coordinator evaluates the ticket and performs classification and prioritization when required.
5. The coordinator assigns an eligible active technician.
6. The assigned technician starts technical work.
7. The assigned technician investigates the issue and records a valid resolution.
8. The ticket owner confirms the resolution and closes the ticket.

An eligible Resolved ticket may alternatively be reopened by its owner when the same issue persists and the applicable reopening conditions are satisfied.

Reassignment, unauthorized operations, invalid transitions, deadline boundaries, concurrency conflicts, and other exceptions are governed by the corresponding business rules and system requirements.

### 5.3 User Characteristics

| User Role | Expected Usage Characteristics |
|---|---|
| Requester | Occasional ticket submission and monitoring through straightforward application forms |
| IT Technician | Regular review, investigation, and resolution of assigned technical support tickets |
| Help Desk Coordinator | Frequent ticket classification, assignment, prioritization, and operational monitoring |

The application is intended to support users with different levels of technical experience.

Usability expectations shall be evaluated using the measurable conditions defined in NFR-04.

### 5.4 Operating Environment

| Component | Selected Technology |
|---|---|
| Development Host | Windows 11 |
| Development Environment | Visual Studio Code and PowerShell |
| Programming Language | C# 14 |
| Runtime | .NET 10 |
| Application Framework | ASP.NET Core |
| User Interface | Razor Pages and Bootstrap |
| Architecture | Layered Modular Monolith |
| Object-Relational Mapping | Entity Framework Core |
| Database | SQLite |
| Automated Testing | xUnit |
| Code Coverage | Coverlet |
| Version Control | Git and GitHub |
| Project Management | Jira |
| Continuous Integration | GitHub Actions |
| Containerization | Docker |
| System Modeling | Draw.io and PlantUML |

The table identifies selected project technologies rather than claiming that every component has already been integrated or verified.

### 5.5 Current Implementation Boundary

At the reference repository revision, the following technical foundation is available:

- Four-layer .NET solution structure.
- Initial ASP.NET Core Razor Pages application template.
- Unit and integration testing infrastructure.
- Code coverage collection configuration.
- GitHub Actions continuous integration.
- Version-controlled branching and pull request policies.

The product-specific ticket management functionality, application authentication, database persistence, operational dashboard, and business rule implementations remain planned development activities.

The existing infrastructure tests do not establish product-specific TDD evidence, operational acceptance, or compliance with the non-functional requirements.

## 6. High-Level System Architecture

### 6.1 Architectural Overview

The application adopts a Layered Modular Monolith architecture, as established in CIHD-DOC-009.

The system is organized into four logical application layers and is intended to be deployed as a single web application.

The architectural boundaries separate business logic, application use cases, technical infrastructure, and presentation responsibilities.

### 6.2 Layer Responsibilities

| Layer | Project | Primary Responsibility |
|---|---|---|
| Domain | CampusITHelpDesk.Domain | Core business concepts, invariants, validation, and lifecycle rules |
| Application | CampusITHelpDesk.Application | Use case coordination, application policies, and service abstractions |
| Infrastructure | CampusITHelpDesk.Infrastructure | Persistence, authentication infrastructure, transactions, and technical services |
| Web | CampusITHelpDesk.Web | Razor Pages, HTTP processing, input forms, and application composition |

The listed responsibilities describe the selected architectural direction and planned product implementation.

### 6.3 Architectural Dependency Constraints

| Referencing Project | Domain | Application | Infrastructure | Web |
|---|---|---|---|---|
| Domain | N/A | No | No | No |
| Application | Yes | N/A | No | No |
| Infrastructure | Yes | Yes | N/A | No |
| Web | No | Yes | Yes | N/A |

This matrix describes direct project references.

The following architectural constraints apply:

- Domain shall remain independent of the remaining application projects.
- Application shall not reference Infrastructure or Web.
- Infrastructure shall not reference Web.
- Circular project references shall not be introduced.
- Presentation components shall not become the authoritative implementation of business rules.
- Database-specific implementation details shall remain outside Domain.
- Time-dependent business rules shall support controlled time inputs.

### 6.4 Architectural Decisions and Trade-Offs

#### 6.4.1 Layered Modular Monolith

| Attribute | Description |
|---|---|
| Reference | ADR-001, CIHD-DOC-009 |
| Decision | Adopt a four-layer modular monolith |
| Rationale | Maintain explicit responsibilities, independently testable business logic, and manageable deployment complexity |
| Trade-Off | Additional project boundaries and interfaces compared with a single-project application |
| Related Requirements | NFR-03, NFR-05, NFR-06 |

A microservices architecture is not required for the initial MVP because it would introduce unnecessary distributed system complexity.

#### 6.4.2 Optimistic Concurrency and Atomic Persistence

| Attribute | Description |
|---|---|
| Reference | CIHD-DOC-004 and CIHD-DOC-005 |
| Decision | Use application-managed optimistic concurrency and atomic persistence |
| Rationale | Prevent conflicting ticket updates and inconsistent operational history |
| Trade-Off | Stale operations must be rejected and may require users to refresh and retry |
| Related Requirements | BR-12, SR-19, NFR-03 |

The selected concurrency mechanism shall remain compatible with SQLite.

#### 6.4.3 Controlled Time

| Attribute | Description |
|---|---|
| Reference | CIHD-DOC-004, Section 10.8 |
| Decision | Use an injectable time source for time-dependent rules |
| Rationale | Enable deterministic deadline and reopening boundary verification |
| Trade-Off | Requires an explicit time abstraction rather than uncontrolled system-clock access |
| Related Requirements | BR-10, BR-16, BR-17, BR-18, NFR-05 |

Detailed architecture and implementation records remain maintained in the corresponding technical documentation.

## 7. External Interface Requirements

### 7.1 User Interfaces

The initial application shall provide role-appropriate browser-based interfaces consistent with the corresponding functional requirements.

| Actor | Planned Interface Capabilities | Requirement References |
|---|---|---|
| All operational actors | Authentication and authorized application access | UR-01, SR-01, SR-02 |
| Requester | Ticket creation | UR-02, SR-03, SR-04 |
| Requester | Personal ticket list, details, and history | UR-03, SR-05, SR-18 |
| Requester | Resolution confirmation and eligible reopening | UR-07, SR-13, SR-14 |
| IT Technician | Assigned ticket list and details | UR-06, SR-02, SR-05 |
| IT Technician | Start work and record resolution | UR-06, SR-11, SR-12 |
| Help Desk Coordinator | Ticket classification and prioritization | UR-05, SR-06, SR-07 |
| Help Desk Coordinator | Technician assignment and reassignment | UR-04, SR-08, SR-09 |
| Help Desk Coordinator | Operational dashboard and deadline monitoring | UR-08, SR-15–SR-17, SR-20–SR-22 |

The application interface shall use English.

Detailed page layouts, navigation structures, input messages, and interaction designs remain subject to subsequent design and verification activities.

Exact error presentation remains associated with clarification CLR-03.

### 7.2 Software Interfaces

| Interface | Technology or Mechanism | Purpose |
|---|---|---|
| Browser-to-Application | HTTP over TLS (HTTPS) | User interaction and application request processing |
| Presentation-to-Application | Application services and interfaces | Coordinate authorized operational use cases |
| Application-to-Domain | Domain operations and business logic | Enforce operational rules and invariants |
| Persistence Interface | Repository abstractions and EF Core | Manage persistent application records |
| Database Interface | SQLite | Store application data and operational history |
| Time Interface | Injectable controlled time source | Support response deadlines and reopening calculations |

Internal layer interfaces are included to clarify system organization and architectural constraints.

Detailed software interface contracts shall be established during design and implementation without weakening the applicable functional requirements.

### 7.3 Hardware Interfaces

No dedicated external hardware integration is required for the initial MVP.

The application is intended to operate on a suitable development or test host and be accessed through ordinary browser-capable devices.

Automatic machine diagnosis, physical equipment monitoring, and external hardware inventory integration remain outside the initial scope.

### 7.4 Communication Interfaces

The initial application uses browser-based request and response communication.

The applicable authentication, authorization, session protection, and secure transport expectations are defined in NFR-02.

The following external communication interfaces are excluded:

- Institutional LDAP and SSO services.
- External email services.
- External SMS services.
- Third-party ticket management platforms.
- External equipment monitoring systems.

A public integration API is not required by the existing MVP requirements.

### 7.5 Deployment Interface

The planned deployment environment uses Docker to provide reproducible application delivery.

Application startup, persistence, readiness, and smoke test expectations remain governed by NFR-06.

The reference deployment configuration shall be documented and verified during the corresponding deployment activities.

## 8. Requirements Specification Framework

### 8.1 Requirement Identification

| Prefix | Artifact Type |
|---|---|
| STK | Stakeholder |
| SN | Stakeholder Need |
| FRC | Functional Requirement Candidate |
| NFRC | Non-Functional Requirement Candidate |
| UR | User Requirement |
| SR | System Requirement |
| NFR | Non-Functional Requirement |
| BR | Business Rule |
| AC | Acceptance Criterion |
| FS | Form-Based Specification |
| DT | Decision Table |
| TV | Preliminary Verification Candidate |
| AT | Acceptance Test |
| NVT | Non-Functional Verification Test |
| ODR | Organizational Development Requirement |

Established identifiers shall remain stable throughout requirements specification, implementation, verification, and change management.

Retired identifiers shall not be reused for unrelated requirements.

### 8.2 Requirements Classification

Requirements are classified using two independent dimensions.

#### Specification Level

| Level | Description |
|---|---|
| User | High-level stakeholder-oriented capability or expectation |
| System | Detailed and verifiable system behavior or constraint |

#### Requirement Nature

| Nature | Description |
|---|---|
| Functional | Defines behavior, operations, or system responses |
| Non-Functional | Defines measurable quality attributes or constraints |

Domain origin is recorded independently of requirement nature.

A domain-derived requirement may be functional or non-functional.

Organizational development requirements shall remain distinguishable from user-visible product requirements.

### 8.3 Requirements Source Classification

| Source Type | Description |
|---|---|
| Stakeholder-Derived | Based on identified stakeholder needs and recorded feedback |
| Domain-Derived | Based on operational IT help desk policies and domain rules |
| Analysis-Derived | Based on scenarios, exceptions, conflicts, or requirements analysis |
| Technical-Derived | Based on technical constraints and adopted implementation decisions |
| Organizational | Based on project methodology, assignment guidelines, and development practices |

An individual requirement may have multiple source classifications.

### 8.4 Requirement Attributes

Each formal requirement shall retain the applicable attributes defined by its authoritative source specification:

- Requirement identifier.
- Requirement title.
- Requirement statement.
- Specification level.
- Functional or non-functional nature.
- Source classification and references.
- Rationale.
- Priority.
- Dependencies.
- Related business rules.
- Status.
- Version.
- Verification method.
- Acceptance criteria.

Non-functional requirements shall additionally retain their applicable observable measures, numerical thresholds, measurement conditions, and verification procedures.

Detailed attributes maintained in referenced specifications form part of the integrated requirements definition.

### 8.5 Requirements Prioritization

MoSCoW prioritization is used.

| Priority | Description |
|---|---|
| Must Have | Essential for the initial operational workflow |
| Should Have | Important but not essential to the initial release |
| Could Have | Optional enhancement |
| Won't Have for Now | Deferred from the current release scope |

The existing initial user, functional system, and non-functional requirements retain their Must Have priority.

Detailed development ordering remains maintained in CIHD-DOC-007.

Requirement priority shall remain distinct from operational ticket priority.

### 8.6 Requirements Status

| Status | Description |
|---|---|
| Draft | Requirement prepared for review |
| Approved | Requirement accepted for the defined baseline |
| Implemented | Required behavior has been implemented |
| Verified | Implementation has satisfied the specified verification conditions |
| Deferred | Requirement postponed to a future release or change request |
| Changed | Requirement modified through requirements change management |
| Retired | Requirement removed from the active baseline |

The initial UR, SR, and NFR records retain Draft status and Version 1.0 pending formal requirements baseline approval.

Approval of a supporting requirements engineering document does not independently establish formal approval, implementation, or verification of every requirement contained in that document.

### 8.7 Verification Methods

| Method | Description |
|---|---|
| Inspection | Review requirements, design, documentation, or configuration |
| Unit Test | Verify isolated domain behavior |
| Integration Test | Verify interactions involving persistence, authorization, or application components |
| Acceptance Test | Verify stakeholder-facing workflows and expected outcomes |
| Demonstration | Observe required application behavior in a controlled environment |

Measurable non-functional requirements shall use the specific verification procedures and conditions defined in CIHD-DOC-006.

Verification methods and test candidates represent planned activities until corresponding execution evidence becomes available.

### 8.8 Initial Requirements Inventory

| Artifact | Quantity | Current Treatment |
|---|---:|---|
| User Requirements | 8 | Draft |
| Functional System Requirements | 23 | Draft |
| Non-Functional Requirements | 6 | Draft |
| Formal Business Rules | 22 | Existing source specification |
| Stakeholder Needs | 12 | Existing source identifiers |
| Functional Requirement Candidates | 18 | Existing traceability sources |
| Non-Functional Requirement Candidates | 6 | Existing traceability sources |
| Organizational Development Requirements | 8 | Existing development requirements |
| Form-Based Specifications | 2 | Existing operation specifications |
| Reduced Decision Tables | 1 | Existing decision specification |
| Detailed Operational Scenarios | 5 | Existing elicitation scenarios |
| Preliminary Business Rule Verification Cases | 60 | Planned verification |
| Acceptance Test Candidates | 5 | Planned verification |

These quantities describe existing specification artifacts and do not represent completed implementation or successful test execution.

### 8.9 Requirements Integrity

The integrated SRS shall preserve the established requirements, business rules, acceptance criteria, and verification expectations.

Any identified ambiguity, contradiction, missing condition, or proposed requirement modification shall be recorded explicitly.

The SRS shall distinguish:

- Existing source definitions from proposed changes.
- Product requirements from organizational development requirements.
- Planned verification from actual verification results.
- Technical self-review from independent requirements validation.
- Requirements approval from implementation and acceptance.

Formal requirements approval shall not be recorded until the applicable validation activities have been completed.

## 9. User Requirements

The following user requirements are retained from CIHD-DOC-005, Section 4.

Source: [User and System Requirements Specification](user-system-requirements.md).

Requirement identifiers, statements, attributes, acceptance criteria, versions, and verification methods are preserved.

### 9.1 UR-01 – Authentication and Secure Access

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

### 9.2 UR-02 – Ticket Creation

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

### 9.3 UR-03 – Ticket Tracking and History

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

### 9.4 UR-04 – Technician Assignment and Reassignment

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

### 9.5 UR-05 – Ticket Classification and Prioritization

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

### 9.6 UR-06 – Ticket Progress and Resolution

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

### 9.7 UR-07 – Ticket Closure and Reopening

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

### 9.8 UR-08 – Operational Dashboard and Deadline Monitoring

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

## 10. Functional System Requirements

The following functional system requirements are retained from CIHD-DOC-005, Section 5.

Source: [User and System Requirements Specification](user-system-requirements.md).

Requirement identifiers, statements, attributes, acceptance criteria, versions, and verification methods are preserved.

### 10.1 SR-01 – User Authentication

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

### 10.2 SR-02 – Role and Ticket Relationship Authorization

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

### 10.3 SR-03 – Ticket Input Validation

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

### 10.4 SR-04 – Ticket Creation and Initialization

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

### 10.5 SR-05 – Ticket Listing and Detail Retrieval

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

### 10.6 SR-06 – Ticket Category Management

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

### 10.7 SR-07 – Ticket Priority Management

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

### 10.8 SR-08 – Initial Technician Assignment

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

### 10.9 SR-09 – Technician Reassignment and Recovery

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

### 10.10 SR-10 – Ticket State Transition Enforcement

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

### 10.11 SR-11 – Start Technical Work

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

### 10.12 SR-12 – Ticket Resolution and Resolution Note Validation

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

### 10.13 SR-13 – Requester Confirmation and Ticket Closure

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

### 10.14 SR-14 – Time-Limited Ticket Reopening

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

### 10.15 SR-15 – Initial Response Deadline Calculation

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

### 10.16 SR-16 – Current Overdue Evaluation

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

### 10.17 SR-17 – Initial Response Outcome Classification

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

### 10.18 SR-18 – Ticket Audit History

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

### 10.19 SR-19 – Optimistic Concurrency and Atomic Persistence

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

### 10.20 SR-20 – Operational Dashboard Statistics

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

### 10.21 SR-21 – High and Critical Ticket Monitoring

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

### 10.22 SR-22 – Technician Workload Monitoring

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

### 10.23 SR-23 – Rejection and Exception Handling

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

## 11. Business Rules and Domain Constraints

The following formal business rules are retained from CIHD-DOC-004, Section 5.

Source: [Business Rules Specification](business-rules.md).

The existing business rule identifiers, mandatory rule statements, source references, rationales, and operational conditions are preserved.

Detailed authorization matrices, lifecycle models, boundary analyses, operation specifications, and verification cases remain defined in CIHD-DOC-004.

### 11.1 Ticket Creation and Validation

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

### 11.2 Authorization and Technician Assignment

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

### 11.3 Ticket Lifecycle and Resolution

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

### 11.4 Deadline Monitoring and Data Integrity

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

### 11.5 Field Validation Rules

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

### 11.6 Time-Dependent Business Rules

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

### 11.7 Classification and Operational Information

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

## 12. Non-Functional Requirements

The following non-functional requirements and common verification conditions are retained from CIHD-DOC-006, Sections 4 and 5.

Source: [Non-Functional Requirements Specification](non-functional-requirements.md).

The existing quality requirements, numerical thresholds, measurement conditions, acceptance criteria, and verification methods are preserved.

All verification targets represent planned requirements rather than completed measurement results.

### 12.1 Common Verification Environment

#### 12.1.1 Application Technology Stack

| Component | Selected Technology |
|---|---|
| Operating Environment | Windows 11 development host |
| Application Framework | ASP.NET Core |
| Programming Language | C# |
| User Interface | Razor Pages and Bootstrap |
| Runtime | .NET 10 |
| Object-Relational Mapping | Entity Framework Core |
| Database | SQLite |
| Automated Testing | xUnit |
| Performance Testing | k6 or an equivalent HTTP load-testing tool |
| Version Control | Git and GitHub |
| Continuous Integration | GitHub Actions |
| Containerization | Docker |
| Modeling | Draw.io and PlantUML |

Equivalent verification tools may be selected if they provide the required measurement accuracy and reproducible evidence.

Tool versions used during actual verification shall be recorded.

#### 12.1.2 Reference Test Environment

The following environment is selected as the initial reference configuration.

| Environment Parameter | Planned Configuration |
|---|---|
| Host Operating System | Windows 11 |
| Container Runtime | Docker Desktop using the WSL 2 backend |
| Application CPU Allocation | 2 logical CPUs |
| Application Memory Limit | 4 GB |
| Application Build Configuration | Release |
| Database | SQLite with persistent storage |
| Network | Local development network or localhost |
| External Services | None |
| Application Data | Synthetic test data |
| Logging | Normal application logging without development debug overhead |

The actual hardware, operating system version, runtime versions, resource limits, and container configuration shall be recorded when performance measurements are executed.

If the specified environment cannot be reproduced, the actual environment and measurement limitation shall be documented.

Results collected under different configurations shall not be directly compared without appropriate explanation.

#### 12.1.3 Reference Synthetic Dataset

| Data Entity | Target Quantity |
|---|---:|
| Requester Accounts | 40 |
| Technician Accounts | 8 |
| Coordinator Accounts | 2 |
| Total Accounts | 50 |
| Tickets | 1000 |
| Ticket History Entries | 5000 |
| Ticket Categories | 6 |
| Priority Levels | 4 |
| Impact Levels | 3 |
| Ticket Lifecycle States | 5 |

The synthetic dataset shall include:

- Tickets distributed across supported lifecycle states.
- Tickets distributed across all supported priority levels.
- Tickets assigned to different technicians.
- Unassigned Open tickets.
- Tickets with on-time initial responses.
- Tickets with late initial responses.
- Currently overdue tickets.
- Resolved tickets within and outside the reopening period.
- Closed tickets.
- Active and inactive accounts.
- Representative assignment and resolution history.

Seeded records shall satisfy the defined business rules and state invariants unless explicitly prepared for an invalid-data test.

Passwords, identities, contact information, and support descriptions shall not contain actual university production data.

The starting dataset shall be restored before each comparable performance test run.

#### 12.1.4 Measurement Integrity

Verification activities shall record:

- Tested application version or Git commit.
- Actual verification date.
- Execution environment.
- Test configuration.
- Initial dataset.
- Test duration.
- Measured results.
- Acceptance thresholds.
- Pass or fail outcome.
- Identified limitations.

Failed verification activities shall remain visible in the project evidence.

Successful verification shall not be claimed without corresponding execution records.

### 12.2 NFR-01 – Performance Efficiency

#### Requirement Statement

The system shall provide acceptable response times for common ticket operations and coordinator dashboard requests under the defined reference workload.

The 95th percentile response time shall not exceed two seconds for each measured operation group.

| Attribute | Value |
|---|---|
| Requirement ID | NFR-01 |
| Quality Attribute | Performance Efficiency |
| Specification Level | System |
| Nature | Non-Functional |
| Source Classification | Stakeholder-Derived, Analysis-Derived, Technical-Derived |
| Source | NFRC-01, SN-09, SN-12, IQ-15, IQ-18 |
| Rationale | Allow requesters and operational staff to complete common operations without excessive waiting |
| Priority | Must Have |
| Dependencies | Functional ticket operations, persistent database, operational dashboard |
| Related User Requirements | UR-02, UR-03, UR-04, UR-08 |
| Related System Requirements | SR-03–05, SR-08, SR-11, SR-12, SR-20–22 |
| Related Business Rules | BR-12, BR-21 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | HTTP Load Test |

#### Observable Measures

| Metric | Acceptance Threshold |
|---|---|
| 95th Percentile Response Time | At most 2000 milliseconds per measured operation group |
| Unexpected Request Failure Rate | Less than 1% |
| Concurrent Virtual Users | 20 |
| Minimum Measurement Duration | 5 minutes per run |
| Warm-Up Duration | 60 seconds |
| Independent Test Runs | 3 |
| Minimum Samples | 100 measured operations per operation group per run |

#### Performance Workload

The performance test shall include the following representative workload distribution.

| Operation Group | Target Workload Share |
|---|---:|
| Ticket List Retrieval | 30% |
| Ticket Detail Retrieval | 30% |
| Coordinator Dashboard Retrieval | 20% |
| Ticket Creation | 10% |
| Valid Ticket Workflow Updates | 10% |
| Total | 100% |

Valid workflow updates may include technician assignment, start-work operations, and ticket resolution.

The workload shall use appropriately authenticated accounts for each operation.

Test data shall be prepared so that ordinary workflow updates do not unintentionally compete for the same ticket version.

Intentional concurrency conflicts shall be evaluated separately under NFR-03.

The achieved workload distribution and sample counts shall be included in the verification report.

If the minimum sample count is not reached, the measurement duration shall be extended.

#### Measurement Conditions

- The application shall run in Release configuration.
- The initial synthetic dataset shall contain approximately 1000 tickets and 5000 history entries.
- Twenty virtual users shall execute the defined workload concurrently.
- A pacing interval of one second shall be applied between representative user operations.
- Authentication sessions shall be established before the measured workload begins.
- Warm-up measurements shall be excluded from acceptance calculations.
- Response times shall be measured from request submission until the complete expected HTTP response is received, including required redirects.
- Each operation group shall be evaluated separately.
- The reference dataset shall be restored between independent test runs.
- Actual dataset growth caused by ticket creation shall be recorded.
- Unrelated resource-intensive host activities should be minimized.
- Expected application rejections shall not be counted as unexpected failures, provided they are explicitly identified in the test scenario.

#### Acceptance Criteria

- AC-NFR-01-01: Twenty concurrent virtual users complete the specified workload.
- AC-NFR-01-02: The p95 response time does not exceed 2000 milliseconds for each operation group in every qualifying run.
- AC-NFR-01-03: Unexpected request failure rate remains below 1% in every qualifying run.
- AC-NFR-01-04: The application remains available throughout the measured workload.
- AC-NFR-01-05: The reference dataset, workload, resource configuration, measurement duration, and sample counts are recorded.
- AC-NFR-01-06: Three independent qualifying test runs satisfy the defined thresholds.

#### Verification Evidence

- Load-testing scripts.
- Synthetic dataset configuration.
- Test environment information.
- Workload distribution.
- Response-time statistics.
- Request failure statistics.
- Individual test run reports.
- Final performance evaluation.

#### Verification Reference

NVT-01 – Performance Load Test.

### 12.3 NFR-02 – Security

#### Requirement Statement

The system shall protect authentication credentials, user sessions, ticket information, and protected operations against unauthorized access within the defined application scope.

All defined security verification scenarios shall produce their expected results.

| Attribute | Value |
|---|---|
| Requirement ID | NFR-02 |
| Quality Attribute | Security |
| Specification Level | System |
| Nature | Non-Functional |
| Source Classification | Stakeholder-Derived, Domain-Derived, Technical-Derived |
| Source | NFRC-02, SN-03, SN-12, IQ-19 |
| Rationale | Protect support request information and prevent unauthorized application behavior |
| Priority | Must Have |
| Dependencies | Local authentication, server-side authorization, protected session management |
| Related User Requirements | UR-01, UR-03, UR-04, UR-06, UR-07 |
| Related System Requirements | SR-01, SR-02, SR-05, SR-08–14, SR-18, SR-23 |
| Related Business Rules | BR-01, BR-04, BR-05, BR-08, BR-09, BR-12 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Integration Test, Configuration Inspection |

#### Observable Measures

| Metric | Acceptance Threshold |
|---|---|
| Defined Authorization Test Pass Rate | 100% |
| Unauthorized Ticket Information Disclosures | 0 |
| Unauthorized Successful Ticket Modifications | 0 |
| Plaintext Passwords in Persistent Storage | 0 |
| Exposed Authentication Secrets in Test Logs and Ordinary Views | 0 |
| Successful Invalid Anti-Forgery Requests | 0 |
| Security Scenario Coverage | All defined scenarios and applicable authorization matrix entries |

#### Authentication Requirements

The application shall:

- Use a supported ASP.NET Core authentication mechanism.
- Store passwords using a supported salted password-hashing mechanism.
- Never store plaintext user passwords.
- Reject invalid credentials.
- Prevent inactive accounts from performing protected operations.
- Protect authentication cookies using HttpOnly settings.
- Use Secure authentication cookies when operating through HTTPS.
- Apply an appropriate SameSite cookie policy.
- Terminate the active application session when the user logs out.

The local development HTTP configuration, if required, shall remain distinguishable from the intended HTTPS deployment configuration.

#### Authorization Requirements

The application shall enforce the role-based authorization matrix defined in CIHD-DOC-004, Section 7.2.

Authorization shall be evaluated on the server for protected reads and modifications.

Changing a URL, submitting a manipulated ticket identifier, or modifying form parameters shall not bypass authorization.

Requester, technician, and coordinator permissions shall remain restricted to their documented operational scope.

Unauthorized responses shall not disclose restricted ticket information.

#### Additional Security Requirements

- State-changing browser form operations shall use appropriate anti-forgery protection.
- User-supplied text shall be encoded when rendered in ordinary application views.
- Database queries shall use parameterized access through the selected persistence mechanism.
- Authentication secrets shall not be included in source control.
- Application logs shall not expose passwords or authentication tokens.
- Application error responses shall not expose unnecessary internal exception details.

#### Representative Security Verification Scenarios

| Test ID | Scenario | Expected Result |
|---|---|---|
| SEC-01 | Valid credentials for an active user | Authentication succeeds |
| SEC-02 | Invalid password | Authentication fails |
| SEC-03 | Inactive account | Protected access denied |
| SEC-04 | Unauthenticated protected request | Access denied or redirected |
| SEC-05 | Requester reads another requester's ticket | Access denied |
| SEC-06 | Requester modifies another requester's ticket | Operation rejected |
| SEC-07 | Technician reads an unassigned ticket | Access denied |
| SEC-08 | Technician modifies another technician's ticket | Operation rejected |
| SEC-09 | Requester attempts technician assignment | Operation rejected |
| SEC-10 | Technician attempts priority modification | Operation rejected |
| SEC-11 | Unauthorized dashboard access | Access denied |
| SEC-12 | Invalid or missing anti-forgery token | State-changing browser request rejected |
| SEC-13 | Password storage inspection | No plaintext passwords |
| SEC-14 | Authentication secret inspection | No exposed passwords or tokens |
| SEC-15 | Logout followed by protected access | Previous application session no longer grants access |
| SEC-16 | HTML or script-like content submitted in ticket text | Content rendered safely without script execution |
| SEC-17 | Role or identity manipulation through submitted form data | Server-side identity and role restrictions preserved |
| SEC-18 | Account disabled after authentication | Subsequent protected operations denied |

The representative scenarios shall be expanded into positive and negative authorization tests covering the applicable role-based permission matrix.

#### Acceptance Criteria

- AC-NFR-02-01: All defined security verification scenarios pass.
- AC-NFR-02-02: All tested unauthorized resource access attempts are rejected.
- AC-NFR-02-03: No tested unauthorized operation successfully modifies ticket data.
- AC-NFR-02-04: No plaintext passwords are found in persistent storage.
- AC-NFR-02-05: Authentication secrets are not exposed in ordinary views or examined logs.
- AC-NFR-02-06: Invalid anti-forgery requests cannot modify protected application state.
- AC-NFR-02-07: Logout and account deactivation prevent subsequent unauthorized protected access.

#### Verification Evidence

- Authorization integration tests.
- Role and operation coverage matrix.
- Authentication test results.
- Anti-forgery verification results.
- Password storage inspection.
- Authentication configuration inspection.
- Security-related CI test reports.

Passing these checks establishes compliance with the defined project security requirements.

It does not constitute a comprehensive security audit or production security certification.

#### Verification Reference

NVT-02 – Security Verification.

### 12.4 NFR-03 – Reliability and Data Integrity

#### Requirement Statement

The system shall preserve consistent ticket information, lifecycle states, technician assignments, timestamps, and audit history when invalid operations, concurrent modifications, or persistence failures occur.

No tested failure scenario shall produce a data integrity violation.

| Attribute | Value |
|---|---|
| Requirement ID | NFR-03 |
| Quality Attribute | Reliability and Data Integrity |
| Specification Level | System |
| Nature | Non-Functional |
| Source Classification | Domain-Derived, Analysis-Derived, Technical-Derived |
| Source | NFRC-03, SN-12, EL-SC-02, EL-SC-03, EL-SC-04 |
| Rationale | Prevent inconsistent ticket states, conflicting assignments, lost updates, and partial persistence |
| Priority | Must Have |
| Dependencies | Persistent storage, transaction handling, optimistic concurrency, audit history |
| Related User Requirements | UR-04, UR-06, UR-07 |
| Related System Requirements | SR-08–14, SR-18, SR-19, SR-23 |
| Related Business Rules | BR-06, BR-07, BR-11, BR-12, BR-16–18 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Integration Test, Concurrency Test |

#### Observable Measures

| Metric | Acceptance Threshold |
|---|---|
| Defined Reliability Scenario Pass Rate | 100% |
| Data Integrity Violations | 0 |
| Successful Stale Updates | 0 |
| Multiple Current Assignees per Ticket | 0 |
| Partial Ticket and History Transactions | 0 |
| Repetitions per Reliability Scenario | At least 10 independent repetitions |

#### Data Integrity Conditions

The following invariants shall be preserved:

- Every ticket has a unique identifier.
- Every ticket has a valid requester reference.
- Every ticket has a supported lifecycle state.
- Every ticket has a supported category and priority.
- Every ticket has at most one current technician assignment.
- Closed tickets cannot undergo further lifecycle transitions.
- Original initial response deadlines are preserved according to the baseline rules.
- The first recorded initial response timestamp is not overwritten.
- Successful significant operations have corresponding history records.
- Failed operations do not create successful-operation history records.

#### Representative Reliability Verification Scenarios

| Test ID | Scenario | Expected Result |
|---|---|---|
| REL-01 | Invalid mandatory ticket information | No ticket or associated successful creation history is persisted |
| REL-02 | Unauthorized technician assignment | Original ticket data remains unchanged |
| REL-03 | Two competing initial assignments | Exactly one valid assignment succeeds |
| REL-04 | Concurrent closure and reopening | Only one conflicting operation succeeds |
| REL-05 | Modification using an outdated record version | Stale modification rejected |
| REL-06 | Failure while persisting required history | Entire associated ticket transaction rolled back |
| REL-07 | Invalid resolution note | Original lifecycle state and resolution information preserved |
| REL-08 | Application restart after committed operations | Successfully persisted records remain available |

#### Verification Conditions

Reliability integration tests shall use the actual SQLite persistence provider.

An in-memory database provider shall not replace SQLite for transaction and concurrency verification.

Concurrent scenarios shall use independent database contexts and controlled operation coordination.

Competing requests shall begin with the same expected ticket version.

Persistence failure scenarios shall use controlled failure injection or an equivalent reproducible mechanism.

Each scenario shall be repeated at least ten times using independently prepared test data.

Stored ticket information, history records, and concurrency versions shall be compared against expected results.

#### Acceptance Criteria

- AC-NFR-03-01: All eight reliability scenarios pass.
- AC-NFR-03-02: All required repetitions preserve the defined data invariants.
- AC-NFR-03-03: Conflicting operations cannot overwrite a successful competing update.
- AC-NFR-03-04: No ticket contains multiple simultaneous assignees.
- AC-NFR-03-05: Failed operations do not leave partially persisted changes.
- AC-NFR-03-06: Invalid operations do not create successful-operation history records.
- AC-NFR-03-07: Committed ticket information remains available after a controlled application restart.

#### Verification Evidence

- SQLite integration test implementation.
- Concurrent operation test implementation.
- Before-and-after database assertions.
- Transaction rollback test results.
- Application restart verification.
- Recorded failures and corrective actions.
- CI integration test results.

#### Verification Reference

NVT-03 – Reliability and Concurrency Verification.

### 12.5 NFR-04 – Usability

#### Requirement Statement

The system shall provide understandable and usable interfaces that allow representative requesters, technicians, and coordinators to complete common support operations with minimal assistance.

At least 90% of the defined usability task attempts shall be completed successfully without direct procedural assistance.

| Attribute | Value |
|---|---|
| Requirement ID | NFR-04 |
| Quality Attribute | Usability |
| Specification Level | System |
| Nature | Non-Functional |
| Source Classification | Stakeholder-Derived, Analysis-Derived |
| Source | NFRC-04, SN-01, SN-02, SN-04, SN-09, IQ-02, IQ-03, IQ-15 |
| Rationale | Reduce operational complexity and improve support workflow efficiency |
| Priority | Must Have |
| Dependencies | Completed role-based application interfaces and representative synthetic data |
| Related User Requirements | UR-02–08 |
| Related System Requirements | SR-03–05, SR-06–14, SR-20–22 |
| Related Business Rules | BR-02, BR-07, BR-09, BR-13–16, BR-22 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Task-Based Usability Evaluation |

#### Observable Measures

| Metric | Acceptance Threshold |
|---|---|
| Overall Task Completion Rate | At least 90% |
| Minimum Participants | 3 |
| Assigned Operational Roles | Requester, Technician, Coordinator |
| Tasks per Participant | 5 |
| Total Initial Task Attempts | 15 |
| Minimum Successful Task Attempts | 14 of 15 |
| Ticket Creation Time | At most 120 seconds |
| Ticket Assignment Time | At most 60 seconds |
| Ticket Resolution Time | At most 120 seconds |
| Dashboard Interpretation Time | At most 60 seconds |

Task time limits refer to interaction with the application.

They do not include the time required to investigate or physically resolve a real technical problem.

#### Representative Participants

The usability evaluation shall include at least three actual participants.

| Participant Profile | Assigned Role |
|---|---|
| University student or staff representative | Requester |
| Participant familiar with technical support operations or basic IT concepts | Technician |
| Participant capable of evaluating support workflow management | Coordinator |

Participants may represent the identified operational roles without holding those roles in an actual university IT department.

Participants shall not receive step-by-step instructions during measured tasks.

Basic scenario descriptions, required account credentials, and task objectives may be provided.

Participant identities and actual evaluation dates shall be recorded appropriately.

#### Usability Task Register

| Task ID | Role | Task | Time Limit |
|---|---|---|---|
| UX-01 | Requester | Authenticate and reach the personal ticket page | 60 seconds |
| UX-02 | Requester | Create a valid support ticket | 120 seconds |
| UX-03 | Requester | Locate a previously created ticket and identify its status | 60 seconds |
| UX-04 | Requester | Close an eligible Resolved ticket | 60 seconds |
| UX-05 | Requester | Reopen an eligible Resolved ticket | 60 seconds |
| UX-06 | Technician | Authenticate and locate assigned tickets | 60 seconds |
| UX-07 | Technician | Identify the issue description and location | 60 seconds |
| UX-08 | Technician | Start work on an assigned ticket | 60 seconds |
| UX-09 | Technician | Identify and correct an invalid resolution note | 90 seconds |
| UX-10 | Technician | Resolve a ticket using a valid resolution note | 120 seconds |
| UX-11 | Coordinator | Authenticate and locate the operational dashboard | 60 seconds |
| UX-12 | Coordinator | Identify and modify a ticket priority | 60 seconds |
| UX-13 | Coordinator | Assign an eligible technician | 60 seconds |
| UX-14 | Coordinator | Reassign an eligible ticket | 90 seconds |
| UX-15 | Coordinator | Identify an overdue ticket and interpret technician workload information | 60 seconds |

Independent test fixtures may be used for tasks requiring particular ticket states.

A failed task shall not prevent participants from attempting the remaining tasks.

#### Task Completion Definition

A task is successful only when:

- The participant completes the stated objective.
- The resulting application behavior is correct.
- The applicable time limit is satisfied.
- No direct procedural assistance is required.
- No unresolved blocking error prevents completion.

Participants may correct ordinary input mistakes independently.

The task completion rate shall be calculated as:

Task Completion Rate = Successful Task Attempts / Total Task Attempts × 100

With fifteen initial task attempts, at least fourteen successful attempts are required to satisfy the 90% threshold.

#### Evaluation Conditions

- Use a desktop browser and a consistent evaluation environment.
- Use representative synthetic accounts and ticket data.
- Provide task descriptions before each measured activity.
- Start timing when the participant begins the task.
- Stop timing when the expected task outcome is achieved.
- Record completion time, errors, assistance requests, and participant observations.
- Record incomplete and unsuccessful tasks.
- Preserve initial evaluation results before subsequent usability improvements.

#### User Interface Expectations

The application shall provide:

- Consistent navigation.
- Clearly labeled form fields.
- Understandable ticket statuses.
- Clear validation error messages.
- Visible success and failure feedback.
- Role-appropriate navigation and operations.
- Readable ticket lists and detail views.
- Identifiable priority and overdue indicators.

Priority and overdue information should not rely exclusively on color.

#### Acceptance Criteria

- AC-NFR-04-01: At least three actual participants complete the evaluation.
- AC-NFR-04-02: At least fifteen task attempts are recorded.
- AC-NFR-04-03: The overall successful task completion rate is at least 90%.
- AC-NFR-04-04: Ticket creation, initial assignment, resolution, and dashboard interpretation satisfy their defined time limits.
- AC-NFR-04-05: Task completion times and observed difficulties are recorded.
- AC-NFR-04-06: Failed tasks and identified usability issues are documented with proposed corrective actions.

#### Verification Evidence

- Participant and role records.
- Usability task descriptions.
- Actual task completion times.
- Task success and failure records.
- Participant feedback.
- Usability issue register.
- Corrective action and follow-up results, where applicable.

The small evaluation sample is intended for semester project acceptance.

It does not establish statistical usability performance for the entire university population.

#### Verification Reference

NVT-04 – Task-Based Usability Evaluation.

### 12.6 NFR-05 – Maintainability and Testability

#### Requirement Statement

The application shall maintain a modular structure in which core business rules can be verified independently of the user interface and external infrastructure.

Automated tests shall achieve at least 80% line coverage of the defined core business logic scope.

| Attribute | Value |
|---|---|
| Requirement ID | NFR-05 |
| Quality Attribute | Maintainability and Testability |
| Specification Level | System |
| Nature | Non-Functional |
| Source Classification | Technical-Derived, Organizational |
| Source | NFRC-05, SN-12, CON-05, ODR-02, Software Engineering Semester Project Guidelines |
| Rationale | Support reliable modification, independent verification, and regression prevention |
| Priority | Must Have |
| Dependencies | Modular architecture, automated test project, coverage collection tooling |
| Related User Requirements | UR-01–08 |
| Related System Requirements | SR-03, SR-06–19, SR-21–23 |
| Related Business Rules | BR-01–22 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Automated Unit Test, Coverage Analysis, Architecture Inspection |

#### Observable Measures

| Metric | Acceptance Threshold |
|---|---|
| Core Business Logic Line Coverage | At least 80% |
| Required Core Unit Test Pass Rate | 100% |
| Core Business Logic Dependency on Razor Page Classes | 0 direct dependencies |
| Core Business Logic Dependency on Real System Time | 0 uncontrolled direct clock accesses in deadline logic |
| Representative Business Rules with Planned Verification Mapping | 22 of 22 |

#### Core Business Logic Coverage Scope

The core coverage scope shall include implemented domain behavior responsible for:

- Ticket creation validation.
- Supported category, priority, and impact validation.
- Technician eligibility.
- Technician assignment and reassignment rules.
- Ticket state transition rules.
- Resolution note validation.
- Ticket closure and reopening conditions.
- Initial response deadline calculation.
- Overdue classification.
- Response outcome classification.
- Relevant domain invariants.

The exact assemblies, namespaces, and source files included in the coverage scope shall be recorded after the application architecture is established.

Coverage exclusions may include:

- Automatically generated code.
- Database migration files.
- Razor presentation templates.
- Application startup configuration.
- Test project source files.

Exclusions shall be justified and documented.

Core business logic shall not be excluded merely to increase the reported coverage percentage.

#### Coverage Calculation

Core Logic Line Coverage = Covered Executable Lines / Total Executable Lines Within Defined Scope × 100

The threshold applies to the defined core business logic scope.

It is not a requirement that every application source file individually achieves 80% line coverage.

Coverage results from unrelated generated or presentation code shall not be used to inflate the core business logic coverage result.

#### Architecture Expectations

- Core domain behavior shall remain separate from Razor Pages presentation code.
- Business rule implementations shall not depend directly on user interface classes.
- Time-dependent domain behavior shall use an injectable clock.
- Domain rules shall be testable using controlled inputs.
- Persistence and infrastructure dependencies shall be replaceable or isolated where appropriate.
- Relevant source files and responsibilities shall be documented.

#### Testability Expectations

Automated tests shall evaluate:

- Valid and invalid input partitions.
- Boundary values.
- Authorized and unauthorized operations.
- Valid and invalid state transitions.
- Decision table rules.
- Resolution note conditions.
- Exact response deadlines.
- Exact reopening boundaries.
- Historical response preservation.

Core unit tests shall not require external network services or a running browser.

SQLite persistence and concurrency behavior shall be verified separately using integration tests.

#### Acceptance Criteria

- AC-NFR-05-01: Core business logic line coverage is at least 80%.
- AC-NFR-05-02: All required core unit tests pass.
- AC-NFR-05-03: The coverage scope and exclusions are explicitly documented.
- AC-NFR-05-04: Core domain behavior does not directly depend on Razor Pages presentation classes.
- AC-NFR-05-05: Deadline and reopening tests use a controlled clock.
- AC-NFR-05-06: All twenty-two business rules remain mapped to planned verification cases.
- AC-NFR-05-07: A coverage report can be reproduced using the documented test command.

#### Verification Evidence

- Automated unit test source files.
- Test execution reports.
- Core business logic coverage report.
- Coverage scope and exclusion configuration.
- Architecture and dependency inspection records.
- Controlled-clock test implementation.
- CI test and coverage results.

Code coverage is a structural testing metric.

Achieving the coverage threshold does not independently prove that the implementation is correct or that all relevant behavior has been adequately tested.

#### Verification Reference

NVT-05 – Maintainability and Testability Verification.

### 12.7 NFR-06 – Portability and Deployability

#### Requirement Statement

The application shall support reproducible Docker-based deployment from a documented source revision using a supported container runtime.

Two independent clean deployment attempts shall complete successfully and satisfy all defined deployment smoke tests.

| Attribute | Value |
|---|---|
| Requirement ID | NFR-06 |
| Quality Attribute | Portability and Deployability |
| Specification Level | System |
| Nature | Non-Functional |
| Source Classification | Technical-Derived, Organizational |
| Source | NFRC-06, CON-06, ODR-05, Software Engineering Semester Project Guidelines |
| Rationale | Enable reproducible application startup, demonstration, evaluation, and persistence |
| Priority | Must Have |
| Dependencies | Docker configuration, supported runtime, persistent SQLite storage, documented startup procedure |
| Related User Requirements | UR-01–08 |
| Related System Requirements | Application-wide |
| Related Business Rules | BR-11, BR-12, BR-17 |
| Status | Draft |
| Version | 1.0 |
| Verification Method | Clean Deployment Test, Smoke Test |

#### Observable Measures

| Metric | Acceptance Threshold |
|---|---|
| Independent Clean Deployment Attempts | At least 2 |
| Successful Clean Deployments | 2 of 2 |
| Deployment Smoke Test Pass Rate | 100% |
| Application Readiness Time | At most 60 seconds after container startup |
| Manual Source Code Modifications Required | 0 |
| Host .NET SDK Required for Container Execution | No |
| Persistent Records Lost During Ordinary Container Restart | 0 |

The readiness threshold excludes initial image download and image build duration.

Image download and build durations may depend on network conditions and shall be recorded separately.

#### Deployment Requirements

The project shall provide:

- A Dockerfile.
- Docker Compose configuration or an equivalent reproducible container startup configuration.
- Documented environment configuration.
- Persistent SQLite storage configuration.
- A documented database initialization procedure.
- Synthetic demonstration data or a reproducible seed mechanism.
- A documented application access URL.
- Application readiness verification.
- A documented shutdown and restart procedure.

Deployment shall not require source code modification for ordinary local configuration.

Sensitive values shall not be embedded in the repository or container image.

#### Clean Deployment Procedure

Each independent deployment verification shall begin with a clean application deployment environment.

The procedure shall include:

1. Obtain the specified source revision.
2. Confirm the required container runtime is available.
3. Apply documented environment configuration.
4. Build or obtain the application container image.
5. Start the application using the documented command.
6. Initialize or migrate the SQLite database.
7. Verify application readiness.
8. Execute the defined smoke tests.
9. Restart the application container while preserving the database volume.
10. Verify that committed records remain available.

Clean deployment verification shall not depend on a previously initialized application database.

A deliberately removed persistent volume is outside the ordinary restart persistence guarantee.

#### Deployment Smoke Tests

| Test ID | Smoke Test | Expected Result |
|---|---|---|
| DEP-01 | Start the application container | Container starts successfully |
| DEP-02 | Verify application readiness | Application becomes reachable within 60 seconds |
| DEP-03 | Authenticate using a valid demonstration account | Authentication succeeds |
| DEP-04 | Create and retrieve a valid ticket | Ticket persisted and available |
| DEP-05 | Perform an authorized technician assignment | Ticket enters Assigned status |
| DEP-06 | Access the operational dashboard | Authorized dashboard retrieval succeeds |
| DEP-07 | Restart container while retaining persistent storage | Previously committed ticket remains available |

#### Acceptance Criteria

- AC-NFR-06-01: Two independent clean deployments succeed using the documented procedure.
- AC-NFR-06-02: The application becomes ready within 60 seconds after container startup.
- AC-NFR-06-03: All seven deployment smoke tests pass in each clean deployment verification.
- AC-NFR-06-04: No manual source code modifications are required.
- AC-NFR-06-05: Container execution does not require a host .NET SDK installation.
- AC-NFR-06-06: Ordinary container restart preserves committed ticket information.
- AC-NFR-06-07: Deployment instructions identify the tested source revision, prerequisites, configuration, and commands.

#### Verification Evidence

- Dockerfile.
- Docker Compose configuration.
- Deployment guide.
- Container image and runtime information.
- Actual deployment execution logs.
- Application readiness measurements.
- Smoke test results.
- Database persistence verification.
- Tested Git revision.

The defined deployment requirement concerns reproducible operation on a supported Docker environment.

Compatibility with every operating system, processor architecture, or production infrastructure is not claimed.

#### Verification Reference

NVT-06 – Reproducible Deployment Verification.

## 13. Operational Data Requirements

The following operational data requirements and domain value definitions are retained from CIHD-DOC-004 and CIHD-DOC-005.

These definitions describe required operational information rather than an implemented physical database schema.

Detailed entity relationships and persistence design shall be established through UML modeling and subsequent technical design.

### 13.1 Operational Data Elements

Source: CIHD-DOC-005, Section 7.

#### 13.1.1 User Information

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

#### 13.1.2 Ticket Information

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

#### 13.1.3 Ticket History Information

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

### 13.2 Domain Value Definitions

Source: CIHD-DOC-004, Section 6.

#### 13.2.1 Ticket Categories

| Category | Description | Example |
|---|---|---|
| Network & Connectivity | Network and connectivity incidents | Eduroam connection failure |
| Hardware & Peripherals | Physical equipment incidents | Printer malfunction |
| Software & Licensing | Software and licensing incidents | MATLAB activation problem |
| Account & Access | Authentication and access incidents | Institutional account access issue |
| Classroom / AV Systems | Classroom technology incidents | Projector failure |
| Other / General | Other technical support requests | General technical inquiry |

Exactly one category shall be selected when a ticket is created.

#### 13.2.2 Ticket Priorities

| Priority | Relative Rank | Description |
|---|---|---|
| Low | 1 | Minor issue with limited operational impact |
| Medium | 2 | Issue affecting normal activities with an available workaround |
| High | 3 | Significant issue preventing important individual activities |
| Critical | 4 | Major service interruption affecting multiple users or active teaching |

The numerical ranks represent relative ordering.

They do not represent different SLA durations in the initial baseline.

#### 13.2.3 Ticket Impact Levels

| Impact | Description |
|---|---|
| Individual | The incident affects one requester |
| Multiple Users | The incident affects several users or a shared resource |
| Teaching or Service Disruption | The incident interrupts active teaching or an important service |

Impact and priority shall remain separate domain concepts.

The requester provides impact information.

The coordinator determines priority.

#### 13.2.4 Initial Validation Parameters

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

### 13.3 Input Validation Boundary Analysis

Source: CIHD-DOC-004, Section 14.

#### 13.3.1 Ticket Title

| Input Length After Trimming | Expected Result |
|---|---|
| 0 | Invalid |
| 4 | Invalid |
| 5 | Valid |
| 6 | Valid |
| 99 | Valid |
| 100 | Valid |
| 101 | Invalid |

#### 13.3.2 Ticket Description

| Input Length After Trimming | Expected Result |
|---|---|
| 0 | Invalid |
| 19 | Invalid |
| 20 | Valid |
| 21 | Valid |
| 1999 | Valid |
| 2000 | Valid |
| 2001 | Invalid |

#### 13.3.3 Ticket Location

| Input Length After Trimming | Expected Result |
|---|---|
| 0 | Invalid |
| 1 | Valid |
| 2 | Valid |
| 199 | Valid |
| 200 | Valid |
| 201 | Invalid |

#### 13.3.4 Resolution Note

| Non-Whitespace Character Count | Expected Result |
|---|---|
| 0 | Invalid |
| 19 | Invalid |
| 20 | Valid |
| 21 | Valid |

A note containing nineteen non-whitespace characters and additional spaces shall remain invalid.

A note containing twenty non-whitespace characters and additional spaces shall satisfy the minimum length condition.

#### 13.3.5 Equivalence Partitions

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

## 14. Authorization and Access Control

The authorization rules and operational permission matrix are retained from CIHD-DOC-004, Section 7.

Source: [Business Rules Specification](business-rules.md).

Role-based authorization shall be evaluated together with the applicable account status, ticket relationship, lifecycle state, and operation-specific conditions.

### 14.1 Application Roles

| Role | Operational Responsibility |
|---|---|
| Requester | Submit tickets, track personal tickets, confirm resolution, and reopen eligible tickets |
| Technician | Investigate assigned tickets, start work, and document resolutions |
| Coordinator | Classify, prioritize, assign, reassign, and monitor tickets |

The IT Department Manager remains an indirect stakeholder and does not require a separate application role or interface in the initial MVP.

The initial system uses one operational role per account.

Multiple-role authorization and role inheritance are deferred.

### 14.2 Authorization Matrix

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

### 14.3 Unauthorized Access Behavior

Unauthenticated access shall be rejected or redirected to authentication as appropriate.

Authenticated users attempting prohibited operations shall receive an authorization error.

Restricted ticket information shall not be disclosed through error messages, direct URLs, or unauthorized requests.

No business data shall be modified by unauthorized operations.

## 15. Ticket Lifecycle and State Transitions

The following sections preserve the existing operational state model, assignment policies, deadline calculations, concurrency requirements, dashboard behavior, and logical error outcomes.

Source: [Business Rules Specification](business-rules.md).

The textual specifications remain authoritative for mandatory behavior. Subsequent UML diagrams shall remain consistent with these specifications.

### 15.1 Ticket State Model

Source: CIHD-DOC-004, Section 9.

#### 15.1.1 State Definitions

| State | Description |
|---|---|
| Open | A valid ticket has been created but no technician has been assigned |
| Assigned | An eligible technician has been assigned |
| In Progress | The assigned technician has started investigating the problem |
| Resolved | A technical solution has been recorded and requester confirmation is pending |
| Closed | The requester has confirmed resolution and completed the ticket |

#### 15.1.2 Normal Lifecycle

Open → Assigned → In Progress → Resolved → Closed

#### 15.1.3 Alternative Lifecycle

Resolved → In Progress

The alternative transition represents an authorized reopening operation.

#### 15.1.4 State Transition Table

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

#### 15.1.5 State Transition Matrix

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

#### 15.1.6 State Invariants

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

### 15.2 Technician Assignment and Reassignment

Source: CIHD-DOC-004, Section 8.

#### 15.2.1 Initial Assignment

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

#### 15.2.2 Standard Reassignment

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

#### 15.2.3 Inactive Technician Recovery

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

#### 15.2.4 Assignment Concurrency

If two coordinators attempt conflicting assignments against the same ticket version, only one update shall succeed.

The other operation shall receive a concurrency conflict result.

The unsuccessful operation shall not overwrite the successful assignment or create an additional successful assignment history entry.

### 15.3 Response Deadline and Reopening Calculations

Source: CIHD-DOC-004, Section 10.

#### 15.3.1 Initial Response Deadline

The initial response deadline shall be calculated as:

ResponseDeadlineUtc = CreatedAtUtc + 24 hours

All four priority levels use the same 24-hour duration in the initial baseline.

#### 15.3.2 Currently Overdue Calculation

A ticket is currently overdue when:

InitialResponseAtUtc is null

AND

CurrentTimeUtc > ResponseDeadlineUtc

Equivalent logical expression:

IsCurrentlyOverdue = (InitialResponseAtUtc == null) AND (CurrentTimeUtc > ResponseDeadlineUtc)

#### 15.3.3 Response Outcome Classification

| Condition | Response Outcome |
|---|---|
| No response and current time is at or before deadline | Awaiting Response |
| No response and current time is after deadline | Overdue |
| Response timestamp is at or before deadline | On Time |
| Response timestamp is after deadline | Late |

Currently overdue and historical late-response classification are separate concepts.

A late response clears the currently overdue condition but remains classified as Late.

#### 15.3.4 Reopening Deadline

The reopening deadline shall be calculated as:

ReopenDeadlineUtc = LatestResolvedAtUtc + 72 hours

The timing condition is satisfied when:

CurrentTimeUtc >= LatestResolvedAtUtc

AND

CurrentTimeUtc <= ReopenDeadlineUtc

The timing condition alone does not authorize reopening.

All conditions defined by BR-16 must also be satisfied.

#### 15.3.5 Time Calculation Examples

| Example | Value |
|---|---|
| Ticket Creation | 2026-11-12 09:00:00 UTC |
| Initial Response Deadline | 2026-11-13 09:00:00 UTC |
| Latest Resolution | 2026-11-13 14:00:00 UTC |
| Reopening Deadline | 2026-11-16 14:00:00 UTC |

These timestamps are illustrative test data, not actual project activity records.

#### 15.3.6 Response Deadline Boundary Conditions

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

#### 15.3.7 Reopening Boundary Conditions

| Time Since Latest Resolution | Timing Condition |
|---|---|
| Negative elapsed time | Invalid |
| 0 hours | Valid |
| 71 hours, 59 minutes, 59 seconds | Valid |
| Exactly 72 hours | Valid |
| 72 hours and 1 second | Invalid |
| More than 72 hours | Invalid |

These conditions assume that all other reopening guards are satisfied.

#### 15.3.8 Controlled Clock Requirement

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

### 15.4 Concurrency and Transaction Rules

Source: CIHD-DOC-004, Section 13.

#### 15.4.1 Optimistic Concurrency

Each ticket shall have a concurrency version.

The initial version shall be established when the ticket is created.

Every successful ticket modification shall update the version.

An update request shall include the expected ticket version.

If the expected version differs from the stored version, the operation shall be rejected.

#### 15.4.2 Competing Technician Assignments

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

#### 15.4.3 Competing Closure and Reopening

**Initial Condition**

A ticket is Resolved and eligible for reopening.

Two requests based on the same ticket version attempt closure and reopening.

**Expected Behavior**

Exactly one operation succeeds.

The other operation is rejected because the original ticket version is no longer current or because the resulting state does not permit the requested operation.

The ticket shall not simultaneously become Closed and In Progress.

#### 15.4.4 Atomic Persistence

Ticket modifications and associated successful-operation history entries shall be persisted within one atomic database operation or transaction.

If persistence fails, the transaction shall be rolled back.

A successful ticket change without its required history record shall not be permitted.

A history record for a ticket change that was not successfully persisted shall not be permitted.

#### 15.4.5 Technical Implementation Direction

The application will use Entity Framework Core and SQLite.

An application-managed concurrency token shall be used to support optimistic concurrency.

A database-generated SQL Server rowversion shall not be assumed to be available in SQLite.

The exact concurrency token implementation and transaction behavior will be verified during development and integration testing.

### 15.5 Dashboard Business Rules

Source: CIHD-DOC-004, Section 12.

#### 15.5.1 Dashboard Authorization

The operational dashboard shall be accessible only to authenticated active coordinators.

Requesters and technicians shall not receive coordinator-specific dashboard data.

#### 15.5.2 Ticket Status Counts

The dashboard shall display ticket counts for:

- Open.
- Assigned.
- In Progress.
- Resolved.
- Closed.

Each ticket shall contribute to exactly one lifecycle status count.

Empty result sets shall display zero.

#### 15.5.3 Priority Counts

The dashboard shall display ticket counts grouped by:

- Low.
- Medium.
- High.
- Critical.

Each ticket shall contribute to exactly one priority count.

#### 15.5.4 High and Critical Ticket Visibility

The dashboard shall identify unresolved High and Critical tickets.

An unresolved ticket is defined as a ticket in Open, Assigned, or In Progress status.

Critical tickets shall be displayed before High tickets.

Tickets with equal priority shall be ordered by creation timestamp, oldest first.

Ticket identifier shall be used as a stable tie-breaker when necessary.

Resolved and Closed tickets shall not appear in this unresolved-priority list.

#### 15.5.5 Technician Workload

A technician's active workload shall equal the number of tickets currently assigned to that technician in Assigned or In Progress status.

Resolved and Closed tickets shall not contribute to the active workload count.

Inactive technicians with outstanding active assignments shall remain visible to support reassignment decisions.

A technician without active assignments shall have a workload count of zero.

#### 15.5.6 Overdue Ticket Monitoring

The dashboard shall display currently overdue tickets according to BR-10 and BR-21.

Overdue calculations shall use the current clock without modifying ticket lifecycle states.

A ticket with a recorded initial response shall not be included in the currently overdue list, even when its historical response outcome is Late.

#### 15.5.7 Dashboard Data Integrity

Dashboard operations shall be read-only.

Opening or refreshing the dashboard shall not:

- Modify ticket status.
- Change technician assignments.
- Reset response deadlines.
- Create ticket history entries.
- Modify ticket record versions.

Advanced service performance reporting remains outside the initial dashboard scope.

### 15.6 Error and Exception Handling

Source: CIHD-DOC-004, Section 16.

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

## 16. Form-Based Operation Specifications

Two rule-intensive operations are specified using the existing form-based specification approach.

The original operation identifiers, preconditions, processing rules, postconditions, failure conditions, and related requirements are retained.

Source: CIHD-DOC-004, Section 15.

The following rule-intensive operation specifications provide an initial basis for the formal SRS.

### 16.1 FS-01 – Assign Technician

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

### 16.2 FS-02 – Reopen Ticket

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

The corresponding formal system requirements are maintained in SRS Section 10 and CIHD-DOC-005, Section 5. Additional form-based requirement attributes and verification references are maintained in CIHD-DOC-005, Section 10.

## 17. Decision Table

The following reduced decision table preserves the existing ticket reopening conditions, rejection outcomes, evaluation order, and verification candidates.

Source: CIHD-DOC-004, Section 11.

The table is referenced as DT-01 in CIHD-DOC-005, Section 11.1.

The DT-01 through DT-07 identifiers appearing in the verification case register below identify decision table test candidates in CIHD-DOC-004.

These identifiers are retained in their original source contexts.

### 17.1 Decision Table Objective

Ticket reopening depends on multiple simultaneous authorization, state, timing, eligibility, and concurrency conditions.

A reduced decision table is used to define the expected result for each relevant condition combination.

### 17.2 Conditions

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

### 17.3 Actions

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

### 17.4 Reduced Decision Table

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

### 17.5 Decision Table Verification Cases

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

## 18. Operational Scenarios

The following five operational scenarios are retained from CIHD-DOC-003, Section 5.

Source: [Requirements Elicitation](requirements-elicitation.md).

These scenarios support requirements analysis, UML modeling, acceptance test design, and verification planning.

Scenario narratives remain existing analysis artifacts rather than evidence of completed product execution.

Where a scenario requires clarification, the formal business rules and system requirements shall be consulted and any discrepancy shall be recorded explicitly.

### 18.1 EL-SC-01 – Successful Ticket Creation

**Primary Actor:** Requester (STK-01)

**Related Stakeholder Needs:** SN-01, SN-02, SN-03

**Related Interview Findings:** INT-F01, INT-F02, INT-F03, INT-F16

**Preconditions**

- The requester has an active authenticated account.
- Predefined ticket categories are available.

**Normal Flow**

1. The requester opens the ticket creation page.
2. The requester enters a short ticket title.
3. The requester enters a detailed problem description.
4. The requester selects one of the six supported categories.
5. The requester provides the relevant location or remote-support context.
6. The requester selects the operational impact.
7. The system obtains requester identity from the authenticated account.
8. The system validates the submitted information.
9. The system generates a unique ticket identifier.
10. The system assigns Open status and Medium default priority.
11. The system records the creation timestamp.
12. The initial response deadline is calculated.
13. The ticket is stored.
14. The requester receives confirmation.

**Alternative Flows**

- Invalid title length results in rejection.
- A description shorter than the minimum permitted length results in rejection.
- An unsupported category results in rejection.
- Missing location or impact information results in rejection.
- Unauthorized requests are rejected.
- No ticket is created if validation fails.

**Postconditions**

- One valid ticket exists in Open status.
- The ticket is associated with its requester.
- The ticket contains valid classification and impact information.
- The ticket has a creation timestamp and response deadline.

**Derived Requirements**

FRC-01, FRC-02, FRC-03, FRC-04, FRC-05, FRC-15, FRC-17.

### 18.2 EL-SC-02 – Ticket Prioritization and Assignment

**Primary Actor:** Help Desk Coordinator (STK-03)

**Supporting Actor:** IT Technician (STK-02)

**Related Stakeholder Needs:** SN-04, SN-07, SN-08

**Related Interview Findings:** INT-F07, INT-F09, INT-F10, INT-F11, INT-F12

**Preconditions**

- The coordinator is authenticated.
- An Open ticket exists.
- At least one eligible technician account exists.

**Normal Flow**

1. The coordinator opens the ticket details.
2. The coordinator reviews the reported issue, location, category, and impact.
3. The coordinator selects an appropriate priority.
4. The coordinator selects an active technician.
5. The system verifies the coordinator's permissions.
6. The system validates the technician's role and account status.
7. The system verifies that the ticket state permits assignment.
8. The system validates the current record version.
9. The ticket is assigned to the selected technician.
10. The ticket status changes to Assigned.
11. Assignment information is recorded in the ticket history.

**Alternative Flows**

- Assignment to an inactive technician is rejected.
- Assignment to a user without the Technician role is rejected.
- Unauthorized assignment requests are rejected.
- Invalid ticket states prevent assignment.
- Stale ticket updates are rejected.

**Concurrent Activity**

If two conflicting assignment operations use the same original ticket version, only the first successful update is accepted.

The second operation must refresh the ticket information and be re-evaluated.

**Postconditions**

- The ticket has exactly one assigned technician.
- The ticket is in Assigned status.
- Assignment history is preserved.
- The original response deadline remains unchanged.

**Derived Requirements**

FRC-06, FRC-07, FRC-08, FRC-13, FRC-14, FRC-17, FRC-18.

### 18.3 EL-SC-03 – Ticket Resolution and Closure

**Primary Actor:** IT Technician (STK-02)

**Supporting Actor:** Requester (STK-01)

**Related Stakeholder Needs:** SN-02, SN-05, SN-06

**Related Interview Findings:** INT-F04, INT-F05, INT-F06, INT-F08

**Preconditions**

- The ticket is in Assigned status.
- The assigned technician has an active authenticated account.

**Normal Flow**

1. The technician opens the assigned ticket.
2. The technician changes the status to In Progress.
3. The system records the initial response timestamp if it has not previously been recorded.
4. The technician investigates the reported technical problem.
5. The technician enters a resolution note.
6. The system validates the resolution note.
7. The ticket status changes to Resolved.
8. The resolution timestamp is recorded.
9. The requester reviews the resolution.
10. The requester confirms that the problem has been fixed.
11. The requester closes the ticket.

**Alternative Flows**

- A resolution note containing fewer than 20 non-whitespace characters is rejected.
- Unauthorized technicians cannot resolve the ticket.
- The requester may reopen an eligible Resolved ticket if the problem persists.
- Reopening returns the ticket to In Progress.
- Reopening after the permitted time limit is rejected.
- Closed tickets cannot be reopened.
- If the assigned technician is inactive, the coordinator must correct the assignment before reopening.

**Concurrent Activity**

If ticket closure and reopening are requested simultaneously using the same record version, only one operation succeeds.

The second operation must be re-evaluated against the current ticket state.

**Postconditions**

- The ticket is Closed after requester confirmation or In Progress after successful reopening.
- Resolution information is preserved.
- Significant status changes are recorded.
- The original initial response timestamp remains unchanged.

**Derived Requirements**

FRC-09, FRC-10, FRC-11, FRC-12, FRC-13, FRC-14, FRC-15, FRC-17.

### 18.4 EL-SC-04 – Invalid or Unauthorized Operation

**Primary Actor:** Authenticated User

**Related Stakeholder Needs:** SN-03, SN-05, SN-12

**Related Interview Findings:** INT-F06, INT-F07, INT-F16

**Preconditions**

- A support ticket exists.
- A user attempts an unauthorized or invalid operation.

**Normal Flow**

1. The user submits a ticket operation.
2. The system validates authentication.
3. The system checks the user's role.
4. The system checks the user's relationship to the ticket.
5. The system validates the requested operation.
6. The system validates the ticket's current status and record version.
7. The system identifies an authorization, validation, or concurrency violation.
8. The operation is rejected.
9. The system returns an appropriate error message.

**Example Invalid Operations**

- A requester attempts to assign a technician.
- A technician attempts to modify another technician's ticket.
- A technician attempts to modify ticket priority.
- A user attempts a direct Open-to-Resolved transition.
- A technician attempts to resolve a ticket without a valid resolution note.
- A requester attempts to access another requester's ticket.
- A user attempts to submit a stale update.

**Postconditions**

- The original ticket information remains unchanged.
- No successful transition event is recorded.
- Restricted information is not disclosed.
- Data integrity is preserved.

**Derived Requirements**

FRC-09, FRC-14, FRC-17.

### 18.5 EL-SC-05 – Service Dashboard and Deadline Monitoring

**Primary Actor:** Help Desk Coordinator (STK-03)

**Related Stakeholder:** IT Department Manager (STK-04)

**Related Stakeholder Needs:** SN-09, SN-10, SN-11

**Related Interview Findings:** INT-F13, INT-F14, INT-F15

**Preconditions**

- The coordinator is authenticated.
- Support tickets exist.
- Creation timestamps and response deadline information are available.

**Normal Flow**

1. The coordinator opens the dashboard.
2. The system retrieves relevant tickets.
3. The system evaluates current ticket statuses.
4. The system evaluates ticket priority levels.
5. The system evaluates initial response timestamps.
6. The system identifies tickets whose response deadlines have passed without a qualifying response.
7. Overdue information is displayed as an independent flag.
8. Ticket counts by status and priority are displayed.
9. High and Critical unresolved tickets are displayed prominently.
10. Active technician workloads are displayed.

**Alternative Flows and Boundary Conditions**

- Empty result sets display zero counts.
- A ticket without an initial response is not overdue at the exact deadline.
- A ticket without an initial response becomes overdue immediately after the deadline.
- An initial response recorded exactly at the deadline is considered on time.
- A late initial response removes the current overdue flag while preserving the late-response outcome.
- Overdue evaluation does not modify the ticket lifecycle status.
- Unauthorized users cannot access coordinator-specific dashboard information.

**Postconditions**

- The coordinator receives current operational information.
- Overdue requests and critical incidents can be identified.
- Technician workloads can be evaluated.
- Ticket lifecycle states remain unchanged.

**Derived Requirements**

FRC-14, FRC-15, FRC-16.

### 18.6 Operational Scenario Traceability

Source: CIHD-DOC-005, Section 12.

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

## 19. System Models and UML References

### 19.1 Modeling Purpose

The UML models shall describe the system boundary, operational actors, core domain concepts, significant interactions, and ticket lifecycle.

The models shall complement rather than replace textual requirements, business rules, acceptance criteria, and verification specifications.

Draw.io and PlantUML are the selected modeling technologies.

Draw.io is used for the use case, domain class and ticket
state machine models. PlantUML is retained for both sequence
diagrams. Each model has an editable source and a rendered
SVG representation.

### 19.2 Required UML Model Register

| ID | Model | Related Requirements | Editable Source | Rendered Diagram | Status |
|---|---|---|---|---|---|
| UML-01 | Use Case Diagram | UR-01 through UR-08 | [Draw.io](uml/use-case.drawio) | [SVG](uml/use-case.svg) | Prepared and reviewed |
| UML-02 | Domain Class Diagram | SR-04, SR-08, SR-09, SR-18, SR-19 | [Draw.io](uml/domain-class.drawio) | [SVG](uml/domain-class.svg) | Prepared and reviewed |
| UML-03 | Technician Assignment Sequence | SR-02, SR-08, SR-10, SR-18, SR-19 | [PlantUML](uml/sequence-assignment.puml) | [SVG](uml/sequence-assignment.svg) | Prepared and reviewed |
| UML-04 | Ticket Reopening Sequence | SR-02, SR-09, SR-14, SR-18, SR-19, SR-23 | [PlantUML](uml/sequence-reopening.puml) | [SVG](uml/sequence-reopening.svg) | Prepared and reviewed |
| UML-05 | Ticket State Machine Diagram | SR-10 through SR-14, BR-07, BR-09, BR-16 | [Draw.io](uml/ticket-state-machine.drawio) | [SVG](uml/ticket-state-machine.svg) | Prepared and reviewed |

The listed requirement references retain the initial
modeling coverage established in SRS version 1.0.

Detailed model descriptions, additional traceability references,
modeling decisions, review findings and verification evidence
are maintained in
[CIHD-DOC-014 - UML System Models](uml-system-models.md).

Model references do not establish complete requirements
verification or successful implementation.

### 19.3 Modeling Constraints

The UML models shall:

- Identify the application boundary and operational actors.
- Represent the relevant domain concepts and relationships.
- Include meaningful relationship multiplicities where applicable.
- Represent significant interactions and alternative or failure paths.
- Remain consistent with existing authorization and lifecycle requirements.
- Represent applicable time-dependent and concurrency conditions.
- Avoid unnecessary framework implementation details.
- Preserve traceability to the corresponding requirement and business rule identifiers.

### 19.4 Model Completion and Validation

All five required UML models have been prepared under CIHD-14.

At the 2026-12-08 verification checkpoint, the author
successfully executed the model inventory, XML validation,
sequence structure checks and export hash comparisons.

Visual layout review and AI-assisted technical self-review
have been performed. The corresponding review findings,
corrections and verification limitations are recorded in
CIHD-DOC-014.

The modeling technology adjustment and diagram preparation
do not introduce normative changes to existing requirements,
business rules or acceptance criteria.

Independent requirements review, formal baseline approval
and product verification remain pending.

## 20. Requirements Traceability

### Traceability Scope

This section consolidates existing source mappings without claiming completion of the comprehensive Requirements Traceability Matrix.

Existing identifiers and relationships shall remain stable.

Any mapping discrepancy identified during review shall be recorded and resolved explicitly.

### 20.1 Stakeholder-to-Requirement Traceability

Source: CIHD-DOC-005, Section 16.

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

### 20.2 User-to-System Requirements Traceability

Source: CIHD-DOC-005, Section 13.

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

### 20.3 Functional Requirement Candidate Traceability

Source: CIHD-DOC-005, Section 14.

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

### 20.4 Business Rule Traceability

Source: CIHD-DOC-005, Section 15.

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

### 20.5 Requirements-to-Backlog Traceability

Source: CIHD-DOC-007, Section 17.

#### 20.5.1 User Requirement Mapping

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

#### 20.5.2 Functional System Requirement Mapping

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

#### 20.5.3 Non-Functional Requirement Mapping

| Non-Functional Requirement | Primary Quality Task | Representative Product Stories |
|---|---|---|
| NFR-01 | QT-01 | US-03, US-04, US-13, US-14 |
| NFR-02 | QT-02 | US-01–US-11, US-13, US-14 |
| NFR-03 | QT-03 | US-03, US-05–US-12 |
| NFR-04 | QT-04 | US-03, US-04, US-06, US-09–US-11, US-13, US-14 |
| NFR-05 | QT-05 | US-03, US-05–US-09, US-11, US-12, US-14 |
| NFR-06 | QT-06 | Application-wide |

All six non-functional requirements have planned implementation and verification activities.

#### 20.5.4 Business Rule Mapping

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

### 20.6 Non-Functional Requirements Traceability

Detailed non-functional requirement mappings are retained in CIHD-DOC-006, Sections 7 through 10.

Source: [Non-Functional Requirements Specification](non-functional-requirements.md).

These mappings connect non-functional requirement candidates, stakeholder needs, functional requirements, and business rules to the measurable quality requirements.

### 20.7 Comprehensive Traceability Matrix

The subsequent Requirements Traceability Matrix shall extend existing relationships to include applicable:

- UML models.
- Jira development work items.
- Acceptance criteria.
- Automated tests.
- Implementation revisions.
- Requirements changes.
- Verification results.
- Release evidence.

Planned relationships shall remain distinguishable from verified implementation and test evidence.

## 21. Acceptance Criteria and Verification Strategy

### 21.1 Verification Scope

The acceptance criteria defined in SRS Sections 9, 10, and 12 are retained from the authoritative source specifications.

| Acceptance Criteria Group | Quantity |
|---|---:|
| User and Functional System Requirement Criteria | 184 |
| Non-Functional Requirement Criteria | 40 |
| Total Product Requirement Criteria | 224 |

Verification activities shall evaluate normal operations, invalid input, authorization, boundary conditions, lifecycle transitions, concurrency, persistence, and measurable quality attributes.

The existing criteria and verification candidates remain planned until corresponding execution evidence becomes available.

### 21.2 Requirements Verification Matrix

Source: CIHD-DOC-005, Section 18.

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

### 21.3 Acceptance Test Candidates

Source: CIHD-DOC-005, Section 19.

#### 21.3.1 AT-01 – Complete Ticket Submission Workflow

**Related Requirements:** UR-01, UR-02, UR-03, SR-01–05, SR-15, SR-18.

**Given**

An active requester has authenticated successfully.

**When**

The requester submits a ticket containing a valid title, description, category, location, and impact level.

**Then**

The system creates one uniquely identified ticket with Open status and Medium priority.

The ticket belongs to the authenticated requester, has no assigned technician, and has an initial response deadline of 24 elapsed hours.

The requester can retrieve the ticket through their personal ticket list.

#### 21.3.2 AT-02 – Complete Technician Assignment and Resolution Workflow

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

#### 21.3.3 AT-03 – Requester Closure and Reopening Workflow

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

#### 21.3.4 AT-04 – Operational Dashboard Workflow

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

#### 21.3.5 AT-05 – Unauthorized Operation Rejection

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

### 21.4 Business Rule Verification Plan

Source: CIHD-DOC-004, Section 18.

#### 21.4.1 Preliminary Verification Cases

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

#### 21.4.2 Business Rule Verification Coverage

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

#### 21.4.3 Planned TDD Focus Areas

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

### 21.5 Non-Functional Verification Test Register

Source: CIHD-DOC-006, Section 11.

| Verification ID | Requirement | Verification Activity | Primary Evidence |
|---|---|---|---|
| NVT-01 | NFR-01 | Performance Load Test | Load test script and measurement report |
| NVT-02 | NFR-02 | Security Verification | Security tests and configuration inspection |
| NVT-03 | NFR-03 | Reliability and Concurrency Verification | Integration tests and database assertions |
| NVT-04 | NFR-04 | Task-Based Usability Evaluation | Actual participant evaluation records |
| NVT-05 | NFR-05 | Maintainability and Testability Verification | Automated tests and coverage report |
| NVT-06 | NFR-06 | Reproducible Deployment Verification | Deployment logs and smoke test results |

All six formal non-functional requirements have planned verification activities.

### 21.6 Test-Driven Development Planning

Source: CIHD-DOC-007, Section 19.

#### 21.6.1 Representative TDD Cycles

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

#### 21.6.2 Continuous Verification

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

### 21.7 Verification Evidence and Result Recording

Verification activities shall preserve the actual:

- Tested source revision.
- Requirement and work item identifiers.
- Test configuration and environment.
- Expected and observed outcomes.
- Execution date and time.
- Pass or fail result.
- Relevant test reports and CI records.
- Identified defects and limitations.

The non-functional verification execution plan and result recording procedure remain defined in CIHD-DOC-006, Sections 12 and 13.

### 21.8 Current Verification Status

The existing infrastructure tests and CI results demonstrate the initial technical foundation.

They do not constitute completed product-specific TDD cycles, operational acceptance tests, or non-functional requirement compliance measurements.

No product requirement is marked Implemented or Verified solely because the corresponding specification, verification candidate, or development backlog item exists.

The actual product verification results shall be recorded during subsequent development and quality verification activities.

## 22. Organizational Development Requirements

Organizational development requirements define mandatory software engineering, verification, and project management practices.

They remain distinct from user-visible product functionality.

### 22.1 Organizational Requirement Register

Source: CIHD-DOC-005, Section 20.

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

### 22.2 Organizational Quality Relationships

Source: CIHD-DOC-006, Section 16.

The following development requirements support the defined product quality objectives.

| Organizational Requirement | Related Quality Requirement |
|---|---|
| ODR-01 – Kanban Workflow and WIP Limits | General development consistency |
| ODR-02 – Test-Driven Development | NFR-03, NFR-05 |
| ODR-03 – Git Version Control | NFR-05, NFR-06 |
| ODR-04 – Continuous Integration | NFR-02, NFR-03, NFR-05 |
| ODR-05 – Reproducible Docker Deployment | NFR-06 |
| ODR-06 – Requirements Traceability | All non-functional requirements |
| ODR-07 – Requirements Change Management | All non-functional requirements |
| ODR-08 – Implementation Review | NFR-02, NFR-03, NFR-05 |

The organizational requirements define development and verification practices.

They are not counted as additional user-visible product functionality.

The 80% core business logic coverage target supports maintainability and testability but also reflects the course verification expectations.

### 22.3 Organizational Verification Status

The source requirement attributes are retained from the original specifications.

Actual satisfaction of each organizational requirement shall be evaluated using its applicable Jira, GitHub, test, CI, deployment, and review evidence.

The availability of development infrastructure does not establish completion of all organizational verification activities.

## 23. Assumptions, Dependencies and Constraints

The following assumptions, constraints, dependencies, design decisions, and risks are retained from the existing requirements engineering artifacts.

### 23.1 Requirements Assumptions and Constraints

Source: CIHD-DOC-005, Section 22.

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

### 23.2 Quality Assumptions and Constraints

Source: CIHD-DOC-006, Section 17.

| Assumption ID | Assumption or Constraint |
|---|---|
| QAS-01 | The initial deployment targets a supported local Docker environment. |
| QAS-02 | Performance measurements use synthetic data rather than production university information. |
| QAS-03 | Twenty concurrent virtual users provide a bounded project-level workload rather than a production capacity guarantee. |
| QAS-04 | SQLite is sufficient for the limited initial application scope. |
| QAS-05 | Local authentication is used instead of institutional identity integration. |
| QAS-06 | Representative usability participants will be available during acceptance evaluation. |
| QAS-07 | Core business logic coverage can be collected through supported .NET coverage tools. |
| QAS-08 | Persistent application storage is retained during ordinary container restarts. |
| QAS-09 | Performance measurements use documented resource allocation and consistent dataset preparation. |
| QAS-10 | Quality acceptance thresholds may be refined only through documented requirements review or change management. |

Quality assumptions shall be revisited when implementation or verification evidence indicates that an assumption is no longer valid.

### 23.3 Requirements Dependencies

Source: CIHD-DOC-005, Section 17.

#### 23.3.1 Capability Dependencies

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

#### 23.3.2 Cross-Cutting Requirements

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

#### 23.3.3 Dependency Interpretation

A dependency identifies functionality, data, or behavior required by another requirement.

Dependencies do not require all supporting functionality to be implemented as separate completed work items before test-first development begins.

Shared requirements may be developed incrementally alongside the first operation that requires them.

For example, ticket creation, initial deadline calculation, and creation history may be delivered within the same development increment.

### 23.4 Existing Business Rule Design Decisions

Source: CIHD-DOC-004, Section 20.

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

### 23.5 Requirements and Backlog Risks

Source: CIHD-DOC-007, Section 25.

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

### 23.6 Feasibility Considerations

The initial MVP is intentionally limited to a standalone web application with five connected operational capabilities.

Technical feasibility is supported by the selected .NET development stack, layered architecture, local authentication direction, SQLite persistence, and reproducible deployment approach.

The selected architecture avoids unnecessary external service dependencies and distributed system complexity.

The application shall use synthetic records rather than production university data.

Remaining implementation feasibility depends on development capacity, stakeholder validation, availability of representative evaluation participants, and successful verification of the selected technical mechanisms.

Technical assumptions shall not be treated as proven implementation outcomes until supported by execution evidence.

## 24. Deferred Requirements and Scope Exclusions

The following deferred requirements and change candidates are retained from CIHD-DOC-007, Section 7.

Source: [Requirements Prioritization and Initial Product Backlog](requirements-prioritization-and-backlog.md).

### 24.1 Deferred Feature Register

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

### 24.2 Planned Requirements Evolution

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

### 24.3 Additional Requirements Change Candidate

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

### 24.4 Scope Control

The deferred register supplements the initial scope exclusions defined in SRS Section 2.6.

Deferred capabilities shall not be introduced into the initial implementation without appropriate requirements review, scope evaluation, and an explicitly recorded decision.

The initial uniform response deadline, controlled ticket lifecycle, and requester-confirmed closure remain the applicable initial requirements.

## 25. Requirements Change Management

The requirements change management process preserves traceability between stakeholder needs, requirements, business rules, acceptance criteria, implementation, and verification evidence.

Source: CIHD-DOC-007, Section 22.

### 25.1 Change Process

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

### 25.2 Requirements Change Record Template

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

### 25.3 Baseline and Version Management

Changes occurring before formal baseline approval shall be treated as requirements refinements.

Changes occurring after formal baseline approval shall be recorded through the requirements change process.

Previously implemented requirements shall retain traceability to their historical versions.

The initial planned response policy shall be preserved in the baseline and corresponding tests before an approved priority-based policy replaces it.

No change candidate shall be represented as implemented or verified before the corresponding work is performed.

### 25.4 Initial Response Policy and Change Impact

Source: CIHD-DOC-005, Section 21.

#### 25.4.1 Initial Baseline

The initial baseline maintains a uniform 24-hour response deadline.

The requirements in this document preserve the initial rule defined in BR-17.

| Priority | Initial Deadline |
|---|---|
| Low | 24 hours |
| Medium | 24 hours |
| High | 24 hours |
| Critical | 24 hours |

#### 25.4.2 Future Change Candidate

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

#### 25.4.3 Deferred Requirements

The deferred requirement register is maintained in CIHD-DOC-003, Section 4.3.

Deferred requirements shall not be implemented without appropriate prioritization and scope evaluation.

Changes to the initial approved baseline shall be recorded using the project requirements change management process.

### 25.5 Non-Functional Requirements Change Management

Source: CIHD-DOC-006, Section 18.

Non-functional requirements may require revision when:

- Stakeholder expectations change.
- The application scope changes.
- Performance measurements identify limitations.
- Security verification identifies additional protection requirements.
- Reliability testing exposes new failure conditions.
- Usability evaluation identifies workflow difficulties.
- Deployment constraints change.
- New architecture decisions affect verification conditions.

Any approved modification shall identify:

- Affected NFR identifiers.
- Previous acceptance thresholds.
- Proposed acceptance thresholds.
- Source and rationale.
- Impact on implementation.
- Impact on functional requirements and business rules.
- Impact on automated tests.
- Required verification evidence.

Failed verification shall not automatically justify reducing an acceptance threshold.

The project shall evaluate the cause, feasibility, and stakeholder impact before approving a requirement change.

Changes to the priority-based response policy may also affect performance, reliability, usability, maintainability, and regression verification.

### 25.6 Requirements Change History

| Record | Current Status |
|---|---|
| Initial requirements refinements | Recorded in CIHD-DOC-003 and supporting specifications |
| Formal requirements baseline | Pending validation and independent review |
| CHG-CAND-01 | Deferred change candidate |
| CHG-CAND-02 | Candidate not approved |
| Approved post-baseline product changes | None recorded |
| Implemented post-baseline rule changes | None recorded |

The initial elicitation decisions are pre-baseline refinements rather than evidence of completed post-baseline requirements changes.

The semester project requires at least two meaningful requirements changes, including one change affecting an existing implemented rule.

Actual change requests, decisions, implementation revisions, and regression results shall be recorded as the project evolves.

For changes affecting implemented behavior, the evidence shall identify the original requirement and tests, the approved revised requirement, the corresponding test modifications, the implementation change, and the regression verification outcome.

Existing test expectations that become obsolete shall be identified explicitly.

## 26. Open Requirements Clarifications

The following consistency decisions and clarification records are retained from CIHD-DOC-005, Section 23.

### 26.1 Consistency Decisions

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

### 26.2 Remaining Clarifications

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

### 26.3 Integrated SRS Clarification Status

The source clarification register above is preserved as a historical requirements engineering record.

The following table records its treatment in the initial integrated SRS.

| Clarification ID | Current Status | Required Follow-Up |
|---|---|---|
| CLR-01 | Open | Confirm the recovery policy for a Resolved ticket whose assignee has lost Technician role eligibility |
| CLR-02 | Open | Evaluate whether a separate technical request-size constraint is required without inventing a domain maximum |
| CLR-03 | Open | Define user interface error messages and HTTP behavior while preserving logical rejection outcomes |
| CLR-04 | Addressed in specification | Retain the six measurable NFRs established in CIHD-DOC-006; actual quality verification remains pending |
| CLR-05 | Pending independent review | Complete formal requirements validation after the integrated SRS and required UML models are available |

### 26.4 Identified Source Consistency Issues

| Issue | Source References | Current Treatment |
|---|---|---|
| Recovery eligibility terminology | CIHD-DOC-004, BRD-09 and Section 8.3; CIHD-DOC-005, CLR-01 | Preserve the existing explicit inactive-technician recovery rule; do not extend it to role-ineligible assignees without clarification |
| Decision table identifier overlap | CIHD-DOC-004, Section 11.5; CIHD-DOC-005, Section 11.1 | Preserve the existing decision table and verification candidate identifiers within their source contexts; evaluate naming during traceability review |

No requirement modification or formal resolution is claimed for these issues.

Any accepted clarification that modifies an existing requirement or business rule shall be reflected in the corresponding authoritative source documents.

## 27. Requirements Validation and Review

### 27.1 Validation Objectives

Requirements validation shall evaluate whether the integrated specification represents the intended stakeholder needs and defines a consistent, feasible, understandable, and verifiable product.

The validation process shall evaluate the textual requirements together with the applicable business rules, operational scenarios, acceptance criteria, non-functional requirements, assumptions, and UML models.

### 27.2 Requirements Quality Evaluation Criteria

| Criterion | Evaluation Objective |
|---|---|
| Validity | Determine whether requirements address actual stakeholder needs and intended operational outcomes |
| Consistency | Identify contradictory statements, conditions, transitions, or expected results |
| Completeness | Evaluate coverage of the defined MVP, exceptions, constraints, and quality requirements |
| Realism | Evaluate feasibility within the selected technology, resources, and project scope |
| Verifiability | Confirm that required outcomes can be evaluated through observable verification conditions |
| Comprehensibility | Confirm that statements and domain terminology are clear and understandable |
| Traceability | Confirm that requirements can be connected to their sources and applicable verification activities |

### 27.3 Validation Techniques

The planned validation activities include:

- Structured requirements inspection.
- Cross-document consistency analysis.
- Stakeholder and independent reviewer feedback.
- Operational scenario walkthroughs.
- Acceptance test case generation.
- Decision table and boundary analysis.
- UML model consistency evaluation.
- Prototype evaluation when a representative prototype is available.

The validation process shall identify issues and resulting corrective actions rather than merely declare the requirements complete.

### 27.4 Technical Consistency Review

The CIHD-13 technical review shall evaluate the integrated SRS draft against:

- The original semester project guidelines.
- The existing requirements engineering specifications.
- The established business rules.
- The current architectural direction.
- Requirement identifiers and acceptance criteria.
- Source document integrity.
- Document structure and internal consistency.
- Explicitly recorded clarification and verification limitations.

| Attribute | Current Record |
|---|---|
| Review Type | AI-assisted technical documentation self-review |
| Reviewer | Kadir Altintas |
| Review Date | 2026-12-07 |
| Reviewed Document | CIHD-DOC-013 |
| Document Version | 1.0 |
| Source Baseline | 08e77bceef85677e27884875eb2db0f24b300f94 |
| Review Status | Completed |
| Review Result | Passed within the initial SRS drafting scope |
| Independent Review | Not performed |
| Formal Requirements Baseline Approval | Pending |

#### 27.4.1 Verification Results

| Verification Activity | Executed Checks | Passed | Failed |
|---|---:|---:|---:|
| Automated Technical Review | 49 | 49 | 0 |
| Additional Management Specification Review | 12 | 12 | 0 |
| Author Documentation Self-Review | 10 | 10 | 0 |
| Total | 71 | 71 | 0 |

The automated reviews were executed locally through PowerShell.

The author confirmed completion of the ten-item documentation self-review and reported no additional findings.

The total represents the sum of three review activities. Some checks overlap and shall not be interpreted as independent test coverage.

#### 27.4.2 Specification Integrity Results

| Verification Item | Observed Result |
|---|---|
| Verified Source Documents | 8 |
| Main SRS Sections | 31 |
| User Requirements | 8 |
| Functional System Requirements | 23 |
| Non-Functional Requirements | 6 |
| Total Formal Product Requirements | 37 |
| Business Rules | 22 |
| Product Requirement Acceptance Criteria | 224 |
| Duplicate Product Acceptance Criterion Identifiers | 0 |
| Missing Local Markdown File Links | 0 |
| Form-Based Specifications | 2 |
| Operational Scenarios | 5 |
| Decision Table Verification Candidates | 7 |
| Acceptance Test Candidates | 5 |
| Business Rule Verification Cases | 60 |
| Non-Functional Verification Tests | 6 |
| Documentation Corrections | 2 |
| Requirement Changes During Review | 0 |
| Business Rule Changes During Review | 0 |

The results were obtained through the document integration checks, automated documentation inspection, and additional management specification review.

The automated inspection confirmed that the imported source sections were present after normalization of Markdown heading depth, section numbering, and line endings.

The inspection does not establish full semantic correctness, product implementation, or successful execution of product verification candidates.

#### 27.4.3 Technical Review Findings

| Finding ID | Finding | Severity | Disposition | Status |
|---|---|---|---|---|
| RVF-01 | Ambiguity between inactive and role-ineligible technician recovery | Medium | Preserve the existing explicit rules and resolve through CLR-01 | Open |
| RVF-02 | Decision table and verification candidate identifier overlap | Low | Preserve source contexts and evaluate during traceability review | Pending |
| RVF-03 | Incorrect DOC-005 section reference in the form-based specification section | Low | Correct the functional system requirement reference to Section 5 and retain Section 10 as the additional form-based specification reference | Corrected |
| RVF-04 | Synchronization risk caused by integrated copies of source specifications | Medium | Update affected source documents and SRS content together during requirements change management | Documented |
| RVF-05 | Independent requirements review remains outstanding | Medium | Perform independent review after the required UML models have been prepared | Pending |
| RVF-06 | Jira hyperlink was not independently verified | Low | Remove the unverified URL and preserve the confirmed Jira work item identifier | Corrected |

#### 27.4.4 Corrective Actions

The following documentation corrections were applied and reported successfully by the local correction procedure:

- RVF-03: Corrected the inaccurate formal system requirements source reference in Section 16.
- RVF-06: Removed the unverified Jira URL in Section 31 while retaining the CIHD-13 work item identifier.

The correction procedure verified that the modifications were limited to the intended replacements.

No existing formal requirement or business rule was changed.

#### 27.4.5 Review Conclusion

The integrated SRS satisfies the reviewed initial drafting objectives of CIHD-13.

The source requirements, business rules, acceptance criteria, operational specifications, and management records have been consolidated without an identified unauthorized content change.

Outstanding clarification items and traceability concerns remain documented for subsequent evaluation.

The technical documentation self-review does not replace independent human requirements validation.

The SRS remains Draft, Version 1.0. Formal requirements baseline approval, UML model completion, product implementation, acceptance testing, and non-functional verification remain outside the completed review scope.

### 27.5 Independent Requirements Review

The formal independent requirements review shall take place after the integrated SRS and associated UML models have been prepared, as specified in CIHD-DOC-005, Section 24.5.

The review shall involve an actual independent participant, such as the course instructor, another team member external to the author's own work, or an agreed stakeholder role-player.

AI-assisted analysis and author self-review do not constitute independent human requirements review.

| Review Attribute | Current Record |
|---|---|
| Reviewer | Not yet recorded |
| Represented Role | Not yet recorded |
| Review Date | Not yet recorded |
| Reviewed Revision | Not yet recorded |
| Findings | Pending |
| Recommendations | Pending |
| Decisions | Pending |
| Corrective Actions | Pending |
| Follow-Up Verification | Pending |
| Formal Baseline Approval | Pending |

### 27.6 Requirements Review Finding Template

| Field | Description |
|---|---|
| Finding ID | Unique review finding identifier |
| Source | Actual review activity and reviewer |
| Affected Requirement | Relevant UR, SR, NFR, BR, or model identifier |
| Finding | Observed ambiguity, omission, inconsistency, or feasibility issue |
| Impact | Expected operational or verification consequence |
| Proposed Action | Recommended clarification or correction |
| Decision | Recorded disposition |
| Responsible Owner | Assigned person |
| Verification | Evidence that the correction was evaluated |
| Status | Current finding status |

### 27.7 Formal Baseline Approval Conditions

Formal baseline approval requires:

- Completion of the integrated requirements specification.
- Completion and consistency evaluation of the required UML models.
- Evaluation and documented disposition of outstanding clarifications.
- Completion of the required independent requirements review.
- Recorded review findings and resulting decisions.
- Correction or explicit disposition of identified blocking issues.
- Updated requirements traceability.
- Explicit baseline approval and version identification.

The SRS and formal product requirements remain Draft until the applicable approval conditions are satisfied.

Completion of CIHD-13 establishes preparation of the initial SRS draft, not completion of formal baseline approval.

## 28. Requirements Specification Summary

### 28.1 Integrated Requirements Inventory

| Artifact | Quantity | Status |
|---|---:|---|
| Core Operational Capabilities | 5 | Defined |
| Stakeholder Roles | 4 | Identified |
| Operational Application Actors | 3 | Defined |
| Stakeholder Needs | 12 | Identified |
| User Requirements | 8 | Draft |
| Functional System Requirements | 23 | Draft |
| Non-Functional Requirements | 6 | Draft |
| Total Formal Product Requirements | 37 | Draft |
| Formal Business Rules | 22 | Source definitions retained |
| User and System Requirement Acceptance Criteria | 184 | Planned verification |
| Non-Functional Requirement Acceptance Criteria | 40 | Planned verification |
| Total Product Requirement Acceptance Criteria | 224 | Planned verification |
| Organizational Development Requirements | 8 | Defined |
| Form-Based Specifications | 2 | Included |
| Reduced Decision Tables | 1 | Included |
| Decision Table Conditions | 6 | Defined |
| Decision Table Rules | 7 | Defined |
| Decision Table Verification Candidates | 7 | Planned verification |
| Detailed Operational Scenarios | 5 | Included |
| Logical Error Definitions | 16 | Included |
| Business Rule Verification Cases | 60 | Planned verification |
| Acceptance Test Candidates | 5 | Planned verification |
| Non-Functional Verification Tests | 6 | Planned verification |
| Requirements Assumptions and Constraints | 12 | Defined |
| Quality Assumptions and Constraints | 10 | Defined |
| Business Rule Design Decisions | 18 | Source decisions retained |
| Requirements Consistency Decisions | 10 | Source decisions retained |
| Deferred Requirements | 20 | Deferred |
| Requirements Change Candidates | 2 | Not approved for changed behavior |
| Requirements Clarification Records | 5 | See Section 26 |
| Required UML Diagrams | 5 | Prepared and reviewed |

### 28.2 Academic Requirements Coverage

| Academic Deliverable | Required Minimum | Current Specification | Treatment |
|---|---:|---:|---|
| User Requirements | 6 | 8 | Included |
| System Requirements | 12 | 23 functional system requirements | Included |
| Measurable Non-Functional Requirements | 4 | 6 | Included |
| Form-Based Specifications | 2 | 2 | Included |
| Decision Tables | 1 | 1 | Included |
| Detailed Operational Scenarios | 3 | 5 | Included |
| Use Case Diagram | 1 | 1 | Prepared |
| Class Diagram | 1 | 1 | Prepared |
| Sequence Diagrams | 2 | 2 | Prepared |
| State Diagram | 1 | 1 | Prepared |
| Independent Requirements Review | Required | Not performed | Pending |

The inventory describes specification coverage rather than completed academic assessment, implementation, or verification.

## 29. CIHD-13 Acceptance Criteria Verification

### 29.1 Acceptance Criteria Register

The following register corresponds to the CIHD-13 work item.

Final verification shall use the completed SRS, local verification outputs, pull request evidence, review records, CI results, and Jira attachments.

| Acceptance Criterion | Verification Objective | Evidence Reference | Status |
|---|---|---|---|
| AC-01 | Alignment with Sections 3 and 4 of the semester project guidelines | SRS structure and review checklist | Passed |
| AC-02 | Introduction, scope, stakeholders, and glossary included | Sections 1-4 | Passed |
| AC-03 | Eight user requirements preserved | Section 9 and source comparison | Passed |
| AC-04 | Twenty-three system requirements preserved | Section 10 and source comparison | Passed |
| AC-05 | Six measurable non-functional requirements preserved | Section 12 and source comparison | Passed |
| AC-06 | Twenty-two business rules, acceptance criteria, and relationships preserved | Sections 9-12 and 20 | Passed |
| AC-07 | Required requirement attributes retained | Sections 8-12 and source comparison | Passed |
| AC-08 | Two form-based specifications and one decision table included | Sections 16-17 | Passed |
| AC-09 | At least three detailed operational scenarios included | Section 18 | Passed |
| AC-10 | Interfaces, architectural constraints, assumptions, exclusions, and dependencies documented | Sections 2, 6, 7, 23, and 24 | Passed |
| AC-11 | Unresolved requirements clarifications explicitly recorded | Section 26 | Passed |
| AC-12 | Required UML models referenced with accurate completion status | Section 19 | Passed |
| AC-13 | Document identification, version, status, history, and references included | Document header and Sections 30-31 | Passed |
| AC-14 | Technical consistency and completeness review performed | Section 27 and review evidence | Passed |
| AC-15 | Version-controlled draft integrated through a feature branch and pull request with successful required CI checks | Git and GitHub evidence | Pending |
| AC-16 | Document, commits, pull request, and verification evidence linked to Jira | CIHD-13 | Pending |

Passed indicates satisfaction of the corresponding acceptance criterion within the initial SRS drafting scope, based on the documented technical review and author self-review.

AC-15 and AC-16 remain Pending until the applicable pull request, CI, and Jira evidence is available.

| Verification Summary | Quantity |
|---|---:|
| Total CIHD-13 Acceptance Criteria | 16 |
| Passed | 14 |
| Pending | 2 |
| Failed | 0 |

These results do not establish formal requirements baseline approval or product acceptance.

### 29.2 Definition of Done

The CIHD-13 work item shall be completed only when:

- All applicable acceptance criteria are verified.
- The integrated SRS draft is complete.
- Existing requirements and business rule traceability are preserved.
- The technical documentation review is completed.
- Outstanding issues and validation limitations are recorded.
- Required CI checks succeed.
- Relevant documentation and verification evidence are linked to Jira.
- The document remains Draft pending formal requirements validation and approval.

### 29.3 Current Completion Boundary

The initial SRS preparation task does not include:

- Completion of the comprehensive requirements traceability matrix.
- Final UML diagram creation.
- Independent requirements validation.
- Formal requirements baseline approval.
- Product feature implementation.
- Product acceptance test execution.
- Non-functional requirement compliance measurement.

These activities remain subject to subsequent work items and verification evidence.

## 30. Revision History and Assistance Record

### 30.1 Revision History

| Version | Description | Status |
|---|---|---|
| 1.0 | Initial integrated SRS draft consolidating existing user requirements, system requirements, non-functional requirements, business rules, operational specifications, traceability relationships, and validation plans | Draft |
| 1.1 | CIHD-14 documentation integration: UML model register, modeling technology references, academic coverage and verification checkpoint; no normative requirement changes | Draft |

### 30.2 AI Assistance Record

AI assistance was used to support:

- Organization of the educational SRS structure.
- Consolidation of existing project requirements engineering artifacts.
- Preparation of introductory, architectural, and interface descriptions.
- Preparation of PowerShell-based source integrity and document integration procedures.
- Identification of requirement clarification and identifier consistency issues.
- Preparation of requirements validation and verification records.
- Preparation of the initial UML model register.
- Integration of the completed UML model references under CIHD-14.
- Preparation of model verification and technical self-review documentation.

Existing formal requirement records and business rule definitions were incorporated from version-controlled source documents.

The integration procedures use Git blob verification to check the source document versions and preserve the original specification content, with adaptations to document headings and organization.

The project author remains responsible for reviewing, verifying, adopting, and explaining the resulting specification.

AI-assisted analysis shall not be represented as independent stakeholder feedback, human peer review, implementation evidence, or completed verification.

### 30.3 Verification and Approval Boundary

The actual document review findings, corrections, source revision, integration evidence, and Jira completion records shall be retained when available.

This revision does not claim formal requirements baseline approval or successful implementation of the specified product behavior.

## 31. References

### 31.1 Academic References

- Software Engineering Semester Project Guidelines, Fall 2026.
  - Section 2: Client Stakeholders and Scope.
  - Section 3: Requirements Engineering.
  - Section 4: Requirements Document and UML.
  - Section 6: Git Collaboration and Code Review.
  - Section 7: Test Driven Development and Test Strategy.
  - Section 10: Six-Week Project Checkpoints and Common Deliverables.
  - Section 11: Definition of Done and Final Demonstration.
- Ian Sommerville, Software Engineering, Chapter 4: Requirements Engineering, as referenced by the course guidelines.
- [ISO/IEC/IEEE 29148:2018](https://www.iso.org/standard/72089.html), requirements engineering reference.

### 31.2 Project References

| Document ID | Document |
|---|---|
| CIHD-DOC-001 | [Kanban Workflow Policies and Metrics](kanban-policies.md) |
| CIHD-DOC-002 | [Stakeholder Identification and Analysis](stakeholder-analysis.md) |
| CIHD-DOC-003 | [Requirements Elicitation](requirements-elicitation.md) |
| CIHD-DOC-004 | [Business Rules Specification](business-rules.md) |
| CIHD-DOC-005 | [User and System Requirements](user-system-requirements.md) |
| CIHD-DOC-006 | [Non-Functional Requirements Specification](non-functional-requirements.md) |
| CIHD-DOC-007 | [Requirements Prioritization and Initial Product Backlog](requirements-prioritization-and-backlog.md) |
| CIHD-DOC-008 | [Repository Setup](repository-setup.md) |
| CIHD-DOC-009 | [Solution Architecture](solution-architecture.md) |
| CIHD-DOC-010 | [Testing Infrastructure](testing-infrastructure.md) |
| CIHD-DOC-011 | [Continuous Integration](continuous-integration.md) |
| CIHD-DOC-012 | [Branching and Pull Request Policies](branching-and-pull-request-policies.md) |

### 31.3 Project Management and Version Control References

- [Campus IT Help Desk GitHub Repository](https://github.com/kdraltntas/Campus-IT-HelpDesk).
- CIHD-13 - Prepare Software Requirements Specification (Jira work item).
- [Source Documentation Baseline](https://github.com/kdraltntas/Campus-IT-HelpDesk/tree/08e77bceef85677e27884875eb2db0f24b300f94/docs).

---

End of Software Requirements Specification - Initial Draft.
