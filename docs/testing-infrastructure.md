# Campus IT Help Desk
## Unit and Integration Testing Infrastructure

| Document Information | Value |
|---|---|
| Document ID | CIHD-DOC-010 |
| Related Work Item | CIHD-10 |
| Version | 1.0 |
| Planned Start Date | 2026-11-18 |
| Planned Completion Date | 2026-11-19 |
| Actual Implementation Date | 2026-11-29 |
| Methodology | Kanban |
| Testing Framework | xUnit |
| Target Framework | net10.0 |
| Status | Approved |

## 1. Purpose

This document describes the automated testing infrastructure established for the Campus IT Help Desk application.

The testing infrastructure provides a foundation for:

- Test-Driven Development (TDD).
- Automated unit testing.
- Automated integration testing.
- Regression testing.
- Architectural dependency verification.
- Code coverage measurement.
- Continuous integration.
- Requirements-based verification.

The current implementation verifies the technical testing infrastructure rather than product-specific business functionality.

## 2. Testing Architecture

### 2.1 Architectural Decision Record

| Attribute | Value |
|---|---|
| Decision ID | ADR-002 |
| Title | Separate Unit and Integration Test Projects |
| Decision Date | 2026-11-29 |
| Status | Adopted |
| Selected Approach | Separate xUnit test projects |
| Alternative | Single combined test project |
| Related Requirements | NFR-03, NFR-05, ODR-02, ODR-04 |

### 2.2 Decision Rationale

Separate test projects provide clearer responsibilities, independent execution, appropriate dependency boundaries, and improved control over testing scope.

Unit tests focus on isolated business and application logic.

Integration tests evaluate interactions between application components, HTTP endpoints, persistence mechanisms, and technical services.

Both test categories can be executed independently or together through the solution.

### 2.3 Unit Test Project

**Project:** CampusITHelpDesk.UnitTests

**Location:** tests/CampusITHelpDesk.UnitTests/

Current responsibilities:

- Domain assembly dependency verification.
- Application assembly dependency verification.
- Automated test discovery and execution verification.

Planned responsibilities:

- Ticket input validation.
- Technician eligibility validation.
- Ticket state transition enforcement.
- Resolution note validation.
- Time-limited reopening.
- Initial response deadline calculation.
- Overdue determination.
- Isolated application use case verification.

Unit tests shall avoid unnecessary dependencies on HTTP servers, production databases, and external services.

### 2.4 Integration Test Project

**Project:** CampusITHelpDesk.IntegrationTests

**Location:** tests/CampusITHelpDesk.IntegrationTests/

Current responsibilities:

- ASP.NET Core test host initialization.
- HTTP response verification.
- Razor Pages content verification.
- HTTP endpoint routing verification.

Planned responsibilities:

- Authentication and authorization verification.
- SQLite persistence verification.
- Repository integration testing.
- Atomic transaction verification.
- Optimistic concurrency testing.
- Application workflow verification.
- HTTP-based functional verification.

## 3. Development Environment

| Component | Actual Configuration |
|---|---|
| Operating System | Windows 11 |
| Development Environment | Visual Studio Code |
| Command-Line Environment | PowerShell |
| .NET SDK | 10.0.404 |
| .NET Runtime | 10.0.15 |
| ASP.NET Core Runtime | 10.0.15 |
| Programming Language | C# 14 |
| Target Framework | net10.0 |
| Solution Format | SLNX |
| Test Runner Infrastructure | VSTest |
| Test Framework | xUnit |

## 4. Repository and Development Branch

The existing main branch was synchronized with the remote repository before development.

The working tree was clean.

**Verified Base Commit:**

`5e9754b76ebeb100b1209271f21a882e16d00b79`

**Development Branch:**

`feature/CIHD-10-testing-infrastructure`

Executed commands:

```powershell
git fetch --prune origin
git status
git branch -vv
git rev-parse HEAD
git switch -c feature/CIHD-10-testing-infrastructure
```

The feature branch was successfully created from the verified main branch.

## 5. Test Project Initialization

### 5.1 Unit Test Project Creation

```powershell
dotnet new xunit -n CampusITHelpDesk.UnitTests -o tests/CampusITHelpDesk.UnitTests -f net10.0 --no-restore
```

Result: Passed.

### 5.2 Integration Test Project Creation

```powershell
dotnet new xunit -n CampusITHelpDesk.IntegrationTests -o tests/CampusITHelpDesk.IntegrationTests -f net10.0 --no-restore
```

Result: Passed.

### 5.3 Solution Registration

```powershell
dotnet sln CampusITHelpDesk.slnx add tests/CampusITHelpDesk.UnitTests/CampusITHelpDesk.UnitTests.csproj

dotnet sln CampusITHelpDesk.slnx add tests/CampusITHelpDesk.IntegrationTests/CampusITHelpDesk.IntegrationTests.csproj
```

Both test projects were successfully registered.

The solution now contains six projects.

| Project | Type | Framework |
|---|---|---|
| CampusITHelpDesk.Domain | Class Library | net10.0 |
| CampusITHelpDesk.Application | Class Library | net10.0 |
| CampusITHelpDesk.Infrastructure | Class Library | net10.0 |
| CampusITHelpDesk.Web | ASP.NET Core Razor Pages | net10.0 |
| CampusITHelpDesk.UnitTests | xUnit Test Project | net10.0 |
| CampusITHelpDesk.IntegrationTests | xUnit Test Project | net10.0 |

