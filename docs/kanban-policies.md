# Campus IT Help Desk
## Kanban Workflow Policies and Metrics

| Document Information | Value |
|---|---|
| Document ID | CIHD-DOC-001 |
| Related Work Item | CIHD-1 |
| Version | 1.0 |
| Methodology | Kanban |
| Planned Project Start | 2026-11-09 |
| Planned Project End | 2026-12-20 |
| Status | Approved |

## 1. Purpose

This document defines the explicit Kanban policies used throughout the Campus IT Help Desk project. Its purpose is to maintain a controlled development workflow, limit work in progress, ensure consistent quality, and support evidence-based process improvement.

## 2. Work Item Definition

A work item represents a clearly defined and independently verifiable unit of project work.

The following Jira work types are used:

- **Epic:** A major capability or group of related work items.
- **Story:** A user-oriented requirement or feature.
- **Task:** A technical, organizational, or documentation activity.
- **Bug:** A defect requiring investigation and correction.
- **Subtask:** A smaller activity belonging to a parent work item.

Each actionable work item must have a clear summary, description, priority, assignee, and acceptance criteria.

## 3. Kanban Workflow

The workflow consists of five states:

**Backlog → Ready → In Progress → Review → Done**

### 3.1 Backlog

The Backlog contains proposed and prioritized work items that have not yet been selected for implementation.

**Entry Policy:**

- Newly created work items enter the Backlog.
- Deferred work items may return from Ready.

**Exit Policy:**

- The work item satisfies the Definition of Ready.
- Its priority and dependencies have been evaluated.
- Capacity is available in Ready.

### 3.2 Ready

Ready contains work items that are sufficiently defined and available for implementation.

**Entry Policy:**

- Acceptance criteria are defined.
- Required dependencies are identified.
- The work item is assigned and prioritized.

**Exit Policy:**

- Capacity is available in In Progress.
- The assignee selects the highest-priority eligible work item.

Items may return to Backlog through the Defer transition when requirements, dependencies, or priorities change.

### 3.3 In Progress

In Progress contains work items undergoing active development or execution.

**Entry Policy:**

- The work item satisfies the Definition of Ready.
- The WIP limit permits additional work.

**Activities:**

- Requirements analysis and design when applicable.
- Test-driven development for core business rules.
- Implementation and refactoring.
- Automated testing.
- Documentation updates.

**Exit Policy:**

- The required implementation or deliverable is complete.
- Relevant local verification checks have passed.
- Capacity is available in Review.
- The work item is ready for review.

### 3.4 Review

Review contains completed implementations or deliverables awaiting verification.

**Review Activities:**

- Acceptance criteria verification.
- Code quality and maintainability checks.
- Automated test and CI result inspection.
- Requirements traceability verification.
- Documentation review.

If deficiencies are identified, the Request Changes transition returns the work item to In Progress. Rework takes priority over starting new work.

The item may proceed to Done only when the Definition of Done is satisfied.

### 3.5 Done

Done contains work items that satisfy all applicable completion criteria.

Completed work items remain in Done. Defects discovered after completion are recorded as linked Bug work items.

### 3.6 Workflow Transitions

| Source | Destination | Transition |
|---|---|---|
| Start | Backlog | Create |
| Backlog | Ready | Ready |
| Ready | Backlog | Defer |
| Ready | In Progress | In Progress |
| In Progress | Review | Review |
| Review | In Progress | Request Changes |
| Review | Done | Done |

Transitions must comply with the defined entry and exit policies.

## 4. Work-in-Progress Limits

| Workflow State | Minimum | Maximum |
|---|---|---|
| Backlog | None | Unlimited |
| Ready | None | 3 |
| In Progress | None | 1 |
| Review | None | 1 |
| Done | None | Unlimited |

Work must be pulled according to available capacity rather than pushed into a full workflow state.

The primary objective is to finish existing work before starting new work.

WIP limits will be configured and monitored through the Jira Kanban board.

## 5. Definition of Ready (DoR)

A work item is ready when:

- Its objective and scope are clearly defined.
- Its acceptance criteria are measurable or verifiable.
- Relevant requirement IDs are identified where applicable.
- Dependencies and known risks are documented.
- Its priority and assignee are defined.
- Its scope is sufficiently small to complete within a manageable development period.
- Necessary tools and information are available.

Work items that do not satisfy these conditions remain in the Backlog.

## 6. Definition of Done (DoD)

A work item is considered Done when:

- All applicable acceptance criteria are satisfied.
- Required implementation or documentation is complete.
- Relevant automated tests pass.
- TDD evidence is preserved for applicable business rules.
- Required CI checks are successful.
- Required review activities are completed.
- Relevant requirements and documentation are updated.
- The work item is linked to relevant commits, tests, or documents.
- No unresolved critical defect prevents the intended use.

For documentation-only tasks, automated build and software testing requirements may be marked as not applicable with justification.

Code completion alone does not establish release readiness. Release readiness additionally requires successful packaging, deployment, and operational verification where applicable.

## 7. Blocked Work Policy

A work item is considered blocked when progress cannot continue because of an unresolved dependency, missing information, technical issue, or external constraint.

When a work item becomes blocked:

1. Mark the work item using the Jira flag or impediment mechanism.
2. Record the blocking reason and responsible owner.
3. Record the actual blocking date and time.
4. Identify the next action required to remove the blockage.
5. Review the blockage during regular workflow inspections.
6. Remove the flag when the issue is resolved and record the resolution.

Blocked work remains in its current workflow state and continues to count toward the applicable WIP limit.

## 8. WIP Breach Policy

WIP limits must not be exceeded during normal operation.

