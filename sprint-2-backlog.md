\# Sprint 2 — Sprint Backlog



\## 1. Sprint Goal



Retrieve tourism data for Gradara from the updated external API,

validate and transform the data, store it in the local database,

and display tourism content to authenticated users.



\## 2. Sprint Information



\- Sprint: 2

\- Duration: 2 weeks (planned)

\- Team: 1 developer

\- Availability: 6 hours/day, 6 days/week

\- Available capacity: 72 hours

\- Estimated workload: 70 hours (preliminary)

\- Status: Done



\## 3. Selected User Story



| ID | User Story | Priority | Story Points | Status |

|---|---|---|---|---|

| US-03 | Tourism Content | 3 | 5 | Done |



\### User Story



As an authenticated user, I want to browse tourism content

for a selected municipality so that I can discover places

and activities.



\### Acceptance Criteria



\- Tourism data is retrieved from the external API.

\- Valid data is stored in the local database.

\- Stored tourism content is displayed in the application.



\## 4. Task Decomposition



\### US-03 — Tourism Content (5 SP)



| Task | Description | Estimated Hours | Status |

|---|---|---:|---|

| T3.1 | Analyse API endpoints, data formats and available content | 6 | Done |

| T3.2 | Design tourism entities and database structure | 8 | Done |

| T3.3 | Implement API data retrieval and pagination | 12 | Done |

| T3.4 | Implement data validation and transformation | 10 | Done |

| T3.5 | Implement local storage and duplicate handling | 8 | Done |

| T3.6 | Implement protected backend endpoints for stored content | 6 | Done |

| T3.7 | Implement React tourism content display | 10 | Done |

| T3.8 | Perform testing, integration checks and documentation | 10 | Done |

| \*\*Total\*\* | | \*\*70\*\* | |



\### T3.6 — Protected Backend Endpoints: Testing Strategy



\*\*Implementation Status:\*\* Done



Implemented JWT-protected endpoints:

\- GET /api/TourismContent

\- GET /api/TourismContent/{id}



\*\*Manual API Testing — Completed\*\*



The endpoints were tested manually using PowerShell

and curl, following the official .NET slides (15/43).



Verified scenarios:

\- GET all without JWT: 401 Unauthorized.

\- GET all with valid JWT: 200 OK.

\- GET by ID without JWT: 401 Unauthorized.

\- GET by nonexistent ID with valid JWT: 404 Not Found.



\*\*Automated Testing — Completed during T3.8\*\*



Five NUnit integration tests were implemented using

WebApplicationFactory and an isolated SQLite in-memory database.



Verified scenarios:

\- GET all without JWT: 401 Unauthorized.

\- GET all with valid JWT: 200 OK.

\- GET by ID without JWT: 401 Unauthorized.

\- GET by nonexistent ID with valid JWT: 404 Not Found.

\- GET by existing ID with valid JWT: 200 OK, with correct content.



All five integration tests passed.



The tests use isolated data to ensure repeatability

and support regression testing.



US-03  was completed after React integration, automated

testing and all Definition of Done criteria were verified.



\## 5. Effort Estimation



Estimation method: Relative Estimation supported by

Task Decomposition and Points-to-Hours Approximation.



\- Reference User Story: US-02 = 2 Story Points

\- Reference estimated effort: 28 hours

\- Preliminary approximation: 14 hours per Story Point

\- US-03 estimated complexity: 5 Story Points

\- Preliminary estimated effort: 70 hours



Story Points represent relative complexity and uncertainty,

not a fixed number of hours.



The task estimates are initial planning assumptions and

may be revised based on actual progress.



\## 6. Sprint Capacity



\- Daily availability: 6 hours

\- Weekly availability: 36 hours

\- Planned Sprint duration: 2 weeks

\- Total available capacity: 72 hours

\- Estimated workload: 70 hours

\- Capacity buffer: 2 hours



The limited buffer requires careful monitoring of risks

and remaining work.





\## 7. External API



\- Municipality: Gradara

\- API: https://apipublic.eppoi.io

\- Documentation: https://apipublic.eppoi.io/scalar/



The ingestion implementation supports four tourism categories:

\- cultural-institutes-or-sites

\- public-events

\- paths

\- articles



The latest verified import retrieved 32 tourism records

