# Sprint 3 — Sprint Backlog


## 1. Sprint Goal



Implement user profiling and personalised tourism

recommendations for Gradara.



Allow authenticated users to complete a preferences

questionnaire and receive tourism content ranked according

to their interests, with fallback recommendations when

relevant matches are insufficient.



## 2. Sprint Information



- Sprint: 3

- Duration: 3 weeks (planned)

- Team: 1 developer

- Availability: 6 hours/day, 6 days/week

- Available capacity: 108 hours

- Estimated workload: 100 hours

- Capacity buffer: 8 hours

- Status: Completed



## 3. Selected User Stories



| ID | User Story | Story Points | Status |

|---|---|---:|---|

| US-04 | Preferences Questionnaire | 3 | Done |

| US-05 | Personalised Recommendations | 8 | Done |

| **Total** | | **11** | |



US-04 and US-05 were selected for Sprint 3

after Task Decomposition and capacity assessment.

The Sprint scope and estimated workload were

confirmed during Sprint Planning.



## 4. Preliminary Capacity Assessment



- Initial estimation reference: US-02 = 2 SP / 28 hours.

- Preliminary approximation: 14 hours per SP.

- Candidate workload: 11 SP.

- Preliminary effort: 154 hours.

- Available capacity: 72 hours.



The preliminary effort exceeds the planned capacity.



Story Points represent relative complexity and uncertainty,

not a fixed conversion into working hours.



Task decomposition and estimation refinement are required

before confirming the Sprint commitment.



## 5. Sprint Planning Status



- User Stories identified.

- Sprint Goal defined.

- Preliminary capacity constraint identified.

- Task decomposition: Completed.

- Capacity assessment: Completed.

- Risk Planning: Completed.

- Sprint Monitoring: Defined.

- Definition of Done: Defined.



## 6. Task Decomposition



### US-04 — Preferences Questionnaire (3 SP)



| Task | Description | Estimated Hours | Status |

|---|---|---:|---|

| T4.1 | Define questionnaire questions and answer options | 4 | Done |

| T4.2 | Design user preferences data model and SQLite persistence | 6 | Done |

| T4.3 | Implement preference profile generation from questionnaire answers | 6 | Done |

| T4.4 | Implement JWT-protected backend endpoints for user preferences | 8 | Done |

| T4.5 | Implement React preferences questionnaire | 8 | Done |

| T4.6 | Perform automated testing and integration verification | 6 | Done |

| **Total** | | **38** | |



The initial estimate for US-04 is 38 working hours.



This estimate was obtained through Task Decomposition.

It is preliminary and may be refined during Sprint Planning.



The implementation will reuse the existing authentication,

SQLite persistence and React application architecture.





#### T4.1 — Questionnaire Design



The questionnaire collects three aspects of user preferences:



1. Tourism interests (multiple selection):

&#x20;  - History and architecture

&#x20;  - Art and museums

&#x20;  - Nature and walking

&#x20;  - Events and festivals

&#x20;  - Theatre and cultural activities



2. Travel style (single selection):

&#x20;  - Independent exploration

&#x20;  - Guided or organised experiences

&#x20;  - Both



3. Time availability (single selection):

&#x20;  - A few hours

&#x20;  - Half a day

&#x20;  - A full day



### Interest Mapping



| Interest | Available Tourism Typologies |

|---|---|

| History and architecture | Castello, Chiesa, Palazzo, Roccaforte, Torre |

| Art and museums | Museo, Galleria, Mostra |

| Nature and walking | Parco, A piedi |

| Events and festivals | Festival, Cerimonia, Laboratorio, Manifestazione musicale |

| Theatre and cultural activities | Teatro, Visita guidata |



These mappings are preliminary project decisions based on

the actual Typology values stored in the Gradara database.



Some content may match more than one interest.

Articles and other unmatched content remain eligible for

fallback recommendations.



Travel style may contribute to ranking when supported

by available content information.



Time availability will be stored in the user profile.

It may contribute to ranking when reliable duration

data is available. Missing durations will not exclude

tourism content from recommendations.

The questionnaire will produce a structured preference

profile for use by the recommendation system.



