# Campus IT Help Desk
## Branching and Pull Request Policies

| Document Information | Value |
|---|---|
| Document ID | CIHD-DOC-012 |
| Related Work Item | CIHD-12 |
| Version | 1.0 |
| Planned Start Date | 2026-11-22 |
| Planned Completion Date | 2026-11-22 |
| Methodology | Kanban |
| Repository Platform | GitHub |
| Status | Approved |

## 1. Purpose

This document establishes the Git branching, commit, pull request, review, continuous integration, and repository governance policies for the Campus IT Help Desk project.

The primary objective is to maintain a stable main branch while ensuring that repository changes are traceable, reviewed, verified, and integrated through a controlled development workflow.

The policies support requirements traceability, Test-Driven Development, reproducible verification, and evidence-based project management.

## 2. Scope

This document covers:

- Git branching strategy.
- Branch naming conventions.
- Commit message conventions.
- Pull request preparation and documentation.
- Technical and independent review policies.
- Continuous Integration quality gates.
- Main branch protection.
- Repository rulesets.
- Workflow permissions.
- Merge strategy.
- TDD revision preservation.
- Post-merge verification.
- Branch cleanup.
- Exception and recovery procedures.
- Repository governance evidence.

Application business logic, deployment automation, and formal product acceptance testing remain outside the implementation scope of this work item.

## 3. Reference Documents

| Reference | Document |
|---|---|
| CIHD-DOC-001 | Kanban Workflow Policies and Metrics |
| CIHD-DOC-004 | Business Rules Specification |
| CIHD-DOC-005 | User and System Requirements |
| CIHD-DOC-006 | Non-Functional Requirements |
| CIHD-DOC-007 | Requirements Prioritization and Initial Product Backlog |
| CIHD-DOC-008 | Git and GitHub Repository Setup |
| CIHD-DOC-009 | Solution Architecture |
| CIHD-DOC-010 | Testing Infrastructure |
| CIHD-DOC-011 | Continuous Integration Infrastructure |

Academic reference:

Software Engineering Semester Project — Process Management, Requirements Engineering and DevOps.

Relevant sections:

- Section 6 — Git Collaboration and Code Review.
- Section 7 — Test Driven Development and Test Strategy.
- Section 8 — Continuous Integration Delivery and Operation.
- Section 11 — Definition of Done and Final Demonstration.

## 4. Repository Information

| Attribute | Value |
|---|---|
| Repository | Campus-IT-HelpDesk |
| Owner | kdraltntas |
| Visibility | Private |
| Default Branch | main |
| Version Control System | Git |
| Repository Hosting | GitHub |
| Work Management | Jira |
| Project Key | CIHD |
| CI Platform | GitHub Actions |

Repository URL:

https://github.com/kdraltntas/Campus-IT-HelpDesk

The repository is the authoritative version-controlled source for project documentation, source code, test code, configuration, and technical decisions.

Jira maintains work item history, acceptance criteria, and supporting verification evidence.

## 5. Initial Repository Baseline

Before CIHD-12 implementation, the repository state was verified.

| Verification Item | Observed Result |
|---|---|
| Active Branch | main |
| Local Branch Count | 1 |
| Remote Branch Count | 1 |
| Reachable Commit Count | 9 |
| Merged Pull Requests | 3 |
| Local and Remote Synchronization | Identical |
| Working Tree | Clean |
| Existing Pull Request Template | Not present |

Baseline commit:

```text
79544a28d2a98e26e01134b0a4e621c5543fc38d
```

The baseline corresponds to the successful integration of CIHD-11 through Pull Request #3.

The repository already contained an operational CI workflow and six passing infrastructure tests at this checkpoint.

## 6. Git Branching Strategy

The project adopts a lightweight branching strategy based on short-lived work item branches.

This approach is suitable for the project's Kanban methodology, limited development scope, and continuous integration practices.

### 6.1 Main Branch

The main branch is the primary integration branch.

The main branch shall:

- Remain usable.
- Contain verified changes.
- Preserve traceable development history.
- Pass applicable automated checks.
- Serve as the baseline for subsequent work item branches.

Normal development shall not be performed directly on main.

### 6.2 Feature Branches

Feature branches shall be used for new functionality, infrastructure improvements, documentation changes, and other planned work items.

Each branch shall correspond to a specific Jira work item or an explicitly documented related scope.

Feature branches should remain short-lived.

### 6.3 Bug Fix Branches

