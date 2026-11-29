# Campus IT Help Desk
## .NET Solution Architecture and Project Structure

| Document Information | Value |
|---|---|
| Document ID | CIHD-DOC-009 |
| Related Work Item | CIHD-9 |
| Version | 1.0 |
| Planned Start Date | 2026-11-16 |
| Planned Completion Date | 2026-11-17 |
| Actual Setup Date | 2026-11-29 |
| Methodology | Kanban |
| Architecture | Layered Modular Monolith |
| Status | Approved |

## 1. Purpose

This document describes the initial software architecture, .NET solution structure, project dependencies, development configuration, and runtime verification of the Campus IT Help Desk application.

The architecture aims to provide:

- Separation of concerns.
- Independent business logic.
- Maintainable source code organization.
- Explicit architectural dependencies.
- Automated testability.
- Reproducible development and build environments.
- Support for continuous integration.
- Compatibility with future containerized deployment.

This document records the implemented project foundation and distinguishes it from planned application functionality.

## 2. Architecture Selection

### 2.1 Modular Monolith

The project adopts a modular monolith architecture organized into four logical layers.

The application will be deployed as a single web application while maintaining explicit boundaries between business logic, application operations, infrastructure services, and presentation components.

The architecture avoids unnecessary distributed system complexity during the initial academic project.

### 2.2 Architectural Decision Record

| Attribute | Value |
|---|---|
| Decision ID | ADR-001 |
| Title | Adopt a Layered Modular Monolith |
| Status | Adopted |
| Decision Date | 2026-11-29 |
| Related Requirements | NFR-03, NFR-05, NFR-06 |
| Selected Approach | Four-layer modular monolith |
| Alternative 1 | Single-project monolithic application |
| Alternative 2 | Microservices architecture |

### 2.3 Decision Rationale

A single-project application would simplify initial setup but could increase coupling between business rules, database operations, and presentation components.

A microservices architecture would introduce additional deployment, communication, monitoring, and consistency requirements that are unnecessary for the initial MVP.

The layered modular monolith provides an appropriate balance between maintainability, testability, implementation complexity, and deployment simplicity.

### 2.4 Architectural Trade-offs

| Advantage | Trade-off |
|---|---|
| Independent business logic | Additional project organization |
| Explicit dependency boundaries | More interfaces and configuration |
| Improved testability | Requires consistent architectural discipline |
| Single deployment unit | No independent service deployment |
| Simplified local development | Shared application process |

## 3. Development Environment

| Component | Actual Configuration |
|---|---|
| Operating System | Windows 11 |
| Development Environment | Visual Studio Code |
| Command-Line Environment | PowerShell |
| Git Version | 2.55.0.windows.3 |
| .NET SDK | 10.0.404 |
| .NET Runtime | 10.0.15 |
| ASP.NET Core Runtime | 10.0.15 |
| Programming Language | C# 14 |
| Target Framework | net10.0 |
| Solution Format | SLNX |
| Repository Hosting | GitHub |

The required .NET project templates were available, including classlib, webapp, sln, and xunit.

The xUnit template will be used during the subsequent automated testing infrastructure task.

## 4. Repository and Development Branch

### 4.1 Repository Information

| Attribute | Value |
|---|---|
| Repository | Campus-IT-HelpDesk |
| Visibility | Private |
| Default Branch | main |
| Remote | origin |
| Repository URL | https://github.com/kdraltntas/Campus-IT-HelpDesk |

### 4.2 Initial Repository Verification

Before development began, the main branch was synchronized with origin/main.

The working tree was clean.

The repository was positioned at the following verified commit:

`37085d98b5a64efeb4a9ab3198d146f76ba7aced`

### 4.3 Development Branch

The following feature branch was created:

`feature/CIHD-9-solution-setup`

Executed commands:

```powershell
git fetch origin
git status
git switch -c feature/CIHD-9-solution-setup
git branch -vv
```

Branch creation completed successfully.

The initial base commit of the feature branch was 37085d9.

## 5. Solution Initialization

### 5.1 Solution Creation

The .NET solution was created using:

```powershell
dotnet new sln -n CampusITHelpDesk --format slnx
```

The generated solution file is:

`CampusITHelpDesk.slnx`

The SLNX format provides an XML-based representation of the solution and its registered projects.