T4.3 completed: Implemented `UserPreferencesRequest.cs` and `UserProfileService.cs` to transform questionnaire answers into a structured user profile. Verified with one successful NUnit test and backend compilation. Commit: `ede0eb1`.


T4.5 completed: Implemented `PreferencesQuestionnaire.jsx` and integrated it into `HomePage.jsx` to allow authenticated users to complete the preferences questionnaire. Implemented loading and saving of preferences through the existing JWT-protected backend endpoints. Updated `App.css` to provide a consistent questionnaire layout and navigation interface. Changes committed and pushed (`e9af2fe`).


The React implementation follows the existing application architecture. Testing and integration verification were subsequently completed under T4.6.


T4.6 completed (14/12/2026): Verified the React frontend with a successful production build (`npm run build`) and ESLint (`npm run lint`). Backend compilation succeeded and all 18 NUnit tests passed (`dotnet test`). Manual frontend-backend integration verification confirmed successful preference saving and retrieval after returning to the homepage and reopening the questionnaire.

The implementation and integration checks were completed successfully. No test failures were reported.


Reference: `Sprint 3 Overview.pdf`, slides 5 and 8. The implementation follows the existing .NET architecture, Scrum task monitoring and the automated testing approach adopted in previous Sprints.



### US-05 — Personalised Recommendations (8 SP)



| Task | Description | Estimated Hours | Status |

|---|---|---:|---|

| T5.1 | Define recommendation ranking rules and weights | 8 | Done |

| T5.2 | Retrieve user preference profile and tourism content | 6 | Done |

| T5.3 | Implement preference-based relevance scoring | 12 | Done |

| T5.4 | Implement fallback recommendation strategy | 8 | Done |

| T5.5 | Implement JWT-protected recommendation endpoint | 8 | Done |

| T5.6 | Integrate personalised recommendations into React homepage | 10 | Done |

| T5.7 | Perform automated tests and verify two different user profiles | 10 | Done |

| **Total** | | **62** | |



The initial estimate for US-05 is 62 working hours.



The recommendation system will use the preference profile

created in US-04 and tourism content stored during Sprint 2.



Ranking will prioritise user preferences and content

relevance, with fallback recommendations when matching

content is insufficient.



The estimate is preliminary and will be reviewed

against the available Sprint capacity.



#### T5.1 — Recommendation Ranking Rules

The recommendation system will reuse the preference profile generated in US-04 and the tourism content imported during Sprint 2.

Ranking rules:

- User interests are retrieved from the existing `UserPreferences` profile and deserialised from JSON.
- Interests are matched against `TourismContent.Typology` using the Interest Mapping defined in T4.1.
- Each matching interest contributes 10 points to the relevance score. Multiple matches are cumulative.
- Missing or unmatched typologies contribute 0 points without causing errors.
- Results are ordered by descending relevance score, then alphabetically by content name.
- `TravelStyle` and `TimeAvailability` remain part of the user profile but do not contribute additional points in the initial ranking strategy because the required content attributes are incomplete.
- Missing estimated durations do not penalise or exclude tourism content.
- Unmatched content remains eligible for fallback recommendations, to be implemented under T5.4.


The ranking rules are deterministic and have been verified using different user profiles. The scoring implementation was completed under T5.3, while automated verification was completed under T5.7.


T5.1 completed (14/12/2026): Defined the initial recommendation ranking rules based on the preference profile implemented in US-04 and the Interest Mapping established in T4.1. Established deterministic relevance scoring, alphabetical tie-breaking and handling of missing content attributes.  Scoring implementation was subsequently completed under T5.3, and automated verification was completed under T5.7.



## 7. Sprint Capacity Review



### Initial Planning Constraint



The original two-week Sprint capacity was 72 hours.



Task Decomposition produced the following estimates:

- US-04: 38 hours.

- US-05: 62 hours.

- Total estimated effort: 100 hours.



The estimated workload exceeds the original capacity

by 28 hours.



### Confirmed Planning Adjustment



A three-week Sprint was selected to preserve both

User Stories and the complete Sprint 3 objectives.



- Daily availability: 6 hours.

- Weekly availability: 36 hours.

- Confirmed Sprint duration: 3 weeks.

- Confirmed capacity: 108 hours.

- Estimated workload: 100 hours.