Bug fix branches shall be used for identified defects linked to Jira Bug work items.

The branch shall preserve the relationship between the defect, corrective implementation, regression tests, and review evidence.

### 6.4 Hotfix Branches

Hotfix branches may be used for urgent corrective changes.

Urgency does not automatically exempt a change from testing, traceability, review, or CI verification.

Any exceptional integration procedure shall be documented.

### 6.5 Long-Lived Branches

A separate permanent develop branch is not required.

The project shall avoid unnecessary long-lived branches and integration complexity.

Temporary evidence branches or tags may be retained when necessary to preserve TDD revisions or diagnostic evidence.

## 7. Branch Naming Convention

The following naming conventions are adopted:

| Branch Type | Pattern |
|---|---|
| Main | main |
| Feature | feature/CIHD-n-short-description |
| Bug Fix | bugfix/CIHD-n-short-description |
| Hotfix | hotfix/CIHD-n-short-description |

Branch descriptions shall use concise lowercase English words separated by hyphens.

The Jira issue key shall retain its established format.

Examples:

```text
feature/CIHD-12-branching-pr-policies
feature/CIHD-25-ticket-creation
bugfix/CIHD-40-invalid-state-transition
hotfix/CIHD-50-critical-startup-failure
```

The latter three identifiers are illustrative naming examples and do not represent created Jira work items.

Branch names shall be meaningful and traceable.

## 8. Commit Message Convention

The existing commit message convention established in CIHD-DOC-008 is retained.

```text
<ISSUE-KEY>: <Concise description>
```

Commit descriptions should use imperative English wording.

Examples:

```text
CIHD-12: Establish branching and pull request policies
CIHD-12: Add standardized pull request template
CIHD-25: Validate ticket creation input
```

Commit messages shall:

- Include the related Jira work item identifier.
- Describe the purpose of the change.
- Avoid vague descriptions.
- Represent a meaningful and coherent change.
- Preserve relevant implementation and verification history.

Generated merge commits may retain GitHub's standard merge commit title, provided the associated pull request and branch establish Jira traceability.

## 9. Commit Scope and Quality

Commits should be sufficiently small to support review and defect diagnosis.

Unrelated changes should not be combined without justification.

Before committing, the developer shall inspect:

- Changed files.
- Intended scope.
- Staged differences.
- Whitespace and formatting.
- Generated files.
- Credentials and sensitive information.
- Relevant test results.

Explicit file staging is preferred over indiscriminate staging.

Example commands:

```powershell
git status --short
git --no-pager diff
git --no-pager diff --cached
git --no-pager diff --cached --check
git --no-pager diff --cached --stat
```

A preliminary secret scan does not constitute a comprehensive security audit.

## 10. Standard Development Workflow

The normal development workflow is:

1. Identify a Ready Jira work item.
2. Verify Definition of Ready and WIP capacity.
3. Transition the work item to In Progress.
4. Synchronize the local main branch.
5. Create a dedicated work item branch.
6. Implement the intended changes.
7. Apply TDD where core business rules are involved.
8. Execute relevant local verification.
9. Inspect and commit the intended changes.
10. Push the work item branch.
11. Open a pull request targeting main.
12. Transition the work item to Review when ready.
13. Perform the applicable review.
14. Verify required CI checks.
15. Resolve outstanding review findings.
16. Merge using the approved merge strategy.
17. Verify post-merge CI and local repository consistency.
18. Clean up the integrated branch.
19. Record final Jira evidence.
20. Transition the work item to Done when its Definition of Done is satisfied.

Failed verification shall be addressed before normal integration.

A work item requiring corrective development shall return from Review to In Progress according to CIHD-DOC-001.

## 11. Pull Request Policy

Normal repository changes shall be integrated through pull requests targeting main.

Every pull request shall identify:

- Related Jira work item.
- Purpose of the change.
- Implemented changes.
- Affected requirements and business rules.
- Applicable acceptance criteria.
- Verification results.
- CI execution evidence.
- Review findings.
- Risks and limitations.
- Documentation impact.

Items that are not applicable shall be identified with an appropriate justification.

The pull request description shall not claim unperformed tests, unverified acceptance criteria, or independent approval that did not occur.

### 11.1 Pull Request Title Convention

```text
CIHD-n: Concise English description
```

Example:

```text
CIHD-12: Establish branching and pull request policies
```

### 11.2 Pull Request Scope

A pull request should address a coherent work item.

Additional changes discovered during development shall be evaluated against the intended scope.