### 5.2 Directory Structure

The following directories were established:

```powershell
New-Item -ItemType Directory -Path src, tests -Force
```

| Directory | Purpose |
|---|---|
| src/ | Application source projects |
| tests/ | Planned automated test projects |
| docs/ | Project documentation |
| .git/ | Git repository metadata |

The tests directory remains empty during this work item.

Git does not track empty directories. The tests directory will become version-controlled when test project files are created during CIHD-10.

## 6. Solution Project Structure

The solution contains four application projects.

| Project | Project Type | Target Framework |
|---|---|---|
| CampusITHelpDesk.Domain | Class Library | net10.0 |
| CampusITHelpDesk.Application | Class Library | net10.0 |
| CampusITHelpDesk.Infrastructure | Class Library | net10.0 |
| CampusITHelpDesk.Web | ASP.NET Core Razor Pages | net10.0 |

All four projects were successfully created and registered in the solution.

## 7. Architectural Layers

### 7.1 Domain Layer

**Project:** CampusITHelpDesk.Domain

The Domain layer is responsible for the core business concepts and rules of the application.

Planned responsibilities include:

- Ticket entities.
- Ticket lifecycle states.
- Ticket priority and category definitions.
- Business rule enforcement.
- Valid state transitions.
- Resolution note validation.
- Technician eligibility rules.
- Initial response deadline rules.
- Ticket reopening constraints.
- Domain-level validation.

The Domain project shall not reference Application, Infrastructure, or Web.

The Domain layer shall remain independently testable without requiring a web server or database.

### 7.2 Application Layer

**Project:** CampusITHelpDesk.Application

The Application layer coordinates the operational use cases of the system.

Planned responsibilities include:

- Ticket creation operations.
- Ticket classification and prioritization.
- Technician assignment and reassignment.
- Ticket lifecycle operations.
- Requester confirmation and reopening.
- Authorization-related application policies.
- Dashboard query coordination.
- Repository abstractions.
- Application service interfaces.
- Data transfer objects.

The Application layer may depend on Domain but shall not depend on Infrastructure or Web.

### 7.3 Infrastructure Layer

**Project:** CampusITHelpDesk.Infrastructure

The Infrastructure layer provides technical implementations required by the application.

Planned responsibilities include:

- Entity Framework Core integration.
- SQLite database persistence.
- Database context configuration.
- Repository implementations.
- Database migrations.
- Transaction management.
- Optimistic concurrency mechanisms.
- Authentication and identity persistence.
- Technical service implementations.

The Infrastructure layer may reference Domain and Application.

### 7.4 Web Layer

**Project:** CampusITHelpDesk.Web

The Web layer provides the ASP.NET Core Razor Pages presentation interface.

Planned responsibilities include:

- Requester interfaces.
- Technician interfaces.
- Coordinator interfaces.
- Input forms.
- Ticket lists and detail pages.
- Operational dashboards.
- HTTP request processing.
- Authentication and authorization integration.
- Dependency injection configuration.
- Application composition root.

The Web project references Application and Infrastructure.

Infrastructure references shall primarily support dependency injection and technical composition rather than direct business logic implementation in Razor Pages.

## 8. Project Creation Commands

### 8.1 Domain Project

```powershell
dotnet new classlib -n CampusITHelpDesk.Domain -o src/CampusITHelpDesk.Domain -f net10.0 --no-restore
```

### 8.2 Application Project

```powershell
dotnet new classlib -n CampusITHelpDesk.Application -o src/CampusITHelpDesk.Application -f net10.0 --no-restore
```

### 8.3 Infrastructure Project

```powershell
dotnet new classlib -n CampusITHelpDesk.Infrastructure -o src/CampusITHelpDesk.Infrastructure -f net10.0 --no-restore
```

### 8.4 Web Project

```powershell
dotnet new webapp -n CampusITHelpDesk.Web -o src/CampusITHelpDesk.Web -f net10.0 --auth None --no-restore
```

All four template creation operations completed successfully.

Authentication was intentionally excluded from the initial template configuration.

Authentication and authorization will be implemented during their corresponding product development stories.

## 9. Solution Registration

The four application projects were added using the .NET solution management commands.

