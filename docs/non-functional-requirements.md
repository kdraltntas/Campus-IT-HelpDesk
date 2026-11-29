# Campus IT Help Desk
## Non-Functional Requirements Specification

| Document Information | Value |
|---|---|
| Document ID | CIHD-DOC-006 |
| Related Work Item | CIHD-6 |
| Version | 1.0 |
| Planned Start Date | 2026-11-14 |
| Planned Completion Date | 2026-11-15 |
| Methodology | Kanban |
| Status | Approved |

## 1. Purpose

This document defines the measurable non-functional requirements of the Campus IT Help Desk application.

The primary objective is to establish explicit quality expectations, measurable acceptance thresholds, verification procedures, and operational constraints for the initial Minimum Viable Product.

The requirements are derived from stakeholder needs, requirements elicitation findings, business rules, functional system requirements, technical design decisions, and organizational project requirements.

The specification covers six quality attributes:

- Performance.
- Security.
- Reliability and data integrity.
- Usability.
- Maintainability and testability.
- Portability and deployability.

The defined requirements will support architecture design, implementation, automated verification, acceptance testing, continuous integration, and deployment validation.

All numerical thresholds in this document represent planned acceptance targets rather than measured implementation results.

## 2. Scope

The non-functional requirements apply to the initial Campus IT Help Desk application, including:

- Local authentication.
- Role-based authorization.
- Ticket creation and tracking.
- Ticket classification and prioritization.
- Technician assignment and reassignment.
- Ticket lifecycle management.
- Resolution, closure, and reopening.
- Initial response deadline monitoring.
- Operational dashboard functionality.
- Persistent ticket history.
- Concurrent operation handling.
- Docker-based application deployment.

The requirements apply to the standalone application using synthetic data.

Production-scale university infrastructure, external identity services, real notification services, and advanced distributed deployment architectures remain outside the initial project scope.

## 3. Non-Functional Requirements Specification Framework

### 3.1 Requirement Identification

Each non-functional requirement shall have a unique NFR identifier.

The identifiers shall remain stable throughout requirements specification, implementation, verification, and change management.

### 3.2 Requirements Classification

Non-functional requirements are classified using two independent dimensions.

| Classification Dimension | Value |
|---|---|
| Specification Level | System |
| Requirement Nature | Non-Functional |

Requirement source classifications may include:

- Stakeholder-Derived.
- Domain-Derived.
- Analysis-Derived.
- Technical-Derived.
- Organizational.

Organizational development requirements shall remain distinguishable from user-visible product behavior.

### 3.3 Requirement Attributes

Each requirement includes:

- Unique identifier.
- Requirement statement.
- Quality attribute.
- Specification level.
- Requirement nature.
- Source classification.
- Source references.
- Rationale.
- Priority.
- Dependencies.
- Related functional requirements.
- Related business rules.
- Status.
- Version.
- Observable quality measures.
- Acceptance thresholds.
- Verification conditions.
- Verification methods.
- Expected verification evidence.

### 3.4 Requirement Status

All requirements initially have Draft status and Version 1.0.

Document approval permits the use of this specification during subsequent requirements engineering activities.

Formal requirements baseline approval will occur after independent review of the integrated SRS.

Implementation and verification statuses shall only be updated when corresponding evidence becomes available.

### 3.5 Requirement Priority

All six non-functional requirements are classified as Must Have for the initial project baseline.

Individual verification criteria may be refined through requirements review or formal requirements change management.

Acceptance thresholds shall not be silently reduced when implementation results fail to satisfy them.

## 4. Common Verification Environment

### 4.1 Application Technology Stack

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
| Modeling | PlantUML |

Equivalent verification tools may be selected if they provide the required measurement accuracy and reproducible evidence.

Tool versions used during actual verification shall be recorded.

### 4.2 Reference Test Environment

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

### 4.3 Reference Synthetic Dataset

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

### 4.4 Measurement Integrity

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

## 5. Formal Non-Functional Requirements

### 5.1 NFR-01 – Performance Efficiency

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

### 5.2 NFR-02 – Security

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

### 5.3 NFR-03 – Reliability and Data Integrity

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

### 5.4 NFR-04 – Usability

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

### 5.5 NFR-05 – Maintainability and Testability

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

### 5.6 NFR-06 – Portability and Deployability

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

## 6. Non-Functional Requirements Summary