Unrelated defects or enhancements should be recorded as separate work items where appropriate.

### 11.3 Draft Pull Requests

Draft pull requests may be used for incomplete work or early feedback.

A draft pull request shall not be treated as merge-ready.

## 12. Pull Request Template

A standardized pull request template has been created at:

```text
.github/pull_request_template.md
```

The template contains the following sections:

| Section | Purpose |
|---|---|
| Work Item | Jira and requirement traceability |
| Summary | Purpose of the change |
| Changes | Implementation summary |
| Change Type | Classification |
| Requirements and Traceability | Requirement impact |
| Acceptance Criteria | Verification outcomes |
| Testing and Verification | Local tests, TDD, and CI |
| Impact Assessment | Technical and operational impact |
| Risks and Limitations | Outstanding concerns |
| Documentation | Documentation consistency |
| Review | Review evidence |
| Pre-Merge Checklist | Integration readiness |
| Post-Merge Verification | Final repository verification |
| Additional Evidence | Supporting references |

The template was created and inspected locally during CIHD-12.

GitHub automatic template population remains pending verification after the template is integrated into the default branch.

The CIHD-12 pull request may use the template content manually.

## 13. Review Policy

Review shall evaluate the correctness, maintainability, traceability, and verification quality of repository changes.

### 13.1 Review Objectives

The reviewer shall consider:

- Requirement consistency.
- Business rule correctness.
- Acceptance criteria.
- Authorization and validation.
- Boundary conditions.
- Test quality.
- Architecture consistency.
- Code readability.
- Maintainability.
- Security implications.
- Documentation accuracy.
- CI results.
- Outstanding limitations.

The review scope shall be appropriate to the change type.

### 13.2 Technical Self-Review

Technical self-review is performed by the change author.

It may include technical inspection of code, configuration, documentation, and verification evidence. Technical inspection without an independent reviewer does not establish independent peer review.

Technical self-review shall be recorded explicitly.

It shall not be represented as an independent reviewer approval.

### 13.3 Independent Peer Review

Independent review requires a person other than the change author to inspect the work and provide identifiable feedback.

Independent reviews shall be requested where required by the academic guidelines and applicable project arrangements.

Review records shall identify the actual reviewer, scope, findings, decisions, and corrective actions.

The project uses an individual implementation and simulated role arrangement as reported by the project author.

The use of role personas does not establish independent authorship or independent reviewer participation.

Where independent review is unavailable, the limitation shall be recorded rather than concealed.

Normal feature and bug-fix pull requests shall receive independent peer review as required by the academic guidelines. Where the approved individual implementation arrangement requires an exception, the applicable instructor authorization and review limitation shall be documented. Technical self-review does not independently satisfy the peer review requirement.

### 13.4 Review Findings

Review findings should identify a specific concern and its potential impact.

Corrective actions shall be linked to the relevant change.

Unresolved critical findings shall prevent normal integration.

### 13.5 Review Conversation Resolution

Review conversations shall be resolved after the underlying issue has been addressed or an acceptable decision has been documented.

Resolving a conversation without addressing its substance does not demonstrate review quality.

## 14. Continuous Integration Quality Gate

The project uses the Continuous Integration workflow established in CIHD-DOC-011.

| Attribute | Configuration |
|---|---|
| Workflow Name | Continuous Integration |
| Workflow File | .github/workflows/ci.yml |
| Job Identifier | build-and-test |
| Job Display Name | Build and Test |
| Runner | Ubuntu 24.04 |
| Required SDK | 10.0.404 |
| Build Configuration | Release |

The workflow performs:

- Repository checkout.
- .NET SDK configuration.
- Dependency restore.
- Solution build.
- Unit testing.
- Integration testing.
- Coverage collection.
- Report verification.
- Artifact publication.

Normal integration requires successful applicable CI results for the latest pull request revision.

A successful earlier workflow does not establish that subsequent unverified changes are safe to merge.

### 14.1 Failed CI Policy

When CI fails:

- Do not merge the failing revision.
- Inspect the failure logs and available artifacts.
- Identify the underlying cause.
- Implement the required correction.
- Run relevant local verification.
- Push a corrective commit.
- Verify the new CI execution.
- Record significant defects and diagnostic findings where applicable.

Failed build or test results shall not be suppressed merely to obtain a successful pipeline.

### 14.2 Expected TDD Failures

Expected Red revisions may exist on development branches.

They shall be distinguished from unexpected integration failures.

