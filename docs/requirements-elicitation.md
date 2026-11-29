# Campus IT Help Desk
## Requirements Elicitation

| Document Information | Value |
|---|---|
| Document ID | CIHD-DOC-003 |
| Related Work Item | CIHD-3 |
| Version | 1.0 |
| Planned Start Date | 2026-11-11 |
| Planned Completion Date | 2026-11-12 |
| Revision Date | 2026-11-27 |
| Methodology | Kanban |
| Status | Approved |

## 1. Purpose and Scope

This document records the requirements elicitation and analysis activities performed for Campus IT Help Desk, a web-based technical support request management system for a university IT department.

The primary objective is to identify, analyze, evaluate, and prioritize stakeholder needs, functional requirements, non-functional requirements, business rules, operational constraints, and potential conflicts.

The findings establish the foundation for subsequent business rule specification, Software Requirements Specification (SRS), UML modeling, development, and verification activities.

The initial Minimum Viable Product (MVP) includes five connected capabilities:

- Ticket creation and tracking.
- Ticket classification and prioritization.
- Technician assignment and reassignment.
- Controlled status management and resolution.
- Service dashboard and response deadline monitoring.

Additional stakeholder requests are evaluated according to their operational value, implementation complexity, dependencies, and compatibility with the semester project schedule.

## 2. Requirements Elicitation Techniques

Three complementary requirements elicitation techniques are used.

| Technique ID | Technique | Purpose | Status |
|---|---|---|---|
| EL-T01 | Structured Stakeholder Interview | Collect direct stakeholder feedback and identify operational needs | Interview responses received |
| EL-T02 | Scenario-Based Analysis | Identify required behavior, exceptions, permissions, and state transitions | Completed |
| EL-T03 | Document Analysis | Identify domain requirements, project constraints, and mandatory deliverables | Completed |

### 2.1 Structured Stakeholder Interview

A structured questionnaire containing twenty questions was prepared to investigate stakeholder needs, operational expectations, workflow rules, authorization requirements, and service management policies.

The questionnaire covers the perspectives of requesters, IT technicians, Help Desk Coordinators, and IT Department Managers.

### 2.2 Scenario-Based Analysis

Representative operational scenarios are analyzed to identify normal flows, alternative flows, exceptional conditions, concurrent activities, and expected system outcomes.

### 2.3 Document Analysis

The following documents provide additional requirements sources:

- Software Engineering Semester Project Guidelines.
- Campus IT Help Desk Project Proposal.
- CIHD-DOC-001 – Kanban Workflow Policies and Metrics.
- CIHD-DOC-002 – Stakeholder Identification and Analysis.

The findings from these techniques are combined to establish initial requirements and identify areas requiring additional clarification.

## 3. Structured Stakeholder Interview

### 3.1 Interview Objectives

The stakeholder interview aims to:

- Understand technical support request management problems.
- Identify mandatory ticket information.
- Determine stakeholder information needs.
- Define ticket categories and priority levels.
- Identify assignment and authorization requirements.
- Establish ticket lifecycle expectations.
- Determine resolution and reopening conditions.
- Identify response deadline and service monitoring expectations.
- Evaluate additional operational capabilities.
- Establish priorities for the initial MVP.

### 3.2 Interview Execution Record

| Attribute | Value |
|---|---|
| Interview ID | INT-01 |
| Participant | Görkem Öcal |
| Represented Stakeholder Role | Help Desk Coordinator (STK-03) |
| Interviewer | Kadir Altıntaş |
| Interview Date | 2026-11-11 (as reported) |
| Interview Method | Face-to-face structured interview |
| Interview Duration | 30 minutes (as reported) |
| Client Context | University IT Department |
| Questions Prepared | 20 |
| Questions Answered | 19 |
| Record Preparation Date | 2026-11-27 |
| Interview Record Status | Reviewed |

The participant evaluated the proposed system from the Help Desk Coordinator perspective while considering requester, technician, and management needs.

The following responses are condensed English summaries of the reported interview responses.

### 3.3 Interview Questions and Responses – Requester Perspective

#### IQ-01 – Centralized Technical Support Management

**Question**

Would centralized ticket management be more effective than receiving technical support requests through telephone calls, emails, and direct visits?

**Response**

A centralized system would reduce lost and duplicate requests, provide unique tracking identifiers, improve prioritization, and support balanced technician workloads.

Historical support records would also provide useful information regarding recurring technical problems, resource requirements, and departmental performance.

**Identified Requirements**

- Centralized ticket management.
- Unique ticket identifiers.
- Controlled prioritization.
- Technician workload monitoring.
- Historical ticket records.

#### IQ-02 – Mandatory Ticket Information

**Question**

What information should be mandatory when creating a support ticket?

**Response**

Requester identity should be obtained automatically from the authenticated account.

Tickets should include a technical category, physical location, impact information, short title, and detailed description.

The description should contain sufficient information to prevent vague submissions.

Integration with institutional LDAP or SSO services and detailed subcategories would provide additional operational value.

**Identified Requirements**

- Authenticated requester identity.
- Mandatory ticket title and description.
- Technical category selection.
- Mandatory location or remote-support context.
- Mandatory impact information.
- Server-side input validation.

**Additional Requests**

- Institutional authentication integration.
- Technical subcategories.
- Automated routing.

#### IQ-03 – Ticket Tracking Information

**Question**

Which information should requesters be able to see when tracking their tickets?

**Response**

Requesters should see the ticket identifier, creation date, current status, assigned technician, expected response information, ticket history, and resolution notes.

Comment threads, attachments, additional waiting states, and satisfaction ratings would improve communication and service evaluation.

**Identified Requirements**

- Ticket details and creation timestamp.
- Current status.
- Priority information.
- Assigned technician.
- Initial response deadline.
- Ticket history.
- Resolution information.

**Additional Requests**

- Comment threads.
- File attachments.
- Satisfaction ratings.
- Additional waiting states.
- Estimated resolution time.

#### IQ-04 – Ticket Closure

**Question**

Should resolved tickets be closed by their original requesters?

**Response**

A two-stage resolution and closure process is preferred.

Technicians should mark tickets as Resolved after documenting corrective actions. Requesters should then confirm the resolution or reopen the ticket if the problem persists.

Automatic closure after an unanswered confirmation period would prevent resolved tickets from accumulating indefinitely.