```powershell
dotnet sln CampusITHelpDesk.slnx add src/CampusITHelpDesk.Domain/CampusITHelpDesk.Domain.csproj

dotnet sln CampusITHelpDesk.slnx add src/CampusITHelpDesk.Application/CampusITHelpDesk.Application.csproj

dotnet sln CampusITHelpDesk.slnx add src/CampusITHelpDesk.Infrastructure/CampusITHelpDesk.Infrastructure.csproj

dotnet sln CampusITHelpDesk.slnx add src/CampusITHelpDesk.Web/CampusITHelpDesk.Web.csproj
```

### 9.1 Actual Solution Configuration

```xml
<Solution>
  <Folder Name="/src/">
    <Project Path="src/CampusITHelpDesk.Application/CampusITHelpDesk.Application.csproj" />
    <Project Path="src/CampusITHelpDesk.Domain/CampusITHelpDesk.Domain.csproj" />
    <Project Path="src/CampusITHelpDesk.Infrastructure/CampusITHelpDesk.Infrastructure.csproj" />
    <Project Path="src/CampusITHelpDesk.Web/CampusITHelpDesk.Web.csproj" />
  </Folder>
</Solution>
```

### 9.2 Registration Verification

```powershell
dotnet sln CampusITHelpDesk.slnx list
```

Result: Four application projects successfully registered.

## 10. Architectural Dependency Rules

### 10.1 Direct Dependency Matrix

| Referencing Project | Domain | Application | Infrastructure | Web |
|---|---|---|---|---|
| Domain | N/A | No | No | No |
| Application | Yes | N/A | No | No |
| Infrastructure | Yes | Yes | N/A | No |
| Web | No | Yes | Yes | N/A |

This matrix describes direct project references rather than transitive references.

### 10.2 Dependency Graph

```text
Web
 ├── Application
 │    └── Domain
 └── Infrastructure
      ├── Application
      └── Domain
```

### 10.3 Architectural Constraints

- Domain shall remain independent of the remaining application projects.
- Application shall not reference Infrastructure or Web.
- Infrastructure shall not reference Web.
- Circular project references shall not be introduced.
- Presentation components shall not become the authoritative implementation of business rules.
- Database-specific implementation details shall remain outside Domain.
- Time-dependent business rules shall support controlled time inputs.
- Cross-layer interactions shall follow explicit responsibilities and interfaces where appropriate.

## 11. Project Reference Configuration

The following five direct project references were established.

```powershell
dotnet add src/CampusITHelpDesk.Application/CampusITHelpDesk.Application.csproj reference src/CampusITHelpDesk.Domain/CampusITHelpDesk.Domain.csproj

dotnet add src/CampusITHelpDesk.Infrastructure/CampusITHelpDesk.Infrastructure.csproj reference src/CampusITHelpDesk.Domain/CampusITHelpDesk.Domain.csproj

dotnet add src/CampusITHelpDesk.Infrastructure/CampusITHelpDesk.Infrastructure.csproj reference src/CampusITHelpDesk.Application/CampusITHelpDesk.Application.csproj

dotnet add src/CampusITHelpDesk.Web/CampusITHelpDesk.Web.csproj reference src/CampusITHelpDesk.Application/CampusITHelpDesk.Application.csproj

dotnet add src/CampusITHelpDesk.Web/CampusITHelpDesk.Web.csproj reference src/CampusITHelpDesk.Infrastructure/CampusITHelpDesk.Infrastructure.csproj
```

### 11.1 Reference Verification Results

| Project | Expected References | Actual References | Result |
|---|---:|---:|---|
| Domain | 0 | 0 | Passed |
| Application | 1 | 1 | Passed |
| Infrastructure | 2 | 2 | Passed |
| Web | 2 | 2 | Passed |
| Total | 5 | 5 | Passed |

The direct dependency graph contains no circular project references.

## 12. Template Cleanup

The automatically generated Class1.cs files were removed from the three class library projects.

```powershell
Remove-Item -LiteralPath "src/CampusITHelpDesk.Domain/Class1.cs"

Remove-Item -LiteralPath "src/CampusITHelpDesk.Application/Class1.cs"

Remove-Item -LiteralPath "src/CampusITHelpDesk.Infrastructure/Class1.cs"
```

Verification command:

```powershell
Get-ChildItem .\src -Recurse -Filter Class1.cs
```

No remaining Class1.cs files were reported.

The application-specific domain classes will be introduced during requirements-driven TDD activities.

## 13. SDK Version Management

The repository contains a global.json file.

```json
{
  "sdk": {
    "version": "10.0.404",
    "rollForward": "latestPatch",
    "allowPrerelease": false
  }
}
```

This configuration establishes SDK 10.0.404 as the minimum selected version within its feature band and permits compatible later patch versions.

Preview SDK versions are excluded.

### 13.1 Verification

```powershell
dotnet --version
```

Actual result:

```text
10.0.404
```

Result: Passed.

Future CI and developer environments shall install a compatible SDK version.

## 14. Common Build Configuration

The repository contains a Directory.Build.props file defining common MSBuild settings.

| Configuration | Selected Value |
|---|---|
| Nullable | enable |
| ImplicitUsings | enable |
| LangVersion | 14.0 |
| Deterministic | true |
| WarningLevel | 4 |
| TreatWarningsAsErrors | false |
| EnableNETAnalyzers | true |
| AnalysisLevel | latest |
| EnforceCodeStyleInBuild | true |
| Application Version | 0.1.0 |

ContinuousIntegrationBuild is enabled conditionally when the CI property equals true.

The initial warning policy permits warnings to be reported without automatically failing the build.

A stricter quality gate may be introduced after the initial CI infrastructure is established.

### 14.1 Effective MSBuild Property Verification

```powershell
dotnet msbuild src/CampusITHelpDesk.Domain/CampusITHelpDesk.Domain.csproj -getProperty:TargetFramework,LangVersion,Nullable,ImplicitUsings,Deterministic,EnableNETAnalyzers
```

Actual output:

```json
{
  "Properties": {
    "TargetFramework": "net10.0",
    "LangVersion": "14.0",
    "Nullable": "enable",
    "ImplicitUsings": "enable",
    "Deterministic": "true",
    "EnableNETAnalyzers": "true"
  }
}
```

The expected effective properties were verified for the Domain project.

The common configuration is available to projects under the repository directory structure through MSBuild property inheritance.

## 15. Coding Conventions

The repository contains an .editorconfig file defining initial coding conventions.

| Convention | Selected Standard |
|---|---|
| Character Encoding | UTF-8 |
| Default Line Ending | LF |
| C# Indentation | Four spaces |
| JSON and YAML Indentation | Two spaces |
| XML Project File Indentation | Two spaces |
| Namespace Style | File-scoped |
| Brace Style | Allman |
| Accessibility Modifiers | Explicit |
| Nullable Reference Diagnostics | Warning |
| Final Newline | Required |
| Windows Batch Line Ending | CRLF |

The coding conventions complement the existing .gitattributes configuration.

The presence of coding conventions does not establish that all future source code complies with them.

Compliance shall be evaluated through development review and applicable analyzers.

## 16. Configuration File Verification

| Configuration File | Observed Size | Result |
|---|---:|---|
| global.json | 114 bytes | Passed |
| Directory.Build.props | 873 bytes | Passed |
| .editorconfig | 2023 bytes | Passed |

All three configuration files were successfully saved before command-line verification.

## 17. Current Repository Structure

```text
Campus-IT-HelpDesk/
├── docs/
│   ├── kanban-policies.md
│   ├── stakeholder-analysis.md
│   ├── requirements-elicitation.md
│   ├── business-rules.md
│   ├── user-system-requirements.md
│   ├── non-functional-requirements.md
│   ├── requirements-prioritization-and-backlog.md
│   ├── repository-setup.md
│   └── solution-architecture.md
├── src/
│   ├── CampusITHelpDesk.Domain/
│   │   └── CampusITHelpDesk.Domain.csproj
│   ├── CampusITHelpDesk.Application/
│   │   └── CampusITHelpDesk.Application.csproj
│   ├── CampusITHelpDesk.Infrastructure/
│   │   └── CampusITHelpDesk.Infrastructure.csproj
│   └── CampusITHelpDesk.Web/
│       ├── Pages/
│       ├── Properties/
│       ├── wwwroot/
│       ├── Program.cs
│       ├── appsettings.json
│       ├── appsettings.Development.json
│       └── CampusITHelpDesk.Web.csproj
├── tests/
├── .editorconfig
├── .gitattributes
├── .gitignore
├── CampusITHelpDesk.slnx
├── Directory.Build.props
├── global.json
└── README.md
```

