# Campus IT Help Desk
## Git and GitHub Repository Setup

| Document Information | Value |
|---|---|
| Document ID | CIHD-DOC-008 |
| Related Work Item | CIHD-8 |
| Version | 1.0 |
| Planned Start Date | 2026-11-16 |
| Planned Completion Date | 2026-11-16 |
| Actual Repository Setup Date | 2026-11-29 |
| Methodology | Kanban |
| Status | Approved |

## 1. Purpose

This document records the initialization, configuration, and verification of the Git and GitHub repositories for the Campus IT Help Desk project.

The repository provides the technical foundation for:

- Version-controlled development.
- Requirements documentation management.
- Incremental software implementation.
- Requirements-to-commit traceability.
- Test-Driven Development.
- Code review and pull requests.
- Continuous integration.
- Reproducible software releases.

The recorded verification results are based on actual command-line executions performed during repository setup.

## 2. Development Environment

| Component | Configuration |
|---|---|
| Operating System | Windows 11 |
| Development Environment | Visual Studio Code |
| Command-Line Environment | PowerShell |
| Version Control System | Git |
| Git Version | 2.55.0.windows.3 |
| Repository Hosting | GitHub |
| Authentication Helper | Git Credential Manager |
| Remote Connection Protocol | HTTPS |

The existing Git installation was successfully verified before repository initialization.

## 3. Project Directory Migration

The existing project directory was relocated to establish a consistent workspace structure for Visual Studio Code projects.

### 3.1 Previous Project Location

```text
%USERPROFILE%\Projects\Campus-IT-HelpDesk
```

### 3.2 Current Project Location

```text
%USERPROFILE%\Desktop\Projeler\VsCode\Campus-IT-HelpDesk
```

### 3.3 Migration Procedure

The following PowerShell commands were used to establish the destination directory and relocate the project.

```powershell
$source = "$HOME\Projects\Campus-IT-HelpDesk"
$destination = "$HOME\Desktop\Projeler\VsCode"

New-Item -ItemType Directory -Path $destination -Force

if ((Test-Path $source) -and (-not (Test-Path "$destination\Campus-IT-HelpDesk"))) {
    Move-Item -LiteralPath $source -Destination $destination -ErrorAction Stop
    Write-Host "Project moved successfully."
} else {
    Write-Host "Check source and destination paths."
}
```

### 3.4 Migration Verification

| Verification Item | Actual Result |
|---|---|
| Project migration | Successful |
| Destination directory | Verified |
| Existing documentation files | 7/7 present |
| Previous project directory | No longer exists |
| Visual Studio Code workspace location | Updated |

All seven existing documentation files remained present after relocation.

## 4. Git Configuration

### 4.1 User Configuration

The global Git author configuration was established before creating the initial commit.

| Configuration | Value |
|---|---|
| user.name | Kadir Altıntaş |
| user.email | Configured GitHub account email |
| init.defaultBranch | main |
| System core.autocrlf | true |
| Global core.autocrlf | Not explicitly configured |
| System credential.helper | manager |

The configured email address is omitted from this document to avoid unnecessary duplication of personal contact information.

### 4.2 Configuration Verification Commands

```powershell
git --version
git config --global --list
git config --show-origin --get-all core.autocrlf
git config --show-origin --get-all credential.helper
```

The Git installation, author identity, default branch configuration, and credential helper were successfully verified.

Repository-specific line-ending rules are managed through the .gitattributes file rather than modifying global line-ending behavior.

## 5. Local Repository Initialization

The local Git repository was initialized using:

```powershell
git init -b main
```

The initialization completed successfully on 2026-11-29.

### 5.1 Initialization Verification

```powershell
git status
git branch --show-current
git rev-parse --show-toplevel
Get-ChildItem -Force
```

### 5.2 Verification Results

| Verification Item | Actual Result |
|---|---|
| Repository initialization | Successful |
| Default branch | main |
| Repository metadata directory | .git created |
| Repository root | Correct project directory |
| Initial commit history | Empty before the initial commit |
| Existing documentation | Initially untracked |

The local repository was initialized without modifying the existing project documentation.

## 6. Repository Configuration Files

### 6.1 README.md

The README.md file establishes the initial repository overview.

Its documented content includes:

- Project purpose and scope.
- Planned MVP capabilities.
- Operational user roles.
- Ticket lifecycle.
- Initial business rules.
- Planned technology stack.
- Kanban workflow and WIP limits.
- Requirements engineering artifacts.
- Non-functional acceptance targets.
- Incremental development roadmap.
- Documentation references.
- Current implementation status.