A failing Red revision shall not be merged into main as the current usable implementation.

## 15. Merge Strategy

The project adopts the Create a Merge Commit strategy.

This strategy preserves original development commit identities and the integration relationship between feature branches and main.

Squash merging and rebase merging are disabled for GitHub pull request integration.

This supports:

- Original commit preservation.
- Jira traceability.
- TDD evidence preservation.
- Review history.
- Defect investigation.
- Reproducible revision identification.

Merge commits do not independently establish implementation correctness.

All applicable review and verification requirements remain necessary.

## 16. Repository Merge Settings

The following repository settings were inspected and configured through GitHub.

| Setting | Configuration |
|---|---|
| Allow merge commits | Enabled |
| Default merge commit message | Default message |
| Allow squash merging | Disabled |
| Allow rebase merging | Disabled |
| Always suggest updating pull request branches | Enabled |
| Allow auto-merge | Disabled |
| Automatically delete head branches | Disabled |

The changes were verified through the repository settings interface.

The branch update suggestion supports developer awareness but does not itself enforce branch freshness.

Automatic merging is disabled to retain a deliberate review and verification decision.

Automatic branch deletion is disabled so that branch cleanup occurs after post-merge verification.

## 17. Main Branch Protection

A repository ruleset has been created to protect the default branch.

| Attribute | Observed Configuration |
|---|---|
| Ruleset Name | Main Branch Protection |
| Enforcement Status | Active |
| Ruleset Target | Default branch |
| Matched Branch | main |
| Targeted Branch Count | 1 |
| Configured Branch Rule Count | 4 |
| Bypass List | Empty |

The saved ruleset was inspected through GitHub Settings.

No subscription enforcement warning was visible in the inspected configuration.

The Active configuration is recorded separately from observed runtime enforcement.

## 18. Branch Rules Configuration

| Branch Rule | Configuration |
|---|---|
| Restrict creations | Disabled |
| Restrict updates | Disabled |
| Restrict deletions | Enabled |
| Require linear history | Disabled |
| Require deployments to succeed | Disabled |
| Require signed commits | Disabled |
| Require a pull request before merging | Enabled |
| Require status checks to pass | Enabled |
| Block force pushes | Enabled |
| Require code scanning results | Disabled |
| Require code quality results | Disabled |
| Restrict code coverage | Disabled |
| Automatically request Copilot code review | Disabled |

The four enabled primary rules are:

1. Restrict deletions.
2. Require a pull request before merging.
3. Require status checks to pass.
4. Block force pushes.

Linear history is not required because the project uses merge commits.

Deployment, signing, code scanning, and coverage restrictions are not currently configured as mandatory rules.

Their absence shall not be interpreted as successful verification of the associated quality attributes.

## 19. Pull Request Protection Settings

| Setting | Configuration |
|---|---|
| Required approvals | 0 |
| Dismiss stale approvals | Disabled |
| Require review from specific teams | Disabled |
| Require review from Code Owners | Disabled |
| Require approval of most recent reviewable push | Disabled |
| Require conversation resolution | Enabled |
| Additional approval for unattributed Copilot PRs | Disabled |
| Allowed merge methods | Merge |

The required approval count is zero because the project currently operates under an individual implementation arrangement.

This prevents the repository workflow from depending on an unavailable approving reviewer.

Independent review obligations remain separate academic and process requirements.

An approval count of zero shall not be interpreted as evidence of peer review.

## 20. Required Status Check Settings

| Setting | Configuration |
|---|---|
| Require status checks to pass | Enabled |
| Require branches to be up to date before merging | Enabled |
| Do not require status checks on creation | Disabled |
| Required Status Check | Build and Test |
| Status Check Source | GitHub Actions |

The required check was initially added manually using the existing CI job display name and the Any source configuration.

Pull Request #4 and Continuous Integration workflow run 47814166237 confirmed that the configured check matches the actual Build and Test job.

Following successful CI execution, the required status check source was restricted to GitHub Actions.

This configuration reduces the risk of an identically named status check from another source satisfying the merge requirement.

Verification of the source-specific check against the subsequent pull request revision remains pending.

Merge blocking during pending or failed CI has not yet been directly observed.

## 21. GitHub Actions Permissions

Repository-level Actions settings were inspected.

| Setting | Observed Configuration |
|---|---|
| Actions permissions | Allow all actions and reusable workflows |
| Require full-length commit SHA | Disabled |
| Repository retention | 90 days |
| Cache retention | 7 days |
| Cache size eviction limit | 10 GB |