| Requirement | Quality Attribute | Primary Acceptance Threshold |
|---|---|---|
| NFR-01 | Performance | p95 response time at most 2000 ms with 20 concurrent users |
| NFR-02 | Security | 100% of defined security checks pass; zero tested unauthorized disclosures or modifications |
| NFR-03 | Reliability | Zero data integrity violations across all defined reliability scenarios |
| NFR-04 | Usability | At least 90% successful task completion |
| NFR-05 | Maintainability | At least 80% core business logic line coverage |
| NFR-06 | Portability | Two successful clean deployments with all smoke tests passing |

Each requirement contains an observable measure, acceptance threshold, measurement conditions, verification method, and expected evidence.

The requirements collectively define the initial quality expectations for the Campus IT Help Desk application.

## 7. Non-Functional Requirement Candidate Mapping

| Candidate ID | Original Quality Attribute | Formal Requirement |
|---|---|---|
| NFRC-01 | Performance | NFR-01 |
| NFRC-02 | Security | NFR-02 |
| NFRC-03 | Reliability | NFR-03 |
| NFRC-04 | Usability | NFR-04 |
| NFRC-05 | Maintainability | NFR-05 |
| NFRC-06 | Portability | NFR-06 |

All six preliminary non-functional requirement candidates have been mapped to formal measurable requirements.

## 8. Stakeholder Traceability

| Stakeholder | Relevant Needs | Related Non-Functional Requirements |
|---|---|---|
| STK-01 – Requester | SN-01, SN-02, SN-03, SN-12 | NFR-01, NFR-02, NFR-03, NFR-04 |
| STK-02 – IT Technician | SN-04, SN-05, SN-06, SN-12 | NFR-01, NFR-02, NFR-03, NFR-04 |
| STK-03 – Help Desk Coordinator | SN-07, SN-08, SN-09, SN-12 | NFR-01, NFR-02, NFR-03, NFR-04 |
| STK-04 – IT Department Manager | SN-10, SN-11, SN-12 | NFR-01, NFR-02, NFR-03 |
| Project Development and Evaluation | Organizational development requirements | NFR-05, NFR-06 |

Maintainability and deployability also indirectly support stakeholder interests by improving the reliability of development, maintenance, and system availability.

## 9. Functional Requirements Traceability

| Non-Functional Requirement | Related User Requirements | Representative System Requirements |
|---|---|---|
| NFR-01 | UR-02, UR-03, UR-04, UR-08 | SR-03–05, SR-08, SR-11, SR-12, SR-20–22 |
| NFR-02 | UR-01, UR-03, UR-04, UR-06, UR-07 | SR-01, SR-02, SR-05, SR-08–14, SR-18, SR-23 |
| NFR-03 | UR-04, UR-06, UR-07 | SR-08–14, SR-18, SR-19, SR-23 |
| NFR-04 | UR-02–08 | SR-03–14, SR-20–22 |
| NFR-05 | UR-01–08 | SR-03, SR-06–19, SR-21–23 |
| NFR-06 | UR-01–08 | Application-wide |

Non-functional requirements complement functional requirements.

For example, SR-02 defines the required authorization behavior, while NFR-02 establishes security expectations, measurable verification criteria, and supporting protection requirements.

## 10. Business Rule Traceability

| Non-Functional Requirement | Representative Business Rules | Verification Relationship |
|---|---|---|
| NFR-01 | BR-12, BR-21 | Responsive and read-only operational monitoring |
| NFR-02 | BR-01, BR-04, BR-05, BR-08, BR-09, BR-12 | Authentication, authorization, and operation protection |
| NFR-03 | BR-06, BR-07, BR-11, BR-12, BR-16–18 | Assignment uniqueness, state consistency, atomic persistence, timestamp preservation |
| NFR-04 | BR-02, BR-07, BR-09, BR-13–16, BR-22 | Understandable forms, validation, and lifecycle operations |
| NFR-05 | BR-01–22 | Independently testable business logic and verification mapping |
| NFR-06 | BR-11, BR-12, BR-17 | Persistent history, transaction consistency, and retained deadlines |

The business rules remain authoritative for detailed domain behavior.

Non-functional requirements shall not silently modify existing business rules.

## 11. Verification Test Register

