# NVT-04 · Task-based usability evaluation

**Initial evaluation and P01 follow-up** · [CIHD-40](https://kadiraltintas.atlassian.net/browse/CIHD-40) · [DOC-006 §5.4](https://github.com/kdraltntas/Campus-IT-HelpDesk/blob/9ed6d5440b8b382e27d2a2f73609e06d31be1ed6/docs/non-functional-requirements.md#54-nfr-04--usability) · [Tested build](https://github.com/kdraltntas/Campus-IT-HelpDesk/blob/9ed6d5440b8b382e27d2a2f73609e06d31be1ed6/README.md)

**Participants met all success criteria in at least 14 of 15 initial attempts (93.33%).** The evaluation met the 90% target. The remaining task was completed, but its individual time could not be verified. No failure was confirmed. All three participants wanted clearer feedback after completing an action.

[Initial attempts](#initial-attempt-records) · [Repeat timings](#follow-up-measurements-for-p01) · [Improvement plan](#improvement-plan) · [Acceptance assessment](#acceptance-assessment)

## Initial participants and method

On 2026-12-15, three participants each attempted five tasks in Chrome 158.0.8127.108 on Windows. The moderator recorded consent, a participant code and a debrief for each role. The local HTTPS deployment used Release revision `9ed6d5440b8b382e27d2a2f73609e06d31be1ed6`, synthetic accounts and a separate SQLite database. The technical rehearsal used a different database and contributes no participant results.

| Code | Role | Timing entries | Passes in export | Verified passes | Timing unverified |
| --- | --- | ---: | ---: | ---: | --- |
| P01 | Requester | 3 separate + 1 combined | 4 | 4 | UX-01 |
| P02 | Technician | 5 | 5 | 5 | — |
| P03 | Coordinator | 5 | 4 | 5 | — |

**Scoring.** [DOC-006 §5.4](../../docs/non-functional-requirements.md#54-nfr-04--usability) requires a completed objective, correct application behavior, time within the task limit, no direct assistance and no unresolved blocker. A participant may correct a mistake independently. Three cumulative form exports contained 4, 9 and 14 timing entries. The earlier entries were unchanged, so the final export supplied each task once. Recalculation reproduced 13 passes and two unscored rows. The moderator clarified the following entries.

- **UX-01 and UX-02.** P01 signed in and reached personal tickets without help. The observation was entered under UX-02 with the new ticket ID. The 73.47 seconds covered both tasks. This puts ticket creation within its 120-second limit but leaves the 60-second sign-in limit unverified.
- **UX-11.** The moderator confirmed that P03 reached the operational dashboard. The form had a blank objective field, a time of 2.98 seconds and positive evidence for the other conditions. Counting this attempt brings the verified total to 14. The recorded time is unchanged.

## Initial attempt records

Times are in seconds. **Export** shows the original score. **Assessment** includes the clarifications. The combined duration appears once. A blank observation does not establish the absence of difficulties. Database checks corroborate stored changes but cannot establish a page visit, a spoken answer or elapsed time.

| Task | Code | Objective | Time entered | Limit | Export | Assessment | Evidence and limitations |
| --- | --- | --- | ---: | ---: | --- | --- | --- |
| UX-01 | P01 | Sign in and reach personal tickets | — | 60 | Unscored | Completed, timing unverified | The moderator confirmed the objective. The note under UX-02 records unaided access to personal tickets. The combined interval does not resolve the 60-second limit. |
| UX-02 | P01 | Create a valid ticket | 73.47 | 120 | Pass | Pass | The combined UX-01 and UX-02 interval is an upper bound for creation. The new ticket ID matches the session database. P01 hesitated over Location. |
| UX-03 | P01 | Find the earlier ticket and identify its status | 6.55 | 60 | Pass | Pass | The library printer ticket was Open. The moderator recorded success. |
| UX-04 | P01 | Close a resolved ticket | 8.53 | 60 | Pass | Pass | History shows the requester closed the email ticket. |
| UX-05 | P01 | Reopen a resolved ticket | 10.15 | 60 | Pass | Pass | History shows the requester reopened the projector ticket. It returned to In Progress. |
| UX-06 | P02 | Sign in and find assigned tickets | 5.59 | 60 | Pass | Pass | Moderator recorded success. |
| UX-07 | P02 | Identify the issue and its location | 23.00 | 60 | Pass | Pass | Moderator recorded success. The participant’s exact spoken answer was not transcribed. |
| UX-08 | P02 | Start work | 9.37 | 60 | Pass | Pass | History shows work started on the monitor ticket. |
| UX-09 | P02 | Correct an invalid resolution note | 46.29 | 90 | Pass | Pass | P02 reported using browser Back after the expected short-note rejection. A valid note and resolution were persisted. |
| UX-10 | P02 | Resolve a second ticket | 24.23 | 120 | Pass | Pass | History confirms resolution and a saved note for the scanner ticket. |
| UX-11 | P03 | Sign in and reach Operations Dashboard | 2.98 | 60 | Unscored | Pass | The moderator confirmed the objective after export. P03 reported hesitation finding the dashboard. |
| UX-12 | P03 | Identify and change priority | 14.03 | 60 | Pass | Pass | Priority changed from Medium to High. The deadline also changed. |
| UX-13 | P03 | Assign a technician | 15.95 | 60 | Pass | Pass | The previously unassigned smartboard ticket is Assigned to A. |
| UX-14 | P03 | Reassign a ticket | 16.81 | 90 | Pass | Pass | The VPN ticket moved from A to B. |
| UX-15 | P03 | Identify overdue work and interpret workload | 29.77 | 60 | Pass | Pass | Moderator recorded success. Session state supports one overdue ticket and active counts of A 4 and B 1 at evaluation time. The exact spoken answer was not transcribed. |

The baseline contained 11 tickets. The read-only comparison after the initial evaluation found 12 tickets and 13 additional history entries supporting nine tasks with persisted changes. The Critical fixture had a synthetic creation time to make it overdue at the session. Its age does not measure participant activity.

## Follow-up measurements for P01

The moderator reported that P01 repeated both tasks in the same environment using the same procedure. These separate timings supplement AC-NFR-04-05. They do not change the original score or establish the missing initial time.

| Repeat task | Objective | Reported time | Limit | Timing result |
| --- | --- | ---: | ---: | --- |
| P01 · UX-01 | Sign in and view personal tickets | 5 s | 60 s | Within limit |
| P01 · UX-02 | Create a ticket | 30 s | 120 s | Within limit |

**Evidence limitation.** The prepared database still contained 12 tickets and only one creation after fixture setup when checked again. The moderator reported the second creation, but the database did not corroborate it. The reason is unknown. The repeat has no separate date, assistance record or error observations. No conclusion about improvement can be drawn from these two timings.

## Improvement plan

The findings below summarize participant feedback translated from Turkish. The proposed order reflects the interruption to the task and how many roles encountered the issue. Implementation and evaluation of these recommendations are separate work.

### 1. Keep people in the task and confirm the result

**U-01 · Recover from an invalid resolution note (P02, UX-09).** P02 had to use browser Back after submitting a short note. The [resolution handler](https://github.com/kdraltntas/Campus-IT-HelpDesk/blob/9ed6d5440b8b382e27d2a2f73609e06d31be1ed6/src/CampusITHelpDesk.Web/Pages/Tickets/Resolve.cshtml.cs) returns a plain validation response. For a short note, show the error beside the field, preserve the entered text and move focus to the error or affected field. Explain that spaces do not count toward the 20-character minimum.

- Keep the server-side rule, HTTP 400 response and existing authorization, antiforgery and version checks. Do not expose ticket data when access has changed.
- Verify that the rejected submission leaves the ticket and history unchanged. Have a technician correct the note without browser Back and complete UX-09 within 90 seconds. Check for one successful resolution.

**U-02 · Make the outcome visible (all roles, including UX-02, UX-10 and UX-13).** P01 reported scrolling to find confirmation. P02 relied on text and P03 searched for changed values. Put a concise, persistent confirmation near the top of the destination page. Name the action and the resulting status or ticket ID. Pair text with a visual cue and announce it to assistive technology. Keep the existing [session-bound creation confirmation](https://github.com/kdraltntas/Campus-IT-HelpDesk/blob/9ed6d5440b8b382e27d2a2f73609e06d31be1ed6/src/CampusITHelpDesk.Web/Pages/Dashboard.cshtml.cs).

- Check creation, resolution, assignment and reassignment. Ask each participant what changed before prompting them to look for a message.
- Verify that a failed action never produces success feedback. Reload the destination and sign in with another account to check that confirmations neither repeat nor cross sessions.

### 2. Clarify location and navigation

**U-03 · Explain Location (P01, UX-02).** P01 hesitated over whether to enter the classroom for a Wi-Fi problem. The [current hint](https://github.com/kdraltntas/Campus-IT-HelpDesk/blob/9ed6d5440b8b382e27d2a2f73609e06d31be1ed6/src/CampusITHelpDesk.Web/Pages/Tickets/Create.cshtml) describes length. Add a concrete example such as “Enter the room where the issue occurs, e.g. B-204, or describe your remote setup.” Retain the length constraint. Repeat the Wi-Fi task and check that the requester supplies the relevant location without help within 120 seconds.

**U-04 · Make Operations Dashboard easier to find (P03, UX-11).** P03 paused to locate the dashboard and questioned the default product name, Home and Privacy links. Add an explicit Coordinator link in [shared navigation](https://github.com/kdraltntas/Campus-IT-HelpDesk/blob/9ed6d5440b8b382e27d2a2f73609e06d31be1ed6/src/CampusITHelpDesk.Web/Pages/Shared/_Layout.cshtml), label the product “Campus IT Help Desk” and keep privacy information in the footer. Retain server-side authorization. Time the complete journey from signed out to the operational view against 60 seconds. Verify that other roles cannot see or open that view.

### 3. Simplify the shared interface

**U-05 · Improve visual hierarchy (all roles).** All three participants wanted a simpler, more polished interface. Start with ticket lists, details and the dashboard. Give the primary action a clear position, use a consistent heading hierarchy and retain text labels for priority and overdue indicators. Check keyboard focus, narrow layouts and legibility without color. Ask each role to identify the next action and explain the ticket status without hints.

### Verification after implementation

Use fresh synthetic records and the same task definitions. Record the tested revision, browser, participant role, date, each task’s start and stop times, assistance, errors and feedback. Treat any repeat as a separate observation. Compare task outcomes with the initial records above and document unresolved issues by finding ID.

## Acceptance assessment

[Effective requirements](../../docs/requirements-validation-and-baseline.md) · UR-02–08 · SR-03–05, SR-06–14 and SR-20–22 · [BR-02, BR-07, BR-09, BR-13–16 and BR-22](../../docs/business-rules.md)

| Criterion | Assessment | Basis |
| --- | --- | --- |
| AC-NFR-04-01 | Met | Three participants completed their role sessions. Each has a consent record, five attempted tasks and a debrief. |
| AC-NFR-04-02 | Met | Fifteen distinct initial attempts are documented across three roles. The first two tasks share a single timing entry. |
| AC-NFR-04-03 | Met | 13 exported passes plus the clarified UX-11 yield 14 verified passes out of 15 attempts (93.33%). UX-01 remains in the denominator with no failure assigned. |
| AC-NFR-04-04 | Met | Creation took at most 73.47 s against 120 s. Assignment took 15.95/60 s, resolution 24.23/120 s and dashboard interpretation 29.77/60 s. |
| AC-NFR-04-05 | Documented with follow-up | The initial session recorded 13 individual times, one combined interval and observed difficulties. P01’s repeat timings of 5 s and 30 s provide separate measurements for the two remaining objectives. The original interval remains unsplit. |
| AC-NFR-04-06 | Met | U-01 through U-05 document the issues and proposed actions. No task was confirmed to have failed. |

## Evidence handling

The three original exports were retained separately and verified by SHA-256. The final export digest is `f7f0582a669e09e2422e88f3be4bbfe48a69bdb4f2b1e0e14681153451a7edd8`. The report uses participant codes and paraphrased feedback. Results apply only to this small role-based evaluation.