for Gradara across the four categories.



The external API supports municipality filtering and pagination.

Retrieved records are validated, transformed and stored locally.



\## 8. Risk Planning



\### Risk Assessment Method



Risks are evaluated using a 4x4 Risk Matrix.



\- Probability: 1 (Very Low) to 4 (Very High).

\- Impact: 1 (Minor) to 4 (Critical).

\- Risk Exposure = Probability x Impact.

\- Low Risk: 1-4.

\- Medium Risk: 5-9.

\- High Risk: 10-16.



All assessments are preliminary and will be reviewed

during Sprint Monitoring.



\### Risk Register



| ID | Risk | Probability | Impact | Exposure | Level |

|---|---|---:|---:|---:|---|

| R1 | External API unavailable or unstable | 3 | 4 | 12 | High |

| R2 | Missing, invalid or complex tourism data | 3 | 3 | 9 | Medium |

| R3 | Pagination or duplicate data handling errors | 2 | 3 | 6 | Medium |

| R4 | Sprint workload exceeds available capacity | 3 | 4 | 12 | High |



\### Risk Response Planning



\#### R1 — External API Availability

\- Mitigation: Verify API availability and response formats early.

\- Contingency: Continue development and testing with previously retrieved sample responses until the API becomes available.

\- Monitoring: Check API availability during ingestion development.



\#### R2 — Data Quality

\- Mitigation: Validate required fields, handle null values and safely process text containing HTML.

\- Contingency: Skip invalid records, log validation failures and preserve valid records.

\- Monitoring: Review validation results and rejected records.



\#### R3 — Pagination and Duplicate Records

\- Mitigation: Use stable external identifiers and test pagination boundaries.

\- Contingency: Correct ingestion logic and repeat the affected import.

\- Monitoring: Compare imported record counts with API results.



\#### R4 — Limited Sprint Capacity

\- Mitigation: Prioritise US-03 acceptance criteria and monitor remaining effort.

\- Contingency: Replan lower-priority implementation details without silently removing acceptance criteria.

\- Monitoring: Review task progress and remaining work regularly.



\### Risk Monitoring



The Risk Register will be reviewed during Sprint execution.



Changes in probability, impact, exposure and response actions

will be documented when new evidence becomes available.





\### Risk Review — 2026-12-07



\*\*R1 — External API Availability\*\*

\- Initial Risk Exposure: 12 (High).

\- Implemented response: HTTP request failures, timeouts and

&#x20; malformed API responses are handled during tourism import.

&#x20; Failures are logged and the import continues with the next category.

\- Verification: An NUnit test simulated HTTP 503 for one

&#x20; category and confirmed successful processing of the other three.

\- Residual risk: A complete API outage can still prevent new

&#x20; content from being imported. Previously stored content remains

&#x20; available through the local database.

\- Assessment: Mitigation verified for HTTP 503.

&#x20; Initial risk values remain unchanged.



\*\*R2 — Data Quality\*\*

\- Initial Risk Exposure: 9 (Medium).

\- Implemented response: Required fields are validated,

&#x20; optional fields are handled safely and HTML descriptions

&#x20; are cleaned before storage.

\- Verification: Four NUnit mapper tests passed.

\- Residual risk: Unexpected changes in the external API

&#x20; data structure may require further adjustments.

\- Assessment: Mitigation verified. Initial risk values

&#x20; remain unchanged.



\*\*R3 — Pagination and Duplicate Records\*\*

\- Initial Risk Exposure: 6 (Medium).

\- Implemented response: Automatic API pagination and

&#x20; duplicate detection based on external identifiers.

\- Verification: API retrieval tests and three NUnit

&#x20; storage tests passed.

\- Residual risk: Future changes in API pagination

&#x20; behaviour may require additional verification.

\- Assessment: Mitigation verified. Initial risk values

&#x20; remain unchanged.



\*\*R4 — Limited Sprint Capacity\*\*

\- Initial Risk Exposure: 12 (High).

\- Observed deviation: Sprint 2 activities continued

&#x20; beyond the initially planned two-week duration.

\- Implemented response: The acceptance criteria were

&#x20; prioritised and task progress was monitored separately

&#x20; from the completion of the User Story.

\- Residual risk: Documentation and Git integration

