# Campus IT Help Desk
## Requirements Validation, Traceability and Baseline

| Document Information | Value |
|---|---|
| Document ID | CIHD-DOC-015 |
| Related Work Item | CIHD-15 |
| Version | 1.0 |
| Planned Start | 2026-11-28 |
| Planned Completion | 2026-11-29 |
| Methodology | Kanban |
| Status | Draft - baseline candidate |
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
