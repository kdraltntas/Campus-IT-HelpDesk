# Campus IT Help Desk
## Stakeholder Identification and Analysis

| Document Information | Value |
|---|---|
| Document ID | CIHD-DOC-002 |
| Related Work Item | CIHD-2 |
| Version | 1.0 |
| Planned Start Date | 2026-11-10 |
| Planned Completion Date | 2026-11-11 |
| Methodology | Kanban |
| Status | Approved |

## 1. Purpose

This document identifies and analyzes the stakeholders associated with the Campus IT Help Desk system.

The purpose of stakeholder analysis is to understand stakeholder needs, expectations, responsibilities, interests, and decision-making authority before defining detailed system requirements.

The findings will provide a foundation for requirements elicitation, business rule definition, requirements prioritization, and system modeling.

## 2. System Context

Campus IT Help Desk is a web-based support ticket management system designed for a university IT department.

The system will centralize technical support requests related to network connectivity, hardware, software, and user accounts.

Requesters will submit support tickets, IT technicians will investigate and resolve assigned issues, and Help Desk Coordinators will manage priorities, assignments, and operational workflows.

The IT Department Manager will evaluate service performance and define operational policies.

## 3. Client Identification

| Attribute | Description |
|---|---|
| Client | University IT Department |
| Client Type | Simulated organizational client |
| Primary Client Representative | Help Desk Coordinator |
| Business Domain | IT Support and Service Request Management |
| Primary Objective | Efficient, traceable, and reliable management of technical support requests |

The Help Desk Coordinator represents the operational needs of the client and provides input regarding ticket classification, prioritization, assignment, and workflow requirements.

The IT Department Manager represents higher-level organizational objectives and service performance expectations.

## 4. Stakeholder Register

| Stakeholder ID | Stakeholder | Classification |
|---|---|---|
| STK-01 | Requester (Student or Staff) | Direct |
| STK-02 | IT Technician | Direct |
| STK-03 | Help Desk Coordinator | Direct |
| STK-04 | IT Department Manager | Indirect |

Direct stakeholders interact with the application to perform operational activities.

Indirect stakeholders are affected by the system's performance and outcomes without necessarily participating in daily application operations.

## 5. Detailed Stakeholder Analysis

### 5.1 STK-01 – Requester

**Description**

A university student or staff member who experiences a technical problem and requires assistance from the IT department.

**Primary Goals**

- Submit technical support requests easily.
- Receive timely technical assistance.
- Track the progress of submitted tickets.
- Review and confirm ticket resolutions.

**Needs and Expectations**

- A simple and understandable user interface.
- Clear ticket status information.
- Protection of personal and ticket-related information.
- Appropriate handling of unresolved technical problems.
- The ability to reopen eligible tickets.

**Responsibilities**

- Provide accurate problem descriptions.
- Select an appropriate ticket category.
- Review ticket resolutions.
- Provide additional information when necessary.

**Decision-Making Authority**

The requester may create tickets, review their own tickets, and perform permitted closure or reopening operations.

The requester cannot assign technicians or modify operational priorities.

**Influence:** Medium

**Interest:** High

### 5.2 STK-02 – IT Technician

**Description**

An IT department employee responsible for investigating and resolving assigned technical support tickets.

**Primary Goals**

- Access assigned support requests efficiently.
- Investigate and resolve technical problems.
- Maintain accurate resolution records.
- Manage assigned workload effectively.

**Needs and Expectations**

- Clear ticket descriptions and category information.
- Visibility of assigned tickets.
- Access to relevant priority and deadline information.
- Controlled and predictable status transitions.
- Protection against conflicting ticket updates.

**Responsibilities**

- Review assigned tickets.
- Start work on assigned technical problems.
- Update ticket progress.
- Record valid resolution notes.
- Follow established operational procedures.

**Decision-Making Authority**

The IT Technician may perform authorized status transitions on assigned tickets and record resolution information.

Technicians cannot independently assign tickets or override coordinator-controlled priorities.

**Influence:** Medium

**Interest:** High

### 5.3 STK-03 – Help Desk Coordinator

**Description**

An IT department employee responsible for supervising daily help desk operations and distributing support requests among technicians.

**Primary Goals**

- Maintain an organized support request workflow.
- Ensure appropriate technician assignment.
- Prioritize urgent technical problems.
- Monitor unresolved and overdue tickets.

**Needs and Expectations**

- Access to all support tickets.
- Ticket categorization and prioritization controls.
- Technician assignment functionality.
- Visibility of technician workload.
- Dashboard information regarding ticket status and deadlines.

**Responsibilities**

- Review incoming support requests.
- Classify and prioritize tickets.
- Assign tickets to available and active technicians.
- Monitor workflow progress.
- Identify operational delays and assignment problems.

**Decision-Making Authority**

The Help Desk Coordinator has operational authority over ticket classification, prioritization, technician assignment, and permitted administrative workflow actions.

The coordinator is the primary client representative for operational requirements.

**Influence:** High

**Interest:** High

### 5.4 STK-04 – IT Department Manager

**Description**

An organizational decision-maker responsible for IT service quality, resource allocation, and departmental performance.

The manager is an indirect stakeholder because daily ticket processing is not required for this role.

**Primary Goals**

- Improve IT service quality.
- Reduce unresolved support requests.
- Monitor operational efficiency.
- Evaluate response performance.

**Needs and Expectations**

- Reliable service performance information.
- Visibility of unresolved and overdue tickets.
- Consistent operational procedures.
- Evidence of effective resource utilization.
- Compliance with organizational policies.

**Responsibilities**

- Define service-level expectations.
- Evaluate departmental performance.
- Approve significant operational policy changes.
- Make resource allocation decisions.

**Decision-Making Authority**