&#x20; activities are still pending.

\- Assessment: A schedule deviation was identified.

&#x20; Actual working hours were not recorded reliably,

&#x20; so no effort overrun is assumed.



\## 9. Sprint Monitoring



\### Monitoring Strategy



Sprint progress will be monitored by comparing planned

activities with actual progress throughout the Sprint.



The following indicators will be tracked:



\- Task status: To Do, In Progress, Done.

\- Estimated effort versus actual working hours.

\- Remaining effort for incomplete tasks.

\- Completed and remaining Story Points.

\- Schedule deviations and corrective actions.

\- Risk Exposure and changes in the Risk Register.



\### Initial Sprint Baseline



| Indicator | Initial Value |

|---|---|

| Planned User Stories | 1 (US-03) |

| Planned Story Points | 5 |

| Completed Story Points | 0 |

| Remaining Story Points | 5 |

| Estimated Effort | 70 hours |

| Available Capacity | 72 hours |

| Capacity Buffer | 2 hours |



Story Points will be considered completed when US-03

satisfies its acceptance criteria and Definition of Done.



Task progress will be tracked separately to monitor

partial completion during the Sprint.





\### Sprint Progress Update — 2026-12-07



| Indicator | Current Value |

|---|---|

| Completed User Stories | 1 (US-03) |

| Completed Tasks | 8/8 |

| Completed Story Points | 5 |

| Remaining Story Points | 0 |

| US-03 Status | Done |

| Definition of Done | Satisfied |

| Git Integration | PR #8 merged into main |



All 5 Story Points were completed after US-03

satisfied its acceptance criteria and Definition of Done.



The original Sprint baseline remains unchanged.

Actual working hours were not recorded reliably.



\### Planned vs Actual Schedule — Sprint 2



| Date | Planned Activities | Actual Progress | Observation |

|---|---|---|---|

| 2026-11-14 | Sprint Planning and initial API analysis | Defined Sprint Goal, Task Decomposition, estimates, Risk Planning, Monitoring and Definition of Done; selected Gradara | Planning completed and pushed to GitHub. T3.1 remains In Progress. |

| 2026-11-15 | Day 2 - T3.2: Tourism database design | Created TourismContent.cs, updated ApplicationDbContext, generated and applied the AddTourismContent migration | T3.2 completed. Both .NET projects compiled successfully. The migration does not modify the Users table. Actual hours not recorded. |

| 2026-11-17 | Day 3 - T3.1 completion and T3.3 implementation | Completed analysis of four API categories, configured HttpClient, implemented TourismApiService and automatic pagination and added NUnit integration test | T3.1 completed. Backend and test projects compiled successfully. |

| 2026-11-18 | Day 3 - T3.3 verification | Verified live API retrieval: 4/4 NUnit tests passed in both executions, retrieved 29 records in the first execution and 30 in the second | T3.3 completed. Public events increased from 9 to 10 between the two executions. |

| 2026-11-19 | Day 4 - T3.4: Data validation and transformation | Implemented TourismContentMapper with GUID and name validation, optional field handling, HTML description cleaning and 4 NUnit unit tests | T3.4 completed. All 8 NUnit tests passed. Sample records from all four API categories were checked for field compatibility. Actual hours not recorded. |

| 2026-11-24 | Day 5 - T3.5: Local storage and duplicate handling | Implemented TourismContentStorageService with SQLite persistence and duplicate detection; added 3 NUnit tests for new records, duplicates within the same import and records already stored | T3.5 completed. All 11 NUnit tests passed. Actual hours not recorded. |

| 2026-11-30 | Day 6 - T3.6: Protected backend endpoints | Implemented TourismContentController with JWT-protected GET all and GET by ID endpoints; verified HTTP 200, 401 and 404 responses using PowerShell and curl | T3.6 completed. Backend build succeeded. Automated integration tests planned for T3.8. Actual hours not recorded. |

| 2026-12-03 | T3.7 - React tourism content display | Imported 32 Gradara records; implemented automatic content loading, category-based display, high-resolution images and detail pages | T3.7 implementation progressed. Manual frontend checks performed. Actual hours not recorded. |