## 6. Project Dependency Configuration

### 6.1 Unit Test References

```powershell
dotnet add tests/CampusITHelpDesk.UnitTests/CampusITHelpDesk.UnitTests.csproj reference src/CampusITHelpDesk.Domain/CampusITHelpDesk.Domain.csproj

dotnet add tests/CampusITHelpDesk.UnitTests/CampusITHelpDesk.UnitTests.csproj reference src/CampusITHelpDesk.Application/CampusITHelpDesk.Application.csproj
```

### 6.2 Integration Test References

```powershell
dotnet add tests/CampusITHelpDesk.IntegrationTests/CampusITHelpDesk.IntegrationTests.csproj reference src/CampusITHelpDesk.Web/CampusITHelpDesk.Web.csproj

dotnet add tests/CampusITHelpDesk.IntegrationTests/CampusITHelpDesk.IntegrationTests.csproj reference src/CampusITHelpDesk.Infrastructure/CampusITHelpDesk.Infrastructure.csproj
```

### 6.3 Direct Project Reference Matrix

| Referencing Project | Direct Dependencies |
|---|---|
| Domain | None |
| Application | Domain |
| Infrastructure | Domain, Application |
| Web | Application, Infrastructure |
| UnitTests | Domain, Application |
| IntegrationTests | Web, Infrastructure |

### 6.4 Dependency Verification

| Verification | Expected | Actual | Result |
|---|---:|---:|---|
| Application project references | 5 | 5 | Passed |
| Unit test project references | 2 | 2 | Passed |
| Integration test project references | 2 | 2 | Passed |
| Total direct project references | 9 | 9 | Passed |
| Circular project dependencies | 0 | 0 | Passed |

Application projects shall not depend on test projects.

The test infrastructure remains separate from the production application dependency graph.

## 7. Testing Package Configuration

### 7.1 Package Versions

| NuGet Package | Requested | Resolved | Test Project |
|---|---|---|---|
| coverlet.collector | 6.0.4 | 6.0.4 | Both |
| Microsoft.NET.Test.Sdk | 17.14.1 | 17.14.1 | Both |
| xunit | 2.9.3 | 2.9.3 | Both |
| xunit.runner.visualstudio | 3.1.4 | 3.1.4 | Both |
| Microsoft.AspNetCore.Mvc.Testing | 10.0.15 | 10.0.15 | IntegrationTests |

All requested package versions were successfully resolved.

The xUnit template package versions were retained to avoid unnecessary dependency changes.

The ASP.NET Core integration testing package version was selected to align with the installed ASP.NET Core runtime version.

### 7.2 Integration Testing Package Installation

```powershell
dotnet add tests/CampusITHelpDesk.IntegrationTests/CampusITHelpDesk.IntegrationTests.csproj package Microsoft.AspNetCore.Mvc.Testing --version 10.0.15 --no-restore
```

### 7.3 Package Responsibilities

| Package | Responsibility |
|---|---|
| xunit | Test definitions and assertions |
| xunit.runner.visualstudio | Test discovery and execution adapter |
| Microsoft.NET.Test.Sdk | Test platform infrastructure |
| Microsoft.AspNetCore.Mvc.Testing | ASP.NET Core integration testing |
| coverlet.collector | Automated coverage data collection |

Additional mocking and assertion libraries have not been introduced.

Their use will be evaluated when concrete implementation requirements arise.

## 8. WebApplicationFactory Configuration

### 8.1 Application Entry Point

The Web project's Program.cs file was extended with the following declaration after app.Run():

```csharp
// Expose the application entry point for integration testing.
public partial class Program
{
}
```

This declaration exposes the generated application entry point to the integration test project.

The existing application middleware and endpoint configuration were preserved.

### 8.2 Test Host Architecture

Integration testing uses the following execution flow:

```text
xUnit Integration Tests
          |
          v
WebApplicationFactory<Program>
          |
          v
       TestServer
          |
          v
ASP.NET Core Application
          |
          v
HTTP Response and Assertions
```

WebApplicationFactory initializes the ASP.NET Core application in the test environment.

TestServer processes HTTP requests without requiring a separately started Kestrel server.

### 8.3 HTTP Client Configuration

The initial integration tests use the following configuration:

```csharp
new WebApplicationFactoryClientOptions
{
    BaseAddress = new Uri("https://localhost"),
    AllowAutoRedirect = false
}
```

The HTTPS base address supplies the expected request scheme.

Automatic redirection is disabled to prevent unexpected redirects from being hidden during assertions.

The tests use in-memory HTTP request processing and do not require an actual TLS connection or a trusted local development certificate.

### 8.4 Runtime Verification

The following application lifecycle messages were observed during integration test execution:

```text
Application started.
Hosting environment: Development
Application is shutting down...
```

These results confirm successful automatic application initialization and shutdown during integration testing.

## 9. Test Organization

### 9.1 Directory Structure

