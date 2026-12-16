# Campus IT Help Desk

Campus IT Help Desk is a web application for reporting and resolving university IT incidents. Requesters track their tickets, coordinators assign work and monitor response deadlines, and technicians record repairs. Requesters can confirm a resolution or reopen a ticket within 72 hours.

[**Download v1.0.0**](https://github.com/kdraltntas/Campus-IT-HelpDesk/releases/tag/v1.0.0) · [Release verification](#project-status) · [Build from source](#build-and-run) · [Documentation](#documentation)

## Run the Windows package

Use Windows 11 x64 with Docker Desktop running Linux containers and port `7454` available. The ZIP includes the application image and a Turkish installation guide. You can run it without Git or the .NET SDK.

1. Download `CIHD-Windows-v1.0.0.zip` and `CIHD-Windows-v1.0.0.zip.sha256` from the release assets. In PowerShell, run `Get-FileHash .\CIHD-Windows-v1.0.0.zip -Algorithm SHA256`. Stop if the result differs from the checksum file.
2. Extract the entire ZIP into a new folder. Open `01-Kilavuz.html`, run `Kurulum.cmd` and choose **1** to install.
3. When the menu reports **HTTPS hazır**, choose **3** to create a test account with the `Requester` role. Use synthetic data and a new password. Create separate `Coordinator` and `Technician` accounts to try the full workflow.
4. Choose **4** to open [the local sign-in page](https://localhost:7454/Account/Login). Review the local certificate and approve the Windows trust prompt only if authorized.

Choose **5** to stop the application and **2** to restart it with the same data. **6** removes this installation and its ticket data after confirmation.

## Project Overview

The application uses ASP.NET Core Razor Pages and SQLite. The [deployment guide](docs/deployment-guide.md) covers Docker Compose, storage, smoke tests and recovery for a source checkout.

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
| Version | [v1.0.0](https://github.com/kdraltntas/Campus-IT-HelpDesk/releases/tag/v1.0.0) |
| Current Status | Released for academic evaluation |

## Core Features

- Local user authentication.
- Role-based authorization.
- Technical support ticket creation.
- Ticket input validation.
- Ticket tracking and history.
- Ticket classification and prioritization.
- Technician assignment and reassignment.
- Controlled ticket lifecycle transitions.
- Technical resolution documentation.
- Requester confirmation and automatic closure of eligible unconfirmed resolutions.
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

An eligible Resolved ticket may return to In Progress through an authorized reopening operation. The internal scheduler closes unconfirmed Resolved tickets strictly after 72 elapsed hours from the latest resolution when scheduling is enabled; requester confirmation remains available until closure.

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
| Initial Response SLA | Low 24h / Medium 12h (default) / High 4h / Critical 30min, elapsed UTC |
| Reopening Period | 72 elapsed hours |
| Timestamp Standard | UTC |

Detailed business rules are maintained in the Business Rules Specification.

## Technology Stack

| Component | Technology |
|---|---|
| Programming Language | C# 14 |
| Framework | ASP.NET Core 10 |
| Runtime | .NET 10 |
| User Interface | Razor Pages |
| Frontend Styling | Bootstrap |
| Database | SQLite |
| Object-Relational Mapping | Entity Framework Core |
| Architecture | Layered Modular Monolith |
| Automated Testing | xUnit |
| Test Execution | VSTest |
| Integration Testing | WebApplicationFactory |
| In-Memory HTTP Testing | TestServer |
| Code Coverage | Coverlet |
| Coverage Report Format | Cobertura XML |
| Test Result Format | TRX |
| Version Control | Git |
| Repository Hosting | GitHub |
| Continuous Integration | GitHub Actions |
| Containerization | Docker |
| UML Modeling | PlantUML |
| Development Environment | Visual Studio Code |
| Command-Line Environment | PowerShell |

## Architecture

The application follows a layered modular monolith architecture.

| Project | Responsibility |
|---|---|
| CampusITHelpDesk.Domain | Core entities and business rules |
| CampusITHelpDesk.Application | Application use cases and interfaces |
| CampusITHelpDesk.Infrastructure | Persistence and technical implementations |
| CampusITHelpDesk.Web | Razor Pages presentation and application composition |

The Domain project remains independent of the other application projects.

All application projects target .NET 10.

### Project Structure

```text
Campus-IT-HelpDesk/
├── .github/
│   ├── workflows/
│   │   └── ci.yml
│   └── pull_request_template.md
├── docs/
├── src/
│   ├── CampusITHelpDesk.Domain/
│   ├── CampusITHelpDesk.Application/
│   ├── CampusITHelpDesk.Infrastructure/
│   └── CampusITHelpDesk.Web/
├── tests/
│   ├── CampusITHelpDesk.UnitTests/
│   └── CampusITHelpDesk.IntegrationTests/
├── CampusITHelpDesk.slnx
├── coverlet.runsettings
├── global.json
├── Directory.Build.props
├── .editorconfig
├── .gitattributes
├── .gitignore
└── README.md
```

Detailed architecture and dependency rules are documented in [Solution Architecture and Project Structure](docs/solution-architecture.md).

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

The initial requirements engineering documentation, SRS, UML models, and recorded requirements baseline approval are available. Approval provenance and independent review limitations remain documented in the requirements validation register.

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
| [Solution Architecture and Project Structure](docs/solution-architecture.md) | Layered architecture, project dependencies, build and runtime verification |
| [Testing Infrastructure](docs/testing-infrastructure.md) | Automated testing architecture, xUnit, integration testing, and code coverage verification |
| [Continuous Integration](docs/continuous-integration.md) | GitHub Actions workflow, automated build and test verification, and CI execution evidence |
| [Branching and Pull Request Policies](docs/branching-and-pull-request-policies.md) | Git branching conventions, pull request workflow, review policies, branch protection, and CI quality gates |

See the [requirements change log](docs/requirements-change-log.md) for the approved deadline and closure rules and the [UML model register](docs/uml-system-models.md) for the design diagrams.

## Prerequisites

For development from source, use the following tools.

- Git.
- .NET 10 SDK 10.0.405 or a compatible later servicing patch permitted by `global.json`.
- .NET and ASP.NET Core 10.0.16 or later supported .NET 10 servicing runtimes.
- Visual Studio Code.
- Docker Desktop or a compatible Docker runtime.

### Security Servicing Baseline

CIHD-46 updates Microsoft.Extensions.Identity.Core to 10.0.16
and the SDK baseline to 10.0.405 to address the following advisories:

- [CVE-2026-136581 / GHSA-47j5-f64q-w7xc](https://github.com/advisories/GHSA-47j5-f64q-w7xc)
- [CVE-2026-133289 / GHSA-fq9x-gv3c-8fxr](https://github.com/advisories/GHSA-fq9x-gv3c-8fxr)

Development, CI, and deployment environments must use supported
patched runtimes. Dependency auditing includes transitive packages.
Application authentication behavior and database schema remain unchanged.

The [release verification results](#project-status) cover the packaged runtime and local deployment checks.

## Build and Run

The solution contains four application projects targeting .NET 10.

### Restore Dependencies

```powershell
dotnet restore CampusITHelpDesk.slnx
```

### Debug Build

```powershell
dotnet build CampusITHelpDesk.slnx --configuration Debug --no-restore
```

### Release Build

```powershell
dotnet build CampusITHelpDesk.slnx --configuration Release --no-restore
```

### Configure Local HTTPS

```powershell
dotnet dev-certs https --trust
```

### Run the Web Application

```powershell
dotnet run --project src/CampusITHelpDesk.Web/CampusITHelpDesk.Web.csproj --launch-profile https
```

The default local development endpoints are:

- HTTPS: https://localhost:7083
- HTTP: http://localhost:5206

The HTTP endpoint redirects requests to HTTPS.

The application supports local authentication, protected session access, and logout. Full ticket management and operational dashboard functionality remain under development.

### Create Local Demonstration Accounts

Run the following command from the repository root in an interactive terminal:

    dotnet run --project src/CampusITHelpDesk.Web/CampusITHelpDesk.Web.csproj --no-launch-profile -- --provision-local-account

Enter a synthetic username, display name, and one of the supported operational roles:

- Requester
- Technician
- Coordinator

Enter and confirm a password when prompted. Password input is hidden and is not supplied as a command-line argument.

The provisioning command stores a salted password hash in SQLite and rejects duplicate usernames. It creates an active account and exits without starting the web server.

No default account passwords are included in the repository. Use synthetic demonstration credentials only.

Run the provisioning command separately for each required demonstration account, then launch the application using the HTTPS profile.

The authentication implementation uses:

- Local SQLite account and session persistence.
- ASP.NET Core PasswordHasher.
- Protected authentication cookies.
- Server-side session validation and revocation.
- A fixed eight-hour session lifetime.
- Anti-forgery validation for login and logout forms.
- Cache protection for login and protected dashboard responses.

The default database is created in the Web project's content root. Automated integration tests use isolated temporary databases.

Database initialization uses versioned EF Core migrations. Fresh databases are initialized automatically, and versioned databases receive pending migrations.

Unversioned legacy databases are rejected by default. Before migrating a legacy database, stop the application and back up the database. The `Database__AdoptLegacyIdentitySchema` environment variable may then be set to `true` for the controlled migration operation. Adoption requires an exact match to the initial identity schema and successful foreign key verification. Remove the setting after successful migration.

Do not delete an existing database containing required data to apply a schema change. Database schema management assumes a single application instance during legacy adoption.

Restore the repository-pinned EF Core CLI when working with migrations:

    dotnet tool restore

This command is a local setup mechanism, not a public registration or account administration feature.

## Authorization Foundation

CIHD-43 (US-02A), a child of CIHD-24 (US-02), establishes
the initial server-side authorization foundation.

| Policy | Permitted operational roles |
|---|---|
| OperationalUser | Requester, Technician, Coordinator |
| RequesterOnly | Requester |
| TechnicianOnly | Technician |
| CoordinatorOnly | Coordinator |

Named policies require a validated cookie identity with one
account identifier, one operational role, and one session
identifier. Anonymous or invalid sessions are challenged.
Authenticated access denied by a policy returns HTTP 403.

The existing Dashboard is an authenticated landing page,
not the Coordinator operational statistics dashboard.

Application-level `TicketAuthorization` evaluates operation,
role, account activity, authentication, ownership, and
technician assignment. Unsupported operations and invalid
required context are denied by default.

Future protected operations must obtain the actor from
the validated server-side principal and ticket relationships
from persistence. Request-supplied identifiers are lookup
inputs, not authorization evidence. Lifecycle, timing,
input validation, technician eligibility and concurrency
guards remain independently required.

Authorization decisions must be applied before restricted
information is returned or business state is modified.

### Authorization Verification

- TDD-AUTHZ-01: original 20 authorization tests retained.
- Additional boundary, identity and HTTP security checks
  exercise unassigned ticket relationships, role mismatches,
  malformed principals, named policies and account deactivation.
- The HTTP authorization probe exists only in the integration
  test host. It does not introduce production ticket endpoints.
- Current local regression: 24 unit and 57 integration
  tests passed, 81 tests in total.

Traceability: SR-02, SR-23, DOC-004 Section 7.2,
AC-US-02A-01 through AC-US-02A-05.

CIHD-24 retains its original acceptance criteria. Actual
ticket access, manipulated identifiers, unauthorized mutation
and restricted ticket information checks must be verified
when the respective persistent ticket operations are delivered.

Persistent schema changes shall be delivered using
versioned EF Core migrations.

## Ticket Creation

Authenticated active requesters can create a technical support ticket
from the Dashboard using the Create a support ticket action.

The form accepts title, description, category, location, and impact.
Validation is enforced on the server using the approved business rules.

Ticket ownership is derived from the authenticated session. Status,
priority, assignee, identifiers, timestamps, and the concurrency
version are controlled by the application rather than form parameters.

A successful creation persists the ticket and its creation history
atomically, then redirects to the Dashboard and displays the
generated ticket identifier. The confirmation is bound to the
originating authenticated session and consumed once on the Dashboard.

Ticket creation requires the Requester role and antiforgery validation.
Invalid submissions and persistence failures do not create a
successful-operation history entry.

Subsequent lifecycle operations and concurrency-controlled updates
are delivered by later user stories.

## Ticket Tracking

Authenticated active users can open the ticket list from the
Dashboard using the View tickets action.

- Requesters can view only their own tickets.
- Technicians can view only tickets assigned to them.
- Coordinators can view all operational tickets.

Ticket lists are filtered at the database level. Details and history
are retrieved within the authorized resource scope. Missing and
inaccessible tickets return HTTP 404 without disclosing ticket data.

Ticket details display persisted ticket information, current status,
priority, impact, technician assignment, UTC timestamps, response
deadline, available resolution notes, and successful-operation history.

Response outcomes are calculated without modifying persisted state.
An unanswered ticket is overdue strictly after its deadline.
A recorded response is classified as On Time or Late against
the original response deadline.

Ticket tracking is read-only. Authorized coordinator operations
are available through separate classification, assignment, and reassignment forms.
The [operations dashboard](#operational-ticket-statistics-us-13--cihd-35) shows coordinators the current workload and overdue tickets.

## Ticket Classification

Active Help Desk Coordinators can open an eligible ticket's Details
page and select Classify ticket. Open, Assigned, and In Progress
tickets support all six approved categories and Low, Medium, High,
and Critical priorities. Resolved and Closed tickets cannot be
classified.

Save classification applies the selected category and priority without
changing the ticket's lifecycle, ownership, assignment or impact.
Actual priority changes before the first response recalculate the deadline
from original UTC creation; after the first response the stored deadline
and response outcome are preserved. Category-only and unchanged selections
preserve the deadline. Actual changes create priority/category and, when
applicable, deadline history with old/new values, actor and UTC timestamp.
Unchanged selections do not create history entries.

Classification requires the Coordinator role and a valid record
version. Invalid or unauthorized requests are rejected. If another
operation changes the record, reload the ticket before retrying.
Ticket changes and history entries are persisted atomically.

## Controlled Priority Escalation (CR-01 / CIHD-48)

An active currently assigned technician may select **Escalate priority** on
an Assigned or In Progress ticket and submit a strictly higher priority.
Skipping levels is permitted. Critical tickets have no higher target. The
operation does not grant category, assignment or general classification
permissions. A separate authorization operation and versioned, antiforgery-
protected form enforce the restriction on the server. Live account activity,
role, assignment and original ticket revision are revalidated in a serializable
transaction. Ticket changes and priority/deadline audit entries are committed
atomically; stale, invalid or unauthorized operations do not mutate data.
The existing response evaluator and database schema are retained.

Traceability: BR-04/17, SR-02/04/07/15/18/19/23, UC15,
AC-CR-01-01–13, TDD-CR-01-A/B. Decision, baseline supersession, verification
and integration evidence are maintained in the [Requirements Change Log](docs/requirements-change-log.md).

## Initial Technician Assignment

Active Help Desk Coordinators can open an Open, unassigned ticket's
Details page and select Assign technician. The selection contains
only existing active users with the Technician role.

Successful assignment changes the ticket status to Assigned,
establishes exactly one current technician, and preserves the
applicable stored response deadline and existing classification.
Initial response is not recorded by assignment.

Assignment and status changes are recorded in separate history entries,
including the responsible coordinator, UTC timestamp, and previous
and new values. Ticket updates and history entries are committed
atomically.

The server validates coordinator authorization, technician eligibility,
ticket status, and the expected record version. Account eligibility is
rechecked within the write transaction. Invalid, unauthorized, or stale
submissions are rejected without successful-operation history.

After assignment, the selected technician can access the assigned ticket.
Other technicians cannot access it. If the ticket changes, reload its
details before attempting another operation.

## Technician Reassignment and Inactive Assignment Recovery

Active Help Desk Coordinators can open an eligible ticket's Details
page and select Reassign technician. Assigned and In Progress tickets
support replacement of an existing assignee. Resolved tickets support
recovery only when the current assignee is inactive. Open and Closed
tickets cannot be reassigned.

The replacement selection contains only existing active users with
the Technician role and excludes the current technician.

Successful reassignment preserves the existing lifecycle status,
requester, classification, original response deadline, initial
response timestamp, and resolution information. It renews the ticket
record version and writes one ReassignTechnician history entry with
the previous and replacement technician identifiers, responsible
coordinator, and UTC timestamp.

The server validates coordinator authorization, account eligibility,
lifecycle state, distinct technician identifiers, and the expected
record version. The persistence transaction revalidates the coordinator
and replacement technician and, for Resolved recovery, confirms
that the current assignee remains inactive.

Ticket changes and history are committed atomically. Invalid,
unauthorized, stale, or failed operations do not create successful
reassignment history. The replacement technician gains access to the
ticket, and the previous technician loses technician-scoped access.

The accepted CLR-01 limitation remains unchanged: an active,
role-ineligible current assignee of a Resolved ticket does not qualify
for recovery reassignment.

### US-07 Implementation Traceability

Work item: CIHD-29; increment: INC-02.

Requirements: UR-04, UR-07; SR-09, SR-18, SR-19, SR-23;
NFR-02, NFR-03, NFR-05; BR-04–06, BR-11, BR-12, BR-16, BR-17.
Applicable NFR references identify verification scope rather than
complete system-wide NFR compliance.

| Acceptance criterion | Implementation verification |
|---|---|
| AC-US-07-01 | Coordinator authorization and Assigned/In Progress reassignment tests |
| AC-US-07-02 | Replacement selection, eligibility rejection, and transactional account revalidation |
| AC-US-07-03 | Same-technician rejection in domain, persistence, and HTTP tests |
| AC-US-07-04 | Lifecycle and persisted ticket information preservation |
| AC-US-07-05 | Previous/new technician identifiers, coordinator and UTC audit entry; atomic rollback |
| AC-US-07-06 | Original response deadline and response timestamp preservation |
| AC-US-07-07 | Inactive Resolved recovery and account-state revalidation |
| AC-US-07-08 | Closed ticket rejection without mutation |
| AC-US-07-09 | Stale form rejection, competing revisions, and classification/reassignment conflicts |

Verification classes:

- TicketReassignmentTests: 25 domain test cases.
- TicketReassignmentPersistenceTests: 34 integration test cases.
- TicketReassignmentEndpointTests: 29 HTTP integration test cases.

Supplementary domain TDD cycle TDD-REASSIGN-01:

- RED: 1775303ec47b76e4d10e6d1a814159769df9b3bb.
- GREEN: 0726e55ca42e55ad44d2adfcf15268584192cd9a.
- REFACTOR: ff572cd828c0f0c3b28f5dc5c731fb990025a2c0.

Local Release verification: 393/393 tests passed, including
141 unit and 252 integration tests.

Scoped reassignment domain line coverage: 100%
(41/41 lines). This measurement covers
ReassignTechnician, IsReassignmentStateAllowed, and ForReassignment
only; it does not establish system-wide coverage compliance.

The [AT-02 integration test](tests/CampusITHelpDesk.IntegrationTests/Endpoints/TicketResolutionEndpointTests.cs) exercises assignment, technical work and resolution. It passed in the v1.0.0 build.

## Start Technical Work (US-08 / CIHD-30)

An active assigned technician can open Start technical work from ticket details
and submit the versioned, antiforgery-protected confirmation. The operation
transitions Assigned to In Progress, records the first UTC response timestamp,
renews the record version and atomically persists the StartWork audit entry.
The applicable stored response deadline and unrelated ticket data are preserved.
The existing response evaluator reports On Time at or before the deadline and
Late after it. Repeated, unauthorized, stale or invalid operations are rejected;
account eligibility and the original assignment are checked again at commit.
No database migration or dependency change is required for this story.

Traceability: UR-06; SR-10/11/17/18/19/23; BR-07/11/12/18;
AC-US-08-01 through AC-US-08-07; UC08 / TR-03; TDD-03.
AT-02 also requires the subsequent resolution workflow (US-09).

## Resolve Tickets (US-09 / CIHD-31)

The currently assigned active technician may resolve an In Progress ticket
from its details page. The resolution note must contain at least 20
non-whitespace characters. Unicode scalar values are counted, whitespace
is excluded, and the submitted text is retained. No domain maximum is
specified by the approved baseline (CLR-02); existing host/form size limits
still apply and require separate technical evaluation.

A successful operation records the note and latest UTC resolution timestamp,
changes the status to Resolved and renews the record version. The original
response deadline and initial response timestamp are preserved. ResolveTicket
and ResolutionNote history entries are persisted atomically with the ticket;
prior notes and timestamps remain traceable on subsequent resolution. Invalid,
unauthorized or stale commands do not modify the ticket or successful history.
The existing technician eligibility and version checks are repeated before commit.
No schema or package changes are required.

Traceability: UR-06; SR-10/12/18/19/23; BR-07/08/11/12/15;
AC-US-09-01 through AC-US-09-07; UC09 / TR-04; TDD-04.
The AT-02 automated HTTP scenario starts with an Open ticket and executes
classification, assignment, start work and resolution through actual endpoints.
Synthetic reopened-state tests verify re-resolution only; actual reopening,
closure and the full TV-54 reopening-window scenario are outside US-09.

## Confirm Resolution and Close Tickets (US-10 / CIHD-32)

An active requester can confirm the resolution of their own Resolved ticket
from its details page. The confirmation page displays the recorded solution.
Successful confirmation changes the status to Closed, records the UTC closure
timestamp and renews the record version. Resolution information, original
response deadline, initial response and assignment are preserved. Closure
has no 72-hour limit or active-assignee prerequisite; those restrictions are
not manual closure rules. The initial baseline excluded automatic closure; approved CR-02 adds the internal scheduled alternative described below.

The CloseTicket history entry records the requester, UTC time and Resolved to
Closed transition atomically with the ticket. Invalid, unauthorized or stale
commands leave ticket and history unchanged. The existing transaction path
revalidates the persisted owner, version, state and active requester role.
Closed is terminal. The reopening workflow below includes terminal-state
and competing close/reopen verification.

Traceability: UR-07; SR-10/13/18/19/23; BR-07/09/11/12;
AC-US-10-01 through AC-US-10-07; UC06 / TR-05; supplemental closure TDD.
AT-03 is exercised by the US-11 automated HTTP acceptance test.

## Automatic Closure of Unconfirmed Resolved Tickets (CR-02 / CIHD-49)

The internal hosted service automatically closes persisted Resolved tickets only when more than 72 elapsed hours have passed since their latest resolution. Exactly 72 hours remains within the reopening period, subject to existing authorization and eligibility checks. A subsequent resolution starts a new window. Missing/future timestamps and other states are excluded. Account inactivity does not prevent system closure. Requester confirmation and CR-01 SLA behavior remain unchanged.

The service runs immediately after database initialization and then on a 60-second timer using TimeProvider. It is enabled by default; `AutomaticClosure__Enabled=false` disables scheduling for controlled maintenance or isolated tests. When enabled again, a restarted host re-evaluates persisted eligible tickets. Closure is not guaranteed at the instant of expiry or while the application is stopped. Failed attempts roll back and may retry on a later sweep.

The serializable write transaction verifies the current persisted revision, state and resolution time. A successful command sets Closed and the actual UTC closure time, renews the version once and records exactly one `AutoCloseTicket` history entry (System, null actor). Other data and previous history are preserved. Manual operations retain a user actor; no system login, operational role or public mutation route is introduced. Authorized details identify System; the dashboard reflects persisted status.

**Database upgrade:** the `AllowSystemAuditActor` migration makes only the history actor nullable, with a constraint limiting null actors to `AutoCloseTicket` and retaining the user and ticket foreign keys. Before upgrading a persistent database, stop all application instances and create and verify a consistent pre-upgrade backup (including any SQLite sidecar data as applicable). Startup applies pending migrations. Direct downgrade of this migration is intentionally unsupported: the old schema cannot represent System audit entries. To roll back, stop the application, restore the verified pre-upgrade backup and matching previous application version; subsequent changes made after that backup are not retained. Never apply test or recovery commands to the live database. See [CR-02](docs/requirements-change-log.md#cr-02--automatic-closure-of-unconfirmed-resolved-tickets).

Traceability: UR-03/06/07/08; SR-10/13/18/19/23; BR-07/09/11/12/16; TR-07; AC-CR-02-01–16. Domain TDD, real SQLite persistence/migration and controlled hosted worker integration tests support this change.

## Reopen Eligible Resolved Tickets (US-11 / CIHD-33)

An active requester may explicitly reopen their own Resolved ticket when
its original issue persists. The latest resolution timestamp must exist,
and elapsed time must be between zero and 72 hours inclusive. The current
assignee must be an active eligible technician. The command validates the
acting account, ownership, lifecycle state, period, assignee and version
in the approved first-failure order (DOC-004 section 11 / FS-02).

Reopening changes status to In Progress, renews the version and records
ReopenTicket history atomically. Assignment, creation time, original
response deadline and initial response, and previous resolution information
are preserved. A subsequent resolution establishes a new reopening window.
The shared transactional store distinguishes StartWork and ReopenTicket,
rechecks the current revision and both eligible accounts, and rolls back
on history failure. Closed tickets cannot reopen. Inactive assignees may
be recovered using the existing coordinator reassignment workflow; CLR-01
(active but role-ineligible Resolved assignee) remains an accepted limitation.

Traceability: UR-07; SR-10/14/18/19/23; BR-07/09/11/12/16/17/18;
AC-US-11-01 through AC-US-11-10; FS-02; DT-01--07; UC07 / UML-04 / TR-06;
TDD-05; TV-08/09/11/32/37/38/39/45/54. AT-03 exercises actual HTTP reopen,
subsequent resolution and owner closure, followed by terminal rejection.

## Response Deadlines and Overdue Information (US-12 / CIHD-34)

The initial MVP used a uniform 24-hour policy. Approved [CR-01](docs/requirements-change-log.md#cr-01--priority-based-sla-and-escalation-policy)
changes response targets to Low 24h, Medium 12h, High 4h and Critical 30min
(elapsed UTC). New tickets default to Medium. Actual authorized priority changes
before the initial response recalculate from creation; after first response,
preserve the stored deadline and historical outcome. Category-only/no-op,
assignment, reassignment and reopening preserve the applicable deadline.
Legacy stored deadlines are retained until an eligible pre-response priority change.
The first authorized Start Work records the initial response timestamp once.
Subsequent lifecycle operations preserve it.

`TicketResponseEvaluator.Evaluate` classifies the response independently of
lifecycle status and without updating the ticket, version, assignment or history.
The tracking service evaluates authorized lists and details with a trusted
`TimeProvider` clock; no background job or persisted overdue state is required.

| Initial response | Time condition | Response outcome | Currently overdue |
|---|---|---|---|
| Not recorded | Current time at or before deadline | Awaiting Response | No |
| Not recorded | Current time strictly after deadline | Overdue | Yes |
| Recorded | Response at or before deadline | On Time | No |
| Recorded | Response strictly after deadline | Late | No |

The historical Late outcome remains visible after the current overdue condition
clears. Reuse the genuine response-evaluator RED/GREEN revisions from CIHD-26
(TDD-06 response-classification subset), and the creation and first-response
implementation evidence from CIHD-25 and CIHD-30. CIHD-34 adds supplemental
regression cases across all priorities and lifecycle transitions, real HTTP
start-work boundary checks, and read-only monitoring before, at and after the
deadline. These new regression cases are not new TDD RED/GREEN cycles.

A controlled boundary fault-injection exercise changes only `>` to `>=` in an
isolated detached worktree, verifies that the existing exact-deadline test
fails, restores the original implementation, and verifies passing results.
The injected fault is not committed or pushed. Execution evidence is linked
from CIHD-34; this is distinct from TDD and a failed CI pipeline.

Traceability: UR-03/08, SR-15/16/17, BR-10/17/18/21, AC-US-12-01–09,
TV-06/07/20/22/35/36/37/46/52/53. CIHD-35 and CIHD-36 cover the operational dashboard and TV-58. The [AT-04 integration test](tests/CampusITHelpDesk.IntegrationTests/Endpoints/TicketReopeningEndpointTests.cs) checks the dashboard workflow. CR-01 introduced the priority-based deadlines above.

## Operational Ticket Statistics (US-13 / CIHD-35)

An authenticated active Help Desk Coordinator can open the operational
dashboard from the existing authenticated landing page.

The coordinator-specific route is `/Operations/Dashboard`.
Requesters and technicians retain their existing landing page and
ticket access scope without receiving operational statistics.

The dashboard displays:

- Ticket counts for all five lifecycle states.
- Ticket counts for all four priority levels.
- Currently overdue ticket count and associated ticket list.
- Zero counts when no tickets match a category or the database is empty.

Statistics and overdue tickets are calculated from the same authorized
ticket snapshot. The existing ticket tracking service, read-only
persistence queries, response evaluator, and controlled clock are reused.

A ticket is currently overdue only when its initial response timestamp
is absent and the current UTC time is strictly later than its response
deadline. Recorded late responses are not currently overdue.

Opening or refreshing the dashboard does not modify ticket status,
priority, assignment, deadline, concurrency version, or audit history.

| Traceability | References |
|---|---|
| Work item | CIHD-35 / US-13 |
| Requirements | UR-08, SR-16, SR-20 |
| Business rules | BR-10, BR-12, BR-20, BR-21 |
| Use case | UC14 |
| Acceptance criteria | AC-US-13-01 through AC-US-13-07 |
| Verification | Aggregate unit tests, application authorization tests, persisted HTTP dashboard tests |
| Scenario coverage | TV-55 and the US-13 portion of TV-58 / AT-04 |

Unresolved High and Critical ticket monitoring and technician workloads
are integrated through US-14 / CIHD-36 in the same operational dashboard.

The original US-13 implementation retained the initial uniform policy; the dashboard now evaluates the applicable stored CR-01 deadline.
No new lifecycle state, database migration, or package dependency is
introduced by this work item.

## Priority and Technician Workload Monitoring (US-14 / CIHD-36)

The operational dashboard also displays unresolved High and Critical
tickets and the current active workload of technicians.

Unresolved tickets are limited to Open, Assigned, and In Progress.
Critical tickets appear before High tickets, followed by oldest creation
timestamp first and ascending ticket identifier as a stable tie-breaker.
Low, Medium, Resolved, and Closed tickets are excluded from this list.

Technician workload counts only tickets currently assigned to that
technician in Assigned or In Progress status. Resolved and Closed
tickets do not contribute to active workload.

The read-only technician roster includes current Technician-role
accounts, including inactive technicians and technicians with zero
active assignments. Each row displays the account identifier, display
name, active/inactive status, and workload count. Workloads are grouped
by account identifier rather than display name.

Inactive technician visibility does not change assignment eligibility
or authorize otherwise prohibited recovery operations.

All ticket-derived dashboard results use the same authorized ticket
snapshot and existing response evaluation. Technician roster data is
read through a separate authorized query projecting only the necessary
account fields. Transaction-level consistency across these separate
reads under concurrent account changes is not guaranteed.

The dashboard does not modify tickets, account eligibility,
assignments, deadlines, concurrency versions, or history.

| Traceability | References |
|---|---|
| Work item | CIHD-36 / US-14 |
| Requirements | UR-08, SR-21, SR-22 |
| Business rules | BR-05, BR-06, BR-07, BR-20; DOC-004 Sections 12.4–12.7 |
| Use case | UC14 |
| Acceptance criteria | AC-US-14-01 through AC-US-14-09 |
| Verification | Monitoring unit tests, application authorization tests, persisted dashboard HTTP tests |
| Scenario coverage | TV-55–58 and AT-04 |

`AT04_OperationalDashboardWorkflow` verifies the combined dashboard
capabilities using persisted tickets, controlled time, authorized HTTP
requests, actual reassignment, and before/after persistence snapshots.

The original US-14 implementation retained the uniform policy. CR-01 now
supplies priority-specific deadlines without changing dashboard ordering,
workload or read-only semantics. No database migration or package dependency
is introduced.

## Cross-Cutting Authorization Verification (US-02 / CIHD-24)

Authorization is enforced on the server for every protected operation.
The initial authorization foundation was implemented through US-02A /
CIHD-43 and extended with resource-specific checks throughout the
product increments.

The authorization matrix is defined in
[Business Rules, Section 7.2](docs/business-rules.md).
Role permissions do not bypass active account, lifecycle, validation,
timing, technician eligibility, or concurrency conditions.

| Acceptance criterion | Executable verification |
|---|---|
| AC-US-02-01 | TicketTrackingEndpointTests: requester-scoped listing and details |
| AC-US-02-02 | TicketTrackingEndpointTests and assignment/reassignment access-transfer tests |
| AC-US-02-03 | TicketTrackingEndpointTests: coordinator visibility across tickets |
| AC-US-02-04 | TicketAuthorizationTests.Matrix_EnforcesRoleAndRelationship and operation-specific HTTP authorization tests |
| AC-US-02-05 | TicketTrackingSecurityTests.TamperedQueryParameters_ShouldNotExpandAccess, overposting regressions, and AT-05 |
| AC-US-02-06 | Operation-specific rejected-command persistence snapshots and AT-05 |
| AC-US-02-07 | InaccessibleDetails_ShouldNotDiscloseOrMutate, cross-session confirmation regression, dashboard denial tests, and AT-05 |

The protected operations are covered by the creation, tracking,
classification, assignment, reassignment, start-work, resolution,
closure, reopening, and operational dashboard endpoint tests.

The consolidated acceptance scenario
`TicketClosureEndpointTests.AT05_UnauthorizedOperationRejection`
uses two distinct requester-owned persisted tickets, legitimate owner
forms, a valid authenticated session, a valid antiforgery token, and
the target ticket's current concurrency version.

The scenario verifies role and identifier manipulation, rejection of
unauthorized detail access, closure and reopening, absence of restricted
ticket information in responses, and unchanged ticket and successful
operation history snapshots. Legitimate owner access is retained.

| Traceability | References |
|---|---|
| Work item | CIHD-24 / US-02; CIHD-43 / US-02A |
| User requirements | UR-01, UR-03, UR-06 |
| System requirements | SR-02, SR-23; SR-19 for AT-05 integrity |
| Business rules | BR-01, BR-04, BR-05, BR-08, BR-09, BR-12 |
| Verification | TV-02, TV-12, TV-19, TV-30, TV-31, TV-34, TV-43, TV-55 |
| Acceptance scenario | AT-05 |
| Existing TDD evidence | TDD-AUTHZ-01, PR #10 |

No new authorization rule, production logic, schema, migration, or
package dependency is introduced by this verification work.

The existing authorization TDD history is retained. AT-05 is an
acceptance regression, not a new claimed Red-Green cycle.

The [NVT-02 security report](evidence/security/NVT-02.md) maps these
checks to SEC-01–18 and the effective role matrix, including CR-01
escalation and CR-02 system closure. The [NVT-03 reliability report](evidence/reliability/NVT-03.md)
covers data integrity and competing writes.

## Testing

The solution includes two automated test projects.

| Project | Responsibility |
|---|---|
| CampusITHelpDesk.UnitTests | Isolated business logic and architectural verification |
| CampusITHelpDesk.IntegrationTests | HTTP endpoints and component integration verification |

### Run All Tests

```powershell
dotnet test CampusITHelpDesk.slnx --configuration Debug
```

### Run Unit Tests

```powershell
dotnet test tests/CampusITHelpDesk.UnitTests/CampusITHelpDesk.UnitTests.csproj
```

### Run Integration Tests

```powershell
dotnet test tests/CampusITHelpDesk.IntegrationTests/CampusITHelpDesk.IntegrationTests.csproj
```

Integration tests use WebApplicationFactory and TestServer. A manually started web application is not required.

### Code Coverage

```powershell
dotnet test CampusITHelpDesk.slnx --configuration Debug --settings coverlet.runsettings --collect "XPlat Code Coverage" --results-directory TestResults
```

Coverage reports are generated in Cobertura XML format.

Generated test results and coverage artifacts are excluded from version control.

### Initial Testing Baseline

| Metric | Result |
|---|---|
| Unit and Architecture Tests | 2/2 Passed |
| Integration Tests | 4/4 Passed |
| Total Automated Tests | 6/6 Passed |
| Failed Tests | 0 |
| Skipped Tests | 0 |
| Test Pass Rate | 100% |
| Integration Line Coverage | 50% |
| Integration Branch Coverage | 73.33% |
| Unit Test Coverage | N/A |

The initial coverage results describe the application infrastructure rather than implemented business functionality.

The [v1.0.0 results](#project-status) report line coverage for the Domain and Application projects against the 80% course target.

Detailed testing architecture and verification evidence are available in [Testing Infrastructure](docs/testing-infrastructure.md).

## Continuous Integration

GitHub Actions runs the **Build and Test** job first. After it passes, **Package and Deploy Test Environment** builds the versioned image and checks HTTPS startup and SQLite initialization in an ephemeral container.

[![Continuous Integration](https://github.com/kdraltntas/Campus-IT-HelpDesk/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/kdraltntas/Campus-IT-HelpDesk/actions/workflows/ci.yml)

### Workflow Configuration

| Component | Configuration |
|---|---|
| CI Platform | GitHub Actions |
| Workflow | .github/workflows/ci.yml |
| Runner | Ubuntu 24.04 |
| SDK Configuration | global.json |
| Build Configuration | Release |
| Automated Testing | xUnit and VSTest |
| Code Coverage | Coverlet |
| Test Reports | TRX and Cobertura XML |
| Artifact Retention | 30 days |

The workflow runs automatically for pull requests targeting main and pushes to main. Manual execution is also configured.

### Initial CI Baseline

| Metric | Result |
|---|---|
| Initial PR Workflow | Success |
| Workflow Duration | 47 seconds |
| Job Duration | 43 seconds |
| Successfully Built Projects | 6/6 |
| Build Warnings | 0 |
| Build Errors | 0 |
| Automated Tests Passed | 6/6 |
| Integration Line Coverage | 58.62% |
| Integration Branch Coverage | 73.33% |
| Unit Test Coverage | N/A |
| Artifact Publication | Successful |
| Artifact Integrity Verification | Passed |

The initial CI results represent infrastructure verification rather than formal business logic coverage compliance.

Detailed configuration and execution evidence are available in [Continuous Integration](docs/continuous-integration.md).

[View Initial Successful CI Execution](https://github.com/kdraltntas/Campus-IT-HelpDesk/actions/runs/46292238751)

## Repository Governance

The project uses a lightweight Git branching strategy based on short-lived Jira-linked work item branches.

### Branching Strategy

| Branch Type | Naming Convention |
|---|---|
| Main | `main` |
| Feature | `feature/CIHD-n-short-description` |
| Bug Fix | `bugfix/CIHD-n-short-description` |
| Hotfix | `hotfix/CIHD-n-short-description` |

Normal development is performed on dedicated work item branches rather than directly on main.

### Commit Message Convention

```text
CIHD-n: Concise English description
```

### Pull Request Workflow

1. Synchronize the local main branch.
2. Create a dedicated work item branch.
3. Implement and verify the intended changes.
4. Commit and push the changes.
5. Open a pull request targeting main.
6. Complete the applicable review.
7. Verify the required CI checks.
8. Merge using the merge commit strategy.
9. Verify the post-merge repository state.
10. Clean up the integrated branch and finalize Jira evidence.

A standardized [Pull Request Template](.github/pull_request_template.md) is maintained in the repository.

### Merge Strategy

| Setting | Configuration |
|---|---|
| Merge commits | Enabled |
| Squash merging | Disabled |
| Rebase merging | Disabled |
| Branch update suggestions | Enabled |
| Automatic merging | Disabled |
| Automatic branch deletion | Disabled |

The merge commit strategy preserves original development revisions and supports traceable Test-Driven Development evidence.

### Main Branch Protection

The repository contains an active ruleset named Main Branch Protection targeting the default main branch.

| Protection Rule | Configuration |
|---|---|
| Pull request requirement | Enabled |
| Required status checks | Enabled |
| Required CI check | Build and Test |
| Required status check source | GitHub Actions |
| Up-to-date branch requirement | Enabled |
| Review conversation resolution | Required |
| Force push restriction | Enabled |
| Branch deletion restriction | Enabled |
| Required approving reviews | 0 |
| Bypass list | Empty |

The saved ruleset configuration has been verified.

The required status check source is restricted to GitHub Actions. Runtime enforcement verification is tracked through CIHD-12 execution evidence.

### Review Policy

Changes shall receive an appropriate technical review before integration.

Author technical self-review, technical inspection, and independent peer review shall be distinguished explicitly.

The configured approval count does not establish independent reviewer participation or remove applicable academic review obligations.

### Workflow Security

The repository uses restricted default workflow token permissions. The Continuous Integration workflow explicitly requests read-only repository contents access.

GitHub Actions pull request creation and approval permissions are disabled.

Full-length Action commit SHA enforcement and Action allowlisting remain potential security improvements.

Detailed policies, configuration records, and verification evidence are maintained in [Branching and Pull Request Policies](docs/branching-and-pull-request-policies.md).

## Security and Privacy

The project uses synthetic demonstration data.

Production university credentials, authentication secrets, private configuration values, and sensitive operational information shall not be committed to the repository.

### Security verification (CIHD-38 / NFR-02)

All 18 defined scenarios passed in the local Release run. The
[evidence and reproduction steps](evidence/security/NVT-02.md) cover
authorization, session handling, password storage, output encoding and
antiforgery checks for all 11 state-changing forms. These results apply
to the tested workflows and configuration. Production security certification
is outside this assessment.

## Project Status

The [v1.0.0 release](https://github.com/kdraltntas/Campus-IT-HelpDesk/releases/tag/v1.0.0) packages [commit `480b7fb`](https://github.com/kdraltntas/Campus-IT-HelpDesk/commit/480b7fba77511d2677b391f8531edba868f13273). [Main CI #77](https://github.com/kdraltntas/Campus-IT-HelpDesk/actions/runs/49876548951) built and tested that revision.

| Check | Result for v1.0.0 |
|---|---|
| Automated tests | 288 unit and 566 integration tests passed, with no failures or skips |
| Core line coverage | 1,039 of 1,059 executable lines (98.11%) across Domain and Application |
| CI deployment | The container ran as a non-root user, initialized SQLite and served the HTTPS sign-in page in 2.137 seconds |
| Windows installation | The packaged image started with an empty volume. HTTPS was ready in 1.885 seconds |
| Ticket workflow | Three test accounts completed submission, classification, assignment, resolution, reopening and closure |
| Session and persistence | Sign out required a new login to access a protected page. The same ticket remained closed after restart |

**Known limitation.** If an active assignee loses the Technician role, reopening can be blocked. The current reassignment recovery flow handles inactive assignees only.

## Academic Use

This repository is maintained for an academic Software Engineering semester project.

Development activities, verification results, and project evidence shall reflect actual completed work.

## Performance Verification (NFR-01)

The [NVT-01 measurement report](evidence/performance/NVT-01.md) includes the load driver, reproduction steps, per-run results and environment limitations. Three 20-user runs on local Windows Kestrel met the thresholds. The highest operation-group p95 was 507.80 ms with no unexpected failures in 18,928 measured HTTP requests. Performance under Docker resource limits remains unverified.

## Reliability and Data Integrity (NFR-03)

All eight NVT-03 scenarios passed ten independently seeded SQLite cases
each. The [verification report](evidence/reliability/NVT-03.md) covers
competing assignments, closure versus reopening, stale writes, transaction
rollback, invalid operations and a controlled application-host restart.
It includes reproduction steps and the scope of the 80 checks.

## Usability Evaluation (NFR-04)

Three participants attempted 15 tasks across the Requester, Technician
and Coordinator roles. At least 14 attempts met the success criteria
(93.33%). The [NVT-04 report](evidence/usability/NVT-04.md) explains
the combined timing for the first two tasks and the separate follow-up.
The [improvement plan](evidence/usability/NVT-04.md#improvement-plan)
prioritizes recovery from validation errors and clearer action feedback.

The separate CIHD-50 follow-up implements U-01 through U-05. Technicians
can correct a short resolution note in place. Successful actions show a
one-time confirmation tied to the current session and ticket. The creation
form includes a location example, and Coordinators can open Operations
Dashboard from the main navigation. Ticket actions precede the history,
and narrow screens show labeled rows. The original participant results
describe the earlier interface. A timed retest would measure the effect
of these changes.

## Core Business Logic Coverage Verification (NFR-05)

At main revision 931556394af885bbf49992956a02eaee95080c15, CI #53 yielded 783/783 passing tests and 390/395 (98.73%) combined Domain line coverage. The wider Domain + Application scope achieved 1039/1059 (98.11%). The approved minimum is 80%. See [scope, evidence, and reproduction](docs/testing-infrastructure.md#final-core-business-logic-coverage--cihd-41--nvt-05). Coverage is structural evidence, not a release-readiness claim.

## Reproducible Docker Deployment (NFR-06)

The version-aligned multi-stage Dockerfile and Compose configuration support local HTTPS deployment with persistent SQLite storage, non-root runtime and existing interactive account provisioning. See [deployment guide](docs/deployment-guide.md) for prerequisites, exact-revision clean deployment, DEP-01–07 smoke verification and recovery constraints. Execution evidence, independent setup and recovery results are recorded only after actual verification. This local configuration does not establish public production readiness.

### Deployment verification checkpoint

Two earlier clean deployments passed all 14 smoke checks (DEP-01 through DEP-07 on each installation). HTTPS was ready in 3.287 and 2.861 seconds. After an intentional TLS configuration failure, the recovery exercise passed all six checks on a restored SQLite volume. The ticket, assignment and history survived. See the [execution and recovery records](docs/deployment-guide.md#local-deployment-execution-results-cihd-42) for the revisions and test conditions.

A separate participant reported completing installation from the written guide on the earlier `ba2e8d0` build. The [v1.0.0 verification](#project-status) covers the CI deployment and a local installation of the released Windows package.