**Identified Requirements**

- Separate Resolved and Closed states.
- Requester-controlled confirmation.
- Reopening of eligible resolved tickets.

**Additional Requests**

- Automatic closure after a defined period.
- Resolution notifications.
- User satisfaction evaluation.

#### IQ-05 – Ticket Reopening Period

**Question**

How long should a resolved ticket remain eligible for reopening?

**Response**

A period of approximately 72 hours was suggested to allow requesters sufficient time to verify the technical solution.

Shorter periods may be unsuitable for users who are not present on campus every day. Excessively long periods may reduce the accuracy of service reporting.

The participant described 72 hours using a three-working-day rationale.

**Identified Requirements**

- Time-limited ticket reopening.
- Reopening only for unresolved or recurring instances of the original problem.

**Clarification**

Seventy-two elapsed hours and three working days are not equivalent.

The initial technical proposal uses 72 elapsed hours for deterministic implementation. A working-day calendar remains a possible future refinement.

### 3.4 Interview Questions and Responses – Technician Perspective

#### IQ-06 – Technician Information Needs

**Question**

What information should technicians be able to access when investigating assigned tickets?

**Response**

Technicians require requester information, physical location, technical category, problem description, priority, response deadline, and relevant ticket history.

Equipment identifiers, attachments, previous device-related incidents, and internal technical notes would improve diagnosis.

**Identified Requirements**

- Access to assigned ticket details.
- Requester identification.
- Physical location information.
- Priority and deadline visibility.
- Relevant ticket history.

**Additional Requests**

- Equipment inventory identifiers.
- Attachments.
- Cross-ticket device history.
- Internal technical notes.

#### IQ-07 – Ticket Lifecycle

**Question**

Is the Open, Assigned, In Progress, Resolved, and Closed lifecycle suitable?

**Response**

The proposed lifecycle provides a suitable foundation.

Additional Pending User and Pending Vendor states would support situations where a technician cannot continue working because of missing user information, replacement parts, warranty procedures, or external dependencies.

Resolution deadline calculations should account for such waiting periods.

**Identified Requirements**

- Controlled ticket lifecycle.
- Explicit transition permissions.
- Predictable status management.

**Additional Requests**

- Pending User state.
- Pending Vendor state.
- Resolution deadline pausing.

#### IQ-08 – Priority Management Authority

**Question**

Should technicians be permitted to modify ticket priorities?

**Response**

Coordinators should have full priority management authority.

Technicians may need limited escalation authority when technical investigation reveals that a problem has a greater operational impact than originally expected.

Technicians should not be permitted to reduce priorities without appropriate authorization.

**Identified Requirements**

- Coordinator-controlled priority management.
- Protection against unauthorized priority reduction.

**Additional Request**

- Technician-controlled upward priority escalation.

#### IQ-09 – Resolution Note Validation

**Question**

Should resolution notes be mandatory, and is a minimum of ten non-whitespace characters sufficient?

**Response**

Resolution notes must be mandatory.

A minimum of ten non-whitespace characters may allow insufficient descriptions of the performed technical work.

A threshold of approximately twenty to twenty-five non-whitespace characters would provide a stronger minimum validation condition.

A predefined resolution category could also improve reporting.

**Identified Requirements**

- Mandatory resolution notes.
- Increased minimum note length.
- Resolution validation before status transition.

**Additional Request**

- Predefined resolution categories.

**Record Note**

This response was originally entered under IQ-10 but directly addresses IQ-09. It has been associated with IQ-09 during response analysis.

#### IQ-10 – Incorrect Assignments and Incomplete Tickets

**Question**

How should incorrectly assigned tickets and tickets containing incomplete information be handled?

**Response**

No direct response was recorded for this question.

**Initial Project Decision**

Invalid mandatory input is rejected during ticket creation.

Authorized coordinators may correct eligible technician assignments.

Additional requester clarification may occur outside the application during the initial MVP.

This decision is derived from scenario analysis and related interview responses rather than a direct answer to IQ-10.

### 3.5 Interview Questions and Responses – Coordinator Perspective

#### IQ-11 – Ticket Categories

**Question**

Are Network, Hardware, Software, and Account Support sufficient ticket categories?

**Response**

The four proposed categories cover basic technical support requests but do not adequately distinguish classroom technologies and general inquiries.

Classroom and audiovisual technology incidents require a dedicated category because they can directly interrupt teaching activities.

A general category is also necessary for requests that cannot be classified under the other categories.

**Identified Requirements**

Six predefined ticket categories:

- Network & Connectivity.
- Hardware & Peripherals.
- Software & Licensing.
- Account & Access.
- Classroom / AV Systems.
- Other / General.

#### IQ-12 – Priority Levels

**Question**

Are Low, Medium, and High priority levels sufficient?

**Response**

A Critical priority level is required to distinguish major service interruptions from incidents affecting individual users.

Critical incidents may interrupt active teaching activities or affect many users simultaneously.

**Identified Requirements**

Four priority levels:

- Low.
- Medium.
- High.
- Critical.

#### IQ-13 – Technician Eligibility

**Question**

Should technicians have active accounts and the Technician role before receiving assignments?

**Response**

Both conditions must be enforced through server-side validation.

Inactive accounts must not receive new assignments. Users without appropriate technical responsibilities must not be assigned technical support work.

**Identified Requirements**

- Active technician account validation.
- Technician role validation.
- Server-side assignment authorization.

**Additional Request**

- Support for users holding multiple operational roles.

#### IQ-14 – Multiple Technician Assignments

**Question**

Should a ticket support multiple simultaneous technician assignments?

**Response**

Each ticket should have one primary responsible technician to maintain clear accountability.

Complex incidents may require collaboration between multiple teams, but the primary assignment should remain unique.

Linked tickets, subtasks, or collaborators could support such situations in future releases.

**Identified Requirements**

- Single primary technician assignment.
- Assignment ownership and accountability.

**Additional Requests**

- Linked tickets.
- Subtasks.
- Collaborator and watcher functionality.

#### IQ-15 – Operational Dashboard

**Question**

Which information should appear on the coordinator dashboard?

**Response**

The dashboard should provide ticket status counts, overdue requests, critical and high-priority requests, and technician workload information.

Additional category and location distributions, performance indicators, and satisfaction statistics would improve operational analysis.

**Identified Requirements**