```text
Campus-IT-HelpDesk/
├── src/
│   ├── CampusITHelpDesk.Domain/
│   ├── CampusITHelpDesk.Application/
│   ├── CampusITHelpDesk.Infrastructure/
│   └── CampusITHelpDesk.Web/
├── tests/
│   ├── CampusITHelpDesk.UnitTests/
│   │   ├── Architecture/
│   │   │   └── ArchitectureTests.cs
│   │   └── CampusITHelpDesk.UnitTests.csproj
│   └── CampusITHelpDesk.IntegrationTests/
│       ├── Endpoints/
│       │   └── HomePageTests.cs
│       └── CampusITHelpDesk.IntegrationTests.csproj
├── docs/
│   └── testing-infrastructure.md
├── CampusITHelpDesk.slnx
├── coverlet.runsettings
├── Directory.Build.props
├── global.json
└── README.md
```

Generated build outputs and test result directories are omitted.

The template-generated UnitTest1.cs files were removed from both test projects.

Empty placeholder tests are not included in the reported automated test count.

### 9.2 Test Naming Convention

The preferred naming convention is:

```text
MethodOrComponent_Scenario_ExpectedResult
```

Future examples:

```text
CreateTicket_EmptyTitle_ShouldReject
ReopenTicket_Within72Hours_ShouldSucceed
AssignTechnician_InactiveTechnician_ShouldReject
```

Test names shall communicate the tested component, relevant scenario, and expected behavior.

### 9.3 Arrange–Act–Assert Pattern

Tests shall follow the AAA pattern where practical.

| Phase | Responsibility |
|---|---|
| Arrange | Prepare test data, dependencies, and initial conditions |
| Act | Execute the operation under test |
| Assert | Verify actual results against expected behavior |

### 9.4 Test Design Conventions

- Tests shall have meaningful assertions.
- Tests shall remain independent of execution order.
- Test data shall not contain real user credentials or sensitive production information.
- Time-dependent tests shall use controlled time inputs.
- Boundary conditions shall be explicitly evaluated.
- Integration tests shall use isolated test resources.
- Test cases shall be traceable to relevant requirements or technical objectives.
- Passing tests shall not depend on manually starting the web application.
- Test failures shall remain observable and shall not be suppressed to obtain successful results.

## 10. Initial Unit and Architecture Tests

**File:** tests/CampusITHelpDesk.UnitTests/Architecture/ArchitectureTests.cs

### 10.1 UT-INF-01 – Domain Dependency Isolation

**Test Method:**

`DomainAssembly_ShouldNotDependOnOtherApplicationLayers`

**Objective:** Verify that the compiled Domain assembly does not reference the Application, Infrastructure, or Web assemblies.

**Technique:** .NET assembly reflection.

**Expected Result:** No prohibited application assembly references.

**Actual Result:** Passed.

### 10.2 UT-INF-02 – Application Dependency Isolation

**Test Method:**

`ApplicationAssembly_ShouldNotDependOnInfrastructureOrWeb`

**Objective:** Verify that the compiled Application assembly does not reference Infrastructure or Web.

**Technique:** .NET assembly reflection.

**Expected Result:** No prohibited assembly references.

**Actual Result:** Passed.

### 10.3 Architecture Test Limitations

These tests inspect compiled assembly references.

Unused project references may not appear in assembly metadata. Therefore, reflection-based verification does not replace direct project reference inspection.

The Domain and Application projects do not yet contain implemented product-specific business logic.

The two tests establish initial architectural safeguards rather than business rule coverage.

## 11. Initial HTTP Integration Tests

**File:** tests/CampusITHelpDesk.IntegrationTests/Endpoints/HomePageTests.cs

### 11.1 IT-INF-01 – Home Page HTTP Response

**Test Method:**

`HomePage_WhenRequested_ShouldReturnOk`

**Request:** GET /

**Expected Result:** HTTP 200 OK.

**Actual Result:** Passed.

### 11.2 IT-INF-02 – Home Page Content Type

**Test Method:**

`HomePage_WhenRequested_ShouldReturnHtml`

**Request:** GET /

**Expected Result:** Content media type equals text/html.

**Actual Result:** Passed.

### 11.3 IT-INF-03 – Home Page Content Verification

**Test Method:**

`HomePage_WhenRequested_ShouldContainWelcomeContent`

**Request:** GET /

**Expected Result:** Response content contains Welcome.

**Actual Result:** Passed.

### 11.4 IT-INF-04 – Unknown Endpoint Verification

**Test Method:**

`UnknownEndpoint_WhenRequested_ShouldReturnNotFound`

**Request:** GET /__cihd_missing_endpoint__

**Expected Result:** HTTP 404 Not Found.

**Actual Result:** Passed.

### 11.5 Test Case Summary

| Test ID | Category | Expected Result | Actual Result |
|---|---|---|---|
| UT-INF-01 | Architecture | No prohibited Domain dependencies | Passed |
| UT-INF-02 | Architecture | No prohibited Application dependencies | Passed |
| IT-INF-01 | HTTP Integration | 200 OK | Passed |
| IT-INF-02 | HTTP Integration | text/html | Passed |
| IT-INF-03 | HTTP Integration | Welcome content | Passed |
| IT-INF-04 | HTTP Integration | 404 Not Found | Passed |

Total unique automated tests: 6.

## 12. Initial Restore and Build Verification

### 12.1 NuGet Restore

```powershell
dotnet restore CampusITHelpDesk.slnx
```

| Attribute | Actual Result |
|---|---|
| Restore Result | Passed |
| Total Reported Duration | 17.7 seconds |
| Requested and Resolved Versions | Consistent |

### 12.2 Debug Build