| Verification ID | Requirement | Verification Activity | Primary Evidence |
|---|---|---|---|
| NVT-01 | NFR-01 | Performance Load Test | Load test script and measurement report |
| NVT-02 | NFR-02 | Security Verification | Security tests and configuration inspection |
| NVT-03 | NFR-03 | Reliability and Concurrency Verification | Integration tests and database assertions |
| NVT-04 | NFR-04 | Task-Based Usability Evaluation | Actual participant evaluation records |
| NVT-05 | NFR-05 | Maintainability and Testability Verification | Automated tests and coverage report |
| NVT-06 | NFR-06 | Reproducible Deployment Verification | Deployment logs and smoke test results |

All six formal non-functional requirements have planned verification activities.

## 12. Verification Execution Plan

### 12.1 Verification Scheduling

| Requirement | Initial Verification Stage | Final Verification Stage |
|---|---|---|
| NFR-01 | After representative ticket and dashboard functionality is available | Release performance verification |
| NFR-02 | During authentication and protected operation development | Final security regression verification |
| NFR-03 | During persistence and concurrency implementation | Final reliability regression verification |
| NFR-04 | During interface and workflow evaluation | Final usability acceptance evaluation |
| NFR-05 | Throughout TDD and continuous integration | Final core logic coverage review |
| NFR-06 | During containerization and initial deployment | Clean release deployment verification |

Verification shall occur iteratively rather than being postponed entirely until the final project stage.

### 12.2 Continuous Integration Verification

The continuous integration pipeline shall execute applicable automated verification activities, including:

- Application build.
- Unit tests.
- Integration tests.
- Core business logic coverage collection.
- Applicable security regression tests.
- Applicable reliability regression tests.

The exact pipeline configuration will be defined during GitHub and Continuous Integration setup.

Performance tests and human usability evaluation may require separately controlled execution environments.

Such activities shall retain reproducible evidence even when they are not executed on every code change.

### 12.3 Verification Evidence Organization

The following logical evidence structure is proposed.

| Evidence Category | Planned Location |
|---|---|
| Performance Reports | evidence/performance/ |
| Security Reports | evidence/security/ |
| Reliability Reports | evidence/reliability/ |
| Usability Records | evidence/usability/ |
| Coverage Reports | evidence/coverage/ |
| Deployment Records | evidence/deployment/ |

The evidence directories may be established when the corresponding verification activities begin.

Large generated reports may be retained as CI artifacts and referenced from the project evidence index.

Credentials, authentication tokens, and private participant information shall not be committed unnecessarily.

## 13. Verification Result Recording

### 13.1 Verification Record Template

Each executed verification activity shall record the following information.

| Attribute | Value |
|---|---|
| Verification ID | Applicable NVT identifier |
| Related Requirement | Applicable NFR identifier |
| Application Revision | Tested Git commit or release identifier |
| Execution Date | Actual verification date |
| Environment | Actual hardware, operating system, runtime, and configuration |
| Dataset | Dataset version or description |
| Measurement Procedure | Executed verification method |
| Acceptance Threshold | Approved target value |
| Actual Result | Measured result |
| Outcome | Pass, Fail, or Not Executed |
| Evidence Reference | Report, test result, log, or CI artifact |
| Limitations | Observed limitations |
| Corrective Action | Required action when applicable |

### 13.2 Current Verification Status

| Requirement | Acceptance Target | Actual Result | Status |
|---|---|---|---|
| NFR-01 | p95 at most 2000 ms | Not measured | Planned |
| NFR-02 | 100% defined security checks pass | Not measured | Planned |
| NFR-03 | Zero data integrity violations | Not measured | Planned |
| NFR-04 | At least 90% task completion | Not measured | Planned |
| NFR-05 | At least 80% core logic line coverage | Not measured | Planned |
| NFR-06 | Two successful clean deployments | Not measured | Planned |

No implementation verification has been completed at this requirements specification stage.

Actual results shall be added during subsequent development and verification activities.

## 14. Quality Attribute Trade-Offs

### 14.1 Performance vs. Security

Server-side authentication and authorization introduce additional processing during protected requests.

However, security checks shall not be removed to improve measured response times.

Performance optimization shall preserve the required access restrictions.

### 14.2 Performance vs. Audit History

Recording significant ticket operations introduces additional database writes.

Audit history shall remain mandatory even when it increases the processing cost of a ticket modification.

Database indexing, efficient query design, and appropriate transaction management may be used to improve performance.