- Ticket counts by status.
- Ticket counts by priority.
- Overdue ticket identification.
- High and Critical ticket visibility.
- Technician workload monitoring.

**Additional Requests**

- Location-based incident analysis.
- Advanced service performance metrics.
- Satisfaction statistics.
- At-risk deadline warnings.

### 3.6 Interview Questions and Responses – Management Perspective

#### IQ-16 – Initial Response Deadline

**Question**

Is a uniform 24-hour initial response deadline suitable?

**Response**

Different priority levels should ideally have different response targets.

Critical incidents may require a response within fifteen to thirty minutes, while High incidents may require a response within two to four hours.

Medium incidents may use an eight-to-twelve-working-hour target. A twenty-four-hour target is appropriate for Low incidents.

Working hours and weekends should also be considered.

**Identified Requirements**

- Measurable initial response deadlines.
- Priority-dependent response policies.
- Deadline boundary validation.

**Proposed Delivery Strategy**

Implement a uniform 24-hour response deadline in the initial increment.

Evaluate priority-dependent SLA policies as a subsequent requirements change after implementing and testing the initial rule.

Working-hour calendar calculations are deferred until their complexity and business definitions are evaluated.

#### IQ-17 – Overdue Ticket Identification

**Question**

Should tickets be automatically marked as overdue when their response deadlines expire?

**Response**

Overdue information should be represented as a flag rather than replacing the ticket's current lifecycle status.

Advance warnings and deadline pausing during waiting states would provide additional operational value.

**Identified Requirements**

- Automatic overdue calculation.
- Overdue flag independent of lifecycle status.
- Preservation of the original ticket state.

**Additional Requests**

- At-risk warnings.
- Deadline notifications.
- Resolution deadline pausing.

#### IQ-18 – Service Performance Indicators

**Question**

Which service performance indicators should be monitored?

**Response**

Useful indicators include First Response Time, Mean Time to Resolution, SLA compliance, First Contact Resolution, reopening rate, incident distributions, and customer satisfaction.

These indicators can support service improvement, bottleneck identification, and resource allocation decisions.

**Identified Requirements**

- Initial response timestamp recording.
- Resolution timestamp recording.
- Overdue ticket monitoring.
- Operational workload and ticket statistics.

**Additional Requests**

- Advanced FRT and MTTR reporting.
- SLA compliance dashboards.
- First Contact Resolution reporting.
- Reopening rate reporting.
- Customer satisfaction statistics.

#### IQ-19 – Role-Based Access Control

**Question**

Should requesters access only their own tickets, technicians access their assigned tickets, and coordinators access all tickets?

**Response**

The proposed authorization model provides an appropriate foundation.

Requesters should only access their own tickets.

Technicians should primarily access assigned tickets, although read-only access to unassigned or team-related tickets could improve operational flexibility.

Coordinators require complete operational ticket visibility.

**Identified Requirements**

- Requester ownership restrictions.
- Technician assignment restrictions.
- Coordinator operational access.
- Server-side authorization.

**Additional Request**

- Controlled read-only access to unassigned and team-related tickets.

#### IQ-20 – Additional Features

**Question**

Which additional capabilities should be considered for the first version?

**Response**

Institutional authentication, a basic knowledge base, email or application notifications, and the ability to create tickets on behalf of requesters would provide significant operational value.

The first version should nevertheless remain focused and avoid unnecessary complexity.

**Identified Requirements**

- A focused and usable MVP.
- Clear separation between essential and deferred functionality.

**Additional Requests**

- Institutional SSO integration.
- Self-service knowledge base.
- Email and application notifications.
- On-behalf ticket creation.

### 3.7 Interview Findings

| Finding ID | Identified Need or Requirement | Source |
|---|---|---|
| INT-F01 | Centralized technical support request management | IQ-01 |
| INT-F02 | Mandatory title, description, category, location, and impact information | IQ-02 |
| INT-F03 | Requester access to status, assignment, history, and response information | IQ-03 |
| INT-F04 | Two-stage resolution and requester confirmation | IQ-04 |
| INT-F05 | Time-limited ticket reopening with an approximately 72-hour target | IQ-05 |
| INT-F06 | Controlled technician access and ticket transitions | IQ-06, IQ-07 |
| INT-F07 | Coordinator-controlled priorities and potential technician escalation | IQ-08 |
| INT-F08 | Mandatory resolution notes with increased minimum length | IQ-09 |
| INT-F09 | Controlled assignment correction and input validation | IQ-06, IQ-13, IQ-14, scenario analysis |
| INT-F10 | Six predefined technical support categories | IQ-11 |
| INT-F11 | Four priority levels, including Critical | IQ-12 |
| INT-F12 | Active technician validation and single primary assignment | IQ-13, IQ-14 |
| INT-F13 | Operational dashboard and workload monitoring | IQ-15, IQ-18 |
| INT-F14 | Measurable and potentially priority-dependent response deadlines | IQ-16 |
| INT-F15 | Overdue flag independent of ticket lifecycle status | IQ-17 |
| INT-F16 | Authentication and role-based authorization | IQ-19 |
| INT-F17 | Prioritized MVP scope and future operational enhancements | IQ-20 |

### 3.8 Interview Conclusion

The interview identifies a need for centralized, traceable, and controlled university IT support management.

The participant's feedback supports the proposed core workflow while identifying additional operational needs regarding location information, impact assessment, critical incidents, resolution quality, and service response policies.

The feedback is used to refine the initial design.

Not every requested enhancement is included in the first release. Requirements are evaluated according to their operational importance, implementation complexity, and dependencies.

## 4. Stakeholder Feedback Evaluation

### 4.1 Feedback Evaluation Register