```powershell
dotnet build CampusITHelpDesk.slnx --configuration Debug --no-restore
```

| Project | Reported Duration | Result |
|---|---:|---|
| Domain | 1.8 seconds | Passed |
| Application | 0.6 seconds | Passed |
| Infrastructure | 0.5 seconds | Passed |
| Web | 1.9 seconds | Passed |
| UnitTests | 0.8 seconds | Passed |
| IntegrationTests | 1.0 seconds | Passed |
| Overall Build | 5.6 seconds | Passed |

All six solution projects compiled successfully.

No build errors were reported.

## 13. Automated Test Execution

### 13.1 Unit Test Execution

```powershell
dotnet test tests/CampusITHelpDesk.UnitTests/CampusITHelpDesk.UnitTests.csproj --configuration Debug --no-restore
```

| Metric | Actual Value |
|---|---:|
| Total Tests | 2 |
| Passed | 2 |
| Failed | 0 |
| Skipped | 0 |
| Reported Test Duration | 1.4 seconds |
| Total Command Duration | 2.3 seconds |

### 13.2 Integration Test Execution

```powershell
dotnet test tests/CampusITHelpDesk.IntegrationTests/CampusITHelpDesk.IntegrationTests.csproj --configuration Debug --no-restore
```

| Metric | Actual Value |
|---|---:|
| Total Tests | 4 |
| Passed | 4 |
| Failed | 0 |
| Skipped | 0 |
| Reported Test Duration | 1.4 seconds |
| Total Command Duration | 2.8 seconds |

### 13.3 Solution-Wide Test Execution

```powershell
dotnet test CampusITHelpDesk.slnx --configuration Debug --no-restore
```

| Metric | Actual Value |
|---|---:|
| Total Tests | 6 |
| Passed | 6 |
| Failed | 0 |
| Skipped | 0 |
| Test Pass Rate | 100% |
| Reported Test Duration | 1.9 seconds |
| Total Command Duration | 2.7 seconds |

### 13.4 Execution Assessment

All initial automated tests passed independently and through solution-wide execution.

Test discovery and execution were successfully verified using the xUnit VSTest adapter.

Repeated execution of the same test cases does not increase the number of unique tests.

Recorded command durations are local execution observations and do not constitute application performance measurements.

## 14. Code Coverage Configuration

### 14.1 Coverage Collection Technology

Code coverage is collected using coverlet.collector version 6.0.4.

The collector is invoked through VSTest using XPlat Code Coverage.

Cobertura XML is used as the coverage report format.

### 14.2 Coverage Configuration File

**File:** coverlet.runsettings

```xml
<RunSettings>
  <DataCollectionRunSettings>
    <DataCollectors>
      <DataCollector friendlyName="XPlat Code Coverage">
        <Configuration>
          <Format>cobertura</Format>
          <Include>[CampusITHelpDesk.*]*</Include>
          <Exclude>[CampusITHelpDesk.UnitTests]*,[CampusITHelpDesk.IntegrationTests]*</Exclude>
          <IncludeTestAssembly>false</IncludeTestAssembly>
        </Configuration>
      </DataCollector>
    </DataCollectors>
  </DataCollectionRunSettings>
</RunSettings>
```

### 14.3 Coverage Scope

The selected configuration includes Campus IT Help Desk application assemblies and excludes both test assemblies.

Third-party assemblies are excluded through the application assembly inclusion filter.

The current configuration measures the application infrastructure and implemented source code available at the time of execution.

A dedicated core business logic coverage scope will be evaluated after Domain and Application functionality is implemented.

### 14.4 Coverage Metrics

| Metric | Definition |
|---|---|
| Line Coverage | Proportion of measurable source lines executed |
| Branch Coverage | Proportion of measurable decision branches executed |
| Test Pass Rate | Proportion of executed tests that passed |

A test pass rate of 100% does not imply complete code coverage or absence of software defects.

## 15. Coverage Execution

### 15.1 Unit Test Coverage

```powershell
dotnet test tests/CampusITHelpDesk.UnitTests/CampusITHelpDesk.UnitTests.csproj --configuration Debug --no-build --no-restore --settings coverlet.runsettings --collect "XPlat Code Coverage" --results-directory TestResults/UnitTests --logger "trx;LogFileName=unit-tests.trx"
```

| Verification | Actual Result |
|---|---|
| Tests Passed | 2/2 |
| Failed Tests | 0 |
| Total Command Duration | 2.0 seconds |
| TRX Report | Generated |
| Cobertura Report | Generated |

### 15.2 Integration Test Coverage

```powershell
dotnet test tests/CampusITHelpDesk.IntegrationTests/CampusITHelpDesk.IntegrationTests.csproj --configuration Debug --no-build --no-restore --settings coverlet.runsettings --collect "XPlat Code Coverage" --results-directory TestResults/IntegrationTests --logger "trx;LogFileName=integration-tests.trx"
```

| Verification | Actual Result |
|---|---|
| Tests Passed | 4/4 |
| Failed Tests | 0 |
| Total Command Duration | 2.5 seconds |
| TRX Report | Generated |
| Cobertura Report | Generated |

## 16. Initial Coverage Baseline

### 16.1 Actual Coverage Results