- Capacity buffer: 8 hours.



The three-week duration was selected during Sprint Planning

to accommodate both User Stories and preserve the

required personalisation functionality.



The original two-week capacity assessment is preserved

to document the planning adjustment.



Actual working hours will be recorded during development,

as identified in the Sprint 2 Retrospective.





## 8. Risk Planning



### Risk Assessment Method



Risks are evaluated using the same 4x4 Risk Matrix

adopted in Sprint 2.



- Probability: 1 (Very Low) to 4 (Very High).

- Impact: 1 (Minor) to 4 (Critical).

- Risk Exposure = Probability x Impact.

- Low Risk: 1-4.

- Medium Risk: 5-9.

- High Risk: 10-16.



### Risk Register



| ID | Risk | Probability | Impact | Exposure | Level |

|---|---|---:|---:|---:|---|

| R1 | Questionnaire answers do not adequately represent user interests | 3 | 3 | 9 | Medium |

| R2 | Recommendation scoring produces inaccurate or inconsistent rankings | 3 | 4 | 12 | High |

| R3 | Too few tourism items match the user's preferences | 3 | 3 | 9 | Medium |

| R4 | Sprint workload exceeds available capacity | 3 | 4 | 12 | High |



### Risk Response Planning



#### R1 — User Preference Quality

- Mitigation: Define clear questionnaire questions and consistent answer options.

- Contingency: Refine questionnaire mapping and profile generation.

- Monitoring: Verify generated profiles using different questionnaire answers.



#### R2 — Recommendation Ranking

- Mitigation: Define deterministic scoring rules and explicit ranking weights.

- Contingency: Adjust scoring weights and correct ranking logic based on test results.

- Monitoring: Compare rankings generated for at least two different user profiles.



#### R3 — Insufficient Matching Content

- Mitigation: Design a fallback strategy that progressively relaxes matching constraints.

- Contingency: Include additional available tourism content when personalised matches are insufficient.

- Monitoring: Verify that the application displays additional results even when few items match.



#### R4 — Limited Sprint Capacity

- Mitigation: Track actual working hours and review remaining effort regularly.

- Contingency: Replan implementation details while preserving the Sprint Goal and acceptance criteria.

- Monitoring: Compare actual progress against the 100-hour estimate and 108-hour capacity.



### Risk Monitoring



Risks will be reviewed during Sprint execution.



Risk responses, observed problems and corrective actions

will be documented when relevant evidence becomes available.



Initial risk assessments will be preserved as the

planning baseline.





## 9. Sprint Monitoring



### Monitoring Strategy



Sprint progress will be monitored by comparing planned

activities with actual results throughout Sprint 3.



The following indicators will be tracked:



- Task status: To Do, In Progress, Done.

- Estimated hours versus actual working hours.

- Remaining effort for incomplete tasks.

- Completed and remaining Story Points.

- Schedule deviations and corrective actions.

- Risk Exposure and risk response effectiveness.



### Initial Sprint Baseline



| Indicator | Initial Value |

|---|---|

| Planned User Stories | 2 (US-04, US-05) |

| Planned Story Points | 11 |

| Completed Story Points | 0 |

| Remaining Story Points | 11 |

| Planned Tasks | 13 |

| Estimated Effort | 100 hours |

| Available Capacity | 108 hours |

| Capacity Buffer | 8 hours |



Story Points will be considered completed only when

the corresponding User Story satisfies its acceptance

criteria and Definition of Done.



### Actual Effort Tracking



Actual working hours will be recorded for each task.



| Task | Estimated Hours | Actual Hours | Status |

|---|---:|---:|---|

| T4.1 | 4 | - | Done |

| T4.2 | 6 | - | Done |

| T4.3 | 6 | - | Done |

| T4.4 | 8 | - | Done |

| T4.5 | 8 | - | Done |

| T4.6 | 6 | - | Done |

| T5.1 | 8 | - | Done |

| T5.2 | 6 | - | Done |

| T5.3 | 12 | - | Done |

| T5.4 | 8 | - | Done |

| T5.5 | 8 | - | Done |

| T5.6 | 10 | - | Done |

| T5.7 | 10 | - | Done |