| Feedback ID | Evaluation Area | Stakeholder Feedback | Project Decision |
|---|---|---|---|
| FB-01 | Centralized Management | Centralize support requests and provide traceability | Accepted for MVP |
| FB-02 | Ticket Information | Include location and impact information | Accepted for MVP |
| FB-03 | Description Validation | Require a more informative problem description | Accepted; minimum 20 characters |
| FB-04 | Ticket Categories | Introduce six categories | Accepted for MVP |
| FB-05 | Priority Levels | Introduce Critical priority | Accepted for MVP |
| FB-06 | Technician Eligibility | Validate active account and Technician role | Accepted for MVP |
| FB-07 | Assignment Ownership | Maintain one responsible technician | Accepted for MVP |
| FB-08 | Resolution Quality | Increase minimum resolution note length | Accepted; minimum 20 non-whitespace characters |
| FB-09 | Closure Workflow | Separate resolution and requester confirmation | Accepted; automatic closure deferred |
| FB-10 | Reopening | Allow approximately 72 hours for reopening | Accepted with elapsed-hour interpretation proposed |
| FB-11 | SLA Management | Introduce priority-dependent response deadlines | Scheduled as a future change candidate |
| FB-12 | Waiting States | Introduce Pending User and Pending Vendor states | Deferred |
| FB-13 | Priority Escalation | Permit technicians to increase priorities | Deferred; coordinator retains initial authority |
| FB-14 | Overdue Monitoring | Use an independent overdue flag | Accepted for MVP |
| FB-15 | Dashboard | Show critical incidents, workloads, and basic statistics | Accepted for MVP; advanced reporting deferred |
| FB-16 | Authorization | Enforce role-based access restrictions | Accepted; broader technician visibility deferred |
| FB-17 | Institutional Authentication | Integrate LDAP or SSO | Deferred |
| FB-18 | Additional Features | Notifications, knowledge base, and on-behalf creation | Deferred |

### 4.2 Accepted Requirement Refinements

| Decision ID | Previous Proposal | Revised Proposal | Source |
|---|---|---|---|
| DEC-01 | Four ticket categories | Six ticket categories | IQ-11 |
| DEC-02 | Three priority levels | Four priority levels | IQ-12 |
| DEC-03 | Minimum 10-character description | Minimum 20-character description | IQ-02 |
| DEC-04 | Minimum 10 non-whitespace resolution characters | Minimum 20 non-whitespace resolution characters | IQ-09 |
| DEC-05 | Location not required | Mandatory location or remote-support context | IQ-02, IQ-06 |
| DEC-06 | Impact not recorded | Mandatory impact information | IQ-02 |
| DEC-07 | Basic dashboard | Include High and Critical ticket visibility | IQ-15 |
| DEC-08 | General overdue indicator | Explicit independent overdue flag | IQ-17 |

These decisions represent refinements made before establishing the initial formal requirements baseline.

They are not counted as implemented requirements changes because the affected functionality has not yet been implemented.

### 4.3 Deferred Requirement Register

| Deferred ID | Requirement | Deferral Rationale |
|---|---|---|
| DEF-01 | LDAP and institutional SSO integration | External infrastructure and credential access required |
| DEF-02 | Priority-dependent SLA policy | Suitable for a subsequent controlled requirements change |
| DEF-03 | Working-hour and holiday calculations | Additional calendar and timing complexity |
| DEF-04 | Pending User and Pending Vendor states | Increases state machine and timing complexity |
| DEF-05 | Technician-controlled priority escalation | Requires additional authorization and audit rules |
| DEF-06 | Automatic ticket closure | Requires additional timing and state transition rules |
| DEF-07 | Email and application notifications | Additional infrastructure and event processing |
| DEF-08 | File attachments and ticket messaging | Additional storage, security, and communication requirements |
| DEF-09 | Knowledge base | Additional content management functionality |
| DEF-10 | Advanced service performance reporting | Outside basic dashboard scope |
| DEF-11 | Linked tickets, subtasks, and collaborators | Additional entity relationships and permissions |
| DEF-12 | Equipment inventory integration | Separate operational domain |
| DEF-13 | User satisfaction ratings | Nonessential for the initial operational workflow |
| DEF-14 | On-behalf ticket creation | Additional authorization and requester identity rules |
| DEF-15 | Expanded technician ticket visibility | Requires additional privacy and team authorization rules |
| DEF-16 | Technical subcategories and automatic routing | Additional classification and assignment complexity |
| DEF-17 | Multiple operational roles | Additional authorization and identity management complexity |
| DEF-18 | Internal notes and cross-ticket device history | Additional information access and privacy rules |
| DEF-19 | Predefined resolution categories | Additional classification and reporting functionality |
| DEF-20 | Estimated resolution times and at-risk warnings | Requires additional service policies and calculation rules |

Deferred requirements remain available for subsequent prioritization.

Deferral does not indicate that a stakeholder need is invalid.

### 4.4 Future Requirements Change Candidate

| Attribute | Description |
|---|---|
| Change Candidate ID | CHG-CAND-01 |
| Title | Priority-Based SLA and Escalation Policy |
| Source | IQ-08, IQ-12, IQ-16, IQ-17 |
| Initial Rule | Uniform 24-hour initial response deadline |
| Proposed Future Rule | Different response deadlines based on ticket priority, with an explicit escalation policy |
| Expected Impact | Business rules, system requirements, deadline calculation, dashboard, and automated tests |
| Status | Deferred Change Candidate |

The initial response deadline rule will first be implemented and verified using TDD.

A subsequent change request may introduce priority-specific deadlines and escalation behavior.

The formal change request, affected requirements, implementation impact, decisions, and regression test results will be recorded when the change is initiated.

## 5. Scenario-Based Analysis

### 5.1 EL-SC-01 – Successful Ticket Creation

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

### 5.2 EL-SC-02 – Ticket Prioritization and Assignment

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

### 5.3 EL-SC-03 – Ticket Resolution and Closure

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

### 5.4 EL-SC-04 – Invalid or Unauthorized Operation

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

### 5.5 EL-SC-05 – Service Dashboard and Deadline Monitoring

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

## 6. Functional Requirement Candidates