Generated build output directories and Git metadata are omitted from this representation.

## 18. NuGet Restore Verification

### 18.1 Execution

```powershell
dotnet restore CampusITHelpDesk.slnx
```

### 18.2 Actual Result

| Attribute | Result |
|---|---|
| Execution Date | 2026-11-29 |
| Restore Operation | Successful |
| Total Reported Duration | 1.2 seconds |
| Reported Errors | None |

No additional application-specific Entity Framework Core or persistence packages were introduced during this work item.

Database infrastructure packages will be configured during the relevant implementation activities.

## 19. Build Verification

### 19.1 Debug Build

```powershell
dotnet build CampusITHelpDesk.slnx --configuration Debug --no-restore
```

| Project | Result | Reported Duration |
|---|---|---:|
| Domain | Passed | 5.4 seconds |
| Application | Passed | 0.4 seconds |
| Infrastructure | Passed | 0.4 seconds |
| Web | Passed | 4.9 seconds |
| Overall Build | Passed | 11.1 seconds |

### 19.2 Release Build

```powershell
dotnet build CampusITHelpDesk.slnx --configuration Release --no-restore
```

| Project | Result | Reported Duration |
|---|---|---:|
| Domain | Passed | 0.2 seconds |
| Application | Passed | 0.5 seconds |
| Infrastructure | Passed | 0.2 seconds |
| Web | Passed | 0.9 seconds |
| Overall Build | Passed | 1.9 seconds |

### 19.3 Build Summary

| Verification Item | Actual Result |
|---|---|
| Application Projects | 4 |
| Successful Debug Project Builds | 4/4 |
| Successful Release Project Builds | 4/4 |
| Successful Build Configurations | 2/2 |
| Reported Errors | None |
| Reported Warnings | None observed in supplied output |
| Assembly Generation | Successful |

Build durations represent observed local execution results.

They do not constitute application response-time measurements or performance acceptance testing.

## 20. Build Artifact Verification

Generated application assemblies were observed in Debug and Release output directories.

The generated assemblies include:

- CampusITHelpDesk.Domain.dll
- CampusITHelpDesk.Application.dll
- CampusITHelpDesk.Infrastructure.dll
- CampusITHelpDesk.Web.dll

Dependency assemblies were also present in the output directories of referencing projects.

### 20.1 Git Exclusion Verification

```powershell
git check-ignore -v -- src/CampusITHelpDesk.Domain/bin/Debug/net10.0/CampusITHelpDesk.Domain.dll
```

Actual output:

```text
.gitignore:5:[Bb]in/    src/CampusITHelpDesk.Domain/bin/Debug/net10.0/CampusITHelpDesk.Domain.dll
```

The representative build artifact was successfully excluded by the existing .gitignore configuration.

Result: Passed.

## 21. HTTPS Development Configuration

### 21.1 Development Certificate

The ASP.NET Core development certificate was configured using:

```powershell
dotnet dev-certs https --trust
```

Actual result:

```text
Successfully trusted the existing HTTPS certificate.
```

Certificate verification command:

```powershell
dotnet dev-certs https --check --trust
```

### 21.2 Certificate Verification Results

| Attribute | Actual Result |
|---|---|
| Common Name | localhost |
| Certificate Type | HTTPS Development Certificate |
| Trusted | Yes |
| Valid From | 2026-11-29 15:53:38 UTC |
| Valid Until | 2027-11-29 15:53:38 UTC |
| Verification Result | Passed |

The certificate is intended exclusively for the local development environment.

Its private key and exported certificate files shall not be committed to the repository.

Production certificate provisioning is outside this work item's scope.

## 22. Web Application Launch Configuration

The Web project contains HTTP and HTTPS development launch profiles.

| Configuration | Value |
|---|---|
| HTTP Endpoint | http://localhost:5206 |
| HTTPS Endpoint | https://localhost:7083 |
| Selected Launch Profile | https |
| ASP.NET Core Environment | Development |
| Web Server | Kestrel |

### 22.1 Application Execution Command