| Metric | UnitTests | IntegrationTests |
|---|---:|---:|
| Lines Covered | 0 | 18 |
| Measurable Lines | 0 | 36 |
| Raw Line Rate | 1 | 0.5 |
| Interpreted Line Coverage | N/A | 50% |
| Branches Covered | 0 | 22 |
| Measurable Branches | 0 | 30 |
| Raw Branch Rate | 1 | 0.7333 |
| Interpreted Branch Coverage | N/A | 73.33% |

### 16.2 Unit Test Coverage Interpretation

The unit test coverage report contains zero measurable lines and zero measurable branches.

Although the collector reports a raw rate of 1, this result shall not be interpreted as 100% business logic coverage.

The appropriate baseline interpretation is Not Applicable (N/A).

No measurable product-specific business logic has been implemented in the Domain and Application projects.

### 16.3 Integration Test Coverage Interpretation

The integration test execution covered 18 of 36 measurable application lines and 22 of 30 measurable branches.

The resulting infrastructure coverage baseline is:

- Line Coverage: 50%.
- Branch Coverage: 73.33%.

These measurements describe the initial application infrastructure rather than the complete help desk product.

### 16.4 NFR-05 Coverage Target

The project defines a minimum 80% core business logic line coverage target in CIHD-DOC-006.

The current infrastructure baseline shall not be used to determine compliance with that target.

Formal evaluation remains pending until the relevant business logic and its requirements-based automated tests have been implemented.

### 16.5 Coverage Aggregation Policy

Coverage reports from separate test runs shall not be combined by taking an arithmetic average of their percentages.

Any future combined coverage report shall account for the underlying covered and measurable code elements without counting overlapping execution more than once.

## 17. Generated Test Reports

| Artifact | Observed Size |
|---|---:|
| unit-tests.trx | 5137 bytes |
| Unit Test coverage.cobertura.xml | 505 bytes |
| integration-tests.trx | 8641 bytes |
| Integration Test coverage.cobertura.xml | 13212 bytes |

The recursive directory listing contained two coverage XML files for each test project with matching file sizes and reported coverage metrics.

The additional files are consistent with test-platform attachment copies.

They shall not be counted as additional independent test executions.

The coverage and test result files are generated artifacts.

Relevant reports may be preserved separately as supporting project evidence.

## 18. Version Control Exclusion

The existing .gitignore configuration contains the following rule:

```gitignore
[Tt]est[Rr]esults/
```

Verification command:

```powershell
git check-ignore -v -- TestResults/UnitTests/unit-tests.trx TestResults/IntegrationTests/integration-tests.trx
```

Both representative report paths matched line 38 of the existing .gitignore file.

Result: Passed.

The TestResults directory was not included in the reported Git working tree changes.

No .gitignore modification was required.

Generated build binaries, intermediate files, TRX reports, and generated coverage reports shall remain outside the tracked application source tree.

## 19. Test-Driven Development Policy

### 19.1 Red–Green–Refactor

Product-specific business logic shall be implemented using documented TDD cycles where applicable.

| Phase | Expected Evidence |
|---|---|
| Red | A meaningful test fails because the required behavior is missing or incorrect |
| Green | The minimum necessary implementation makes the test pass |
| Refactor | Internal code quality is improved while relevant tests remain successful |

### 19.2 Planned TDD Focus Areas

| Focus Area | Planned Verification |
|---|---|
| Ticket field validation | Valid, invalid, and boundary inputs |
| Technician assignment | Eligibility and assignment constraints |
| State transitions | Valid and invalid lifecycle transitions |
| Resolution notes | Minimum non-whitespace character requirement |
| Ticket reopening | Exact 72-hour boundary and expired reopening |
| Initial response deadlines | Before, at, and after deadline |
| Concurrency | Conflicting operations and data integrity |

### 19.3 Infrastructure Test Classification

The six current tests verify technical and architectural infrastructure.

They are not claimed as completed product-specific Red–Green–Refactor cycles.

No failed TDD execution has been fabricated or retrospectively assigned to these tests.

Actual TDD evidence shall be recorded during subsequent business rule implementation.

## 20. Continuous Integration Readiness

The established testing infrastructure supports automated CI execution.

The following activities are available for future GitHub Actions workflows:

- SDK installation and selection.
- NuGet restore.
- Solution build.
- Unit and integration test execution.
- Test result collection.
- Code coverage collection.
- Test and coverage artifact publication.

GitHub Actions workflow implementation and successful remote CI execution remain pending CIHD-11.

## 21. Requirements Traceability

| Requirement | Contribution | Verification Status |
|---|---|---|
| NFR-02 | Foundation for authorization and security tests | Planned verification |
| NFR-03 | Foundation for integration and reliability tests | Infrastructure prepared |
| NFR-05 | Automated test execution and coverage collection | Infrastructure verified |
| ODR-02 | TDD execution foundation | Established |
| ODR-03 | Dedicated feature branch | Established |
| ODR-04 | Automated build and test commands | Locally verified |
| ODR-06 | Unique test identifiers and documented results | Established |
| ODR-08 | Pull request and technical review | Pending |
| INC-00 | Automated testing infrastructure | Technical implementation verified |

Formal product acceptance and non-functional requirement compliance remain subject to their documented verification procedures.

## 22. Testing Risks and Mitigation