| Candidate ID | Functional Requirement Candidate | Source | Priority |
|---|---|---|---|
| FRC-01 | Authenticate users before granting access to protected functionality. | IQ-19, EL-SC-01 | Must |
| FRC-02 | Allow authenticated requesters to create support tickets. | IQ-01, IQ-02 | Must |
| FRC-03 | Validate ticket title, description, category, location, and impact information. | IQ-02, EL-SC-01 | Must |
| FRC-04 | Generate a unique identifier for every ticket. | IQ-01, IQ-03 | Must |
| FRC-05 | Allow requesters to access their own ticket details and history. | IQ-03, IQ-19 | Must |
| FRC-06 | Allow coordinators to classify tickets and manage four priority levels. | IQ-08, IQ-11, IQ-12 | Must |
| FRC-07 | Allow coordinators to assign tickets to active technicians. | IQ-13, IQ-14 | Must |
| FRC-08 | Allow technicians to access their assigned tickets. | IQ-06, IQ-19 | Must |
| FRC-09 | Validate ticket status transitions and associated permissions. | IQ-04, IQ-07 | Must |
| FRC-10 | Require a valid resolution note before resolving a ticket. | IQ-09 | Must |
| FRC-11 | Allow ticket owners to close their resolved tickets. | IQ-04 | Must |
| FRC-12 | Allow ticket owners to reopen eligible resolved tickets. | IQ-05 | Must |
| FRC-13 | Record significant assignment, priority, and status changes. | IQ-01, IQ-03 | Must |
| FRC-14 | Reject unauthorized operations and restricted ticket access. | IQ-19, EL-SC-04 | Must |
| FRC-15 | Calculate response deadlines, record initial responses, and identify overdue tickets independently of status. | IQ-16, IQ-17 | Must |
| FRC-16 | Display ticket status, priority, overdue, and technician workload information on a coordinator dashboard. | IQ-15, IQ-18 | Must |
| FRC-17 | Preserve ticket data when invalid, unauthorized, or conflicting operations are rejected. | EL-SC-02, EL-SC-04 | Must |
| FRC-18 | Allow authorized coordinators to correct eligible technician assignments. | INT-F09, EL-SC-02, EL-SC-03 | Must |

These candidates represent the initial agreed technical direction of the project, subject to final requirements specification and independent review.

Formal user requirements and system requirements will be defined in subsequent requirements engineering activities.

## 7. Non-Functional Requirement Candidates

| Candidate ID | Quality Attribute | Requirement Candidate | Verification Direction |
|---|---|---|---|
| NFRC-01 | Performance | Common ticket operations and dashboard requests should meet defined response-time limits. | Performance measurement under defined workload |
| NFRC-02 | Security | Protected functionality must enforce authentication, authorization, and ticket ownership restrictions. | Authorization matrix and integration tests |
| NFRC-03 | Reliability | Invalid and concurrent conflicting operations must not corrupt stored information. | Data integrity and concurrency tests |
| NFRC-04 | Usability | Requesters and operational staff should complete common workflows without unnecessary complexity. | Task-based usability evaluation |
| NFRC-05 | Maintainability | Core business rules should be independently testable and separated from presentation concerns. | Automated unit tests and coverage analysis |
| NFRC-06 | Portability | Application deployment should be reproducible through Docker. | Fresh deployment and smoke testing |

Observable thresholds, measurement conditions, and detailed verification methods will be established during CIHD-6.

Development process requirements such as TDD, automated verification, continuous integration, and code review will be documented separately from user-visible functionality.

## 8. Preliminary Business Rules

### 8.1 Business Rule Register

| Candidate ID | Proposed Business Rule |
|---|---|
| BRC-01 | Only authenticated active users with the Requester role may create support tickets. |
| BRC-02 | Every ticket must contain a valid title, description, category, location, and impact selection. |
| BRC-03 | Newly created tickets must have Open status and Medium default priority. |
| BRC-04 | Only authorized coordinators may assign technicians or modify ticket priorities in the initial MVP. |
| BRC-05 | Only active users with the Technician role may receive technician assignments. |
| BRC-06 | A ticket may have at most one assigned technician at a time. |
| BRC-07 | Ticket status transitions must follow the permitted lifecycle and authorization rules. |
| BRC-08 | A valid resolution note is required before resolving a ticket. |
| BRC-09 | Only the ticket owner may close or reopen an eligible resolved ticket. |
| BRC-10 | A ticket without a qualifying initial response becomes overdue strictly after its response deadline. |
| BRC-11 | Significant assignment, priority, and status changes must record the responsible actor and timestamp. |
| BRC-12 | Invalid, unauthorized, and stale operations must not modify existing ticket data. |
| BRC-13 | Ticket titles must contain between 5 and 100 characters inclusive after trimming. |
| BRC-14 | Ticket descriptions must contain between 20 and 2000 characters inclusive after trimming. |
| BRC-15 | Resolution notes must contain at least 20 non-whitespace characters. |
| BRC-16 | A Resolved ticket may be reopened within 72 elapsed hours of its latest resolution, including the exact time boundary. |
| BRC-17 | The initial response deadline is calculated as the ticket creation timestamp plus 24 elapsed hours. |
| BRC-18 | The first authorized Assigned-to-In Progress transition represents the initial response. |
| BRC-19 | Tickets must use one of the six supported technical categories. |
| BRC-20 | Ticket priority must be Low, Medium, High, or Critical. |
| BRC-21 | Overdue must be represented as a flag independent of ticket lifecycle status. |
| BRC-22 | Ticket location or remote-support context and operational impact information must be provided. |

The original response deadline must not be reset by assignment, reassignment, or reopening.

Detailed field validation, authorization conditions, and error handling rules will be established during CIHD-4.

### 8.2 Ticket Categories

| Category | Description |
|---|---|
| Network & Connectivity | Wi-Fi, Eduroam, VPN, and wired network connectivity problems |
| Hardware & Peripherals | Computers, printers, scanners, and peripheral equipment |
| Software & Licensing | Applications, operating systems, and software licensing |
| Account & Access | Institutional accounts, authentication, passwords, and access permissions |
| Classroom / AV Systems | Projectors, interactive boards, classroom computers, and audiovisual systems |
| Other / General | Technical requests and inquiries outside the other categories |

### 8.3 Priority Levels

| Priority | Description |
|---|---|
| Low | Minor issue or request that does not significantly interrupt work |
| Medium | Issue affecting normal activities while an alternative remains available |
| High | Significant issue preventing an individual from performing important activities |
| Critical | Major incident affecting multiple users, essential services, or active teaching activities |

The coordinator determines the final priority using the available ticket information.

Impact information supports this decision but does not automatically determine priority in the initial MVP.

### 8.4 Ticket Impact Levels

| Impact Level | Description |
|---|---|
| Individual | Affects one requester |
| Multiple Users | Affects several users or a shared resource |
| Teaching or Service Disruption | Interrupts active teaching or an important university service |

The requester selects the impact when submitting a ticket.

Impact values and priority values remain separate concepts.

### 8.5 Proposed Ticket Lifecycle

The normal ticket lifecycle is:

Open → Assigned → In Progress → Resolved → Closed