Actual working hours were not consistently recorded during
Sprint 3. Therefore, a reliable comparison between actual
effort and the estimated 100 hours is not available.

Missing values have not been replaced with estimated hours.
This issue is documented in the Sprint Retrospective.



### Planned vs Actual Schedule



| Date | Planned Activity | Actual Progress | Observation |

|---|---|---|---|

| 08/12/2026 | US-04: Questionnaire design and data model | T4.1 and T4.2 completed; SQLite migration applied. | Defined questionnaire questions and answers; implemented the preferences data model using the existing .NET and SQLite architecture. |
| 09/12/2026 | US-04: Preparation for profile generation | Integrated estimated tourism durations into the backend, SQLite database and React interface. | The EPPOI API provides estimated duration only for 3 Paths records (50, 60 and 90 minutes). Missing values are handled without inventing data. |
| 10/12/2026 | US-04: Profile Vector Builder | T4.3 completed; backend compilation succeeded; 1 NUnit test passed. | Fixed the missing DataAnnotations import and resolved the executable file lock. Changes committed and pushed (`ede0eb1`). |
| 11/12/2026 | US-04: JWT-protected user preferences endpoints | T4.4 completed; POST and GET endpoints implemented and backend compilation succeeded. | Verified unauthorised access (401), preference creation, retrieval and update (200), and invalid empty interests (400). Changes committed and pushed (`f579e02`). |
| 11/12/2026 | US-04: React preferences questionnaire | T4.5 completed; questionnaire implemented and integrated into the React homepage. | Implemented preference selection, loading and saving through the existing API; updated questionnaire styling and navigation. Changes committed and pushed (`e9af2fe`). Automated testing and complete integration verification remain under T4.6. |
| 14/12/2026 | US-04: Automated testing and integration verification | T4.6 completed; frontend build and ESLint passed, backend compilation succeeded and all 18 NUnit tests passed. | Manual integration verification confirmed successful saving and retrieval of user preferences after reopening the questionnaire. No test failures were reported. |
| 14/12/2026 | US-05: Recommendation ranking design | T5.1 completed; initial ranking rules and relevance weights defined. | Reused the US-04 preference profile and T4.1 Interest Mapping. Defined deterministic scoring, alphabetical tie-breaking and handling of missing content attributes. Implementation remains planned under T5.3. |
| 14/12/2026 | US-05: Recommendation data retrieval | T5.2 completed; implemented `RecommendationDataService` to retrieve user preferences and stored tourism content from SQLite using asynchronous Entity Framework Core queries with `AsNoTracking()`. | Registered the service in `Program.cs` using scoped dependency injection. Backend solution compiled successfully. Changes committed and pushed to GitHub (`1c08800`). Recommendation scoring and automated functional testing remain planned under T5.3 and T5.7. |
| 15/12/2026 | US-05: Preference-based relevance scoring and ranking | T5.3 completed; implemented `RecommendationScoringService` with the Interest Mapping defined in T4.1. Added `CalculateScore()` to assign 10 points for each matching user interest and `RankContents()` to sort tourism content by descending relevance score and alphabetically when scores are equal. | Handled missing or unmatched typologies without errors, avoiding penalties for unavailable content attributes. Registered the service in `Program.cs` using scoped dependency injection. Backend solution compiled successfully. Changes committed and pushed to GitHub (`5faf06d`). Automated scoring and ranking tests remain planned under T5.7. |
| 15/12/2026 | US-05: Fallback recommendation strategy | T5.4 completed; implemented `ApplyFallback()` in `RecommendationScoringService` to supplement personalised recommendations with unmatched tourism content when relevant results are insufficient. | Reused the existing scoring and ranking logic to prioritise matching content and include generic items up to a maximum of 10 results. Backend solution compiled successfully. Changes committed and pushed to GitHub (`5d73f00`). Automated fallback verification remains planned under T5.7. |
| 16/12/2026 | US-05: JWT-protected recommendation endpoint | T5.5 completed; implemented `RecommendationsController` with authenticated GET `/api/Recommendations`, retrieval of user preferences and tourism content, interest deserialisation, relevance ranking and fallback recommendations. | Verified unauthorised access (401) and authenticated access (200) using the JWT managed by the React application. The endpoint returned 10 recommendations from 32 available tourism records. Backend compilation succeeded and all 18 existing NUnit tests passed. Changes committed and pushed to GitHub (`01f93e4`). Dedicated recommendation tests remain planned under T5.7. |
| 17/12/2026 | US-05: React homepage integration | T5.6 completed; integrated personalised recommendations into `HomePage.jsx` using the existing JWT-protected recommendation endpoint. Implemented a responsive horizontal carousel with navigation arrows, tourism images and `Read more` buttons. | Preserved the existing tourism categories and browsing functionality. Fixed the automatic refresh of recommendations after updating questionnaire preferences, without requiring logout or page reload. React production build (`npm run build`) and ESLint (`npm run lint`) passed. Changes committed and pushed to GitHub (`b588359`). Automated recommendation tests remain planned under T5.7. |
| 18/12/2026 | US-05: Automated testing and verification | T5.7 completed; implemented five NUnit tests in `RecommendationScoringServiceTests.cs` to verify preference scoring, relevance ranking, different rankings for two user profiles and fallback recommendations. | All 5 recommendation tests passed. The complete backend test suite also passed (23/23 tests, 0 failures). Backend compilation succeeded. Changes committed and pushed to GitHub (`2cef8f1`). |
| 18/12/2026 | Sprint 3: Functional demo verification | Verified the preferences questionnaire, preference saving and retrieval, automatic recommendation refresh, horizontal carousel navigation, tourism detail page and return to homepage. | Manual frontend-backend checks completed successfully. Recommendation scoring, ranking for two different preference profiles and fallback were verified separately through NUnit tests. All 23 backend tests passed. Sprint Review documentation remains to be completed. |