The current CI workflow uses the following Action version references:

```yaml
actions/checkout@v6
actions/setup-dotnet@v6
actions/upload-artifact@v7
```

Full-length commit SHA enforcement is not enabled because the current workflow uses major version tags.

Action allowlisting and immutable SHA pinning remain possible security improvements.

No claim is made that all third-party action supply-chain risks have been eliminated.

## 22. Workflow Token Permissions

| Setting | Observed Configuration |
|---|---|
| Default Workflow Permissions | Read repository contents and packages |
| Default broad read/write permissions | Not selected |
| Run workflows from fork pull requests | Disabled |
| Allow Actions to create and approve PRs | Disabled |
| Cross-repository access | Not accessible |

The CI workflow additionally declares:

```yaml
permissions:
  contents: read
```

Checkout credential persistence is disabled in the existing workflow.

These settings support the Principle of Least Privilege for the current CI implementation.

Repository-level default token permissions do not constitute an absolute restriction on every permission that may be requested by future workflow configuration.

Workflow permission changes shall therefore receive explicit review.

## 23. Evidence Retention Policy

| Evidence Type | Retention |
|---|---|
| Repository default retention | 90 days |
| CI workflow test and coverage artifacts | 30 days |
| Actions cache | 7 days |

The existing workflow explicitly requests 30-day artifact retention.

Important academic evidence shall be preserved locally or through an appropriate project evidence record before hosted artifacts expire.

Generated reports and build outputs shall not be committed unnecessarily to the source repository.

## 24. Test-Driven Development Evidence Policy

Core business logic shall be developed using genuine Red–Green–Refactor cycles.

For each representative cycle, preserve:

- Related requirement or Jira work item identifier.
- Test description.
- Expected failure behavior.
- Red revision.
- Actual failure output.
- Green revision.
- Passing output.
- Refactor revision or justification.
- Regression verification.

Expected test failures shall demonstrate missing or incorrect behavior.

Environment and tooling failures shall not be presented as successful Red evidence.

The merge commit strategy preserves integrated development history.

Where necessary, additional evidence tags or retained references shall be used to preserve revisions that would otherwise become inaccessible.

The six existing infrastructure tests do not constitute completed product-specific TDD cycles.

## 25. Requirements Traceability

| Requirement | Contribution |
|---|---|
| ODR-01 | Integration workflow aligned with Kanban policies |
| ODR-02 | TDD revision preservation |
| ODR-03 | Controlled Git branching and integration |
| ODR-04 | Continuous Integration quality gate |
| ODR-06 | Jira and requirement traceability |
| ODR-07 | Controlled version history for requirements changes |
| ODR-08 | Documented review and integration process |
| NFR-05 | Support for maintainable and testable development |
| INC-00 | Repository governance foundation |

This work item provides organizational and technical support for these requirements.

It does not establish complete compliance with all related requirements.

## 26. Pre-Merge Verification Policy

Before normal integration, verify that:

- The pull request targets main.
- The Jira work item is identifiable.
- The branch follows the naming convention.
- The change scope is appropriate.
- Applicable pre-merge acceptance criteria are satisfied.
- Post-merge acceptance criteria are identified and remain pending until verified.
- Relevant tests pass.
- Required CI checks pass.
- The branch is appropriately synchronized with the target.
- Applicable reviews have been completed.
- Outstanding critical findings are resolved.
- Relevant documentation is current.
- Sensitive information is not included.
- Generated artifacts are excluded appropriately.
- The approved merge strategy is selected.

Technical controls shall supplement, rather than replace, the review of substantive requirements and quality evidence.

## 27. Post-Merge Verification

Following integration, the developer shall verify:

- Successful main branch CI execution.
- Local main synchronization.
- Local and remote commit consistency.
- Relevant local build and test results.
- Required file availability.
- Evidence preservation.
- Repository cleanliness.

Standard commands:

```powershell
git switch main
git pull --ff-only origin main
git status
git rev-parse HEAD
git rev-parse origin/main
git ls-remote --heads origin
```

For applicable solution changes:

```powershell
dotnet restore CampusITHelpDesk.slnx
dotnet build CampusITHelpDesk.slnx --configuration Release --no-restore
dotnet test CampusITHelpDesk.slnx --configuration Release --no-build --no-restore
```

Final results shall be recorded using actual execution evidence.

## 28. Branch Cleanup Policy

Integrated work item branches should be removed after successful post-merge verification.