| 2026-12-04 | T3.7 - UI improvements and integration | Implemented interactive category filtering, selected-category highlighting and All categories navigation; removed manual import and load buttons; committed and pushed changes (873103e) | Frontend implementation progressed. Final testing and Definition of Done verification pending. Actual hours not recorded. |

| 2026-12-07 | T3.7 - Final React integration verification | Verified the complete authenticated user flow: successful login, automatic display of stored Gradara tourism content, filtering across four categories, All categories reset, Read more detail pages and navigation back to the homepage | T3.7 completed (Done). The React interface successfully retrieves and displays tourism content through JWT-protected backend endpoints. Actual hours not recorded. |

| 2026-12-07 | T3.8 - Automated testing and quality verification | Implemented 5 NUnit HTTP integration tests using WebApplicationFactory and isolated SQLite; added API failure handling with logging and continuation across categories, verified by an additional NUnit test simulating HTTP 503. All 17 NUnit tests passed. Backend compilation, frontend ESLint, Vite production build and manual frontend-backend integration checks succeeded | T3.8 testing and integration checks completed successfully. Documentation, risk review, Definition of Done verification and Git integration remain pending. Actual hours not recorded. |









Actual effort will be recorded when reliable working

time information is available.



Remaining effort will be reviewed throughout the Sprint

without assuming that planned hours equal actual hours.



\### Sprint Burndown



The Sprint Burndown will track remaining work over time.



Initial baseline:

\- Planned Story Points: 5.

\- Remaining Story Points: 5.

\- Completed Story Points: 0.



Progress observations will be recorded during Sprint

execution. Missing historical observations will not

be reconstructed using invented values.



\### Risk Monitoring



The Risk Register will be reviewed regularly.



Particular attention will be given to:

\- R1: External API availability.

\- R2: Tourism data quality.

\- R3: Pagination and duplicate handling.

\- R4: Limited Sprint capacity.



Changes in Risk Exposure and corrective actions

will be documented when necessary.



\### Monitoring and Corrective Actions



When deviations from the initial plan are identified,

the following information will be recorded:



\- Description of the deviation.

\- Impact on Sprint Goal, workload or schedule.

\- Corrective action adopted.

\- Updated task status and remaining effort.



Original estimates will be preserved as the planning

baseline to support the Sprint Retrospective.





\### Schedule Deviation Review — 2026-12-07



\*\*Identified deviation\*\*

\- Sprint 2 activities continued beyond the initially planned

&#x20; two-week duration.

\- The original estimate was 70 working hours within

&#x20; an available capacity of 72 hours.



\*\*Impact\*\*

\- The Sprint schedule was extended compared with the

&#x20; initial plan.

\- US-03 acceptance criteria were implemented and verified,

&#x20; but documentation and Git integration remained incomplete.

\- Actual working hours were not recorded reliably;

&#x20; therefore, an effort overrun cannot be confirmed.



\*\*Corrective actions\*\*

\- Prioritised completion of the US-03 acceptance criteria.

\- Completed automated testing and integration verification.

\- Addressed external API failures through error handling

&#x20; and a dedicated NUnit test.

\- Continued with documentation, risk review and

&#x20; Definition of Done verification before Git integration.



\*\*Current assessment\*\*

\- The original estimates remain unchanged for comparison.

\- T3.8 and US-03 were completed on 2026-12-07

&#x20; after satisfying all Definition of Done criteria.





\## 10. Definition of Done



US-03 will be considered Done only when all the following

criteria have been verified.





\### Functional Requirements



\- \[x] Tourism data for Gradara is retrieved from the updated external API.

\- \[x] API pagination is handled correctly for the selected content.

\- \[x] Retrieved data is validated and transformed.

\- \[x] Valid tourism records are stored in the local database.

\- \[x] Repeated ingestion does not create duplicate records.

\- \[x] Stored tourism content is accessible through backend endpoints.

\- \[x] Authenticated users can view tourism content in the React application.

\- \[x] Unauthenticated access to protected content is rejected.





\### Testing and Quality



\- \[x] US-03 acceptance criteria are verified.

\- \[x] Relevant automated tests are implemented and passed.

\- \[x] API failures, missing values and invalid data are handled.

\- \[x] Backend build and tests pass.

\- \[x] Frontend ESLint and production build pass.

\- \[x] The registration, login and tourism content flow is verified.



\### Documentation and Scrum Process