| Current State | Next State | Authorized Actor | Condition |
|---|---|---|---|
| Open | Assigned | Help Desk Coordinator | Eligible technician selected |
| Assigned | In Progress | Assigned IT Technician | Active account and valid assignment |
| In Progress | Resolved | Assigned IT Technician | Valid resolution note |
| Resolved | Closed | Ticket Owner | Requester confirmation |
| Resolved | In Progress | Ticket Owner | Valid reopening period and active assignee |

All other lifecycle transitions are rejected.

Coordinators may reassign Assigned or In Progress tickets without changing their current status.

A Resolved ticket with an inactive assignee may receive a replacement eligible technician before requester reopening.

Closed tickets are terminal within the initial MVP.

Pending User, Pending Vendor, and automatic closure are deferred capabilities.

The application ticket lifecycle is separate from the Jira development workflow.

### 8.6 Initial Response Deadline Policy

The initial response deadline is calculated as:

Initial Response Deadline = Creation Timestamp + 24 Hours

The following conditions apply:

- Time is measured in elapsed hours.
- Timestamps are stored using UTC.
- The first authorized Assigned-to-In Progress transition records the initial response.
- A response recorded at or before the deadline is considered on time.
- A ticket without an initial response is currently overdue only after the deadline.
- A late response remains recorded as late even after the current overdue flag is cleared.
- Assignment, reassignment, and reopening do not reset the original deadline.
- A controlled clock will be used for deterministic deadline testing.

Priority-dependent deadlines and working-hour calendar calculations remain deferred until a subsequent requirements change.

## 9. Operational Constraints

| Constraint ID | Constraint |
|---|---|
| CON-01 | The application will operate as a standalone web-based system. |
| CON-02 | Synthetic data will be used instead of production university information. |
| CON-03 | Local authentication will be used within the initial MVP. |
| CON-04 | The application will use ASP.NET Core, Razor Pages, EF Core, and SQLite. |
| CON-05 | Core business rules will be developed using TDD. |
| CON-06 | Deployment must be reproducible using Docker. |
| CON-07 | The project scope must remain feasible within the semester schedule. |
| CON-08 | External authentication, real notifications, automatic diagnosis, and external inventory integrations are excluded from the initial MVP. |

## 10. Ambiguities, Conflicts, and Decisions

### 10.1 Requirements Decision Register

| Question ID | Initial Question | Refined Project Decision | Source |
|---|---|---|---|
| OQ-01 | Permitted title length | 5–100 characters | Technical design |
| OQ-02 | Permitted description length | 20–2000 characters | IQ-02 |
| OQ-03 | Supported categories | Six categories | IQ-11 |
| OQ-04 | Supported priorities | Low, Medium, High, Critical | IQ-12 |
| OQ-05 | Valid resolution note | Minimum 20 non-whitespace characters | IQ-09 |
| OQ-06 | Reopening period | 72 elapsed hours; working-day interpretation deferred | IQ-05, technical decision |
| OQ-07 | Initial response deadline | Uniform 24 hours for the initial increment | IQ-16, incremental delivery decision |
| OQ-08 | Qualifying response event | First Assigned-to-In Progress transition | Scenario analysis |
| OQ-09 | Technician priority permissions | Coordinator-only modification for initial MVP | IQ-08, scope decision |
| OQ-10 | Technician reassignment | Authorized correction of eligible assignments | INT-F09, scenario analysis |
| OQ-11 | Separate management interface | Excluded from initial MVP | Stakeholder analysis and scope decision |
| OQ-12 | Location information | Mandatory location or remote-support context | IQ-02, IQ-06 |
| OQ-13 | Impact information | Mandatory impact selection | IQ-02 |
| OQ-14 | Overdue representation | Independent calculated flag | IQ-17 |
| OQ-15 | Automatic closure | Deferred; requester confirmation required | IQ-04 |
| OQ-16 | Additional waiting states | Deferred from initial lifecycle | IQ-07 |

The decision register distinguishes stakeholder requests from project scope and technical decisions.

### 10.2 Conflict CF-01 – Response Speed vs. Technician Capacity

**Involved Stakeholders**

Requester, IT Technician, Help Desk Coordinator.

**Conflict**

Requesters expect rapid assistance, while the IT department has limited technical resources.

**Resolution**

Introduce four priority levels, mandatory impact information, controlled assignments, and technician workload visibility.

Maintain a measurable uniform response deadline in the first increment and evaluate priority-dependent escalation in a later increment.

**Rationale**

The solution provides operational prioritization without introducing excessive timing complexity before the initial workflow is implemented.

### 10.3 Conflict CF-02 – Information Visibility vs. Privacy

**Involved Stakeholders**

Requester, IT Technician, Help Desk Coordinator.

**Conflict**

Technicians may require broader access to support requests, while requesters expect their information to remain protected.

**Resolution**

Apply strict role and ticket relationship restrictions.

Requesters access their own tickets.

Technicians access assigned tickets.

Coordinators access all operational tickets.

Broader technician visibility is deferred until appropriate team-based access policies are specified.

**Rationale**

The initial model provides understandable, enforceable, and testable access restrictions.

### 10.4 Conflict CF-03 – Resolution Speed vs. Resolution Quality

**Involved Stakeholders**

IT Technician, Requester, IT Department Manager.

**Conflict**

Technicians may prioritize rapid completion, while requesters and management require meaningful technical documentation.

**Resolution**

Require resolution notes containing at least 20 non-whitespace characters before allowing a transition to Resolved.

Allow requesters to confirm resolution or reopen eligible tickets.

**Rationale**

The solution establishes a measurable minimum documentation condition and preserves requester involvement in final closure.

The length threshold does not independently guarantee technical accuracy or meaningful content.

### 10.5 Conflict CF-04 – Administrative Flexibility vs. Workflow Consistency

**Involved Stakeholders**

Help Desk Coordinator, IT Technician.

**Conflict**

Operational staff require flexibility in assignment and escalation, while uncontrolled changes may create inconsistent states or responsibilities.

**Resolution**

Allow coordinator-controlled priority changes and technician reassignment.

Preserve significant change history.

Reject unauthorized and stale operations.

Defer technician-controlled priority escalation until its authorization rules are defined.

**Rationale**

This approach maintains operational accountability while allowing essential assignment corrections.

### 10.6 Ambiguous Requirement Refinement