### Sprint Burndown



Initial baseline:

- Planned Story Points: 11.

- Remaining Story Points: 11.

- Completed Story Points: 0.



Progress observations will be recorded during the Sprint.

Historical values will not be reconstructed using
invented data.

### Progress Update — 14/12/2026

- Completed User Stories: 1 (US-04).
- Completed Story Points: 3.
- Remaining Story Points: 8.
- US-05 remains To Do.

US-04 was completed after successful automated tests and frontend-backend integration verification. The remaining Sprint effort concerns US-05 — Personalised Recommendations.


### Progress Update — 18/12/2026

- Completed User Stories: 2 (US-04, US-05).
- Completed Story Points: 11.
- Remaining Story Points: 0.
- Completed Tasks: 13/13.
- Remaining Tasks: 0.

US-05 was completed after implementing and verifying personalised recommendations, relevance ranking and fallback behaviour. Five dedicated NUnit tests passed, and the complete backend test suite passed (23/23 tests). The Sprint Goal has been achieved. Sprint Review and Sprint Retrospective were subsequently completed.
Git integration was subsequently completed through Pull Request #9.


### Functional Demo Verification — 18/12/2026

The Sprint 3 functional demo was verified successfully.

The manual checks covered the preferences questionnaire, saving and retrieving user preferences, automatic recommendation updates after changing interests, horizontal carousel navigation, tourism content details and return navigation.

Recommendation scoring, relevance ranking, different rankings for two preference profiles and fallback behaviour were verified through five dedicated NUnit tests.

The complete backend test suite passed (23/23 tests), and the frontend production build and ESLint checks passed.

All planned User Stories and development tasks were completed.
Sprint Review, Sprint Retrospective and Git integration
were subsequently completed.


### Risk Monitoring



The four identified risks will be reviewed during

Sprint execution.



Observed issues, risk responses and corrective actions

will be documented when relevant evidence is available.

### Risk Monitoring Update — 18/12/2026

- **R1 — User Preference Quality:** The questionnaire was implemented with predefined interests and validated answers. Profile creation and preference persistence were verified through automated and manual tests. No unresolved issues were identified during the checks performed.
- **R2 — Recommendation Ranking:** Deterministic scoring and alphabetical tie-breaking were implemented. NUnit tests verified scoring, relevance ordering and different rankings for two preference profiles. All tests passed.
- **R3 — Insufficient Matching Content:** A fallback strategy was implemented to include generic tourism content when personalised matches are insufficient. The fallback behaviour was verified with a dedicated NUnit test.
- **R4 — Limited Sprint Capacity:** All 13 planned development tasks were completed. Actual working hours were not consistently recorded, so the real effort cannot be reliably compared with the estimated 100 hours.