```powershell
dotnet run --project src/CampusITHelpDesk.Web/CampusITHelpDesk.Web.csproj --configuration Debug --no-build --launch-profile https
```

The successful browser rendering and HTTP responses confirm that the application was running and accepting requests.

## 23. Initial Web Application Smoke Testing

### 23.1 Objective

Verify that the initial ASP.NET Core application can respond to HTTPS requests, render its default Razor Pages interface, and redirect HTTP requests to HTTPS.

These tests evaluate the initial runtime infrastructure.

They do not verify Campus IT Help Desk business functionality.

### 23.2 SMK-01 – HTTPS Response Verification

**Test ID:** SMK-01

**Expected Result:** HTTP status 200 OK.

**Executed Commands:**

```powershell
$response = Invoke-WebRequest -Uri "https://localhost:7083/" -UseBasicParsing
$response.StatusCode
$response.StatusDescription
```

**Actual Output:**

```text
200
OK
```

**Result:** Passed.

### 23.3 SMK-02 – Razor Pages Rendering Verification

**Test ID:** SMK-02

**Expected Result:** The HTTPS response contains the default Welcome page content.

**Executed Command:**

```powershell
$response.Content -match "Welcome"
```

**Actual Output:**

```text
True
```

The Welcome page was also observed in the web browser at localhost:7083.

**Result:** Passed.

### 23.4 SMK-03 – HTTP to HTTPS Redirection

**Test ID:** SMK-03

**Expected Result:** An HTTP HEAD request receives a temporary redirect to the configured HTTPS endpoint.

**Executed Command:**

```powershell
curl.exe -I http://localhost:5206/
```

**Actual Output:**

```text
HTTP/1.1 307 Temporary Redirect
Date: Sun, 29 Nov 2026 13:19:06 GMT
Server: Kestrel
Location: https://localhost:7083/
```

**Result:** Passed.

### 23.5 Smoke Test Summary

| Test ID | Expected Result | Actual Result | Status |
|---|---|---|---|
| SMK-01 | 200 OK | 200 OK | Passed |
| SMK-02 | Welcome content present | True | Passed |
| SMK-03 | 307 HTTPS redirect | 307 Temporary Redirect | Passed |

| Metric | Actual Value |
|---|---:|
| Executed Smoke Tests | 3 |
| Passed Smoke Tests | 3 |
| Failed Smoke Tests | 0 |
| Pass Rate | 100% |

Execution Date: 2026-11-29.

These results are limited to the initial ASP.NET Core template and development runtime configuration.

They are not equivalent to the seven Docker deployment smoke tests specified in NFR-06.

## 24. Architectural Requirements Traceability

| Requirement | Architectural Contribution | Status |
|---|---|---|
| NFR-01 | Foundation for application performance measurement | Planned verification |
| NFR-02 | HTTPS development configuration and planned authorization boundaries | Partially established |
| NFR-03 | Separation of persistence and business logic responsibilities | Architecture prepared |
| NFR-04 | Razor Pages presentation foundation | Architecture prepared |
| NFR-05 | Independent Domain layer, common build configuration, and explicit dependencies | Architecture prepared |
| NFR-06 | Single deployable application architecture | Architecture prepared |
| ODR-02 | Independent layers suitable for TDD | Foundation prepared |
| ODR-03 | Feature branch development | Established |
| ODR-04 | Reproducible solution build foundation | Foundation prepared |
| ODR-05 | Container-compatible application structure | Planned verification |
| ODR-08 | Feature branch prepared for review | Pending review |

Formal non-functional requirement acceptance remains subject to the measurement and verification procedures defined in CIHD-DOC-006.

## 25. Planned Test Architecture

The following test projects will be introduced during CIHD-10.

| Planned Project | Primary Responsibility |
|---|---|
| CampusITHelpDesk.UnitTests | Isolated domain and application logic verification |
| CampusITHelpDesk.IntegrationTests | HTTP, authorization, persistence, and component integration verification |

Planned testing technologies include:

- xUnit.
- Controlled time providers.
- ASP.NET Core integration testing infrastructure.
- SQLite-based persistence verification.
- Automated code coverage collection.

The exact package configuration and test dependencies will be established during CIHD-10.

No automated unit or integration test execution is claimed in this document.