### 14.3 Reliability vs. Concurrent Throughput

SQLite provides a lightweight deployment and persistence solution appropriate for the initial project scope.

Its write concurrency limitations may affect performance under larger workloads.

Optimistic concurrency and atomic persistence shall remain mandatory.

Performance improvements shall not permit lost updates or inconsistent assignments.

### 14.4 Usability vs. Input Validation

Additional mandatory information and validation rules may increase ticket submission effort.

Clear field labels, validation messages, and predefined selections shall reduce unnecessary interaction complexity without removing required operational information.

### 14.5 Maintainability vs. Implementation Effort

Separating domain behavior, persistence, and presentation requires initial architectural effort.

The separation is justified by improved testability, clearer responsibilities, and reduced regression risk.

Unnecessary architectural complexity shall be avoided.

### 14.6 Portability vs. Infrastructure Complexity

Docker improves deployment reproducibility but introduces container configuration and persistent storage requirements.

The initial application shall use a simple container-based deployment model.

Distributed services, orchestration platforms, and external production infrastructure are not required.

## 15. Quality Risk Register

| Risk ID | Quality Risk | Likelihood | Impact | Mitigation |
|---|---|---|---|---|
| QR-01 | SQLite write contention reduces performance | Medium | High | Use bounded transactions and measure representative workloads |
| QR-02 | Missing server-side authorization exposes restricted tickets | Medium | High | Implement role and ownership integration tests |
| QR-03 | Concurrent updates overwrite ticket information | Medium | High | Implement optimistic concurrency and competing-operation tests |
| QR-04 | Inadequate tests produce misleading coverage results | Medium | High | Review assertion quality and test behavior rather than coverage alone |
| QR-05 | Usability participants are unavailable | Medium | Medium | Arrange representative participants before acceptance evaluation |
| QR-06 | Docker deployment loses SQLite data | Medium | High | Configure persistent storage and verify restart behavior |
| QR-07 | Environment differences produce inconsistent performance measurements | Medium | Medium | Record resource limits, runtime versions, and dataset configuration |
| QR-08 | Deferred enhancements increase MVP complexity | Medium | High | Maintain the deferred requirements register and evaluate changes formally |

The project author is responsible for tracking these quality risks within the project risk management process.

Risk likelihood and impact estimates shall be reviewed during relevant project checkpoints.

These entries represent initial risk assessments rather than observed implementation failures.

## 16. Organizational Development Requirements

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

## 17. Quality Assumptions and Constraints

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

## 18. Requirements Change Management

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

## 19. Requirements Review and Validation

### 19.1 Review Criteria

The non-functional requirements shall be evaluated according to:

- Correctness.
- Completeness.
- Consistency.
- Feasibility.
- Measurability.
- Clarity.
- Testability.
- Traceability.

### 19.2 Initial Quality Requirements Evaluation

| Evaluation Criterion | Initial Assessment |
|---|---|
| Correctness | Requirements are linked to identified quality attributes and project needs. |
| Completeness | All six preliminary quality candidates are addressed. |
| Consistency | Requirements align with the functional scope and approved business rules. |
| Feasibility | Acceptance thresholds are designed for a bounded semester project environment. |
| Measurability | Every formal NFR contains an observable measure and explicit threshold. |
| Clarity | Verification conditions, assumptions, and expected outcomes are documented. |
| Testability | Every requirement has a defined verification procedure and expected evidence. |
| Traceability | Quality requirements are mapped to candidates, stakeholder needs, functional requirements, and relevant business rules. |

The feasibility of the selected numerical thresholds will be evaluated using actual implementation measurements.

### 19.3 Documentation Review Checklist

| Review Item | Status |
|---|---|
| At least four measurable non-functional requirements defined | Prepared |
| All six preliminary NFR candidates mapped | Prepared |
| Unique NFR identifiers assigned | Prepared |
| Requirement classifications and sources documented | Prepared |
| Rationales, priorities, dependencies, statuses, and versions documented | Prepared |
| Observable measures and acceptance thresholds defined | Prepared |
| Performance workload, dataset, and environment defined | Prepared |
| Security verification conditions defined | Prepared |
| Reliability and concurrency verification defined | Prepared |
| Usability participants, tasks, and success criteria defined | Prepared |
| Maintainability and coverage thresholds defined | Prepared |
| Reproducible deployment and smoke tests defined | Prepared |
| Verification methods and expected evidence documented | Prepared |
| Requirements traceability established | Prepared |
| Quality risks, assumptions, and trade-offs documented | Prepared |
| Organizational and product requirements distinguished | Prepared |
| Documentation self-review | Completed – Passed |