The README explicitly distinguishes planned product capabilities and quality targets from completed implementation and verification results.

### 6.2 .gitignore

The repository-specific .gitignore configuration excludes unnecessary generated files and local development artifacts.

| Exclusion Category | Representative Patterns |
|---|---|
| Build outputs | bin/, obj/ |
| IDE-generated files | .vs/, .idea/ |
| Test results | TestResults/, coverage/ |
| SQLite databases | *.db, *.sqlite, *.sqlite3 |
| Local environment files | .env |
| Local application configuration | appsettings.Local.json |
| Private keys and certificates | *.key, *.pfx, *.pem |
| Log files | *.log |
| Temporary files | *.tmp, *.bak |
| Operating system files | Thumbs.db, .DS_Store |

Required source files, project configurations, database migrations, automated test sources, Docker configurations, and CI workflow definitions remain eligible for version control.

### 6.3 .gitattributes

The repository uses explicit text normalization rules to reduce platform-dependent line-ending differences.

| File Category | Line-Ending Policy |
|---|---|
| C# source files | LF |
| .NET project files | LF |
| Markdown documentation | LF |
| JSON and YAML configuration | LF |
| PlantUML models | LF |
| Web source files | LF |
| Docker configuration | LF |
| PowerShell scripts | LF |
| Shell scripts | LF |
| Windows batch scripts | CRLF |
| Binary files | Binary treatment |

This configuration supports development on Windows and subsequent verification within Linux-based CI and container environments.

## 7. Configuration Verification

### 7.1 File Availability

The following file sizes were observed after saving the repository configuration files.

| File | Observed Size |
|---|---:|
| .gitattributes | 1109 bytes |
| .gitignore | 1311 bytes |
| README.md | 8480 bytes |

All three files were present and contained saved content.

### 7.2 Git Attributes Verification

```powershell
git check-attr text eol -- README.md docs/business-rules.md
```

Actual output:

```text
README.md: text: set
README.md: eol: lf
docs/business-rules.md: text: set
docs/business-rules.md: eol: lf
```

Result: Passed.

### 7.3 Git Ignore Verification

```powershell
git check-ignore -v -- bin/Debug/test.dll obj/test.tmp .env data/test.db
```

Actual output:

```text
.gitignore:5:[Bb]in/    bin/Debug/test.dll
.gitignore:6:[Oo]bj/    obj/test.tmp
.gitignore:62:.env      .env
.gitignore:48:*.db      data/test.db
```

All four representative paths matched their intended exclusion rules.

Result: Passed.

## 8. Setup Issue and Resolution

### 8.1 Issue Identification

| Attribute | Value |
|---|---|
| Issue Reference | SETUP-ISS-01 |
| Related Work Item | CIHD-8 |
| Category | Repository configuration |
| Detection Date | 2026-11-29 |
| Status | Resolved |

The initial Git attributes verification returned unspecified values for both text normalization and line-ending rules.

```text
README.md: text: unspecified
README.md: eol: unspecified
docs/business-rules.md: text: unspecified
docs/business-rules.md: eol: unspecified
```

### 8.2 Root Cause

The .gitattributes file existed but contained zero bytes.

The intended configuration had been entered in Visual Studio Code without saving the file to disk.

Git reads repository configuration from the filesystem rather than unsaved editor content.

### 8.3 Corrective Action

The repository configuration files were saved using the Visual Studio Code save functionality.

File sizes and Git attributes were then verified again.

### 8.4 Resolution Verification

After saving the files:

- The .gitattributes file contained 1109 bytes.
- The expected text normalization rule was active.
- The expected LF line-ending rule was active.
- The remaining configuration files contained saved content.

The repeated verification passed.

### 8.5 Preventive Improvement

Repository configuration files should be saved before command-line verification.

File availability and content should be verified before investigating more complex configuration or encoding issues.

This issue represents an actual development environment configuration problem rather than an application software defect.

## 9. Initial Staging

The repository configuration files and existing documentation were added to the Git staging area.

```powershell
git add .gitattributes .gitignore README.md docs/
```

Git reported expected warnings indicating that CRLF line endings would be replaced by LF according to the repository attributes.

These warnings did not prevent successful staging.

### 9.1 Staged File Register