| Risk ID | Risk | Mitigation |
|---|---|---|
| TST-RISK-01 | Placeholder tests inflate test counts | Remove template-generated empty tests |
| TST-RISK-02 | Tests depend on a manually started application | Use WebApplicationFactory and TestServer |
| TST-RISK-03 | Time-sensitive tests become nondeterministic | Use controlled time providers |
| TST-RISK-04 | Tests depend on execution order | Maintain isolated test data and setup |
| TST-RISK-05 | Coverage percentages are misinterpreted | Record raw counts and measurement scope |
| TST-RISK-06 | Generated reports enter version control | Verify .gitignore rules |
| TST-RISK-07 | Infrastructure tests are mistaken for product TDD | Maintain separate test classifications |
| TST-RISK-08 | Package incompatibilities affect execution | Verify requested and resolved versions |
| TST-RISK-09 | Reflection tests miss unused project references | Retain direct project reference verification |

## 23. Schedule Variance

| Attribute | Value |
|---|---|
| Planned Start Date | 2026-11-18 |
| Planned Completion Date | 2026-11-19 |
| Technical Implementation Date | 2026-11-29 |
| Technical Implementation Variance | 10 calendar days after planned completion |
| Planning Baseline | Preserved |

Actual execution and verification dates are recorded separately from planned dates.

The final Jira closure date remains pending.

## 24. Acceptance Criteria Verification

| ID | Acceptance Criterion | Result |
|---|---|---|
| AC-01 | Main branch synchronized | Passed |
| AC-02 | Dedicated feature branch created | Passed |
| AC-03 | xUnit UnitTests project created | Passed |
| AC-04 | xUnit IntegrationTests project created | Passed |
| AC-05 | Both test projects target net10.0 | Passed |
| AC-06 | Both test projects registered in solution | Passed |
| AC-07 | Test project references comply with architecture | Passed |
| AC-08 | Testing packages configured successfully | Passed |
| AC-09 | WebApplicationFactory supported | Passed |
| AC-10 | Integration tests execute without manual application startup | Passed |
| AC-11 | Initial unit infrastructure tests implemented | Passed |
| AC-12 | Initial HTTP integration tests implemented | Passed |
| AC-13 | All initial automated tests pass | Passed |
| AC-14 | Solution-wide test execution succeeds | Passed |
| AC-15 | Coverage configuration produces reports | Passed |
| AC-16 | Generated test artifacts excluded | Passed |
| AC-17 | Test organization and naming conventions documented | Passed |
| AC-18 | Testing architecture and evidence documented | Passed |
| AC-19 | Changes committed, pushed, reviewed, and merged | Pending |
| AC-20 | Post-merge build and test verification | Pending |

Eighteen acceptance criteria have been verified.

Version control integration, pull request review, and post-merge verification remain pending.

## 25. Evidence Register

| Evidence ID | Description | Status |
|---|---|---|
| TST-EV-01 | Initial repository synchronization | Observed |
| TST-EV-02 | SDK and xUnit template verification | Observed |
| TST-EV-03 | Feature branch creation | Observed |
| TST-EV-04 | Unit test project creation | Observed |
| TST-EV-05 | Integration test project creation | Observed |
| TST-EV-06 | Six-project solution registration | Observed |
| TST-EV-07 | Test project reference verification | Observed |
| TST-EV-08 | Requested and resolved package versions | Observed |
| TST-EV-09 | Program.cs entry point modification | Observed |
| TST-EV-10 | Successful solution restore | Observed |
| TST-EV-11 | Successful six-project Debug build | Observed |
| TST-EV-12 | Template test cleanup | Observed |
| TST-EV-13 | Unit test execution – 2/2 passed | Observed |
| TST-EV-14 | Integration test execution – 4/4 passed | Observed |
| TST-EV-15 | Automatic application lifecycle | Observed |
| TST-EV-16 | Solution-wide execution – 6/6 passed | Observed |
| TST-EV-17 | Unit test coverage execution | Observed |
| TST-EV-18 | Integration test coverage execution | Observed |
| TST-EV-19 | TRX report generation | Observed |
| TST-EV-20 | Cobertura report generation | Observed |
| TST-EV-21 | Initial coverage metrics | Observed |
| TST-EV-22 | Generated artifact exclusion | Observed |
| TST-EV-23 | Documentation self-review | Completed |
| TST-EV-24 | Feature branch commit and push | Pending |
| TST-EV-25 | Pull request review and merge | Pending |
| TST-EV-26 | Post-merge build and test verification | Pending |

## 26. Documentation Review and Approval

| Review Item | Status |
|---|---|
| Testing architecture documented | Prepared |
| Package configuration documented | Prepared |
| Test project references documented | Prepared |
| WebApplicationFactory configuration documented | Prepared |
| Test naming conventions documented | Prepared |
| Initial test cases documented | Prepared |
| Actual execution results recorded | Prepared |
| Code coverage configuration documented | Prepared |
| Coverage baseline correctly interpreted | Prepared |
| Requirements traceability documented | Prepared |
| Documentation self-review | Completed – Passed |

### 26.1 Approval Record

| Attribute | Value |
|---|---|
| Review Type | Technical and Documentation Self-Review |
| Reviewer | Kadir Altıntaş |
| Review Date | 2026-11-29 |
| Review Status | Completed |
| Review Result | Passed |
| Approved Version | 1.0 |
| Local Build Verification | Passed |
| Initial Unit and Architecture Tests | Passed (2/2) |
| Initial Integration Tests | Passed (4/4) |
| Solution-Wide Test Execution | Passed (6/6) |
| Coverage Collection | Verified |
| Core Business Logic Coverage Compliance | Not yet evaluated |
| Feature Branch Synchronization | Pending |
| Pull Request Review | Pending |
| Post-Merge Verification | Pending |