Before cleanup:

- Confirm that the pull request has been merged.
- Confirm that relevant commits are preserved.
- Preserve any separately required TDD or diagnostic evidence.
- Verify that no unintegrated changes will be lost.

Delete the remote feature branch through GitHub or an appropriate Git command.

Delete the local branch using:

```powershell
git branch -d <branch-name>
git fetch --prune origin
```

Verify the final state:

```powershell
git branch -a
git status
git --no-pager log --graph --oneline --all --decorate
```

Forced deletion shall not be used as the normal cleanup procedure.

## 29. Exception and Recovery Policy

Exceptional repository operations shall be justified and documented.

Direct pushes to main, forced updates, and protection bypasses are prohibited by normal project policy.

A previously integrated defect should normally be corrected through a linked Bug work item and a subsequent pull request.

Where rollback is required, prefer an explicit revert or other documented recovery procedure that preserves traceability.

Do not rewrite shared history merely to conceal an error.

Repository protection changes shall be reviewed and supported by verification evidence.

Protection settings shall not be disabled merely to merge an unverified change.

Any necessary emergency exception shall include its reason, scope, authorization, verification, and follow-up review.

## 30. Kanban Integration

The repository governance workflow supports the established Jira workflow:

Backlog → Ready → In Progress → Review → Done.

| State | Repository-Related Policy |
|---|---|
| Backlog | Work is identified and evaluated |
| Ready | Scope, dependencies, and acceptance criteria are prepared |
| In Progress | Development and local verification |
| Review | Pull request, review, and CI verification |
| Done | Integration and applicable final verification completed |

The established WIP limits remain unchanged:

- Ready: 3.
- In Progress: 1.
- Review: 1.

Blocked work remains subject to the applicable WIP policy.

The Definition of Ready and Definition of Done established in CIHD-DOC-001 remain authoritative.

## 31. Architectural and Process Decision

### ADR-004 — Lightweight Branching and Controlled Pull Request Integration

**Status:** Accepted — policy approved and repository configuration implemented; runtime enforcement verification pending.

**Context**

The project requires stable integration, identifiable work item history, preserved TDD revisions, and manageable development overhead.

A complex multi-branch release model would introduce additional coordination and integration cost without a demonstrated current need.

**Decision**

Adopt short-lived Jira-linked work item branches and controlled pull request integration into main using merge commits.

Configure branch protection and required CI checks through a repository ruleset.

Retain manual review, merge decisions, and post-merge branch cleanup.

**Alternatives Considered**

- Direct development on main.
- Permanent develop branch.
- Squash-based pull request integration.
- Rebase-based pull request integration.

**Consequences**

Positive consequences:

- Preserved development history.
- Clear work item traceability.
- Reduced long-lived branch complexity.
- Support for TDD evidence.
- Consistent integration procedure.

Trade-offs:

- Additional merge commits.
- Manual integration and cleanup steps.
- Dependence on correct CI and repository configuration.
- Independent review remains dependent on actual reviewer availability.

The configured protection rules require runtime verification before complete enforcement claims can be made.

## 32. Risk Register

| Risk ID | Risk | Mitigation |
|---|---|---|
| GIT-RISK-01 | Unverified changes enter main | Pull request policy and required CI checks |
| GIT-RISK-02 | Development history is rewritten | Merge commit strategy and force push restriction |
| GIT-RISK-03 | Important branch is deleted | Deletion restriction |
| GIT-RISK-04 | Required check does not match the actual CI job | Verify the check during the next PR execution |
| GIT-RISK-05 | Unresolved review findings are ignored | Conversation resolution and documented review |
| GIT-RISK-06 | Self-review is misrepresented | Explicit review classification |
| GIT-RISK-07 | Excessive workflow token permissions | Restricted defaults and workflow-level permissions |
| GIT-RISK-08 | Third-party Action reference changes | Review dependencies and consider SHA pinning |
| GIT-RISK-09 | Required evidence expires | Local and Jira evidence preservation |
| GIT-RISK-10 | Branch protection prevents legitimate integration | Verify configuration and resolve specific incompatibilities |
| GIT-RISK-11 | Important TDD revisions become inaccessible | Preserve commits and evidence references |
| GIT-RISK-12 | Repository policy and documentation diverge | Review configuration changes and update the policy document |

Risks and mitigation effectiveness shall be evaluated using actual evidence.

## 33. CIHD-12 Feature Branch