| File | Added Lines |
|---|---:|
| .gitattributes | 63 |
| .gitignore | 100 |
| README.md | 244 |
| docs/business-rules.md | 1727 |
| docs/kanban-policies.md | 368 |
| docs/non-functional-requirements.md | 1433 |
| docs/requirements-elicitation.md | 1559 |
| docs/requirements-prioritization-and-backlog.md | 1981 |
| docs/stakeholder-analysis.md | 382 |
| docs/user-system-requirements.md | 2254 |
| Total | 10111 |

### 9.2 Staging Summary

| Metric | Actual Value |
|---|---:|
| Staged Files | 10 |
| Configuration and Overview Files | 3 |
| Existing Documentation Files | 7 |
| Insertions | 10111 |
| Deletions | 0 |

## 10. Pre-Commit Verification

### 10.1 Staged Change Verification

```powershell
git diff --cached --stat
```

All ten intended files were present in the staging area.

Result: Passed.

### 10.2 Line-Ending Verification

```powershell
git ls-files --eol
```

All ten staged files reported:

```text
i/lf    w/crlf    attr/text eol=lf
```

The staged contents used LF line endings while the existing working copies retained CRLF line endings.

Result: Passed.

### 10.3 Whitespace Verification

```powershell
git diff --cached --check
```

No whitespace errors were reported.

Result: Passed.

### 10.4 Preliminary Sensitive Information Scan

```powershell
git grep --cached -n -i -E "(password|api[_-]?key|secret|access[_-]?token|connectionstring)[[:space:]]*[:=]"
```

No matching lines were reported.

Result: Passed for the specified search expression.

This preliminary scan does not constitute comprehensive secret detection or privacy verification.

Manual review of stakeholder information, institutional details, and other potentially sensitive content remains necessary before wider repository distribution.

## 11. Initial Commit

### 11.1 Commit Creation

The initial repository commit was created using:

```powershell
git commit -m "CIHD-8: Initialize repository and add project documentation"
```

### 11.2 Commit Record

| Attribute | Actual Value |
|---|---|
| Commit Hash | c33500714fe9822c97a6e8a6d4b09316186942c1 |
| Short Commit Hash | c335007 |
| Commit Type | Root Commit |
| Branch | main |
| Author | Kadir Altıntaş |
| Committer | Kadir Altıntaş |
| Author Date | 2026-11-29 15:30:15 +0300 |
| Commit Date | 2026-11-29 15:30:15 +0300 |
| Related Work Item | CIHD-8 |
| Files Changed | 10 |
| Insertions | 10111 |
| Deletions | 0 |

Commit message:

```text
CIHD-8: Initialize repository and add project documentation
```

### 11.3 Commit Verification

```powershell
git status
git log --oneline
git log -1 --format=fuller
git rev-parse HEAD
git show --stat --oneline HEAD
```

The initial commit was successfully recorded.

The working tree was clean following commit creation.

## 12. GitHub Repository Configuration

A private GitHub repository was created to host the project source code and documentation.

| Configuration | Value |
|---|---|
| Repository Owner | kdraltntas |
| Repository Name | Campus-IT-HelpDesk |
| Repository URL | https://github.com/kdraltntas/Campus-IT-HelpDesk |
| Repository Visibility | Private |
| Initial Remote State | Empty |
| Default Development Branch | main |
| Remote Name | origin |
| Connection Protocol | HTTPS |

The GitHub repository was created without an automatically generated README, .gitignore, or license file.

This avoided introducing an unrelated initial commit into the remote repository.

The private visibility setting limits access to authorized repository users.

## 13. Remote Repository Connection

### 13.1 Remote Configuration

```powershell
git remote add origin https://github.com/kdraltntas/Campus-IT-HelpDesk.git
```

### 13.2 Remote Verification

```powershell
git remote -v
```

Actual output:

```text
origin  https://github.com/kdraltntas/Campus-IT-HelpDesk.git (fetch)
origin  https://github.com/kdraltntas/Campus-IT-HelpDesk.git (push)
```

Both fetch and push operations were configured to use the intended GitHub repository.

Result: Passed.

## 14. Initial Push

The initial commit was transferred to GitHub using:

```powershell
git push -u origin main
```

Actual output:

```text
Enumerating objects: 13, done.
Counting objects: 100% (13/13), done.
Delta compression using up to 20 threads
Compressing objects: 100% (13/13), done.
Writing objects: 100% (13/13), 108.20 KiB | 7.21 MiB/s, done.
Total 13 (delta 0), reused 0 (delta 0), pack-reused 0 (from 0)
To https://github.com/kdraltntas/Campus-IT-HelpDesk.git
 * [new branch]      main -> main
branch 'main' set up to track 'origin/main'.
```