## 27. Conclusion

The initial automated testing infrastructure has been successfully established.

Two xUnit test projects were created and integrated into the existing four-project application solution.

All six solution projects compiled successfully.

WebApplicationFactory and TestServer support automated HTTP integration testing without a separately started web application.

Two architecture tests and four HTTP integration tests were implemented and executed successfully.

All six initial automated tests passed.

Coverlet successfully generated Cobertura coverage reports, and VSTest generated TRX test execution reports.

The initial integration coverage baseline was measured as 50% line coverage and 73.33% branch coverage.

Unit test coverage remains not applicable because no measurable business logic lines or branches are present in the current report.

The testing infrastructure provides a verified foundation for subsequent requirements-driven development, TDD, regression testing, and continuous integration.

## 28. Revision History and Assistance Record

### 28.1 Revision History

| Version | Date | Description |
|---|---|---|
| 1.0 | 2026-11-29 | Initial testing architecture, package configuration, automated test execution, and coverage baseline |

### 28.2 Assistance Record

AI assistance was used to propose test project organization, explain package responsibilities, prepare initial test definitions, configure coverage collection, interpret execution results, and organize technical documentation.

The project author executed the documented commands in the local development environment.

Recorded package versions, build results, test counts, execution durations, file sizes, and coverage metrics were derived from actual terminal outputs.

The coverage interpretation distinguishes reported raw rates from meaningful coverage measurements.

Proposed testing conventions remain subject to subsequent review and refinement.

## 29. References

- Software Engineering Semester Project Guidelines.
- CIHD-DOC-004 – Business Rules Specification.
- CIHD-DOC-005 – Initial User and System Requirements Specification.
- CIHD-DOC-006 – Non-Functional Requirements Specification.
- CIHD-DOC-007 – Requirements Prioritization and Initial Product Backlog.
- CIHD-DOC-009 – .NET Solution Architecture and Project Structure.
- INC-00 – Project Foundation.
- xUnit Documentation: https://xunit.net/
- Microsoft .NET Documentation: https://learn.microsoft.com/dotnet/
- ASP.NET Core Integration Testing: https://learn.microsoft.com/aspnet/core/test/integration-tests
- Coverlet Documentation: https://github.com/coverlet-coverage/coverlet
- Campus IT Help Desk Repository: https://github.com/kdraltntas/Campus-IT-HelpDesk

## Final Core Business Logic Coverage — CIHD-41 / NVT-05