## 26. Architecture Risks and Mitigation

| Risk ID | Risk | Mitigation |
|---|---|---|
| ARC-RISK-01 | Business logic leaks into Razor Pages | Centralize business rules in Domain and coordinate operations in Application |
| ARC-RISK-02 | Circular project dependencies emerge | Preserve the documented reference matrix |
| ARC-RISK-03 | Infrastructure details become coupled to Domain | Maintain persistence abstractions and dependency boundaries |
| ARC-RISK-04 | SDK differences cause inconsistent builds | Maintain global.json and compatible CI SDK configuration |
| ARC-RISK-05 | Generated files enter version control | Maintain and verify .gitignore |
| ARC-RISK-06 | Time-dependent tests become nondeterministic | Use controlled time inputs and injectable time providers |
| ARC-RISK-07 | Initial framework smoke tests are mistaken for feature verification | Maintain separate infrastructure, integration, and acceptance test records |

## 27. Schedule Variance

| Attribute | Value |
|---|---|
| Planned Start Date | 2026-11-16 |
| Planned Completion Date | 2026-11-17 |
| Verified Technical Setup Date | 2026-11-29 |
| Technical Setup Variance | 12 calendar days after planned completion |
| Original Planning Baseline | Preserved |

The original planning dates are retained for project schedule analysis.

Actual implementation, build, test, commit, and review dates shall remain unchanged.

The technical setup variance does not establish the final work item closure date.

## 28. CIHD-9 Acceptance Criteria Verification

| ID | Acceptance Criterion | Result |
|---|---|---|
| AC-01 | .NET 10 SDK and runtime verified | Passed |
| AC-02 | Existing repository synchronized before development | Passed |
| AC-03 | Dedicated development branch created | Passed |
| AC-04 | Valid .NET solution file created | Passed |
| AC-05 | Source and test directory structures established | Passed |
| AC-06 | Domain project created | Passed |
| AC-07 | Application project created | Passed |
| AC-08 | Infrastructure project created | Passed |
| AC-09 | Razor Pages Web project created | Passed |
| AC-10 | All four projects target .NET 10 | Passed |
| AC-11 | All four projects registered in solution | Passed |
| AC-12 | Project references comply with architecture | Passed |
| AC-13 | Common configuration and coding conventions established | Passed |
| AC-14 | Unnecessary template classes removed | Passed |
| AC-15 | NuGet restore completed | Passed |
| AC-16 | Debug and Release builds completed with zero errors | Passed |
| AC-17 | Initial web application started successfully | Passed |
| AC-18 | Initial web application responds successfully | Passed |
| AC-19 | Architecture documented and reviewed | Passed |
| AC-20 | Development changes committed and synchronized | Pending execution |

Nineteen acceptance criteria have been verified.

Git commit creation, remote synchronization, and pull request review remain pending. Final verification evidence will be recorded in the associated Jira work item.

## 29. Evidence Register

| Evidence ID | Description | Status |
|---|---|---|
| ARC-EV-01 | Git repository synchronization output | Observed |
| ARC-EV-02 | .NET SDK and runtime verification | Observed |
| ARC-EV-03 | Available project templates | Observed |
| ARC-EV-04 | Feature branch creation | Observed |
| ARC-EV-05 | Solution initialization | Observed |
| ARC-EV-06 | Four application project creation outputs | Observed |
| ARC-EV-07 | Target framework verification | Observed |
| ARC-EV-08 | Solution project registration | Observed |
| ARC-EV-09 | Five project reference verifications | Observed |
| ARC-EV-10 | Template class removal verification | Observed |
| ARC-EV-11 | Configuration file availability | Observed |
| ARC-EV-12 | Effective MSBuild property verification | Observed |
| ARC-EV-13 | Successful NuGet restore | Observed |
| ARC-EV-14 | Successful Debug build | Observed |
| ARC-EV-15 | Successful Release build | Observed |
| ARC-EV-16 | Build artifact exclusion | Observed |
| ARC-EV-17 | Trusted HTTPS certificate verification | Observed |
| ARC-EV-18 | Development launch configuration | Observed |
| ARC-EV-19 | Browser screenshot of running application | Captured |
| ARC-EV-20 | SMK-01 HTTPS response | Observed |
| ARC-EV-21 | SMK-02 Razor Pages rendering | Observed |
| ARC-EV-22 | SMK-03 HTTPS redirection | Observed |
| ARC-EV-23 | Feature branch commit and push | Pending |
| ARC-EV-24 | Pull request review and merge | Pending |