### 14.1 Push Summary

| Attribute | Actual Result |
|---|---|
| Push Operation | Successful |
| Remote Branch | main |
| Objects Transferred | 13 |
| Transfer Size | 108.20 KiB |
| Upstream Tracking | Configured |
| Authentication | Successful |

The remote main branch was successfully created.

## 15. Local and Remote Consistency Verification

### 15.1 Working Tree Status

```powershell
git status
```

Actual output:

```text
On branch main
Your branch is up to date with 'origin/main'.

nothing to commit, working tree clean
```

### 15.2 Branch Tracking

```powershell
git branch -vv
```

Actual output:

```text
* main c335007 [origin/main] CIHD-8: Initialize repository and add project documentation
```

### 15.3 Remote Commit Verification

```powershell
git ls-remote --heads origin
```

Actual output:

```text
c33500714fe9822c97a6e8a6d4b09316186942c1    refs/heads/main
```

### 15.4 Local Commit Verification

```powershell
git rev-parse HEAD
```

Actual output:

```text
c33500714fe9822c97a6e8a6d4b09316186942c1
```

### 15.5 Synchronization Result

| Verification Item | Result |
|---|---|
| Local branch | main |
| Remote tracking branch | origin/main |
| Local HEAD | c335007 |
| Remote HEAD | c335007 |
| Commit consistency | Identical |
| Working tree | Clean |
| Initial synchronization | Passed |

These results represent the verified initial synchronization checkpoint before the creation of this repository setup document.

## 16. Git Commit Convention

The project adopts the following initial commit message convention:

```text
<ISSUE-KEY>: <Concise description>
```

Example:

```text
CIHD-8: Initialize repository and add project documentation
```

The Jira work item identifier establishes traceability between project management activities and repository changes.

The detailed branching, pull request, and code review policies will be defined during the corresponding project foundation task.

The direct initial push to main represents repository bootstrapping before those policies are established.

## 17. Requirements Traceability

| Requirement Reference | Contribution |
|---|---|
| ODR-03 | Git-based version control established |
| ODR-04 | Remote repository foundation prepared for CI |
| ODR-06 | Requirements documentation placed under version control |
| ODR-07 | Repository history prepared for future requirements change tracking |
| ODR-08 | Remote repository prepared for future code review activities |
| INC-00 | Project foundation partially established |

This work item establishes version control infrastructure.

It does not complete continuous integration, code review, application implementation, or software testing requirements.

## 18. Schedule Variance

| Attribute | Value |
|---|---|
| Original Planned Setup Date | 2026-11-16 |
| Actual Setup Date | 2026-11-29 |
| Setup Date Variance | 13 calendar days later than planned |
| Original Planning Baseline | Preserved |

Repository setup was executed later than originally planned.

Actual Git timestamps and project evidence remain unchanged.

The schedule variance shall be considered during subsequent progress reporting and remaining project schedule evaluation.

The 13-day variance refers to the verified repository setup milestone, not the final closure date of CIHD-8.

## 19. CIHD-8 Acceptance Criteria Verification

| ID | Acceptance Criterion | Result |
|---|---|---|
| AC-01 | Git installation and user configuration verified | Passed |
| AC-02 | Local Git repository initialized | Passed |
| AC-03 | Default branch named main | Passed |
| AC-04 | Project-specific README available | Passed |
| AC-05 | Appropriate .gitignore configured | Passed |
| AC-06 | Repository-level text file settings configured | Passed |
| AC-07 | Seven existing documentation files tracked | Passed |
| AC-08 | Sensitive information and unnecessary artifacts excluded | Passed |
| AC-09 | Initial Git commit created | Passed |
| AC-10 | Private GitHub repository created | Passed |
| AC-11 | Origin remote configured | Passed |
| AC-12 | Initial commit pushed to GitHub | Passed |
| AC-13 | Local and remote repository states consistent | Passed |
| AC-14 | Working tree clean after initial push | Passed |
| AC-15 | Repository initialization evidence documented | Passed |

All fifteen acceptance criteria have been reviewed and satisfied.

Repository initialization, configuration, initial commit creation, and remote synchronization have been successfully verified.

## 20. Evidence Register

