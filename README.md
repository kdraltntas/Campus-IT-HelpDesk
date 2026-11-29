# Campus IT Help Desk

A web-based IT help desk and service request management application developed as a Software Engineering semester project.

## Project Overview

Campus IT Help Desk aims to centralize technical support requests within a university environment.

The application provides a structured workflow for ticket creation, classification, prioritization, technician assignment, technical resolution, requester confirmation, and initial response deadline monitoring.

## Project Information

| Attribute | Value |
|---|---|
| Project Name | Campus IT Help Desk |
| Course | Software Engineering |
| Academic Term | 2026–2027 Fall Semester |
| Project Topic | Topic 4 – IT Help Desk and Service Request Workflow |
| Development Methodology | Kanban |
| Project Management | Jira |
| Jira Project Key | CIHD |
| Version | 0.1.0-dev |
| Current Status | Project Foundation |

## Core Features

The following capabilities are planned for the initial Minimum Viable Product:

- Local user authentication.
- Role-based authorization.
- Technical support ticket creation.
- Ticket input validation.
- Ticket tracking and history.
- Ticket classification and prioritization.
- Technician assignment and reassignment.
- Controlled ticket lifecycle transitions.
- Technical resolution documentation.
- Requester confirmation and ticket closure.
- Time-limited ticket reopening.
- Initial response deadline monitoring.
- Operational coordinator dashboard.
- Optimistic concurrency control.
- Persistent audit history.

## User Roles

| Role | Responsibilities |
|---|---|
| Requester | Create, track, close, and reopen personal support tickets |
| IT Technician | Investigate and resolve assigned tickets |
| Help Desk Coordinator | Classify, prioritize, assign, reassign, and monitor tickets |

## Ticket Lifecycle

Open → Assigned → In Progress → Resolved → Closed

An eligible Resolved ticket may return to In Progress through an authorized reopening operation.

Overdue information is represented independently of ticket lifecycle status.

## Initial Business Rules

| Parameter | Initial Value |
|---|---|
| Supported Categories | 6 |
| Priority Levels | Low, Medium, High, Critical |
| Default Priority | Medium |
| Impact Levels | 3 |
| Maximum Current Assignees | 1 |
| Ticket Title Length | 5–100 characters |
| Ticket Description Length | 20–2000 characters |
| Ticket Location Length | 1–200 characters |
| Minimum Resolution Note Length | 20 non-whitespace characters |
| Initial Response Deadline | 24 elapsed hours |
| Reopening Period | 72 elapsed hours |
| Timestamp Standard | UTC |

Detailed business rules are maintained in the Business Rules Specification.

## Technology Stack

| Component | Technology |
|---|---|
| Programming Language | C# |
| Framework | ASP.NET Core |
| Runtime | .NET 10 |
| User Interface | Razor Pages |
| Frontend Styling | Bootstrap |
| Database | SQLite |
| Object-Relational Mapping | Entity Framework Core |
| Architecture | Modular Monolith |
| Automated Testing | xUnit |
| Version Control | Git |
| Repository Hosting | GitHub |
| Continuous Integration | GitHub Actions |
| Containerization | Docker |
| UML Modeling | PlantUML |
| Development Environment | Visual Studio Code |

## Project Management

The project follows the Kanban development methodology.

### Workflow

Backlog → Ready → In Progress → Review → Done

### Work-in-Progress Limits

| Column | WIP Limit |
|---|---:|
| Backlog | Unlimited |
| Ready | 3 |
| In Progress | 1 |
| Review | 1 |
| Done | Unlimited |

Development activities shall remain traceable to Jira work items, requirements, business rules, Git commits, and verification evidence.

## Requirements Engineering

| Artifact | Quantity |
|---|---:|
| Stakeholder Roles | 4 |
| Stakeholder Needs | 12 |
| User Requirements | 8 |
| Functional System Requirements | 23 |
| Non-Functional Requirements | 6 |
| Business Rules | 22 |
| Product Epics | 6 |
| Planned User Stories | 14 |
| Planned Quality and Technical Tasks | 6 |
| Preliminary Verification Candidates | 60 |
| Planned Acceptance Test Scenarios | 5 |

The initial requirements engineering documentation has been prepared. Formal SRS baseline approval and independent requirements review remain pending.

## Quality Objectives

| Quality Attribute | Planned Acceptance Target |
|---|---|
| Performance | p95 response time of at most 2 seconds under the defined reference workload |
| Security | 100% pass rate for defined security verification scenarios |
| Reliability | Zero data integrity violations across defined reliability scenarios |
| Usability | At least 90% successful task completion |
| Maintainability | At least 80% core business logic line coverage |
| Portability | Two successful clean Docker deployments with all smoke tests passing |

These values represent planned acceptance targets, not measured implementation results.

## Development Approach

The project adopts the following software engineering practices:

- Requirements-driven development.
- Incremental delivery.
- Test-Driven Development (TDD).
- Red–Green–Refactor cycles.
- Unit and integration testing.
- Acceptance testing.
- Git-based version control.
- Pull request and code review workflows.
- Continuous integration.
- Requirements traceability.
- Controlled requirements change management.
- Reproducible deployment.

## Development Roadmap

| Increment | Scope |
|---|---|
| INC-00 | Project Foundation |
| INC-01 | Authentication and Ticket Creation |
| INC-02 | Classification and Technician Assignment |
| INC-03 | Ticket Lifecycle Management |
| INC-04 | SLA and Operational Dashboard |
| INC-05 | Requirements Evolution, Quality Verification, and Release |

## Documentation

| Document | Description |
|---|---|
| [Kanban Workflow Policies and Metrics](docs/kanban-policies.md) | Workflow policies, WIP limits, and process metrics |
| [Stakeholder Identification and Analysis](docs/stakeholder-analysis.md) | Stakeholder roles, needs, and conflicts |
| [Requirements Elicitation](docs/requirements-elicitation.md) | Elicitation findings and preliminary requirements |
| [Business Rules Specification](docs/business-rules.md) | Formal domain rules and verification candidates |
| [User and System Requirements](docs/user-system-requirements.md) | Functional requirements and traceability |
| [Non-Functional Requirements](docs/non-functional-requirements.md) | Measurable quality requirements |
| [Requirements Prioritization and Backlog](docs/requirements-prioritization-and-backlog.md) | Product backlog and development planning |
| [Git and GitHub Repository Setup](docs/repository-setup.md) | Repository initialization, configuration, and synchronization evidence |

Additional technical documentation will be introduced as development progresses.

## Prerequisites

The planned development environment requires:

- Git.
- .NET 10 SDK.
- Visual Studio Code.
- Docker Desktop or a compatible Docker runtime.

## Build and Run

The application solution has not yet been initialized.

Build, test, and execution instructions will be added after the project structure and automated test infrastructure have been configured.

## Testing

The project will use xUnit for automated verification.

Planned testing activities include:

- Unit testing.
- Integration testing.
- Boundary value analysis.
- Equivalence partitioning.
- Decision table testing.
- State transition testing.
- Authorization testing.
- Concurrency testing.
- Acceptance testing.
- Performance testing.
- Deployment smoke testing.

Actual test results and coverage reports will be recorded during implementation.

## Security and Privacy

The project uses synthetic demonstration data.

Production university credentials, authentication secrets, private configuration values, and sensitive operational information shall not be committed to the repository.

## Project Status

The project is currently in the foundation stage.

Initial requirements engineering documentation has been completed. Application implementation, automated verification, continuous integration, and deployment verification have not yet been completed.

## Academic Use

This repository is maintained for an academic Software Engineering semester project.

Development activities, verification results, and project evidence shall reflect actual completed work.