**Initial Statement**

The system should respond quickly to urgent support requests.

**Identified Ambiguities**

- The definition of an initial response is unspecified.
- The term urgent has no measurable classification.
- The deadline starting point is undefined.
- Deadline boundary behavior is unspecified.
- The effect of reassignment and reopening is unclear.
- Working-hour and elapsed-hour interpretations differ.

**Refined Initial Requirement**

Each ticket receives an initial response deadline of 24 elapsed hours from its creation timestamp.

The first authorized Assigned-to-In Progress transition records the initial response.

A response recorded exactly at the deadline is considered on time.

A ticket without a qualifying response becomes overdue strictly after its deadline.

Overdue information is displayed independently of the current ticket status.

Assignment, reassignment, and reopening do not reset the original deadline.

**Future Refinement**

Priority-dependent SLA policies may be introduced through formal requirements change management.

**Rationale**

The refined requirement establishes a measurable threshold, observable response event, explicit timing boundaries, and consistent exception behavior.

## 11. Requirements Grouping and Dependencies

### 11.1 Requirement Groups

| Capability | Related Candidates | Dependencies |
|---|---|---|
| Authentication and Authorization | FRC-01, FRC-14 | Local user accounts and role definitions |
| Ticket Creation and Tracking | FRC-02–05 | Authentication, validation, persistence |
| Classification and Assignment | FRC-06–08, FRC-18 | Ticket creation, technician eligibility, authorization |
| Status Management and Resolution | FRC-09–13, FRC-17 | Assignment, lifecycle rules, data integrity |
| Dashboard and Deadline Monitoring | FRC-15, FRC-16 | Ticket timestamps, priorities, response recording |

### 11.2 Preliminary Implementation Order

1. Establish local authentication and role-based authorization.
2. Implement ticket creation and tracking.
3. Implement ticket classification and priority management.
4. Implement technician assignment and reassignment.
5. Implement ticket lifecycle management.
6. Implement resolution, closure, and reopening.
7. Implement deadline monitoring and the operational dashboard.

Ticket creation and initial response timestamps must be supported from the first relevant development increment.

### 11.3 Prioritization Strategy

MoSCoW prioritization is used to distinguish essential requirements from optional capabilities.

| Priority | Definition |
|---|---|
| Must Have | Required for the initial usable support workflow |
| Should Have | Provides significant operational value but is not essential to the first increment |
| Could Have | Optional enhancement dependent on available development capacity |
| Won't Have for Now | Explicitly deferred from the current release scope |

The eighteen functional requirement candidates define the initial essential workflow.

Priority-dependent SLA policies will be considered during subsequent change management.

Deferred integrations and advanced reporting will not prevent the initial core workflow from being delivered.

## 12. Requirements Traceability

### 12.1 Stakeholder-to-Requirement Mapping

| Stakeholder | Stakeholder Needs | Elicitation Sources | Requirement Candidates |
|---|---|---|---|
| STK-01 – Requester | SN-01, SN-02, SN-03 | IQ-01–05, EL-SC-01, EL-SC-03 | FRC-01–05, FRC-11, FRC-12, FRC-14 |
| STK-02 – IT Technician | SN-04, SN-05, SN-06 | IQ-06–10, EL-SC-02, EL-SC-03 | FRC-08–10, FRC-13 |
| STK-03 – Help Desk Coordinator | SN-07, SN-08, SN-09 | IQ-11–15, EL-SC-02, EL-SC-05 | FRC-06, FRC-07, FRC-13, FRC-15, FRC-16, FRC-18 |
| STK-04 – IT Department Manager | SN-10, SN-11 | IQ-16–20, EL-SC-05 | FRC-15, FRC-16 |
| All Stakeholders | SN-12 | IQ-19, EL-SC-04 | FRC-09, FRC-14, FRC-17, NFRC-02, NFRC-03 |

### 12.2 Interview Finding Traceability

| Finding ID | Related Requirement Candidates |
|---|---|
| INT-F01 | FRC-02, FRC-04, FRC-13 |
| INT-F02 | FRC-02, FRC-03 |
| INT-F03 | FRC-05, FRC-13, FRC-15 |
| INT-F04 | FRC-09, FRC-11 |
| INT-F05 | FRC-12 |
| INT-F06 | FRC-08, FRC-09 |
| INT-F07 | FRC-06, FRC-14 |
| INT-F08 | FRC-10 |
| INT-F09 | FRC-03, FRC-18 |
| INT-F10 | FRC-03, FRC-06 |
| INT-F11 | FRC-06 |
| INT-F12 | FRC-07, FRC-08 |
| INT-F13 | FRC-16 |
| INT-F14 | FRC-15 |
| INT-F15 | FRC-15, FRC-16 |
| INT-F16 | FRC-01, FRC-14 |
| INT-F17 | MVP scope and deferred requirement register |

### 12.3 Future Traceability Structure

The requirement candidates will be mapped to formal identifiers during requirements specification.

The traceability structure will connect:

Stakeholder Need → Elicitation Finding → Requirement Candidate → Formal Requirement → Business Rule → Jira Work Item → Acceptance Criteria → Test Case → Implementation Evidence

This structure will support requirements verification, change impact analysis, implementation tracking, and coverage evaluation.

## 13. Requirements Validation and Review

### 13.1 Requirements Quality Evaluation

| Criterion | Initial Evaluation |
|---|---|
| Correctness | Requirement candidates are connected to reported stakeholder feedback and scenario analysis. |
| Completeness | Five representative scenarios cover the essential workflow. |
| Consistency | Refined priority, authorization, assignment, and lifecycle rules are aligned. |
| Feasibility | The initial scope is constrained to a standalone application and basic service dashboard. |
| Clarity | Requirement identifiers, decisions, exceptions, and timing semantics are explicitly recorded. |
| Testability | Validation conditions, authorization requirements, and time boundaries are identified. |
| Traceability | Stakeholder needs and interview findings are mapped to functional requirement candidates. |

### 13.2 Preliminary Verification Candidates