Actual terminal outputs and the captured browser screenshot provide evidence of the completed technical activities.

Final Git and Jira evidence shall be recorded after the corresponding operations are performed.

## 30. Documentation Review and Approval

### 30.1 Review Checklist

| Review Item | Status |
|---|---|
| Architecture responsibilities documented | Prepared |
| Architecture selection rationale documented | Prepared |
| Solution project structure verified | Prepared |
| Direct dependencies verified | Prepared |
| SDK configuration documented | Prepared |
| Common build configuration documented | Prepared |
| Coding conventions documented | Prepared |
| Actual build results recorded | Prepared |
| Actual smoke test results recorded | Prepared |
| Requirements traceability established | Prepared |
| Completed and planned functionality distinguished | Prepared |
| Documentation self-review | Completed – Passed |

### 30.2 Approval Record

| Attribute | Value |
|---|---|
| Review Type | Technical and Documentation Self-Review |
| Reviewer | Kadir Altıntaş |
| Review Date | 2026-11-29 |
| Review Status | Completed |
| Review Result | Documentation review passed |
| Approved Document Version | 1.0 |
| Architecture Initialization | Verified |
| Local Build Verification | Passed |
| Initial Web Smoke Tests | Passed (3/3) |
| Automated Unit and Integration Testing | Pending CIHD-10 |
| Continuous Integration Verification | Pending CIHD-11 |
| Feature Branch Synchronization | Pending |
| Pull Request Review | Pending |

## 31. Remaining Project Foundation Activities

The following technical activities remain planned:

- Unit test project initialization.
- Integration test project initialization.
- Automated testing package configuration.
- Initial automated test execution.
- Code coverage infrastructure.
- GitHub Actions workflow configuration.
- Automated CI build and test execution.
- Formal branching and pull request policies.
- Formal Software Requirements Specification.
- Independent requirements review.
- UML modeling.
- Requirements-driven application implementation.

The current application provides a verified framework foundation rather than a completed help desk system.

## 32. Conclusion

The initial Campus IT Help Desk .NET solution has been successfully established.

Four application projects targeting .NET 10 were created and registered in the solution.

Five direct project references establish the selected layered architecture without circular project dependencies.

Repository-level SDK configuration, common build settings, and coding conventions were introduced.

NuGet restore, Debug build, and Release build operations completed successfully.

The ASP.NET Core development certificate was trusted, and the initial Razor Pages application responded successfully through HTTPS.

All three initial runtime smoke tests passed.

The resulting architecture provides a maintainable and testable foundation for subsequent automated testing, continuous integration, and requirements-driven implementation.

## 33. Revision History and Assistance Record

### 33.1 Revision History

| Version | Date | Description |
|---|---|---|
| 1.0 | 2026-11-29 | Initial solution architecture, project dependencies, development configuration, build verification, and smoke test documentation |

### 33.2 Assistance Record

AI assistance was used to propose the initial layered architecture, explain .NET CLI commands, prepare common configuration files, interpret build results, define initial smoke tests, and organize architectural documentation.

The project author executed the recorded commands in the local development environment.

Build results, SDK versions, project reference counts, HTTP status codes, and runtime verification results were derived from actual execution outputs.

The proposed architecture and configuration decisions remain subject to subsequent technical review and refinement.

## 34. References

- Software Engineering Semester Project Guidelines.
- CIHD-DOC-004 – Business Rules Specification.
- CIHD-DOC-005 – Initial User and System Requirements Specification.
- CIHD-DOC-006 – Non-Functional Requirements Specification.
- CIHD-DOC-007 – Requirements Prioritization and Initial Product Backlog.
- CIHD-DOC-008 – Git and GitHub Repository Setup.
- INC-00 – Project Foundation.
- .NET Documentation: https://learn.microsoft.com/dotnet/
- ASP.NET Core Documentation: https://learn.microsoft.com/aspnet/core/
- Campus IT Help Desk Repository: https://github.com/kdraltntas/Campus-IT-HelpDesk