This verification extends the historical infrastructure baseline above; it does not revise the approved NFR-05 threshold. Measurement source: main revision `931556394af885bbf49992956a02eaee95080c15`, [CI run #53](https://github.com/kdraltntas/Campus-IT-HelpDesk/actions/runs/49135660533), [artifact 16684793285](https://github.com/kdraltntas/Campus-IT-HelpDesk/actions/runs/49135660533/artifacts/16684793285). The original ZIP was retrieved and inspected, its SHA-256 matches the GitHub artifact digest (`f7538608156106c490e2a1c740d76570e46134c044780cc2910810080f292493`), and the two TRX counters confirm 288/288 unit and 495/495 integration tests. Four physical XML reports represent two distinct byte-identical-per-suite reports. Retain the original archive outside tracked source before expiration. No new product test execution is claimed for this archive analysis.

### Scope and method

Primary scope: all measurable source lines in `CampusITHelpDesk.Domain` (Identity and Tickets namespaces). This includes all creation validation, supported values, technician eligibility, lifecycle and resolution guards, manual and automatic closure, reopening, CR-01 SLA and response outcome behavior, and domain history invariants. Supplemental wider scope includes **all** measurable `CampusITHelpDesk.Application` lines (Authorization, Identity and Tickets), including the service and dashboard behavior. No class or method in either assembly is selectively removed based on coverage. Non-executable declarations and lines without compiler sequence points contribute no measurable denominator. Infrastructure/persistence/migrations and Web/presentation/startup are outside this core metric, not exempt from integration/security/reliability verification; generated and test code are not counted as core business logic. The existing broad `coverlet.runsettings` collection is unchanged.

Deduplicate report bytes by SHA-256 within each suite; use unique `(assembly, filename, source line)` keys from class-level Cobertura lines, count a line once if either suite has hits > 0. The Domain/Application line sets agree exactly between the two reports; per-report unique-line totals reconcile with XML totals. Combined coverage is the union, not the arithmetic mean of suite percentages or the sum of duplicated lines. Branch coverage is not aggregated here; line coverage is the normative threshold.

| Scope | Covered | Measurable | Line coverage |
|---|---:|---:|---:|
| Domain — unit only | 389 | 395 | 98.48% |
| Domain — integration only | 344 | 395 | 87.09% |
| Domain — combined | 390 | 395 | **98.73%** |
| Application — combined | 649 | 664 | 97.74% |
| Domain + Application — combined | 1039 | 1059 | **98.11%** |

Primary scope exceeds 80% by 18.73 percentage points; the wider scope also exceeds the threshold. The measured executable source-file inventory is below. Names are relative to `src/`; remaining source declarations must be checked for absence of measurable behavior, not silently excluded. All numbers refer to the exact CI revision above.

| File | Covered / measurable |
|---|---:|
| `CampusITHelpDesk.Application/Authorization/TicketAuthorization.cs` | 55/55 |
| `CampusITHelpDesk.Application/Identity/LocalSession.cs` | 6/6 |
| `CampusITHelpDesk.Application/Tickets/ITicketAssignmentStore.cs` | 4/4 |
| `CampusITHelpDesk.Application/Tickets/ITicketAutoClosureStore.cs` | 1/1 |
| `CampusITHelpDesk.Application/Tickets/ITicketReadStore.cs` | 30/30 |
| `CampusITHelpDesk.Application/Tickets/OperationalDashboardService.cs` | 21/21 |
| `CampusITHelpDesk.Application/Tickets/OperationalTicketMonitoring.cs` | 41/41 |
| `CampusITHelpDesk.Application/Tickets/OperationalTicketStatistics.cs` | 21/21 |
| `CampusITHelpDesk.Application/Tickets/TicketAssignmentService.cs` | 64/65 |
| `CampusITHelpDesk.Application/Tickets/TicketAutoClosureService.cs` | 17/20 |
| `CampusITHelpDesk.Application/Tickets/TicketClassificationService.cs` | 85/88 |
| `CampusITHelpDesk.Application/Tickets/TicketCreationService.cs` | 22/24 |
| `CampusITHelpDesk.Application/Tickets/TicketLifecycleService.cs` | 146/148 |
| `CampusITHelpDesk.Application/Tickets/TicketReassignmentService.cs` | 91/92 |
| `CampusITHelpDesk.Application/Tickets/TicketTrackingService.cs` | 45/48 |
| `CampusITHelpDesk.Domain/Identity/OperationalRoles.cs` | 1/1 |
| `CampusITHelpDesk.Domain/Identity/UserAccount.cs` | 9/9 |
| `CampusITHelpDesk.Domain/Tickets/Ticket.cs` | 255/259 |
| `CampusITHelpDesk.Domain/Tickets/TicketCreationInput.cs` | 6/6 |
| `CampusITHelpDesk.Domain/Tickets/TicketHistoryEntry.cs` | 76/77 |
| `CampusITHelpDesk.Domain/Tickets/TicketInputValidator.cs` | 36/36 |
| `CampusITHelpDesk.Domain/Tickets/TicketResponseEvaluator.cs` | 7/7 |

### Behavioral and architecture assessment

The five uncovered Domain lines are in `Ticket.cs` (94, 126–128: unsupported SLA priority and empty classification actor defensive guards) and `TicketHistoryEntry.cs` (136: invalid audit actor invariant exception). They remain in the denominator. Do not interpret coverage as proof that every guard is tested; existing application authorization, database constraint and invalid-input tests are complementary evidence. The broader Application scope has 15 uncovered lines, including outcome/failure/defensive paths; see the generated per-file report. No coverage-only assertions or exclusions are added. Evaluate any material behavioral gaps through normal defect handling, rather than chasing 100%.

Domain has no project references; Application references Domain only. Existing `ArchitectureTests` assert compiled dependency direction and passed in the unit suite. Deadline/reopening/automatic closure accept explicit UTC instants, with injected TimeProvider in the application and fixed/controlled-clock tests. DOC-004 Section 18.2 maps all BR-01–22 to verification candidates; CR-01/02 overlays preserve identifiers and supersede incompatible baseline expectations. Mapping existence is not proof that every individual planned TV was executed. Representative TDD revisions remain in Git: CIHD-25 (2d8898a/89b5ec3/bee77ee), CIHD-28 (2cd48f4/d137c3e/0aa516a), CIHD-30 (05d1652/5e45a4f), CIHD-31 (4c77736/7751569), CIHD-33 (04de0da/9580eac), CIHD-34 (historical 8b76356/422d09b consolidated in afcb833), CIHD-48 and CIHD-49 (a186f21/a4afadf). Preserve original reports and documented refactor decisions; no new product-specific TDD cycle is claimed for verification tooling.

### Reproduction

From the repository root, after downloading a successful exact-revision CI artifact ZIP:

```powershell
$result = & .\scripts\Measure-CoreCoverage.ps1 -ArchivePath 'path-to-test-and-coverage-results.zip'
$result | ConvertTo-Json -Depth 8
```

Use the existing Release restore/build and separate unit/integration coverage commands in `.github/workflows/ci.yml` to generate a fresh comparable report when source changes. For a local archive use the same top-level `UnitTests/` and `IntegrationTests/` directories, each containing its TRX and coverage reports. Never combine unrelated revisions, configurations or instrumentations. The helper validates report uniqueness, same core line sets, positive denominators, TRX pass counts and actual line identities. It does not itself establish artifact provenance or independently prove a source file without sequence points is declaration-only. The exact archive hash and revision are recorded above. No coverage threshold enforcement in CI is asserted; required CI collects and verifies report presence as before.

AC-NFR-05-01 and -02 supported by the measured archive; -03 documented here; -04 and -05 supported by architecture/clock inspection and passing tests; -06 by the 22-rule mapping; -07 by the reproducible command and existing collection configuration. Final local helper reproduction, source inventory review, PR review and required CI are recorded separately in CIHD-41 and its PR. Operational release readiness, independent verification, and other NFRs remain separate.