| Test ID | Verification Focus | Expected Result |
|---|---|---|
| TV-01 | Invalid ticket status transition | Reject operation and preserve state |
| TV-02 | Unauthorized technician assignment | Reject assignment |
| TV-03 | Assignment to inactive technician | Reject assignment |
| TV-04 | Resolution note with 19 non-whitespace characters | Reject resolution |
| TV-05 | Resolution note with 20 non-whitespace characters | Minimum length condition satisfied |
| TV-06 | Initial response exactly at deadline | Response classified as on time |
| TV-07 | No initial response immediately after deadline | Overdue flag is true |
| TV-08 | Reopening exactly at 72-hour boundary | Time condition satisfied |
| TV-09 | Reopening after 72-hour boundary | Reject reopening |
| TV-10 | Concurrent competing assignments | Only one conflicting update succeeds |
| TV-11 | Concurrent closure and reopening | Only one conflicting update succeeds |
| TV-12 | Unauthorized ticket access | Deny access |
| TV-13 | Description containing 19 characters | Reject ticket creation |
| TV-14 | Description containing 20 valid characters | Minimum length condition satisfied |
| TV-15 | Missing location information | Reject ticket creation |
| TV-16 | Missing impact information | Reject ticket creation |
| TV-17 | Unsupported ticket category | Reject ticket creation |
| TV-18 | Coordinator selects Critical priority | Accept valid priority update |
| TV-19 | Technician attempts priority modification | Reject unauthorized update |
| TV-20 | Overdue evaluation of an Assigned ticket | Display overdue flag without changing Assigned status |
| TV-21 | Assignment to user without Technician role | Reject assignment |
| TV-22 | Reassignment of an eligible ticket | Preserve original response deadline |

These verification candidates provide directions for subsequent TDD and integration test design.

Test execution and implementation results will be documented during the corresponding development activities.

### 13.3 Requirements Review Record

| Review Activity | Status |
|---|---|
| Structured Stakeholder Questionnaire | Completed |
| Direct Stakeholder Interaction | Reported responses received |
| Stakeholder Response Analysis | Completed |
| Scenario-Based Analysis | Completed |
| Document Analysis | Completed |
| Stakeholder Feedback Evaluation | Completed |
| Requirement Candidate Identification | Completed |
| Business Rule Candidate Identification | Completed |
| Conflict and Ambiguity Analysis | Completed |
| Preliminary Prioritization | Completed |
| Requirements Traceability | Completed |
| CIHD-3 Documentation Self-Review | Completed – Passed |
| Independent SRS Requirements Review | Planned |
| Formal Requirements Baseline Approval | Planned |

Independent requirements review will be performed during formal requirements specification.

The independent review will evaluate requirement correctness, completeness, consistency, feasibility, clarity, testability, and traceability.

Identified issues and resulting decisions will be recorded separately.

### 13.4 Elicitation Findings Summary

| Category | Quantity |
|---|---|
| Identified Stakeholder Roles | 4 |
| Elicitation Techniques | 3 |
| Structured Interview Questions | 20 |
| Recorded Interview Answers | 19 |
| Requirements Findings | 17 |
| Feedback Evaluation Entries | 18 |
| Accepted Pre-Baseline Refinements | 8 |
| Deferred Requirements | 20 |
| Operational Scenarios | 5 |
| Functional Requirement Candidates | 18 |
| Non-Functional Requirement Candidates | 6 |
| Preliminary Business Rules | 22 |
| Operational Constraints | 8 |
| Requirements Decision Entries | 16 |
| Analyzed Stakeholder Conflicts | 4 |
| Preliminary Verification Candidates | 22 |

### 13.5 Subsequent Requirements Engineering Activities

| Work Item | Activity | Expected Deliverable |
|---|---|---|
| CIHD-4 | Define Business Rules | Business Rules Specification |
| CIHD-5 | Define Initial User and System Requirements | Formal User and System Requirements |
| CIHD-6 | Define Non-Functional Requirements | Measurable Non-Functional Requirements |
| CIHD-7 | Requirements Prioritization and Initial Backlog | Prioritized Requirements and Development Backlog |

Subsequent requirements engineering activities will establish at least:

- Six user requirements.
- Twelve system requirements.
- Four measurable non-functional requirements.
- Two form-based requirements specifications.
- One decision table.
- Detailed acceptance criteria for implementation work items.

Requirements changes occurring after the first formal baseline will be recorded through the project's requirements change management process.

### 13.6 Conclusion

Requirements elicitation has established a structured foundation for Campus IT Help Desk through stakeholder feedback, scenario-based analysis, and document analysis.

The findings identify centralized ticket management, accurate ticket information, controlled assignment, role-based authorization, resolution quality, deadline monitoring, and operational visibility as essential capabilities.

Stakeholder feedback has resulted in eight initial requirement refinements, including expanded categories and priorities, improved validation requirements, and additional operational information.

The initial scope remains focused on delivering a complete and testable support ticket workflow.

Deferred requirements have been recorded to preserve stakeholder expectations and support subsequent prioritization.

The resulting requirement candidates and project decisions provide the foundation for detailed business rule specification and formal requirements engineering.

## 14. Revision History and Assistance Record

### 14.1 Revision History

| Version | Description |
|---|---|
| 0.1 | Initial questionnaire, scenario analysis, and requirement candidates |
| 0.2 | Expanded stakeholder perspectives, findings, and requirements traceability |
| 0.3 | Integrated internal evaluation, document analysis, conflict resolution, and preliminary verification |
| 1.0 | Incorporated reported stakeholder interview responses, feedback evaluation, revised requirement candidates, expanded business rules, and deferred requirement register |

### 14.2 Assistance Record

AI assistance was used to organize the stakeholder questionnaire, translate and summarize the provided interview responses, analyze requirement conflicts, refine requirement candidates, and prepare traceability and verification tables.

The project author is responsible for reviewing the resulting documentation, verifying interview metadata, and adopting and explaining the documented project decisions.

## 15. References

- Software Engineering Semester Project Guidelines – Section 2: Client, Stakeholders, and Scope.
- Software Engineering Semester Project Guidelines – Section 3: Requirements Engineering.
- Software Engineering Semester Project Guidelines – Section 13: Topic 4 – IT Help Desk and Service Request Workflow.
- Software Engineering Semester Project Guidelines – Section 14: Responsible Use of Assistance.
- Campus IT Help Desk – Project Proposal.
- CIHD-DOC-001 – Kanban Workflow Policies and Metrics.
- CIHD-DOC-002 – Stakeholder Identification and Analysis.
- INT-01 – Stakeholder Interview with Görkem Öcal, Help Desk Coordinator perspective, as reported by the project author.