| Attribute | Observed Result |
|---|---|
| Feature Branch | feature/CIHD-12-branching-pr-policies |
| Base Branch | main |
| Base Commit | 79544a28d2a98e26e01134b0a4e621c5543fc38d |
| Working Tree at Creation | Clean |
| Local Branch Count at Creation | 2 |
| Branch Creation | Successful |

The feature branch was created from the synchronized repository baseline.

Remote branch publication has been completed and local and remote commit consistency has been verified. Pull Request #4 has been opened. Final integration remains pending.

## 34. Verification Results

| Verification ID | Verification Activity | Result |
|---|---|---|
| GIT-V-01 | Repository baseline synchronization | Passed |
| GIT-V-02 | Clean initial working tree | Passed |
| GIT-V-03 | Merge strategy configuration | Passed |
| GIT-V-04 | Ruleset creation | Passed |
| GIT-V-05 | Active ruleset configuration | Passed |
| GIT-V-06 | Target branch and bypass configuration | Passed |
| GIT-V-07 | Branch rule configuration | Passed |
| GIT-V-08 | Pull request protection settings | Passed |
| GIT-V-09 | Required status check configuration | Passed — GitHub Actions source configured |
| GIT-V-10 | Actions permissions inspection | Completed |
| GIT-V-11 | Workflow token permissions inspection | Completed |
| GIT-V-12 | Feature branch creation | Passed |
| GIT-V-13 | Pull request template file and content | Passed |
| GIT-V-14 | Automatic template population | Pending |
| GIT-V-15 | Documentation technical review | Passed — Technical self-review |
| GIT-V-16 | README verification | Passed |
| GIT-V-17 | Pull request CI execution | Initial PR #4 execution passed; latest revision pending |
| GIT-V-18 | Required CI gate runtime verification | Required check recognized; merge blocking verification pending |
| GIT-V-19 | Post-merge main CI execution | Pending |
| GIT-V-20 | Final repository synchronization and cleanup | Pending |

Configuration verification confirms the observed saved settings.

It does not independently prove that every configured restriction has blocked a prohibited operation.

## 35. Acceptance Criteria Status

| Acceptance Criterion | Current Evidence Status |
|---|---|
| AC-01 | Passed |
| AC-02 | Passed |
| AC-03 | Passed |
| AC-04 | Passed |
| AC-05 | Passed |
| AC-06 | Passed |
| AC-07 | File and content verified; automatic behavior pending |
| AC-08 | Passed |
| AC-09 | Passed |
| AC-10 | Configuration verified |
| AC-11 | Passed |
| AC-12 | Configuration verified; runtime verification pending |
| AC-13 | Required check recognized; GitHub Actions source configured; runtime verification pending |
| AC-14 | Configuration verified; runtime restrictions not individually exercised |
| AC-15 | Policy documented; final execution pending |
| AC-16 | Passed — Technical documentation self-review |
| AC-17 | Passed |
| AC-18 | Pending |
| AC-19 | Pending |
| AC-20 | Pending |

Final acceptance decisions shall be recorded after the corresponding verification activities are completed.

## 36. Evidence Register

| Evidence ID | Evidence Description | Status |
|---|---|---|
| GIT-EV-01 | Initial repository baseline terminal output | Available |
| GIT-EV-02 | Merge strategy configuration screenshot | Available |
| GIT-EV-03 | Active ruleset screenshot | Available |
| GIT-EV-04 | Ruleset general configuration screenshot | Available |
| GIT-EV-05 | Branch rules configuration screenshot | Available |
| GIT-EV-06 | PR and required status checks screenshot | Available |
| GIT-EV-07 | Actions permissions screenshot | Available |
| GIT-EV-08 | Workflow permissions screenshot | Available |
| GIT-EV-09 | Feature branch creation terminal output | Available |
| GIT-EV-10 | Pull request template verification output | Available |
| GIT-EV-11 | Documentation and README verification | Available |
| GIT-EV-12 | Commit and remote branch publication | Available |
| GIT-EV-13 | Pull request and review evidence | Pull request available; technical PR review pending |
| GIT-EV-14 | Pull request CI and required check evidence | Initial PR #4 execution evidence available |
| GIT-EV-15 | Merge verification | Pending |
| GIT-EV-16 | Main branch CI execution | Pending |
| GIT-EV-17 | Final repository verification | Pending |
| GIT-EV-18 | Jira completion record | Pending |
| GIT-EV-19 | Trusted status check source configuration | Available |