**Observed technical issue:** During NUnit execution, the backend executable was temporarily locked by a running `SPM.Tourism.Api` process. After the process stopped, the tests completed successfully.

**Final verification:** The complete backend test suite passed (23/23 tests), and the React production build and ESLint checks passed.




### Improvement Actions from Sprint 2



- IA-01: Record actual working hours for each task.

- IA-02: Review remaining work and risks regularly.

- IA-03: Integrate automated tests earlier in development.

- IA-04: Reserve capacity for testing, documentation and Git.

- IA-05: Review estimates when implementation complexity changes.





## 10. Definition of Done



Sprint 3 User Stories will be considered Done only

when their acceptance criteria and relevant quality

requirements have been verified.



### US-04 — Preferences Questionnaire



- [x] Authenticated users can complete the questionnaire.

- [x] Questionnaire answers are validated.

- [x] Answers are transformed into a preference profile vector.

- [x] User preferences are stored in SQLite.

- [x] Saved preferences can be retrieved for the authenticated user.

- [x] The questionnaire is integrated into the React application.



### US-05 — Personalised Recommendations



- [x] Recommendations use the user's preference profile.

- [x] Tourism content receives a relevance score based on defined rules.

- [x] Content is ranked according to relevance.

- [x] Personalised content appears first on the homepage.

- [x] Fallback recommendations are shown when matching content is insufficient.

- [x] At least two different user profiles produce different content rankings.

- [x] The existing tourism content browsing functionality remains available.



### Testing and Quality



- [x] Relevant NUnit automated tests are implemented and passed.

- [x] Questionnaire validation and profile generation are tested.

- [x] Recommendation scoring and ordering are tested.

- [x] Fallback behaviour is tested.

- [x] Backend compilation succeeds.

- [x] Frontend ESLint and production build succeed.

- [x] Manual frontend-backend integration checks succeed.

- [x] Sprint 3 demo scenarios are verified.



### Documentation and Scrum Process



- [x] Sprint Backlog reflects actual task progress.

- [ ] Actual working hours are recorded when available.

- [x] Risk responses and schedule deviations are documented.

- [x] Sprint Review is completed.

- [x] Sprint Retrospective is completed.



### Git and Integration



- [x] Implementation changes are committed and pushed.

- [x] Pull Request is created and reviewed.

- [x] Required pre-merge checks are satisfied.

- [x] Pull Request is merged into main.

- [x] Local main branch is synchronised.



### Final Verification



US-04 status: Done.

US-05 status: Done.



The User Stories will be marked Done only after their

respective acceptance criteria and Definition of Done

requirements have been satisfied.


## 11. Sprint Review — 2026-12-18

### Sprint Goal Evaluation

The Sprint Goal was achieved.

Authenticated users can complete a preferences questionnaire
and save their tourism interests, travel style and time availability
in SQLite.

The application retrieves the saved user profile and provides
personalised tourism recommendations for Gradara.

Tourism content is ranked according to relevance, with fallback
recommendations when matching content is insufficient.


### Completed Product Increment

- US-04 — Preferences Questionnaire: Done (3 Story Points).
- US-05 — Personalised Recommendations: Done (8 Story Points).
- All 13 implementation tasks completed.
- Preferences questionnaire integrated into the React application.
- JWT-protected user preferences endpoints implemented.
- User preference profiles stored and retrieved through SQLite.
- Preference-based relevance scoring and ranking implemented.
- Fallback recommendation strategy implemented.
- JWT-protected recommendations endpoint implemented.
- Personalised recommendations displayed in a responsive homepage carousel.
- Recommendations automatically refreshed after updating preferences.
- Existing tourism browsing and detail pages preserved.


### Verification Results

- All 23 NUnit tests passed.
- Five automated tests verified recommendation scoring, ranking,
  different rankings for two preference profiles and fallback behaviour.
- Backend build completed successfully.
- Frontend ESLint and production build passed.
- Questionnaire completion, preference saving and retrieval were
  verified manually.