If a limit is exceeded:

- Record the affected workflow state.
- Document the reason and duration of the breach.
- Prioritize completing existing work before starting additional items.
- Evaluate whether the breach indicates a workflow bottleneck.
- Record corrective actions and review their effectiveness.

Temporary exceptions must be explicitly justified and must not become routine practice.

## 9. Flow Metrics

### 9.1 Work in Progress (WIP)

WIP represents the number of started but unfinished actionable work items.

**WIP = Items in In Progress + Items in Review**

Ready queue size will be monitored separately.

Blocked items remain included in WIP.

### 9.2 Throughput

Throughput represents the number of actionable work items completed during a defined period.

**Throughput = Number of Completed Work Items per Period**

Measurement period: Monday through Sunday.

An item is counted when it reaches Done.

### 9.3 Cycle Time

Cycle time represents the elapsed time between the first transition into In Progress and the transition into Done.

**Cycle Time = Completion Timestamp − First In Progress Timestamp**

Time spent blocked or undergoing rework is included.

Returning from Review to In Progress does not reset the cycle-time measurement.

### 9.4 Work Item Age

Work item age represents the elapsed time since an unfinished work item first entered In Progress.

**Work Item Age = Current Timestamp − First In Progress Timestamp**

This metric applies to started work items that have not reached Done.

### 9.5 Measurement Policy

Metrics will be calculated using actual Jira status transition timestamps.

Calendar time will be used consistently. Weekly results will be recorded in the project documentation.

Epic-level containers will be excluded from delivery metrics. Parent items and subtasks will not be counted twice. Any difference between Jira column counts and the defined analytical scope will be documented.

Planned dates will be maintained separately from actual execution timestamps.

### 9.6 Metric Summary

| Metric | Measurement | Frequency |
|---|---|---|
| Work in Progress | Number of started and unfinished items | Daily |
| Throughput | Number of completed items | Weekly |
| Cycle Time | Time from In Progress to Done | Per completed item |
| Work Item Age | Time since work started | Daily |
| WIP Breaches | Frequency and duration of limit violations | Per occurrence |
| Blocked Work | Reason and duration of blockage | Per occurrence |

## 10. Project Role Responsibilities

The project follows an instructor-approved three-role team simulation model.

| Name | Role | Primary Responsibilities |
|---|---|---|
| Kadir Altıntaş | Project Coordinator & Requirements Engineer | Requirements engineering, SRS documentation, backlog prioritization, stakeholder coordination, and Kanban metrics |
| Emre Yılmaz | Software Developer | Software architecture, database design, backend development, frontend development, implementation, and refactoring |
| Deniz Arslan | QA & DevOps Engineer | Test planning, TDD, automated testing, quality verification, CI/CD, deployment, and defect analysis |

### 10.1 Project Coordinator & Requirements Engineer

- Manage the project backlog and work item priorities.
- Coordinate requirements elicitation and validation.
- Maintain the Software Requirements Specification.
- Monitor Kanban metrics and workflow policies.
- Maintain project documentation and risk records.
- Coordinate progress reporting.

### 10.2 Software Developer

- Design the application architecture.
- Develop the database structure.
- Implement backend business logic.
- Develop frontend components.
- Perform refactoring and technical integration.
- Maintain source code quality and documentation.

### 10.3 QA & DevOps Engineer

- Design and maintain automated tests.
- Apply Test-Driven Development practices.
- Verify acceptance criteria.
- Configure and maintain CI/CD pipelines.
- Manage Docker-based deployment.
- Investigate defects and document corrective actions.

### 10.4 Cross-Functional Responsibilities

Responsibilities are cross-functional rather than permanently isolated.

The role model covers requirements engineering, implementation, testing, documentation, and quality assurance.

All technical work is performed under the approved simulation arrangement. Role-based reviews are distinguished from independent external reviews.

Actual contributions, work item history, and verification results will be maintained through Jira and GitHub.

## 11. Git and Review Policy

- Work items involving source code changes will use short-lived feature branches.
- Branch names, commit messages, and pull requests will reference the corresponding Jira work item ID.
- Changes will be verified before integration into the main branch.
- Relevant automated checks must pass before normal integration.
- Failed TDD revisions may be retained on feature branches for evidence.
- The main branch must remain in a usable condition.
- Code reviews must evaluate correctness, readability, maintainability, and test coverage.
- Independent review will be requested where required and available.
- Any adaptation of the standard peer-review requirement must follow the instructor-approved arrangement.

## 12. Continuous Improvement

The Kanban workflow will be inspected regularly to identify:

- Workflow bottlenecks.
- WIP limit breaches.
- Aging work items.
- Repeated defects.
- Long cycle times.
- Unnecessary waiting and rework.

At least two process improvements will be documented with before-and-after evidence.

Each improvement record will identify:

- The observed problem.
- Supporting measurements or evidence.
- The proposed corrective action.
- The implemented improvement.
- The measured outcome.

## 13. Policy Management

This document will be maintained under version control.

Changes to workflow states, WIP limits, completion criteria, and measurement policies must be documented with their rationale and effective date.

The project will preserve Jira work item history, Git revisions, test evidence, CI results, and actual review records to support traceability and final assessment.

### Revision History

| Version | Description |
|---|---|
| 1.0 | Initial Kanban workflow policies and measurement definitions |

## 14. References

- Software Engineering Semester Project Guidelines – Section 1: Team Formation and Method Selection.
- Section 6: Git Collaboration and Code Review.
- Section 7: Test Driven Development and Test Strategy.
- Section 9: Defect Learning and Process Metrics.
- Section 11: Definition of Done and Final Demonstration.