Available evidence refers to observed screenshots and terminal outputs.

Final Jira attachment availability shall be checked during work item closure.

### Recommended Screenshot Filenames

```text
CIHD-12-merge-strategy-configuration.png
CIHD-12-ruleset-active.png
CIHD-12-ruleset-general-configuration.png
CIHD-12-ruleset-branch-rules.png
CIHD-12-ruleset-pr-and-status-checks.png
CIHD-12-actions-permissions.png
CIHD-12-workflow-permissions.png
CIHD-12-PR4-required-check-passed.png
CIHD-12-PR4-CI-build-and-test-success.png
CIHD-12-ruleset-trusted-status-check-source.png
```

## 37. Verification Limitations

The following limitations remain at this documentation checkpoint:

- Runtime enforcement of the configured ruleset has not yet been observed.
- The required status check is restricted to GitHub Actions; verification against the subsequent pull request revision remains pending.
- Automatic pull request template population remains pending.
- Independent peer review is not established by the current technical self-review process.
- Direct push, force push, and branch deletion restrictions have not been individually exercised.
- Full-length GitHub Action SHA enforcement is not enabled.
- Action allowlisting is not configured.
- Mandatory code scanning is not configured.
- Mandatory coverage threshold enforcement is not configured.
- The existing infrastructure tests do not establish product business rule correctness.
- CIHD-12 pull request integration and final post-merge verification remain pending.

Destructive operations against main shall not be performed solely to demonstrate protection behavior.

Safe configuration inspection and controlled pull request evidence shall be preferred.

## 38. Documentation Review

| Review Attribute | Value |
|---|---|
| Review Scope | Repository governance and policy documentation |
| Review Type | Technical and Documentation Self-Review |
| Independent Approval | Not claimed |
| AI Assistance | Used for drafting, consistency analysis, and verification guidance |
| Review Status | Completed — Passed |

### Review Results

| Review Criterion | Result |
|---|---|
| Document structure and completeness | Passed |
| Consistency with existing project policies | Passed |
| Branching and commit conventions | Passed |
| Repository configuration consistency | Passed |
| Requirements and work item traceability | Passed |
| Review classification accuracy | Passed |
| TDD revision preservation policy | Passed |
| README and template consistency | Passed |
| Required file references | 8/8 verified |
| Line endings and BOM checks | Passed |
| Trailing whitespace verification | Passed |
| Verification limitation disclosure | Passed |

### Corrective Actions

- Clarified the distinction between pre-merge and post-merge acceptance criteria.
- Clarified independent peer review obligations under the individual implementation arrangement.

### Review Conclusion

The repository governance policy document has passed the technical documentation self-review and is approved as an internal project policy baseline.

This approval does not establish independent peer review, complete CIHD-12 execution, or successful runtime enforcement of every repository protection rule.

Remaining implementation and verification activities shall be recorded through the corresponding pull request, CI executions, and Jira completion evidence.

## 39. Document Version History

| Version | Description | Status |
|---|---|---|
| 1.0 | Initial branching, pull request, review, and repository governance policies | Approved |

Future revisions shall preserve the relationship between policy changes, their rationale, relevant Jira work items, and repository configuration evidence.

## 40. References

- Software Engineering Semester Project — Process Management, Requirements Engineering and DevOps.
- CIHD-DOC-001 — Kanban Workflow Policies and Metrics.
- CIHD-DOC-008 — Git and GitHub Repository Setup.
- CIHD-DOC-011 — Continuous Integration Infrastructure.
- GitHub Documentation — About Rulesets.
  https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-rulesets/about-rulesets
- GitHub Documentation — About Protected Branches.
  https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches/about-protected-branches
- GitHub Documentation — About Pull Request Merges.
  https://docs.github.com/en/pull-requests/collaborating-with-pull-requests/incorporating-changes-from-a-pull-request/about-pull-request-merges

## 41. Conclusion

The Campus IT Help Desk project adopts a lightweight Git branching strategy supported by Jira traceability, standardized pull requests, documented review activities, continuous integration, and controlled merge procedures.

Repository merge settings, the Main Branch Protection ruleset, and workflow permission configurations have been inspected.

A dedicated CIHD-12 feature branch and a standardized pull request template have been created.

Technical documentation self-review has been completed. Pull request execution, runtime CI gate verification, integration, and repository cleanup remain necessary before CIHD-12 can be considered complete.

This document establishes the repository governance foundation without claiming unverified implementation, independent review, or runtime enforcement.