- Recommendation updates and horizontal carousel navigation were
  verified manually.
- Tourism detail pages and return navigation were verified manually.
- Functional acceptance criteria for US-04 and US-05 were satisfied.
- Implementation changes committed and pushed to the feature branch.
- Pull Request #9 was subsequently merged into main.


### Sprint Outcome

| Indicator | Result |
|---|---|
| Planned Story Points | 11 |
| Completed Story Points | 11 |
| Remaining Story Points | 0 |
| User Stories Completed | 2/2 |
| Tasks Completed | 13/13 |
| Sprint Goal | Achieved |


### Feedback and Follow-up

The implemented functionality satisfies the functional acceptance
criteria of US-04 and US-05.

No additional stakeholder feedback was recorded during
this individual project review.

The recommendation system currently prioritises tourism interests.
Travel style and time availability are stored in the user profile
but are not used in relevance scoring because the available
tourism content attributes are incomplete.

Further improvements may be considered in later Sprints.

Sprint Review and Sprint Retrospective have been completed.
Git integration was subsequently completed through Pull Request #9.


## 12. Sprint Retrospective — 2026-12-18

### What Went Well

- All US-04 and US-05 acceptance criteria were satisfied.
- Both User Stories were completed through 13 manageable tasks.
- The existing authentication, SQLite and React architecture
  supported the implementation of user personalisation.
- Deterministic scoring rules simplified recommendation testing.
- Five dedicated NUnit tests verified scoring, ranking,
  different user preference profiles and fallback behaviour.
- The complete backend test suite passed (23/23 tests).
- Manual frontend-backend verification confirmed successful
  questionnaire saving, recommendation updates and navigation.
- Risk responses helped address incomplete tourism content
  attributes and insufficient personalised matches.
- Implementation changes were committed and pushed
  progressively to the feature branch.


### What Could Be Improved

- Actual working hours were not recorded consistently,
  preventing a reliable comparison with the 100-hour estimate.
- Dedicated recommendation tests were implemented towards
  the end of the Sprint, under T5.7.
- Frontend integration required an additional correction to
  refresh recommendations after updating user preferences.
- The available tourism content attributes did not support
  using travel style and time availability in relevance scoring.
- Sprint Review, Retrospective and Git integration were
  performed after the development tasks were completed.


### Lessons Learned

- Actual working hours must be recorded during development
  to assess estimation accuracy and capacity usage.
- Automated tests should be introduced progressively,
  alongside the corresponding implementation tasks.
- Deterministic scoring rules improve testability and
  make recommendation behaviour easier to verify.
- Missing external content attributes must be handled
  without inventing values or excluding valid content.
- Frontend-backend integration should be verified after
  changes to user preferences and application state.
- Scrum documentation and Git integration should be
  planned as explicit Sprint completion activities.


### Improvement Actions for Sprint 4

| ID | Improvement Action |
|---|---|
| IA-01 | Record actual working hours after each development session. |
| IA-02 | Introduce automated tests alongside implementation tasks. |
| IA-03 | Verify frontend-backend integration progressively, including state updates and navigation. |
| IA-04 | Review external data limitations before designing functionality that depends on unavailable attributes. |
| IA-05 | Reserve explicit capacity for testing, Sprint documentation and Git integration. |


### Retrospective Outcome

Sprint 3 achieved its functional objective and completed
all 11 planned Story Points across US-04 and US-05.

The Sprint delivered a working preferences questionnaire,
persistent user profiles and personalised tourism
recommendations with deterministic ranking and fallback.

The main improvement priorities for Sprint 4 are
consistent effort tracking, earlier automated testing
and progressive integration verification.

Pull Request #9 was subsequently reviewed and merged into main.


### Sprint 3 Closure — 2026-12-18

Sprint 3 was completed successfully.

Both User Stories (US-04 and US-05) were delivered,
with all 13 planned tasks and 11 Story Points completed.

The Sprint Review and Sprint Retrospective were completed.
The implementation was integrated into main through
Pull Request #9 (merge commit `700aee5`).

The local main branch was synchronised with origin/main.

Actual working hours were not consistently recorded.
This limitation remains documented in the Sprint Retrospective
and will be addressed during Sprint 4.