| Evidence ID | Description | Status |
|---|---|---|
| REP-EV-01 | Project directory migration output | Observed |
| REP-EV-02 | Git installation and configuration output | Observed |
| REP-EV-03 | Local repository initialization output | Observed |
| REP-EV-04 | Configuration file availability verification | Observed |
| REP-EV-05 | Git attributes verification | Observed |
| REP-EV-06 | Git ignore verification | Observed |
| REP-EV-07 | Staged file statistics | Observed |
| REP-EV-08 | Line-ending verification | Observed |
| REP-EV-09 | Whitespace verification | Observed |
| REP-EV-10 | Preliminary sensitive information scan | Observed |
| REP-EV-11 | Initial commit record | Observed |
| REP-EV-12 | Private GitHub repository creation | Observed |
| REP-EV-13 | Remote configuration output | Observed |
| REP-EV-14 | Initial push output | Observed |
| REP-EV-15 | Local and remote commit consistency | Observed |
| REP-EV-16 | Populated GitHub repository screenshot | Captured |
| REP-EV-17 | Final documentation commit and synchronization | Pending execution |

The initial commit provides persistent version control evidence.

Additional screenshots and terminal output records may be retained as supporting project evidence.

## 21. Remaining Project Foundation Activities

The following activities remain planned:

- .NET solution and application project initialization.
- Core application and infrastructure project structure.
- Unit and integration test project configuration.
- GitHub Actions CI workflow configuration.
- Automated build and test verification.
- Git branching and pull request workflow definition.
- Code review policy preparation.
- Formal SRS preparation and independent review.
- UML modeling.
- Incremental product implementation.

No application build, test coverage, CI execution, or deployment result is claimed by this document.

## 22. Document Review and Approval

### 22.1 Review Criteria

The document shall be reviewed for:

- Accuracy of recorded Git configuration.
- Consistency with actual terminal outputs.
- Correct initial commit hash and timestamps.
- Correct repository visibility and remote configuration.
- Accurate representation of synchronization results.
- Appropriate handling of personal and sensitive information.
- Traceability to CIHD-8 acceptance criteria.
- Separation of completed and planned activities.

### 22.2 Document Approval Record

| Attribute | Value |
|---|---|
| Review Type | Technical and Documentation Self-Review |
| Reviewer | Kadir Altıntaş |
| Review Date | 2026-11-29 |
| Review Status | Completed |
| Review Result | Passed (15/15) |
| Approved Document Version | 1.0 |
| Repository Initialization | Verified |
| Initial Remote Synchronization | Verified |
| Automated Application Testing | Not applicable |
| CI Verification | Pending future work item |

## 23. Conclusion

The Campus IT Help Desk local Git repository and private GitHub repository have been successfully established.

Seven existing requirements engineering documents and three repository configuration and overview files were included in the initial commit.

The repository has been configured with explicit text normalization rules and project-specific file exclusion policies.

The initial commit was successfully transferred to GitHub, and local-to-remote consistency was verified using actual commit hash values.

At the initial synchronization checkpoint, the working tree was clean and the local main branch was tracking origin/main.

The repository provides the foundation for subsequent application development, automated testing, continuous integration, and controlled software engineering activities.

## 24. Revision History and Assistance Record

### 24.1 Revision History

| Version | Date | Description |
|---|---|---|
| 1.0 | 2026-11-29 | Initial repository setup, configuration, commit, synchronization, and verification documentation |

### 24.2 Assistance Record

AI assistance was used to propose repository configuration files, explain Git commands, diagnose an unsaved configuration file, interpret terminal results, and organize repository setup documentation.

The recorded Git operations were executed by the project author in the local development environment.

Commit identifiers, timestamps, file statistics, and synchronization results were derived from actual command outputs.

## 25. References

- Software Engineering Semester Project Guidelines – Version Control and Development Process.
- Campus IT Help Desk – Project Proposal.
- CIHD-DOC-001 – Kanban Workflow Policies and Metrics.
- CIHD-DOC-005 – Initial User and System Requirements Specification.
- CIHD-DOC-007 – Requirements Prioritization and Initial Product Backlog.
- ODR-03 – Git Version Control.
- INC-00 – Project Foundation.
- Git documentation: https://git-scm.com/docs
- GitHub documentation: https://docs.github.com/
- Campus IT Help Desk GitHub Repository: https://github.com/kdraltntas/Campus-IT-HelpDesk
- Initial Git Commit: c33500714fe9822c97a6e8a6d4b09316186942c1