### 19.4 Document Approval Record

| Attribute | Value |
|---|---|
| Review Type | Documentation Self-Review |
| Reviewer | Kadir Altıntaş |
| Review Date | 2026-11-27 |
| Review Status | Completed |
| Review Result | Passed (15/15) |
| Approved Document Version | 1.0 |
| Formal SRS Baseline Approval | Pending subsequent independent review |
| Implementation Verification | Not yet executed |

### 19.5 Independent Requirements Review

The non-functional requirements shall be evaluated during the subsequent independent review of the integrated SRS.

The reviewer shall assess:

- Relevance of the selected quality attributes.
- Appropriateness of numerical thresholds.
- Feasibility of the proposed verification conditions.
- Consistency with functional requirements and business rules.
- Adequacy of the verification plan.
- Remaining quality risks and limitations.

The actual reviewer, review date, findings, decisions, and corrective actions shall be recorded separately.

## 20. Non-Functional Requirements Specification Summary

| Artifact | Quantity |
|---|---|
| Formal Non-Functional Requirements | 6 |
| Mapped Preliminary NFR Candidates | 6 |
| Quality Attributes | 6 |
| Planned Verification Activities | 6 |
| Representative Security Scenarios | 18 |
| Reliability Scenarios | 8 |
| Planned Usability Tasks | 15 |
| Deployment Smoke Tests | 7 |
| Quality Attribute Trade-Offs | 6 |
| Quality Risks | 8 |
| Quality Assumptions | 10 |
| Functional System Requirements Referenced | 23 |
| Planned Core Business Logic Line Coverage | At least 80% |

All numerical quality targets represent requirements to be verified.

All scenario and test quantities represent planned verification specifications rather than executed test results.

## 21. Conclusion

This document establishes the initial measurable non-functional requirements of the Campus IT Help Desk application.

Six formal quality requirements have been defined, covering performance, security, reliability, usability, maintainability, and portability.

Each requirement includes an observable measure, acceptance threshold, verification conditions, verification method, and expected evidence.

Performance requirements define a representative workload, synthetic dataset, resource configuration, and response-time threshold.

Security and reliability requirements establish measurable expectations for access protection, invalid operation handling, concurrent modification behavior, and persistent data integrity.

Usability requirements establish representative participant roles, task descriptions, time limits, and successful completion criteria.

Maintainability requirements establish a measurable core business logic coverage target and architectural testability expectations.

Portability requirements establish reproducible Docker deployment, application readiness, smoke testing, and persistent storage verification.

The resulting specification provides a foundation for architecture design, development, continuous integration, automated verification, and final acceptance evaluation.

All quality requirements remain subject to implementation verification and formal SRS baseline approval.

## 22. Revision History and Assistance Record

### 22.1 Revision History

| Version | Description |
|---|---|
| 1.0 | Initial measurable non-functional requirements, verification conditions, quality thresholds, traceability, quality risks, and verification plan |

### 22.2 Assistance Record

AI assistance was used to organize the non-functional requirements specification, propose measurable acceptance thresholds, define verification conditions, prepare representative test scenarios, identify quality trade-offs, and establish traceability.

The numerical targets and reference test environment are proposed project design decisions.

The project author is responsible for reviewing and adopting the requirements, executing the corresponding verification activities, recording actual measurement results, and explaining the resulting decisions.

## 23. References

- Software Engineering Semester Project Guidelines – Section 3: Requirements Engineering.
- Software Engineering Semester Project Guidelines – Section 13: Topic 4 – IT Help Desk and Service Request Workflow.
- Software Engineering Semester Project Guidelines – Section 14: Responsible Use of Assistance.
- Campus IT Help Desk – Project Proposal.
- CIHD-DOC-001 – Kanban Workflow Policies and Metrics.
- CIHD-DOC-002 – Stakeholder Identification and Analysis.
- CIHD-DOC-003 – Requirements Elicitation, Version 1.0.
- CIHD-DOC-004 – Business Rules Specification, Version 1.0.
- CIHD-DOC-005 – Initial User and System Requirements Specification, Version 1.0.