\- \[x] Sprint Backlog is updated with actual progress.

\- \[x] Test results and relevant evidence are documented.

\- \[x] Risks and corrective actions are reviewed.

\- \[x] Deviations from the Sprint Plan are recorded.

\- \[x] Formal Definition of Done checklist is verified before merge.



\### Git and Integration



\- \[x] Implementation changes are committed and pushed.

\- \[x] Pull Request is created and reviewed.

\- \[x] All required pre-merge checks are satisfied.

\- \[x] Pull Request is merged into main.

\- \[x] Local main is synchronised after the merge.



\### Final Verification



US-03 status: Done.



All acceptance criteria and Definition of Done requirements

have been satisfied.



Pull Request #8 was merged into main on 2026-12-07,

and the local main branch was synchronised successfully.



The Sprint Review and Sprint Retrospective will be

documented before formally closing Sprint 2.





\## 11. Sprint Review — 2026-12-07



\### Sprint Goal Evaluation



The Sprint Goal was achieved.



Tourism content for Gradara was retrieved from the external

API, validated, transformed and stored in SQLite.



Authenticated users can browse the stored tourism content

through the React application.



\### Completed Product Increment



\- US-03 — Tourism Content: Done (5 Story Points).

\- All eight implementation tasks completed.

\- Four tourism categories supported.

\- 32 Gradara tourism records imported during verification.

\- Automatic API pagination and duplicate handling implemented.

\- JWT-protected tourism content endpoints implemented.

\- React category filtering and tourism detail pages completed.

\- External API failure handling implemented.



\### Verification Results



\- All 17 NUnit tests passed.

\- Backend build completed successfully.

\- Frontend ESLint and production build passed.

\- Authenticated tourism browsing was verified manually.

\- Definition of Done satisfied.

\- Pull Request #8 merged into main.



\### Sprint Outcome



| Indicator | Result |

|---|---|

| Planned Story Points | 5 |

| Completed Story Points | 5 |

| Remaining Story Points | 0 |

| User Stories Completed | 1/1 |

| Sprint Goal | Achieved |



\### Feedback and Follow-up



The implemented functionality satisfies the US-03

acceptance criteria.



No additional stakeholder feedback was recorded during

this individual project review.



Further tourism recommendation features remain outside

the scope of Sprint 2 and can be addressed in later Sprints.



\## 12. Sprint Retrospective — 2026-12-07



\### What Went Well



\- All US-03 acceptance criteria were satisfied.

\- The implementation was divided into eight manageable tasks.

\- NUnit tests helped verify data validation, storage,

&#x20; authentication and API integration.

\- The React frontend was successfully integrated with

&#x20; the JWT-protected backend.

\- Risk mitigation improved the handling of external API failures.

\- Git commits and the Pull Request supported integration

&#x20; of the completed functionality into main.



\### What Could Be Improved



\- Sprint 2 exceeded its initially planned two-week duration.

\- The initial capacity buffer was only 2 hours.

\- Actual working hours were not recorded consistently,

&#x20; preventing a reliable comparison with the 70-hour estimate.

\- Integration testing and final documentation were completed

&#x20; towards the end of the Sprint.

\- External API changes introduced uncertainty in data retrieval.



\### Lessons Learned



\- Story Points should remain relative estimates rather than

&#x20; being treated as fixed working hours.

\- Testing should be integrated progressively throughout

&#x20; implementation instead of being concentrated at the end.

\- External dependencies require explicit risk responses.

\- Monitoring should distinguish task completion, Story Point

&#x20; completion and actual effort.



\### Improvement Actions for Sprint 3



| ID | Improvement Action |

|---|---|

| IA-01 | Record actual working hours for each development task. |

| IA-02 | Review remaining work and risks regularly during the Sprint. |

| IA-03 | Integrate relevant automated tests earlier in development. |

| IA-04 | Reserve sufficient capacity for testing, documentation and Git integration. |

| IA-05 | Review estimates when implementation complexity differs from initial assumptions. |



\### Retrospective Outcome



Sprint 2 achieved its functional objective and completed

all 5 planned Story Points.



The main improvement priority for Sprint 3 is more

consistent effort tracking and earlier integration testing.



The original Sprint 2 estimates remain unchanged

to preserve the planning baseline.