The IT Department Manager has strategic authority over service-level policies and major operational changes.

The manager may receive summarized performance information through the Help Desk Coordinator without directly operating the application.

**Influence:** High

**Interest:** Medium

## 6. Stakeholder Needs Summary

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

These stakeholder needs are preliminary candidates and will be refined during requirements elicitation.

Stakeholder need identifiers will be referenced by relevant user and system requirements to establish requirements traceability.

## 7. Stakeholder Influence and Interest Analysis

| Stakeholder | Influence | Interest | Engagement Strategy |
|---|---|---|---|
| Requester | Medium | High | Keep informed and collect feedback |
| IT Technician | Medium | High | Consult regularly |
| Help Desk Coordinator | High | High | Manage closely |
| IT Department Manager | High | Medium | Keep satisfied |

The Help Desk Coordinator requires close engagement because operational requirements directly affect the core workflow.

Requesters and technicians provide essential information regarding usability, functionality, and daily operational needs.

The IT Department Manager should be consulted regarding strategic decisions and service-level policies.

## 8. Potential Stakeholder Conflicts

### 8.1 Conflict CF-01 – Response Speed vs. Technician Capacity

**Involved Stakeholders:** Requester, IT Technician, Help Desk Coordinator.

Requesters may expect immediate technical assistance, while the IT department has limited technician availability.

**Proposed Resolution**

Introduce coordinator-controlled prioritization, technician assignment, and response-deadline monitoring.

### 8.2 Conflict CF-02 – Information Visibility vs. Privacy

**Involved Stakeholders:** Requester, IT Technician, Help Desk Coordinator.

Operational staff require access to support ticket information, while requesters expect their personal information to remain protected.

**Proposed Resolution**

Apply role-based authorization and ticket ownership restrictions.

Requesters should only access their own tickets. Technicians should access assigned tickets, while coordinators require broader operational access.

### 8.3 Conflict CF-03 – Fast Resolution vs. Resolution Quality

**Involved Stakeholders:** IT Technician, Requester, IT Department Manager.

Technicians may attempt to complete tickets quickly, while requesters and management expect properly documented and reliable solutions.

**Proposed Resolution**

Require valid resolution notes, controlled status transitions, requester confirmation, and eligible ticket reopening.

### 8.4 Conflict CF-04 – Administrative Flexibility vs. Workflow Consistency

**Involved Stakeholders:** Help Desk Coordinator, IT Technician.

Coordinators require operational flexibility, while technicians require predictable workflow rules.

**Proposed Resolution**

Define explicit authorization rules and permitted ticket state transitions. Reject unauthorized or invalid operations and maintain a traceable history of significant changes.

## 9. Stakeholder Decision Authority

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

Final system permissions will be defined in the Software Requirements Specification and corresponding business rules.

## 10. Stakeholder Communication Plan

| Stakeholder | Communication Method | Planned Frequency | Purpose |
|---|---|---|---|
| Requester | Interview and prototype feedback | During requirements elicitation and acceptance evaluation | Identify usability and support needs |
| IT Technician | Interview and scenario evaluation | During requirements analysis and workflow development | Validate technical workflow expectations |
| Help Desk Coordinator | Requirements review and product demonstration | Weekly, when available | Validate priorities, assignment, and operational rules |
| IT Department Manager | Progress summary and policy review | Major project checkpoints | Evaluate service-level expectations |

This table represents the planned communication strategy.

Completed interactions will be recorded separately with actual dates, participants, findings, and resulting decisions.

## 11. Initial Assumptions

| Assumption ID | Description |
|---|---|
| ASM-01 | The university IT department operates a centralized technical support service. |
| ASM-02 | Requesters and IT personnel use authenticated accounts. |
| ASM-03 | Each ticket can have at most one assigned technician at a time. |
| ASM-04 | The Help Desk Coordinator is responsible for ticket assignments and priorities. |
| ASM-05 | The IT Department Manager does not require a separate application interface within the MVP. |
| ASM-06 | Initial service deadlines will be defined during requirements engineering. |
| ASM-07 | The application will use synthetic data instead of production university information. |
| ASM-08 | Stakeholder needs and operational rules require further validation. |

Assumptions will be reviewed during requirements elicitation. Confirmed assumptions may become formal requirements or business rules.

## 12. Requirements Elicitation Preparation

The stakeholder analysis identifies the following priority areas for subsequent requirements elicitation:

- Ticket submission and input validation.
- User authentication and role-based authorization.
- Ticket classification and priority management.
- Technician assignment and workload management.
- Permitted ticket status transitions.
- Resolution note requirements.
- Ticket closure and reopening.
- Response deadlines and overdue ticket monitoring.
- Data integrity and concurrent modifications.
- Usability and operational performance.

The project will use stakeholder interviews and scenario-based evaluation as complementary elicitation techniques.

Independent feedback will be requested to evaluate the initial requirements and identify missing or ambiguous behavior.

## 13. Conclusion

Four stakeholder roles have been identified, including three direct stakeholders and one indirect stakeholder.

The analysis establishes preliminary stakeholder needs, operational responsibilities, influence levels, communication strategies, potential conflicts, and decision-making authority.

The Help Desk Coordinator has been identified as the primary operational client representative.

The findings of this document will support subsequent requirements elicitation, business rule definition, user requirements, system requirements, and acceptance criteria.

Stakeholder needs and assumptions remain subject to validation.

## 14. Revision History

| Version | Description |
|---|---|
| 1.0 | Initial stakeholder identification and analysis |

## 15. References

- Software Engineering Semester Project Guidelines – Requirements Engineering and Stakeholder Analysis.
- Campus IT Help Desk – Project Proposal.
- CIHD-DOC-001 – Kanban Workflow Policies and Metrics.