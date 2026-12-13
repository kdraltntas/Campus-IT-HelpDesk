# Campus IT Help Desk
## Requirements Validation, Traceability and Baseline

## Controlled change overlay — CR-02

**Effective approved requirements:** CIHD-RB-01 + CR-01 + [CR-02 — Automatic Closure of Unconfirmed Resolved Tickets](requirements-change-log.md#cr-02--automatic-closure-of-unconfirmed-resolved-tickets) ([CIHD-49](https://kadiraltintas.atlassian.net/browse/CIHD-49)). This later delta takes precedence over incompatible initial-baseline and CR-01 statements excluding automatic closure. Earlier versions, approvals, planned dates and evidence remain historical; all unaffected rules (including the CR-01 SLA policy) remain effective. Implementation and verification status are tracked separately in the change log.

CHG-CAND-02 is accepted as CR-02 for academic implementation based on the project author's explicit acceptance of the detailed policy and attestation of simulated-client approval recorded 2026-12-13. Actual stakeholder decision date and independently authenticated approval are not supplied. CIHD-RB-01 and CR-01 approval records are not rewritten.

| Revised traceability | CR-02 verification route |
|---|---|
| UR-06/07; SR-10/13/14; BR-07/09/16; TR-05/06/07 | AC-CR-02-01–05/08/09; TicketAutoClosureTests, TicketAutoClosurePersistenceTests, TicketClosureTests, TicketReopeningTests, AT-02/03. Supersede AC-SR-13-06; retain historical criterion/evidence. |
| SR-18/19; BR-11/12/17/18 | AC-CR-02-06/07/10–12/16; TicketAutoClosureTests, TicketAutoClosurePersistenceTests, DatabaseMigrationTests; audit constraint, migration preservation, rollback and competing revisions. |
| UR-03/08; SR-02/05/20/23; BR-21 | AC-CR-02-13–15; TicketClosureEndpointTests.AutomaticClosureWorker_*; controlled timer, restart, retry, absent mutation route, authorized details/dashboard; AT-04/05 regression. |
| NFR-02/03/05/06 | Existing thresholds remain effective; migration, concurrency, authorization and hosted recovery evidence contributes to verification but does not establish release-wide NFR compliance. |

This extends the baseline RTM without retroactively changing original validation findings. All AT-01–05 remain required regressions. Change-log and PR evidence identify actual revisions, results and approval provenance; final coverage and independent verification remain separate.

---

## Controlled change overlay — CR-01

**Effective approved requirements:** initial baseline CIHD-RB-01 plus [CR-01 — Priority-Based SLA and Escalation Policy](requirements-change-log.md#cr-01--priority-based-sla-and-escalation-policy) (CIHD-48). The original document version, planned dates, initial approval, and baseline content below are retained as historical records. Where the following delta conflicts with the original baseline, the approved CR-01 specification takes precedence; all unaffected requirements remain applicable. Implementation, regression and integration status are tracked separately in the change log.

The approval in Section 14.9 and decisions BD-01/02 remain authentic **initial** baseline records; they are not rewritten or backdated. CHG-CAND-01 has since been accepted as CR-01 for academic implementation, based on the project author's attestation of simulated-client approval and explicit detailed-rule acceptance recorded 2026-12-13. The actual stakeholder decision date and independently authenticated approval evidence were not supplied. CHG-CAND-02 remains a separate change process.

| Revised traceability | CR-01 verification route |
|---|---|
| UR-03/05; SR-02/07; BR-04 | UC11, UC15, UML-01/02/05; AC-CR-01-05–07; authorization matrix, TicketPriorityEscalationTests, transactional persistence and HTTP classification tests. |
| UR-02/08; SR-04/15/16/17; BR-17/10/18 | UML-02/05; AC-CR-01-01–04/08/09/13; PriorityBasedSlaTests, TicketResponseDeadlineTests, creation/lifecycle regressions, legacy persistence and controlled-clock boundary cases. |
| SR-18/19/23; BR-11/12; NFR-02/03/05 | AC-CR-01-10/11; ticket/history atomicity, live account/assignment, stale revision, competing operations and rollback tests. |
| SR-20/21; BR-20/21 | AC-CR-01-12; authorized HTTP Details, operational dashboard and AT-04, including priority-based fixtures. |

Baseline RTM/validation observations below describe CIHD-RB-01. This delta extends the traceability matrix without retroactively changing baseline findings, approval scope or original evidence. Implementation/verification evidence and decision provenance are maintained in the change log; final approval, release and independent verification gaps remain separate.

---

| Document Information | Value |
|---|---|
| Document ID | CIHD-DOC-015 |
| Related Work Item | CIHD-15 |
| Version | 1.1 |
| Planned Start | 2026-11-28 |
| Planned Completion | 2026-11-29 |
| Methodology | Kanban |
| Status | Approved for initial academic MVP - author-attested; see Section 14.9 |
| Source Revision | 84db253d6ba76542581b4c3fb0c3060bdc6e3726 |

## 1. Purpose and Scope

Consolidate requirements validation, independent review findings,
requirements traceability, clarification dispositions and baseline
preparation for the initial Campus IT Help Desk MVP.

The existing 37 formal product requirements, 22 business rules
and five UML models are retained. This work item does not implement
product behavior or expand the approved product scope.

## 2. Validation Method

The validation activities combine structured technical inspection,
source relationship consolidation, scenario analysis, test candidate
inspection and reported independent reviewer feedback.

The original semester project guidelines define the academic
validation criteria.

| Criterion | Evaluation | Limitation |
|---|---|---|
| Validity | Core roles and lifecycle received supportive feedback | Reviewer identified operational enhancement opportunities |
| Consistency | Existing lifecycle and authorization rules retained | CLR-01 remains unresolved |
| Completeness | Defined MVP requirements and candidate verification records are present | Deferred features remain excluded |
| Realism | Existing technology and limited MVP scope retained | Product implementation feasibility is not yet demonstrated |
| Verifiability | Acceptance criteria and verification candidates are consolidated | Actual product test execution is pending |
| Comprehensibility | Structured requirements and UML models support interpretation | Reopening elapsed-time interpretation requires clarification |
| Traceability | Existing source relationships consolidated into RTM | Semantic mapping issues and future implementation links remain outstanding |

These results constitute a preliminary technical validation assessment.
Structural checks do not establish full semantic validation or formal
requirements approval.

## 3. Independent Requirements Review

| Attribute | Record |
|---|---|
| Reviewer | Görkem Öcal |
| Review Format | Five structured questions |
| Responses Received | 5 of 5 |
| Feedback Source | Responses supplied by the project author |
| Reviewer Role | Simulated Client - Help Desk Coordinator; acceptance confirmed by project author |
| Reviewed Materials | Five UML diagrams and requirements summary; confirmed by project author |
| Evidence Provenance | Author-reported feedback; exact chronology and reviewed revisions not independently verified |
| Formal Approval | Not established |

The project author confirmed the reviewer role and reviewed materials.
Original feedback evidence shall be retained without alteration.

The following findings summarize the supplied feedback in English.
The original responses should be retained as review evidence.

## 4. Independent Review Findings and Scope Dispositions

| Finding | Feedback Summary | Related Records | Author Scope Disposition |
|---|---|---|---|
| IRF-01 | Add waiting states for user or vendor dependencies | DEF-04 | Deferred |
| IRF-02 | Allow technician self-assignment from the open queue | BR-04, SR-08, DEF-15 | Deferred enhancement candidate |
| IRF-03 | Allow technicians to raise ticket priority | DEF-05, CHG-CAND-01 | Future controlled change |
| IRF-04 | Replace uniform response targets with priority-specific SLA targets | DEF-02, CHG-CAND-01 | Future controlled change |
| IRF-05 | Retain the 72-hour reopening period | BR-16, SR-14, DEF-03 | Existing elapsed-time rule retained |
| IRF-06 | Permit recovery when the current assignee loses Technician role eligibility | CLR-01, RVF-01, SR-09 | Open clarification; existing rule retained |
| IRF-07 | Automatically close resolved tickets when the reopening period expires | DEF-06, CHG-CAND-02 | Future change candidate |
| IRF-08 | Add ticket comments and attachments | DEF-08 | Deferred |
| IRF-09 | Require a resolution category or root cause | DEF-19 | Deferred |
| IRF-10 | Derive initial priority from reported impact | BR-03, BR-20, BR-22, RCD-02 | Deferred enhancement candidate |

The reviewer suggested approximately 30-60 minutes for Critical,
4 hours for High, 12-24 hours for Medium and 24-48 hours for Low.
These are proposals, not approved SLA thresholds.

The reviewer described 72 hours as three working days. The existing
requirement specifies 72 elapsed hours, including weekends.
This distinction must not be silently changed.

The reviewer's auto-closure rationale included an unverified estimate
of user behavior. It is not treated as measured operational evidence.

The author chose to retain the established MVP scope and models.
Scope-expanding proposals are deferred to avoid unnecessary complexity.
This author decision is not independent stakeholder approval.

## 5. Clarification and Validation Findings

| Record | Disposition | Follow-Up |
|---|---|---|
| CLR-01 / RVF-01 | Open | Retain explicit inactive-assignee recovery; record reopening limitation after Technician role removal |
| CLR-02 | Open technical consideration | Preserve minimum resolution note length; evaluate request-size constraints separately |
| CLR-03 | Deferred to implementation design | Define HTTP and UI errors without changing logical outcomes |
| CLR-04 | Addressed in specification | Execute the six planned NFR verification activities |
| CLR-05 / RVF-05 | Independent feedback received | Reviewer role and materials author-confirmed; retain original evidence and verify outstanding provenance |
| RVF-02 | Context-qualified references proposed | Use DOC-004 Section 11.5 and DOC-005 Section 11.1 to distinguish DT-01 references |
| RVF-03 / RVF-06 | Previously corrected | Preserve existing corrections |
| RVF-04 | Documented synchronization risk | Update affected source specifications together when changes are approved |
| VF-01 | Verification mapping limitation | SR-01 references TV-43, which concerns unauthorized ticket creation; design direct authentication tests |
| VF-02 | Reopening time interpretation | Explain elapsed hours rather than working days to the reviewer |
| VF-03 | RTM encoding and acceptance test mapping defects | Corrected 39 malformed range separators and restored 14 missing AT relationships |

The role-ineligible assignee recovery gap may prevent reopening
within an otherwise valid time window. No new recovery authorization
is introduced. Acceptance of this limitation by the appropriate
baseline approval authority remains pending.

## 6. Requirements Traceability Matrix

The RTM consolidates existing relationships from CIHD-DOC-013
Sections 9, 10, 12, 20 and 21, and CIHD-DOC-014 Section 8.

User requirement UML references are derived through related system
requirements. NFR model relationships represent design intent only.
Other direct relationships are preserved from their source contexts.

The source references are not silently harmonized where different
source tables have different mapping granularity.

US and QT identifiers are planned backlog identifiers, not verified
Jira issue mappings. Test candidates are not executed tests.

All implementation revisions, actual test results and release
evidence remain pending.

### 6.1 Product Requirements RTM

| Requirement | Source and mapped needs | Related requirements | Business rules | Planned backlog | Related UML | Acceptance criteria | Planned verification | Implementation status |
|---|---|---|---|---|---|---|---|---|
| UR-01 | SN-03, SN-12, IQ-19, INT-F16; mapped needs: SN-03, SN-12 | SR-01, SR-02, SR-23 | BR-01, BR-04, BR-09, BR-12 | US-01, US-02 | UML-01, UML-03, UML-04, UML-05 | AC-UR-01-01, AC-UR-01-02, AC-UR-01-03, AC-UR-01-04 | Acceptance Test, Integration Test; AT-01, AT-05 | Planned |
| UR-02 | SN-01, IQ-01, IQ-02, INT-F01, INT-F02; mapped needs: SN-01 | SR-03, SR-04, SR-15, SR-18 | BR-01, BR-02, BR-03, BR-13, BR-14, BR-19, BR-22 | US-03 | UML-01, UML-02, UML-03, UML-04, UML-05 | AC-UR-02-01, AC-UR-02-02, AC-UR-02-03, AC-UR-02-04 | Acceptance Test; AT-01 | Planned |
| UR-03 | SN-02, SN-03, IQ-03, INT-F03; mapped needs: SN-02, SN-03, SN-12 | SR-02, SR-05, SR-17, SR-18 | BR-09, BR-11, BR-12, BR-21 | US-02, US-04, US-12 | UML-01, UML-02, UML-03, UML-04, UML-05 | AC-UR-03-01, AC-UR-03-02, AC-UR-03-03, AC-UR-03-04 | Acceptance Test, Integration Test; AT-01 | Planned |
| UR-04 | SN-08, IQ-13, IQ-14, INT-F09, INT-F12; mapped needs: SN-08, SN-12 | SR-08, SR-09, SR-18, SR-19 | BR-04, BR-05, BR-06, BR-07, BR-11, BR-12, BR-17 | US-06, US-07 | UML-01, UML-02, UML-03, UML-04, UML-05 | AC-UR-04-01, AC-UR-04-02, AC-UR-04-03, AC-UR-04-04, AC-UR-04-05, AC-UR-04-06 | Acceptance Test, Integration Test; AT-02 | Planned |
| UR-05 | SN-07, IQ-02, IQ-08, IQ-11, IQ-12; mapped needs: SN-07 | SR-03, SR-06, SR-07, SR-18 | BR-04, BR-19, BR-20, BR-22 | US-05 | UML-01, UML-02, UML-03, UML-04, UML-05 | AC-UR-05-01, AC-UR-05-02, AC-UR-05-03, AC-UR-05-04, AC-UR-05-05 | Acceptance Test; AT-02 | Planned |
| UR-06 | SN-04, SN-05, SN-06, IQ-06, IQ-07, IQ-09; mapped needs: SN-04, SN-05, SN-06 | SR-02, SR-05, SR-10, SR-11, SR-12, SR-18 | BR-07, BR-08, BR-11, BR-15, BR-18 | US-02, US-04, US-08, US-09 | UML-01, UML-02, UML-03, UML-04, UML-05 | AC-UR-06-01, AC-UR-06-02, AC-UR-06-03, AC-UR-06-04, AC-UR-06-05 | Acceptance Test, Integration Test; AT-02 | Planned |
| UR-07 | SN-02, IQ-04, IQ-05, INT-F04, INT-F05; mapped needs: SN-02 | SR-09, SR-10, SR-13, SR-14, SR-18, SR-19 | BR-07, BR-09, BR-11, BR-12, BR-16 | US-07, US-10, US-11 | UML-01, UML-02, UML-03, UML-04, UML-05 | AC-UR-07-01, AC-UR-07-02, AC-UR-07-03, AC-UR-07-04, AC-UR-07-05, AC-UR-07-06 | Acceptance Test, Integration Test; AT-03 | Planned |
| UR-08 | SN-09, SN-10, SN-11, IQ-15, IQ-16, IQ-17, IQ-18; mapped needs: SN-09, SN-10, SN-11 | SR-15, SR-16, SR-17, SR-20, SR-21, SR-22 | BR-10, BR-17, BR-18, BR-20, BR-21 | US-12, US-13, US-14 | UML-01, UML-02, UML-05 | AC-UR-08-01, AC-UR-08-02, AC-UR-08-03, AC-UR-08-04, AC-UR-08-05, AC-UR-08-06 | Acceptance Test, Integration Test; AT-04 | Planned |
| SR-01 | FRC-01, IQ-19, CON-03; mapped needs: SN-03, SN-12 | UR-01 | BR-01, BR-04, BR-09 | US-01 | UML-01 | AC-SR-01-01, AC-SR-01-02, AC-SR-01-03, AC-SR-01-04 | Integration Test; AT-01, TV-43 | Planned |
| SR-02 | FRC-01, FRC-05, FRC-08, FRC-14, IQ-19; mapped needs: SN-03, SN-04, SN-12 | UR-01, UR-03, UR-06 | BR-01, BR-04, BR-05, BR-08, BR-09 | US-02, US-04 | UML-01, UML-03, UML-04, UML-05 | AC-SR-02-01, AC-SR-02-02, AC-SR-02-03, AC-SR-02-04, AC-SR-02-05 | Integration Test; AT-05, TV-02, TV-12, TV-19, TV-30, TV-31, TV-43, AT-01 | Planned |
| SR-03 | FRC-03, IQ-02, IQ-06, DEC-03, DEC-05, DEC-06; mapped needs: SN-01 | UR-02, UR-05 | BR-02, BR-13, BR-14, BR-19, BR-22 | US-03 | UML-02 | AC-SR-03-01, AC-SR-03-02, AC-SR-03-03, AC-SR-03-04, AC-SR-03-05, AC-SR-03-06, AC-SR-03-07, AC-SR-03-08 | Unit Test, Integration Test; TV-13–17, TV-23–28, TV-41, TV-48–50, AT-01 | Planned |
| SR-04 | FRC-02, FRC-04, EL-SC-01; mapped needs: SN-01 | UR-02 | BR-01, BR-02, BR-03, BR-06, BR-11, BR-17, BR-20 | US-03 | UML-01, UML-02, UML-05 | AC-SR-04-01, AC-SR-04-02, AC-SR-04-03, AC-SR-04-04, AC-SR-04-05, AC-SR-04-06, AC-SR-04-07, AC-SR-04-08 | Unit Test, Integration Test; TV-29, TV-40, TV-46, TV-50, AT-01 | Planned |
| SR-05 | FRC-05, FRC-08, IQ-03, IQ-06; mapped needs: SN-02, SN-04 | UR-03, UR-06 | BR-11, BR-12, BR-21 | US-04 | UML-01, UML-02 | AC-SR-05-01, AC-SR-05-02, AC-SR-05-03, AC-SR-05-04, AC-SR-05-05 | Integration Test, Acceptance Test; TV-12, TV-40, AT-01 | Planned |
| SR-06 | FRC-06, IQ-11, DEC-01; mapped needs: SN-07 | UR-05 | BR-04, BR-11, BR-12, BR-19 | US-05 | UML-01, UML-02, UML-05 | AC-SR-06-01, AC-SR-06-02, AC-SR-06-03, AC-SR-06-04, AC-SR-06-05 | Unit Test, Integration Test; AT-02, TV-17, TV-40 | Planned |
| SR-07 | FRC-06, IQ-08, IQ-12, DEC-02; mapped needs: SN-07 | UR-05 | BR-04, BR-11, BR-12, BR-17, BR-20, BR-22 | US-05 | UML-01, UML-02, UML-05 | AC-SR-07-01, AC-SR-07-02, AC-SR-07-03, AC-SR-07-04, AC-SR-07-05, AC-SR-07-06 | Unit Test, Integration Test; TV-18, TV-19, TV-36, TV-47, AT-02 | Planned |
| SR-08 | FRC-07, IQ-13, IQ-14, EL-SC-02; mapped needs: SN-08 | UR-04 | BR-04, BR-05, BR-06, BR-07, BR-11, BR-12, BR-17 | US-06 | UML-01, UML-02, UML-03, UML-05 | AC-SR-08-01, AC-SR-08-02, AC-SR-08-03, AC-SR-08-04, AC-SR-08-05, AC-SR-08-06, AC-SR-08-07 | Unit Test, Integration Test; TV-02, TV-03, TV-10, TV-21, TV-59, AT-02 | Planned |
| SR-09 | FRC-18, INT-F09, EL-SC-02, EL-SC-03; mapped needs: SN-08 | UR-04, UR-07 | BR-04, BR-05, BR-06, BR-11, BR-12, BR-16, BR-17 | US-07 | UML-01, UML-02, UML-04, UML-05 | AC-SR-09-01, AC-SR-09-02, AC-SR-09-03, AC-SR-09-04, AC-SR-09-05, AC-SR-09-06, AC-SR-09-07, AC-SR-09-08, AC-SR-09-09 | Unit Test, Integration Test; TV-22, TV-33, TV-38, TV-39, TV-42, AT-02 | Planned |
| SR-10 | FRC-09, IQ-04, IQ-07, EL-SC-03, EL-SC-04; mapped needs: SN-05 | UR-06, UR-07 | BR-07, BR-08, BR-09, BR-12, BR-16 | US-06, US-08–US-11 | UML-01, UML-02, UML-03, UML-04, UML-05 | AC-SR-10-01, AC-SR-10-02, AC-SR-10-03, AC-SR-10-04, AC-SR-10-05, AC-SR-10-06 | Unit Test, Integration Test; TV-01, TV-11, TV-32, TV-44, TV-59, TV-60, AT-02 | Planned |
| SR-11 | FRC-09, FRC-15, IQ-07, EL-SC-03; mapped needs: SN-05 | UR-06 | BR-07, BR-11, BR-12, BR-18 | US-08 | UML-01, UML-02, UML-05 | AC-SR-11-01, AC-SR-11-02, AC-SR-11-03, AC-SR-11-04, AC-SR-11-05 | Unit Test, Integration Test; TV-01, TV-06, TV-40, TV-52, AT-02 | Planned |
| SR-12 | FRC-09, FRC-10, IQ-09, DEC-04; mapped needs: SN-05, SN-06 | UR-06 | BR-07, BR-08, BR-11, BR-12, BR-15 | US-09 | UML-01, UML-02, UML-05 | AC-SR-12-01, AC-SR-12-02, AC-SR-12-03, AC-SR-12-04, AC-SR-12-05, AC-SR-12-06, AC-SR-12-07 | Unit Test, Integration Test; TV-04, TV-05, TV-30, TV-44, TV-51, TV-54, AT-02 | Planned |
| SR-13 | FRC-11, IQ-04, INT-F04; mapped needs: SN-02 | UR-07 | BR-07, BR-09, BR-11, BR-12 | US-10 | UML-01, UML-02, UML-05 | AC-SR-13-01, AC-SR-13-02, AC-SR-13-03, AC-SR-13-04, AC-SR-13-05, AC-SR-13-06 | Unit Test, Integration Test; AT-03, TV-11, TV-31, TV-32, TV-60 | Planned |
| SR-14 | FRC-12, IQ-05, INT-F05, EL-SC-03; mapped needs: SN-02 | UR-07 | BR-07, BR-09, BR-11, BR-12, BR-16, BR-17, BR-18 | US-11 | UML-01, UML-02, UML-04, UML-05 | AC-SR-14-01, AC-SR-14-02, AC-SR-14-03, AC-SR-14-04, AC-SR-14-05, AC-SR-14-06, AC-SR-14-07, AC-SR-14-08, AC-SR-14-09 | Unit Test, Integration Test; AT-03, TV-08, TV-09, TV-11, TV-32, TV-37, TV-38, TV-54 | Planned |
| SR-15 | FRC-15, IQ-16, BRC-17, CHG-CAND-01; mapped needs: SN-09, SN-11 | UR-02, UR-08 | BR-03, BR-17 | US-03, US-12 | UML-02, UML-05 | AC-SR-15-01, AC-SR-15-02, AC-SR-15-03, AC-SR-15-04, AC-SR-15-05 | Unit Test, Integration Test; AT-01, AT-04, TV-22, TV-36, TV-46 | Planned |
| SR-16 | FRC-15, IQ-17, DEC-08; mapped needs: SN-09, SN-11 | UR-08 | BR-10, BR-21 | US-12, US-13 | UML-02, UML-05 | AC-SR-16-01, AC-SR-16-02, AC-SR-16-03, AC-SR-16-04, AC-SR-16-05, AC-SR-16-06 | Unit Test, Integration Test; TV-07, TV-20, TV-35, TV-53, TV-58, AT-04 | Planned |
| SR-17 | FRC-15, IQ-16, IQ-17, EL-SC-03; mapped needs: SN-10, SN-11 | UR-03, UR-08 | BR-10, BR-17, BR-18, BR-21 | US-04, US-08, US-12 | UML-02, UML-05 | AC-SR-17-01, AC-SR-17-02, AC-SR-17-03, AC-SR-17-04, AC-SR-17-05 | Unit Test; AT-03, TV-06, TV-35, TV-37, TV-52, AT-04 | Planned |
| SR-18 | FRC-13, IQ-01, IQ-03, IQ-19; mapped needs: SN-02, SN-06, SN-12 | UR-02, UR-03, UR-04, UR-05, UR-06, UR-07 | BR-06, BR-08, BR-11, BR-12, BR-16 | US-03–US-11 | UML-01, UML-02, UML-03, UML-04, UML-05 | AC-SR-18-01, AC-SR-18-02, AC-SR-18-03, AC-SR-18-04, AC-SR-18-05, AC-SR-18-06 | Integration Test, Inspection; AT-01, AT-02, AT-03, TV-33, TV-40, TV-42, TV-45 | Planned |
| SR-19 | FRC-17, EL-SC-02, EL-SC-03, EL-SC-04; mapped needs: SN-12 | UR-04, UR-07 | BR-06, BR-07, BR-11, BR-12 | US-03, US-05–US-11 | UML-02, UML-03, UML-04, UML-05 | AC-SR-19-01, AC-SR-19-02, AC-SR-19-03, AC-SR-19-04, AC-SR-19-05, AC-SR-19-06 | Integration Test; AT-05, TV-10, TV-11, TV-34, TV-45 | Planned |
| SR-20 | FRC-16, IQ-15, IQ-17, IQ-18; mapped needs: SN-09, SN-10 | UR-08 | BR-10, BR-12, BR-20, BR-21 | US-13 | UML-01 | AC-SR-20-01, AC-SR-20-02, AC-SR-20-03, AC-SR-20-04, AC-SR-20-05, AC-SR-20-06, AC-SR-20-07 | Integration Test, Acceptance Test; AT-04, TV-20, TV-55, TV-58 | Planned |
| SR-21 | FRC-16, IQ-12, IQ-15, DEC-07; mapped needs: SN-09, SN-10 | UR-08 | BR-20 | US-14 | UML-01 | AC-SR-21-01, AC-SR-21-02, AC-SR-21-03, AC-SR-21-04, AC-SR-21-05 | Unit Test, Integration Test; TV-57, AT-04 | Planned |
| SR-22 | FRC-16, IQ-15, INT-F13; mapped needs: SN-09, SN-10 | UR-08 | BR-05, BR-06, BR-07 | US-14 | UML-01 | AC-SR-22-01, AC-SR-22-02, AC-SR-22-03, AC-SR-22-04, AC-SR-22-05, AC-SR-22-06 | Unit Test, Integration Test; TV-56, AT-04 | Planned |
| SR-23 | FRC-14, FRC-17, EL-SC-04; mapped needs: SN-03, SN-12 | UR-01 | BR-01, BR-02, BR-04, BR-05, BR-07, BR-09, BR-12 | US-02, US-03, US-05–US-11 | UML-01, UML-03, UML-04 | AC-SR-23-01, AC-SR-23-02, AC-SR-23-03, AC-SR-23-04, AC-SR-23-05, AC-SR-23-06, AC-SR-23-07, AC-SR-23-08 | Unit Test, Integration Test; AT-05, TV-01–04, TV-09, TV-12, TV-17, TV-19, TV-21, TV-34, TV-38, TV-41, TV-45, TV-47 | Planned |
| NFR-01 | NFRC-01, SN-09, SN-12, IQ-15, IQ-18; mapped needs: SN-09, SN-12 | UR-02, UR-03, UR-04, UR-08; SR-03–05, SR-08, SR-11, SR-12, SR-20–22 | BR-12, BR-21 | QT-01; US-03, US-04, US-13, US-14 | Not directly mapped | AC-NFR-01-01, AC-NFR-01-02, AC-NFR-01-03, AC-NFR-01-04, AC-NFR-01-05, AC-NFR-01-06 | HTTP Load Test; NVT-01 | Planned |
| NFR-02 | NFRC-02, SN-03, SN-12, IQ-19; mapped needs: SN-03, SN-12 | UR-01, UR-03, UR-04, UR-06, UR-07; SR-01, SR-02, SR-05, SR-08–14, SR-18, SR-23 | BR-01, BR-04, BR-05, BR-08, BR-09, BR-12 | QT-02; US-01–US-11, US-13, US-14 | UML model set - design intent | AC-NFR-02-01, AC-NFR-02-02, AC-NFR-02-03, AC-NFR-02-04, AC-NFR-02-05, AC-NFR-02-06, AC-NFR-02-07 | Integration Test, Configuration Inspection; NVT-02 | Planned |
| NFR-03 | NFRC-03, SN-12, EL-SC-02, EL-SC-03, EL-SC-04; mapped needs: SN-12 | UR-04, UR-06, UR-07; SR-08–14, SR-18, SR-19, SR-23 | BR-06, BR-07, BR-11, BR-12, BR-16–18 | QT-03; US-03, US-05–US-12 | UML model set - design intent | AC-NFR-03-01, AC-NFR-03-02, AC-NFR-03-03, AC-NFR-03-04, AC-NFR-03-05, AC-NFR-03-06, AC-NFR-03-07 | Integration Test, Concurrency Test; NVT-03 | Planned |
| NFR-04 | NFRC-04, SN-01, SN-02, SN-04, SN-09, IQ-02, IQ-03, IQ-15; mapped needs: SN-01, SN-02, SN-04, SN-09 | UR-02–08; SR-03–05, SR-06–14, SR-20–22 | BR-02, BR-07, BR-09, BR-13–16, BR-22 | QT-04; US-03, US-04, US-06, US-09–US-11, US-13, US-14 | Not directly mapped | AC-NFR-04-01, AC-NFR-04-02, AC-NFR-04-03, AC-NFR-04-04, AC-NFR-04-05, AC-NFR-04-06 | Task-Based Usability Evaluation; NVT-04 | Planned |
| NFR-05 | NFRC-05, SN-12, CON-05, ODR-02, Software Engineering Semester Project Guidelines; mapped needs: SN-12 | UR-01–08; SR-03, SR-06–19, SR-21–23 | BR-01–22 | QT-05; US-03, US-05–US-09, US-11, US-12, US-14 | UML model set - design intent | AC-NFR-05-01, AC-NFR-05-02, AC-NFR-05-03, AC-NFR-05-04, AC-NFR-05-05, AC-NFR-05-06, AC-NFR-05-07 | Automated Unit Test, Coverage Analysis, Architecture Inspection; NVT-05 | Planned |
| NFR-06 | NFRC-06, CON-06, ODR-05, Software Engineering Semester Project Guidelines; mapped needs: Not directly mapped | UR-01–08; Application-wide | BR-11, BR-12, BR-17 | QT-06; Application-wide | Not directly mapped | AC-NFR-06-01, AC-NFR-06-02, AC-NFR-06-03, AC-NFR-06-04, AC-NFR-06-05, AC-NFR-06-06, AC-NFR-06-07 | Clean Deployment Test, Smoke Test; NVT-06 | Planned |

### 6.2 Business Rule RTM

The representative verification coverage and direct test-register
references are shown separately to preserve source relationships.

| Business Rule | System Requirements | Planned Backlog | UML Models | Representative TV References | Direct TV References | Implementation Status |
|---|---|---|---|---|---|---|
| BR-01 | SR-01, SR-02, SR-04 | US-01, US-02, US-03 | UML-01, UML-05 | TV-12, TV-43 | TV-12, TV-43 | Planned |
| BR-02 | SR-03, SR-04, SR-23 | US-03 | UML-02, UML-05 | TV-41, TV-50 | TV-41, TV-50 | Planned |
| BR-03 | SR-04, SR-15 | US-03 | UML-02, UML-05 | TV-29 | TV-29 | Planned |
| BR-04 | SR-02, SR-06–09, SR-23 | US-02, US-05, US-06, US-07 | UML-01, UML-02, UML-03, UML-05 | TV-02, TV-19 | TV-02, TV-19, TV-59 | Planned |
| BR-05 | SR-02, SR-08, SR-09, SR-22, SR-23 | US-02, US-06, US-07, US-14 | UML-01, UML-02, UML-03, UML-04, UML-05 | TV-03, TV-21, TV-39 | TV-03, TV-21, TV-39, TV-59 | Planned |
| BR-06 | SR-04, SR-08, SR-09, SR-18, SR-19, SR-22 | US-03, US-06, US-07, US-14 | UML-01, UML-02, UML-03, UML-05 | TV-10, TV-33, TV-42 | TV-10, TV-33, TV-39, TV-42, TV-59 | Planned |
| BR-07 | SR-08, SR-10–14, SR-19, SR-22, SR-23 | US-06, US-08–US-11, US-14 | UML-01, UML-02, UML-03, UML-04, UML-05 | TV-01, TV-11, TV-32 | TV-01, TV-11, TV-32, TV-59, TV-60 | Planned |
| BR-08 | SR-02, SR-10, SR-12, SR-18 | US-02, US-09 | UML-01, UML-02, UML-05 | TV-30, TV-44 | TV-30, TV-44 | Planned |
| BR-09 | SR-01, SR-02, SR-05, SR-10, SR-13, SR-14, SR-23 | US-02, US-04, US-10, US-11 | UML-01, UML-02, UML-04, UML-05 | TV-31, TV-32, TV-60 | TV-12, TV-31, TV-32, TV-60 | Planned |
| BR-10 | SR-16, SR-17, SR-20 | US-12, US-13 | UML-02, UML-05 | TV-07, TV-35, TV-53 | TV-07, TV-35, TV-53 | Planned |
| BR-11 | SR-04–09, SR-11–14, SR-18, SR-19 | US-03–US-11 | UML-01, UML-02, UML-03, UML-04, UML-05 | TV-33, TV-40, TV-45 | TV-33, TV-40, TV-42, TV-45 | Planned |
| BR-12 | SR-05–14, SR-18–20, SR-23 | US-02–US-11, US-13 | UML-02, UML-03, UML-04, UML-05 | TV-10, TV-11, TV-34, TV-45 | TV-10, TV-11, TV-12, TV-34, TV-45, TV-55 | Planned |
| BR-13 | SR-03 | US-03 | UML-02, UML-05 | TV-23–26 | TV-23, TV-24, TV-25, TV-26 | Planned |
| BR-14 | SR-03 | US-03 | UML-02, UML-05 | TV-13, TV-14, TV-27, TV-28 | TV-13, TV-14, TV-27, TV-28 | Planned |
| BR-15 | SR-12 | US-09 | UML-02, UML-05 | TV-04, TV-05, TV-51 | TV-04, TV-05, TV-51 | Planned |
| BR-16 | SR-09, SR-10, SR-14, SR-18 | US-07, US-11 | UML-02, UML-04, UML-05 | TV-08, TV-09, TV-38, TV-54 | TV-08, TV-09, TV-37, TV-38, TV-54 | Planned |
| BR-17 | SR-04, SR-07–09, SR-14, SR-15, SR-17 | US-03, US-05–US-07, US-11, US-12 | UML-02, UML-03, UML-04, UML-05 | TV-22, TV-36, TV-46 | TV-22, TV-36, TV-46 | Planned |
| BR-18 | SR-11, SR-14, SR-17 | US-08, US-11, US-12 | UML-02, UML-04, UML-05 | TV-06, TV-35, TV-37, TV-52 | TV-06, TV-35, TV-37, TV-52 | Planned |
| BR-19 | SR-03, SR-06 | US-03, US-05 | UML-02, UML-05 | TV-17, TV-50 | TV-17 | Planned |
| BR-20 | SR-04, SR-07, SR-20, SR-21 | US-03, US-05, US-13, US-14 | UML-02, UML-05 | TV-18, TV-29, TV-47 | TV-18, TV-47 | Planned |
| BR-21 | SR-05, SR-16, SR-17, SR-20 | US-04, US-12, US-13 | UML-02, UML-05 | TV-20, TV-58 | TV-20, TV-58 | Planned |
| BR-22 | SR-03, SR-07 | US-03, US-05 | UML-02, UML-05 | TV-15, TV-16, TV-48, TV-49 | TV-15, TV-16, TV-48, TV-49 | Planned |

## 7. Scenario and Verification Planning

The existing operational scenarios, assignment and reopening
form-based specifications, reopening decision table and boundary
cases remain the initial verification design.

Priority verification areas include:

- Valid and unauthorized ticket operations.
- Technician eligibility and single assignment.
- Controlled lifecycle transitions.
- Resolution note validation boundaries.
- Initial response deadline boundaries.
- Reopening at exactly 72 elapsed hours and after expiry.
- Concurrent assignment, closure and reopening operations.
- Atomic ticket and audit history persistence.

The supplied review does not constitute acceptance test execution.

Detailed scenario and decision-table semantic review remains subject
to technical review and resolution of recorded findings.

## 8. Structural Verification Results

The document generation process checks the following inventories
and mapping counts. Successful generation requires every check
to pass before the document is written.

| Verification Item | Expected and Observed Count |
|---|---:|
| User Requirements | 8 |
| System Requirements | 23 |
| Non-Functional Requirements | 6 |
| Total Unique Product Requirements | 37 |
| Unique Product Acceptance Criteria | 224 |
| Business Rule RTM Rows | 22 |
| Product Requirement RTM Rows | 37 |
| Stakeholder Needs | 12 |
| Business Rule Verification Candidates | 60 |
| Acceptance Test Candidates | 5 |
| Non-Functional Verification Candidates | 6 |
| UML Model Mappings | 5 |

These are document structure and inventory checks, not independent
semantic tests, product TDD cycles or runtime test coverage.

## 9. Requirements Baseline Candidate

| Attribute | Value |
|---|---|
| Candidate Identifier | CIHD-RB-01 |
| Initial SRS Version | Draft 1.1 |
| UML Specification Version | Draft 1.0 |
| Product Scope | Existing initial MVP |
| Requirement Changes | None |
| Business Rule Changes | None |
| UML Model Changes | None |
| Approval Authority | Pending confirmation |
| Independent Review Verification | Feedback received; role and materials author-confirmed; provenance limitations remain |
| Formal Baseline Approval | Pending |
| Approval Evidence | Not available |

The pinned source revision identifies the technical baseline candidate.
Version control integration is not equivalent to formal approval.

The following source files identify the candidate specification.

| Source Document | Git Blob SHA |
|---|---|
| [stakeholder-analysis.md](stakeholder-analysis.md) | 61282901ee1c7cb5273f56be1d89c31d2a69dc15 |
| [requirements-elicitation.md](requirements-elicitation.md) | 749894be2443f0005ace784e1de01327bfb8a1f0 |
| [business-rules.md](business-rules.md) | ac184e11e794aae3a081d0fb1c2a1358a400bfe3 |
| [user-system-requirements.md](user-system-requirements.md) | d4c9b8ac6c59914222015718a4812f55945a1354 |
| [non-functional-requirements.md](non-functional-requirements.md) | 192ca8e3bee8c20c1e339e96e8fb7eed97943581 |
| [requirements-prioritization-and-backlog.md](requirements-prioritization-and-backlog.md) | 838e6a391f0d7d55987507966b88a148595e64ac |
| [solution-architecture.md](solution-architecture.md) | cac8b59bb3593667cc5dadcfc75dba6a68c05ece |
| [software-requirements-specification.md](software-requirements-specification.md) | 519e16b6121f6a559fec8d3e7395bb0ae2ad655f |
| [uml-system-models.md](uml-system-models.md) | 044e554f9bf9a5a7b8948ac8d58700b06627999c |

## 10. Change Management Readiness

The existing change management process in CIHD-DOC-007 and
CIHD-DOC-013 Section 25 remains applicable.

Retain the initial response and closure policies until their baseline
behavior has been implemented and verified.

| Candidate | Proposed Evolution | Current Status |
|---|---|---|
| CHG-CAND-01 | Priority-based SLA and controlled escalation | Not approved or implemented |
| CHG-CAND-02 | Automatic ticket closure | Not approved or implemented |

Subsequent approved changes shall identify the actual requester,
reason, affected requirements, impact, decision, implementation
revision and regression verification evidence.

No completed post-baseline requirement change is claimed.

## 11. Remaining Completion Conditions

- Retain original feedback and resolve outstanding provenance limitations.
- Complete technical review of the RTM and validation findings.
- Obtain valid baseline approval and acceptance of outstanding limitations.
- Preserve original review evidence.
- Complete required repository integration, CI and post-merge checks.
- Record verified Jira completion evidence.

## 12. AI Assistance Record

AI assistance supported review feedback summarization, proposed
scope dispositions, traceability extraction, document generation
and structural validation scripting.

The project author is responsible for reviewing the generated
content, confirming the source evidence and approving applicable
scope decisions.

AI assistance is not independent human review.

## 13. References

- Software Engineering Semester Project Guidelines, Sections 2-4.
- CIHD-DOC-004 - Business Rules Specification.
- CIHD-DOC-005 - User and System Requirements Specification.
- CIHD-DOC-006 - Non-Functional Requirements Specification.
- CIHD-DOC-007 - Requirements Prioritization and Initial Product Backlog.
- CIHD-DOC-013 - Software Requirements Specification, Draft v1.1.
- CIHD-DOC-014 - UML System Models, Draft v1.0.
- CIHD-15 independent reviewer feedback supplied by the project author.

## 14. CIHD-16 - Detailed Semantic Validation

### 14.1 Review Context

| Attribute | Value |
|---|---|
| Related Work Item | CIHD-16 |
| Planned Start | 2026-11-29 |
| Planned Completion | 2026-11-29 |
| Source Revision | bd8fde84dc658fc09b0f548214054d4f3e97b860 |
| Review Type | AI-assisted technical requirements inspection |
| Document Revision | 1.1 |
| Baseline Identifier | CIHD-RB-01 |
| Formal Approval | Approved for initial academic MVP; author-attested verbal approval |

The previous CIHD-15 records are retained as historical
validation and integration checkpoints.

CIHD-16 evaluates the remaining validation and approval scope.
No normative requirement, business rule or UML model is modified
by this document revision.

### 14.2 Evaluation Criteria

Each requirement is evaluated against the seven quality
criteria specified in SRS Section 27.2.

- V: Validity within documented stakeholder needs and MVP scope.
- C: Consistency with related requirements and business rules.
- Co: Completeness within the defined requirement scope.
- R: Realism within the selected architecture and resources.
- Ve: Verifiability through observable outcomes.
- Cl: Comprehensibility of the specified behavior.
- T: Traceability to source and verification records.

Assessment notation:

- S: Supported within the inspected specification.
- L: Identified limitation or outstanding clarification.
- P: Further confirmation or execution evidence required.

Validity assessments are technical assessments of documented
needs, not independent stakeholder approval.

Realism assessments establish plausible design feasibility,
not demonstrated implementation feasibility.

All product verification candidates remain unexecuted unless
separately supported by actual execution evidence.

### 14.3 Requirement-Level Quality Assessment

| Requirement | V | C | Co | R | Ve | Cl | T | Technical Assessment and Disposition |
|---|---|---|---|---|---|---|---|---|
| UR-01 | S | S | S | P | S | S | S | Role-scoped access supported by SR-01, SR-02 and SR-23; authentication verification mapping addressed below. |
| UR-02 | S | S | S | P | S | S | S | Valid submission, unique ID, Open status and Medium priority align with SR-03, SR-04 and BR-01-03. |
| UR-03 | S | S | S | P | S | S | S | Ownership, detail retrieval and retained history align with SR-02, SR-05 and SR-18. |
| UR-04 | S | L | L | P | S | L | S | Assignment is defined; exceptional Resolved recovery remains subject to CLR-01. |
| UR-05 | S | S | S | P | S | S | S | Category, impact and priority remain distinct; coordinator authority is preserved. |
| UR-06 | S | S | S | P | S | S | S | Assigned technician access, start-work and resolution align with SR-11 and SR-12. |
| UR-07 | S | L | L | P | S | L | S | Ownership, closure and inclusive reopening defined; CLR-01 and elapsed-time interpretation retained. |
| UR-08 | L | S | S | P | S | S | S | Dashboard and deadline monitoring are coherent; uniform initial SLA remains an operational concern raised in IRF-04. |
| SR-01 | S | S | S | P | S | S | L | Local authentication and active supported account checks are explicit; TV-43 alone is insufficient; SEC-01-04, SEC-15 and SEC-18 provide supplementary planned verification. |
| SR-02 | S | S | S | P | S | S | S | Requester ownership, technician assignment and coordinator access match SRS Section 14 and UML-01. |
| SR-03 | S | S | S | P | S | S | S | Server-side trimmed title, description and location boundaries and supported domain values are explicit. |
| SR-04 | S | S | S | P | S | S | S | Creation defaults, ownership, timestamps, initial version and creation history align with BR-03 and SR-18. |
| SR-05 | S | S | S | P | S | S | S | Authorized lists, persisted details and empty-state behavior are observable and consistent with SR-02. |
| SR-06 | S | S | S | P | S | S | S | Six categories and coordinator-controlled unresolved-state modification align with BR-04 and BR-19. |
| SR-07 | S | S | S | P | S | S | S | Four priorities; coordinator-only changes preserve deadline; impact does not determine priority automatically. |
| SR-08 | S | S | S | P | S | S | S | Initial assignment guards, single assignee, concurrency and original deadline match FS-01 and UML-03. |
| SR-09 | L | L | L | P | S | L | S | Standard reassignment and inactive-assignee recovery are explicit; role-ineligible Resolved recovery is not authorized by the existing rule. |
| SR-10 | S | S | S | P | S | S | S | Five existing-state transitions and terminal Closed state align with BR-07 and UML-05. |
| SR-11 | S | S | S | P | S | S | S | Assigned active technician starts work; first response is recorded once under BR-18. |
| SR-12 | S | S | L | P | S | S | S | Minimum 20 non-whitespace characters and new resolution timestamp are explicit; CLR-02 remains a technical input-size consideration. |
| SR-13 | S | S | S | P | S | S | S | Active owner closes a Resolved ticket; no automatic closure; prior resolution data preserved. |
| SR-14 | S | L | L | P | S | L | S | Ownership, eligible assignee, current version and inclusive 0-72 elapsed-hour guards align with BR-16; CLR-01 remains open. Same-issue intent is not automatically diagnosable. |
| SR-15 | L | S | S | P | S | S | S | Creation plus 24 elapsed hours is deterministic and preserved; IRF-04 proposes a future controlled SLA change. |
| SR-16 | S | S | S | P | S | S | S | Strictly-after-deadline calculation and no response prerequisite preserve lifecycle state and stored data. |
| SR-17 | S | S | S | P | S | S | S | On Time includes exact deadline; Late is retained separately from current overdue. |
| SR-18 | S | S | S | P | S | S | S | Significant successful operations retain actor, timestamp and applicable values; ordinary history mutation is prohibited. |
| SR-19 | S | S | S | P | S | S | S | Expected version, exactly-one competing success and atomic ticket/history persistence align with NFR-03 and both sequence models. |
| SR-20 | S | S | S | P | S | S | S | Coordinator-only, read-only counts and overdue list; zero-count behavior is explicit. |
| SR-21 | S | S | S | P | S | S | S | Critical before High; oldest first and stable ID tie-breaker; Resolved and Closed excluded. |
| SR-22 | S | S | S | P | S | S | S | Assigned and In Progress counts only; inactive technicians with active assignments remain visible. |
| SR-23 | S | S | L | P | S | L | S | Rejections preserve data and confidentiality; CLR-03 leaves exact UI and HTTP mappings to implementation. |
| NFR-01 | S | S | S | P | S | S | S | Per-operation p95 <= 2000 ms, unexpected failures < 1%, 20 virtual users, three qualifying runs; NVT-01 pending. |
| NFR-02 | S | S | S | P | S | S | S | Defined security cases, password protection, session invalidation and anti-forgery checks; NVT-02 pending. |
| NFR-03 | S | S | S | P | S | S | S | Eight reliability scenarios with at least ten independent repetitions each; no integrity violations; NVT-03 pending. |
| NFR-04 | S | S | S | P | S | S | S | At least three real participants and fifteen attempts, >=90% success and defined task timing; NVT-04 pending. |
| NFR-05 | S | S | S | P | S | S | S | Defined core logic coverage >=80%, controlled clock, architectural separation and reproducible coverage; NVT-05 pending. |
| NFR-06 | S | S | S | P | S | S | S | Two clean Docker deployments, readiness within 60 seconds, seven smoke tests and persistence after restart; NVT-06 pending. |

The 37 rows constitute item-level technical inspection.
They are not 37 passed product tests or unconditional
requirements approvals.

### 14.4 Business Rule Consistency Assessment

| Rule | Related Requirements | Model Evidence | Assessment |
|---|---|---|---|
| BR-01 | SR-01, SR-02, SR-04 | UML-01, UML-05 | Active Requester and authenticated ownership are consistent. |
| BR-02 | SR-03, SR-04 | UML-02, UML-05 | All mandatory ticket fields are represented; detailed validation remains textual. |
| BR-03 | SR-04, SR-15 | UML-02, UML-05 | Open, Medium, no assignee and original deadline are consistent. |
| BR-04 | SR-06-09 | UML-01, UML-03, UML-05 | Coordinator-controlled classification and assignment retained. |
| BR-05 | SR-08, SR-09, SR-14 | UML-03, UML-04 | Exists, active and Technician role are consistent; recovery limitation recorded under CLR-01. |
| BR-06 | SR-08, SR-09, SR-19 | UML-02, UML-03 | At most one current assignee and version-checked competing assignments. |
| BR-07 | SR-10-14 | UML-05 | Permitted transitions align; Closed is terminal. |
| BR-08 | SR-12 | UML-02, UML-05 | Assigned active technician, valid note and Resolved transition align. |
| BR-09 | SR-13, SR-14 | UML-01, UML-04, UML-05 | Active authenticated ticket owner controls closure and reopening. |
| BR-10 | SR-16, SR-17 | UML-02, UML-05 | No response and strictly later than deadline; derived flag. |
| BR-11 | SR-18, SR-19 | UML-02-05 | Actor, timestamp, values and atomic history persistence align. |
| BR-12 | SR-19, SR-23 | UML-03-05 | Stale, invalid and unauthorized requests do not commit successful changes. |
| BR-13 | SR-03 | UML-02 | Trimmed title length 5-100 inclusive. |
| BR-14 | SR-03 | UML-02 | Trimmed description length 20-2000 inclusive. |
| BR-15 | SR-12 | UML-02, UML-05 | At least 20 non-whitespace characters; new note after reopening. CLR-02 retained. |
| BR-16 | SR-09, SR-14 | UML-04, UML-05 | Inclusive 0-72 elapsed-hour guard; role-ineligible recovery gap remains open. |
| BR-17 | SR-04, SR-15 | UML-02, UML-03, UML-04, UML-05 | Original 24-hour deadline preserved. IRF-04 remains a controlled change candidate. |
| BR-18 | SR-11, SR-17 | UML-02, UML-04, UML-05 | First response recorded once and preserved; exact deadline is On Time. |
| BR-19 | SR-03, SR-06 | UML-01, UML-02 | Six category values and coordinator-controlled changes align. |
| BR-20 | SR-04, SR-07, SR-21 | UML-01, UML-02 | Four priorities and Medium creation default; no automatic impact-based priority. |
| BR-21 | SR-16, SR-20 | UML-01, UML-02, UML-05 | Overdue remains independent of lifecycle and dashboard refresh does not mutate tickets. |
| BR-22 | SR-03, SR-04 | UML-02 | Location length 1-200 and three supported impact values are consistent. |

The five editable UML sources were inspected against the
applicable textual rules. Conceptual models do not replace
operation-specific guards, complete acceptance criteria,
physical persistence design or executed tests.

### 14.5 Scenario and Operation Walkthrough

| Artifact | Semantic Assessment | Follow-Up |
|---|---|---|
| EL-SC-01 | Active requester, mandatory fields, Open/Medium defaults and deadline align with SR-03-04 and SR-15. | Verify creation and history atomically; include invalid and boundary inputs. |
| EL-SC-02 | Coordinator prioritization, assignment and competing updates align with SR-07-09 and SR-19. | Use the current version after any preceding successful priority change. |
| EL-SC-03 | Start work, resolution, closure and reopening align with SR-11-14. | Preserve first response and prior history; CLR-01 recovery limitation remains. |
| EL-SC-04 | Unauthorized, invalid and stale requests are rejected without data changes or restricted disclosure. | Verify logical errors and persistence invariants under SR-23. |
| EL-SC-05 | Dashboard counts, overdue boundaries and historical response classification align with SR-15-17 and SR-20-22. | Verify zero counts, stable priority ordering, workload and read-only behavior. |
| FS-01 | Assignment actor, state, eligibility, version and deadline postconditions align with UML-03. | Cover competing assignments and history persistence failure. |
| FS-02 | Ownership, timing, eligibility and version guards align with UML-04. | Failure list names inactive assignee; SR-14 and BR-16 also reject role-ineligible assignees. |
| DT-01 | Seven reduced first-failure rules cover six Boolean guards; success requires all guards. | Preserve source-specific DT identifiers and test atomic persistence conflicts separately. |

### 14.6 Boundary and Concurrency Assessment

| Area | Required Behavior | Planned Verification |
|---|---|---|
| Title | 4 reject; 5 and 100 accept; 101 reject after trimming | TV-23-26 |
| Description | 19 reject; 20 and 2000 accept; 2001 reject | TV-13-14, TV-27-28 |
| Location | 0 reject; 1 and 200 accept; 201 reject | TV-15, TV-48-49; include explicit lower-bound case |
| Resolution note | 19 non-whitespace reject; 20 satisfies length condition | TV-04-05, TV-51 |
| Mandatory fields | Missing, whitespace-only and unsupported values rejected | TV-15-17, TV-41, TV-50; include unsupported impact |
| Technician eligibility | Nonexistent, inactive or incorrect-role account rejected | TV-03, TV-21; include nonexistent account |
| Initial response | Creation plus exactly 24 elapsed hours | TV-46 |
| Overdue | Before and at deadline false; after deadline true if unanswered | TV-07, TV-53; include immediately-before case |
| Response outcome | At deadline On Time; after deadline Late | TV-06, TV-35, TV-52 |
| Reopening | Negative elapsed invalid; zero and 72 hours inclusive valid; later invalid | TV-08-09 and DT-04; include zero and negative elapsed cases |
| Repeated resolution | Latest resolution establishes new reopening window | TV-54 |
| Competing assignments | Exactly one otherwise valid version-conflicting operation succeeds | TV-10 |
| Competing close/reopen | Exactly one operation succeeds against original version | TV-11 |
| Atomic history | Required history write failure rolls back ticket modification | TV-45 |
| Authorization | Role, active status, ownership and assignment enforced server-side | SEC-01-12, SEC-15, SEC-17-18 |

Time-dependent tests shall use a controlled clock and the
full supported timestamp precision. Listed cases are planned,
not execution results.

### 14.7 Independent Review Evidence Inspection

| Attribute | Result |
|---|---|
| Evidence File | independent_requirements_review.txt |
| Jira Evidence Location | CIHD-15, attachment 10087 |
| Inspected Copy | Author-supplied file |
| File Size | 6280 bytes |
| SHA-256 | db3ad10578470777b038d24a783c28f6f07ec96af5f52ba9110bc719c11b6972 |
| Reviewer | Gorkem Ocal |
| Role | Simulated Client - Help Desk Coordinator |
| Reviewed Materials | Five UML diagrams and requirements summary |
| Responses Present | 5 of 5 |
| Finding Consistency | IRF-01 through IRF-10 supported by the supplied text |
| Exact Meeting Date and Reviewed Revision | Not established in the inspected file |
| Conditional Operational Acceptance | Separately reported by project author |
| Formal Baseline Approval | Not present in the inspected file |

The inspected file size matches the Jira attachment metadata.
The Jira attachment bytes were not independently downloaded
and compared.

The reviewer explicitly proposed priority-dependent SLA targets
and recovery after loss of Technician role eligibility.

The author retains the initial scope. This is distinct from
formal approval by the appropriate authority.

No independent PR approval is inferred from this feedback.

### 14.8 Remaining Findings and Dispositions

| Finding | Disposition |
|---|---|
| CLR-01 / RVF-01 | Accepted known MVP limitation by the designated simulated client representative, as reported by the author. Existing recovery authorization remains unchanged. |
| CLR-02 | Preserve the existing minimum resolution note length. Technical request-size constraints require separate evaluation. |
| CLR-03 | Refine HTTP and UI error mappings during implementation without changing logical outcomes. |
| CLR-04 | Six measurable NFRs are specified; actual measurements remain pending. |
| CLR-05 / RVF-05 | Original feedback inspected. Verbal baseline approval is author-attested. Earlier independent review chronology and exact reviewed revision remain unconfirmed. |
| RVF-02 | Keep contextual DT identifiers. |
| RVF-04 | Synchronize authoritative source specifications when normative changes are approved. |
| VF-01 | Supplement SR-01 verification mapping with SEC-01-04, SEC-15 and SEC-18. These existing planned security cases cover the identified authentication verification gap. |
| VF-02 | Preserve 72 elapsed hours, including weekends; do not interpret as three working days. |
| SVF-01 | FS-02 failure-condition wording is narrower than the general eligibility guard. Apply SR-14 and BR-16 as authoritative. |
| SVF-02 | Supplement planned verification with the boundary and eligibility cases identified in Section 14.6. |
| IRF-04 | Uniform 24-hour policy accepted for the initial MVP; priority-dependent SLA remains a future controlled change. |

### 14.9 Requirements Baseline Approval Record

| Attribute | Value |
|---|---|
| Baseline Identifier | CIHD-RB-01 |
| Baseline Status | Approved for initial academic MVP |
| Approval Authority | Görkem Öcal |
| Authority Role | Simulated Client Representative |
| Authority Designation | Explicitly confirmed by project author |
| Approval Method | Verbal approval, attested by project author |
| Actual Approval Date | 2026-12-08 |
| Author Review | Completed, 5 of 5 items, author-reported |
| Approval Scope | Initial academic MVP under documented limitations |
| Requirements Source Revision | 84db253d6ba76542581b4c3fb0c3060bdc6e3726 |
| Technical Inspection Revision | bd8fde84dc658fc09b0f548214054d4f3e97b860 |
| SRS Version | 1.1 |
| UML Specification Version | 1.0 |
| Validation Document Version | 1.1 |
| Formal Product Requirements | 37 |
| Business Rules | 22 |
| Product Acceptance Criteria | 224 |
| Normative Requirement Changes | None |
| Normative Business Rule Changes | None |
| UML Model Changes | None |

#### Approved Baseline Decisions

| Decision | Disposition |
|---|---|
| BD-01 | Retain the initial uniform 24-hour response deadline. |
| BD-02 | Defer priority-dependent SLA to subsequent controlled requirements change management. |
| BD-03 | Accept CLR-01 as a known initial MVP limitation without introducing new recovery authorization. |
| BD-04 | Interpret the reopening period as 72 elapsed hours, including weekends. |
| BD-05 | Approve the existing requirements and UML models as the initial MVP development baseline under the documented conditions. |

#### Approval Authority and Evidence Boundary

CIHD-DOC-002 Section 9 assigns operational requirements
validation to the Help Desk Coordinator and service-level
policy definition to the IT Department Manager.

For this academic simulated-client project, the author
explicitly designated Görkem Öcal as the representative
authorized to approve the initial MVP baseline.

The author reports that the representative accepted all
proposed baseline decisions verbally on 2026-12-08.

This is an author-attested verbal approval record.
It is not a signed approval, independently authenticated
communication or real institutional authorization.

The earlier independent review evidence remains unchanged.
Its exact review date and reviewed revision are not established
by the available original feedback file.

Evidence records:

- CIHD-15: independent_requirements_review.txt.
- CIHD-16: Baseline Decision - Author-Reported Acceptance.
- CIHD-16: Author Review and Baseline Approval Evidence.
- Jira work item: https://kadiraltintas.atlassian.net/browse/CIHD-16
- Approval evidence comment: https://kadiraltintas.atlassian.net/browse/CIHD-16?focusedCommentId=10021

The approval date is recorded solely as actual approval evidence.
The original planned schedule remains unchanged.

#### Baseline Control

The approved specification content is identified through the
source revision and Git blob register in Section 9.

Sections 1-13 retain the historical CIHD-15 validation and
baseline candidate records. Their pending approval statements
are superseded for the current baseline by Section 14.9.

The pinned SRS, source specifications and UML revisions retain
their historical document metadata. This approval record
establishes the effective baseline status of the identified
content without rewriting historical source snapshots.

Subsequent normative changes shall follow the requirements
change management procedure defined in SRS Section 25.

#### Accepted Limitations and Outstanding Activities

- CLR-01 remains an accepted technical limitation, not a corrected defect.
- CLR-02 remains a technical request-size consideration.
- CLR-03 remains an implementation-level error presentation decision.
- Earlier independent review provenance limitations remain recorded.
- Product implementation and product-specific TDD remain pending.
- Product acceptance tests and NFR verification remain unexecuted.
- Future requirements changes require genuine change control.

### 14.10 CIHD-16 Acceptance Criteria Checkpoint

| Criterion | Status |
|---|---|
| AC-01 | Item-level requirements assessment reviewed by author |
| AC-02 | Business rule and UML consistency assessment reviewed; CLR-01 limitation retained |
| AC-03 | Scenario, form, decision table and boundary assessment reviewed |
| AC-04 | Independent feedback inspected; provenance limitations explicitly retained |
| AC-05 | CLR-01 accepted as known MVP limitation through author-attested approval |
| AC-06 | CIHD-RB-01 approved within academic simulated-client scope; verbal evidence recorded |
| AC-07 | Normative scope preserved; final repository verification required |
| AC-08 | Repository integration, CI and post-merge closure evidence pending |

### 14.11 Final Author Review and Assistance Record

The project author confirmed completion of the following
five review activities:

1. Review of the 37 requirement assessments.
2. Review of the 22 business rule assessments.
3. Review of scenario, form-based and decision table assessments.
4. Review of findings and clarification dispositions.
5. Designation of the simulated client baseline approval authority.

The author reported acceptance of the reviewed technical
documentation and confirmed the verbal approval decision.

AI assistance supported semantic inspection, assessment
matrix preparation, approval record drafting and verification
script generation.

AI assistance does not constitute independent human review.

No product implementation, product-specific TDD completion,
executed acceptance testing or measured NFR compliance is
claimed by the baseline approval record.
