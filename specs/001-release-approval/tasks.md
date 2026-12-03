# ReleaseFlow implementation tasks

**Status: Draft for human approval.** Implementation begins after explicit approval of this plan. The approved [requirements](requirements.md) and [design](design.md) govern the work. All tasks are pending. Effort estimates are hands-on time.

## Verification commands

Run local .NET commands from the WSL repository root using the existing wrapper. From PowerShell, use the invocation in AGENTS.md. Use WSL-native Git for repository operations. If the sandbox blocks WSL, obtain explicit approval for the specific command through the supported permission mechanism. Prior approvals cover only the commands originally approved. Avoid retrying a known blocked call. Retain the existing project-local SDK and global settings. Resolve package restore authorization before retrieving dependencies.

| Name | Command or procedure |
| --- | --- |
| Version | `bash scripts/dotnet.sh --version` |
| Restore | `bash scripts/dotnet.sh restore ReleaseFlow.slnx` |
| Build | `bash scripts/dotnet.sh build ReleaseFlow.slnx --configuration Release --no-restore` |
| Test | `bash scripts/dotnet.sh test ReleaseFlow.slnx --configuration Release --no-restore` |
| TestFilter | `bash scripts/dotnet.sh test ReleaseFlow.slnx --configuration Release --no-restore --filter 'FullyQualifiedName~<test-class>'` |
| Run | `bash scripts/dotnet.sh run --project src/ReleaseFlow.Api --configuration Release --no-build --no-launch-profile -- --urls http://127.0.0.1:5050 --environment Development` |
| Smoke | With the host running, use `curl -i -H 'Content-Type: application/json' --data '{"applicationName":"demo","version":"1.0"}' http://127.0.0.1:5050/releases`. Follow the returned Location and exercise submit, approve, and reject on two separate records. Check a documented error response and stop the host after verification. |
| OpenApi | With the host running, use `curl -fsS http://127.0.0.1:5050/openapi/v1.json` and inspect the generated paths and responses. |
| CI | Open the authorized pull request's Checks and inspect the SDK, restore, build, and test steps. On the runner, execute restore, build, and tests using its SDK pinned by global.json. |
| Trace | `rg -n 'AC-[0-9]{2}' specs/001-release-approval/requirements.md docs/validation`, then compare all 14 IDs and check each evidence reference. |
| Docker | `docker build -t releaseflow:local .`, then run the image on loopback and perform Smoke. |
| Bootstrap | Run `bash scripts/bootstrap-dotnet.sh` twice against the existing matching SDK, then run Version. |

TestFilter uses the class name specified by each task. For TDD, record the expected failing behavior before production code, then rerun after implementation and refactoring.

## M1 — Project scaffolding

### T01 — Verify the SDK and establish the solution baseline

| Field | Plan |
| --- | --- |
| Priority | Required · P0 |
| Dependencies | None |
| Acceptance criteria | AC-12, AC-14 |
| Expected files or components | ReleaseFlow.slnx, three production projects, xUnit test project, existing global.json and wrapper |
| Implementation scope | Check the SDK pin and approved package set. Create net10.0 projects and the project references in the approved design. Remove generated sample behavior. Restore from approved sources after the dependency approval gate and build the solution. |
| Verification | Version, Restore, Build |
| Definition of Done | The wrapper reports 10.0.404. The build succeeds and the project references enforce the approved dependency direction. |
| Estimated effort | 0.75 h |
| Status | Pending |

## M2 — Domain implementation

### T02 — Create valid immutable Release snapshots

| Field | Plan |
| --- | --- |
| Priority | Required · P0 |
| Dependencies | T01 |
| Acceptance criteria | AC-01, AC-02 |
| Expected files or components | ReleaseFlow.Domain and ReleaseCreationTests |
| Implementation scope | Use Red–Green–Refactor to add typed domain outcomes, system-generated identity, Draft status, read-only fields, and non-blank application name and opaque version. Cover duplicate name/version pairs. |
| Verification | TestFilter ReleaseCreationTests |
| Definition of Done | Record the expected failing test before production behavior, then show passing tests for valid and invalid inputs after refactoring. |
| Estimated effort | 0.75 h |
| Status | Pending |

### T03 — Enforce the lifecycle in the aggregate

| Field | Plan |
| --- | --- |
| Priority | Required · P0 |
| Dependencies | T02 |
| Acceptance criteria | AC-03, AC-04, AC-05, AC-06, AC-07, AC-08 |
| Expected files or components | ReleaseFlow.Domain and ReleaseTransitionTests |
| Implementation scope | Use Red–Green–Refactor for Submit, Approve, and Reject. Parameterize all 12 state and command pairs with valid inputs. Add separate omitted, empty, and blank reason cases. Check identity preservation, the supplied reason, and the old snapshot. |
| Verification | TestFilter ReleaseTransitionTests |
| Definition of Done | Three allowed and nine prohibited pairs pass. Failed operations leave the original snapshot intact, both terminal states reject further commands, and invalid reasons are rejected. |
| Estimated effort | 1.25 h |
| Status | Pending |

## M3 — Application and infrastructure

### T04 — Implement the repository contract and atomic in-memory store

| Field | Plan |
| --- | --- |
| Priority | Required · P0 |
| Dependencies | T03 |
| Acceptance criteria | AC-01, AC-03, AC-08, AC-10 |
| Expected files or components | IReleaseRepository, API Infrastructure, and InMemoryReleaseRepositoryTests |
| Implementation scope | Add insert, lookup, and atomic transition operations. Use one private lock around lookup, decision, and snapshot replacement. Verify insert cannot overwrite, failures preserve data, and competing decisions publish one complete snapshot. Align tasks with a start barrier and use bounded waits. |
| Verification | TestFilter InMemoryReleaseRepositoryTests |
| Definition of Done | Exactly one competing decision commits. The loser returns an invalid-state outcome. Readers observe only complete snapshots and every synchronization wait has a deadline. |
| Estimated effort | 1.25 h |
| Status | Pending |

### T05 — Implement the five application use cases

| Field | Plan |
| --- | --- |
| Priority | Required · P0 |
| Dependencies | T04 |
| Acceptance criteria | AC-01–AC-10 |
| Expected files or components | ReleaseFlow.Application and ReleaseApplicationTests |
| Implementation scope | Delegate rule checks to the aggregate. Retry a generated-ID collision without overwriting a record. Map missing and domain failure outcomes. Route all transitions through the atomic repository method. |
| Verification | TestFilter ReleaseApplicationTests |
| Definition of Done | All use cases work with a fresh real store. Tests cover repeat creation, missing IDs, state changes, rejected operations, and preserved snapshots. |
| Estimated effort | 1 h |
| Status | Pending |

## M4 — HTTP API

### T06 — Expose the lifecycle API and its error contract

| Field | Plan |
| --- | --- |
| Priority | Required · P0 |
| Dependencies | T05 |
| Acceptance criteria | AC-01–AC-10 |
| Expected files or components | API composition root, release endpoints, request and response DTOs, Problem Details mapper |
| Implementation scope | Register the singleton store and transient service. Expose the five approved routes, status names, and creation Location. Handle malformed IDs, missing or malformed JSON, invalid fields, unsupported media types, unknown records, and invalid states. Cover JSON failures that occur before a handler through explicit parsing or framework error handling consistent with the approved contract. |
| Verification | Build, Run, Smoke |
| Definition of Done | A live host serves the five operations. Expected failures use application/problem+json and stable codes, including framework-generated binding failures. Automated HTTP regression coverage is completed in T08. |
| Estimated effort | 1.75 h |
| Status | Pending |

### T07 — Describe the API in generated OpenAPI

| Field | Plan |
| --- | --- |
| Priority | Required · P1 |
| Dependencies | T06 |
| Acceptance criteria | AC-11 |
| Expected files or components | Endpoint metadata and OpenAPI configuration |
| Implementation scope | Document all five operations, request fields, UUIDs, status enum, nullability, Location, media types, and success and error branches. Serve the generated document in development and test hosts. |
| Verification | Build, Run, OpenApi |
| Definition of Done | The generated document is retrievable and describes each contract branch. T09 adds the automated assertion. |
| Estimated effort | 0.75 h |
| Status | Pending |

## M5 — Integration and quality validation

### T08 — Verify HTTP behavior and isolate test hosts

| Field | Plan |
| --- | --- |
| Priority | Required · P0 |
| Dependencies | T06 |
| Acceptance criteria | AC-01–AC-09 |
| Expected files or components | Kestrel test fixture and ReleaseHttpTests |
| Implementation scope | Start the real API composition on an ephemeral loopback port. Give stateful cases isolated stores, await start and shutdown, and dispose the host and clients even on failure. Cover all nine invalid lifecycle pairs, malformed and missing bodies, invalid IDs, unsupported media types, uniform Problem Details, and lack of write on failed requests. |
| Verification | TestFilter ReleaseHttpTests |
| Definition of Done | HTTP assertions verify status, headers, DTOs, error codes and media type. Failed requests preserve stored state. The suite runs without fixed-port conflicts or leaked hosts. |
| Estimated effort | 1.75 h |
| Status | Pending |

### T09 — Verify the HTTP race, OpenAPI, and local regression build

| Field | Plan |
| --- | --- |
| Priority | Required · P0 |
| Dependencies | T04, T07, T08 |
| Acceptance criteria | AC-10, AC-11, AC-14 |
| Expected files or components | ReleaseConcurrencyHttpTests, ReleaseOpenApiTests, and local smoke evidence |
| Implementation scope | Release two independent HTTP requests together against the same pending ID using a bounded start gate and request deadlines. Accept either winner. Assert one 200, one 409, and GET consistency with the winning response. Verify OpenAPI and run the full suite plus a local smoke check. |
| Verification | Build, TestFilter ReleaseConcurrencyHttpTests, TestFilter ReleaseOpenApiTests, Test, Run, Smoke |
| Definition of Done | The competing requests use the real host and cannot hang. OpenAPI assertions pass, full regression and smoke results are captured, and the host is stopped. |
| Estimated effort | 1.25 h |
| Status | Pending |

## M6 — Automated quality gates

### T10 — Run restore, build, and tests in pull request CI

| Field | Plan |
| --- | --- |
| Priority | Required · P0 |
| Dependencies | T01, workflow verification after T09 |
| Acceptance criteria | AC-12 |
| Expected files or components | .github/workflows/ci.yml and GitHub Actions run |
| Implementation scope | Prepare the workflow after T01. Configure the default-branch pull request trigger, exact SDK through global.json, restore, Release build, and xUnit run. Verify it on a pull request only after separate authorization for the required Git and remote actions. |
| Verification | Restore, Build, Test, CI |
| Definition of Done | The workflow propagates build and test failures. Capture the pull request run and step outcomes. Keep AC-12 pending if a remote run is unavailable. |
| Estimated effort | 1 h |
| Status | Pending |

## M7 — Documentation and delivery

### T11 — Document setup and verify a clean checkout

| Field | Plan |
| --- | --- |
| Priority | Required · P1 |
| Dependencies | T09 |
| Acceptance criteria | AC-14 |
| Expected files or components | README.md and clean-checkout evidence |
| Implementation scope | Document owner-provisioned project-local SDK 10.0.404, the existing wrapper, approved package source access, WSL approval handling, and local startup and smoke checks. Follow the instructions from a clean checkout of the candidate with the documented prerequisites. |
| Verification | Version, Restore, Build, Test, Run, Smoke |
| Definition of Done | A fresh checkout can build, test, start, and serve create and retrieve requests without a provisioned service. Capture observed outcomes and stop the API. |
| Estimated effort | 1 h |
| Status | Pending |

### T12 — Review, trace, and record delivery evidence

| Field | Plan |
| --- | --- |
| Priority | Required · P0 |
| Dependencies | T09, T10, T11 |
| Acceptance criteria | AC-01–AC-14, especially AC-13 |
| Expected files or components | docs/ai/workflow.md, docs/ai/decision-log.md, docs/validation/traceability-matrix.md, docs/validation/validation-report.md |
| Implementation scope | Record approvals, domain TDD evidence, and decisions already made. Run AI-assisted review against approved scope, error behavior, atomicity, and missing coverage. Revalidate affected behavior after fixes. Link each AC to a named check and its observed result, evidence, or specific blocker. |
| Verification | Trace, Test, CI |
| Definition of Done | All 14 criteria have a test or procedure and an honest evidence status. Review findings are resolved or disclosed. Release readiness requires passing mandatory checks. |
| Estimated effort | 1.25 h |
| Status | Pending |

## Deferred enhancements

### T13 — Add optional Docker packaging

| Field | Plan |
| --- | --- |
| Priority | Optional · P2 |
| Dependencies | T12 and explicit authorization |
| Acceptance criteria | None |
| Expected files or components | Dockerfile |
| Implementation scope | If approved and time remains, package the existing API using approved base images. |
| Verification | Docker |
| Definition of Done | The image builds and serves the smoke requests. |
| Estimated effort | 0.75 h |
| Status | Pending |

### T14 — Add optional environment bootstrap automation

| Field | Plan |
| --- | --- |
| Priority | Optional · P2 |
| Dependencies | T12 and explicit authorization |
| Acceptance criteria | AC-14 support only |
| Expected files or components | scripts/bootstrap-dotnet.sh |
| Implementation scope | If approved and time remains, automate local SDK readiness checks. Preserve an existing matching SDK and keep any newly authorized provisioning local. |
| Verification | Bootstrap |
| Definition of Done | Two runs with the matching SDK are successful and the second run requires no changes. |
| Estimated effort | 0.75 h |
| Status | Pending |

## Schedule and critical path

- Required work totals **13.75 hours** of hands-on effort. Reserve about two additional hours across both days for approvals, restore delays, and rework. Optional work totals 1.5 hours and can be deferred without reducing acceptance coverage.
- First implementation day: T01–T06, about 6.75 hours, ending with the five operations available locally. Second day: T07–T12, about 7 hours, covering integration, CI, verification, and delivery. Begin the workflow definition after T01 if time allows. Schedule slips or missing approvals must be surfaced with affected criteria.
- Critical path: T01 → T02 → T03 → T04 → T05 → T06 → T08 → T09 → T10/T11 → T12. T07 must also finish before T09. T10 can be authored earlier, but remote verification uses the integrated candidate.

## Risks and blockers

| Risk or dependency | Response |
| --- | --- |
| Sandbox blocks WSL or restore needs network access or package approval | Request scoped approval through the supported mechanism. Use the existing SDK and approved package sources. Record the blocker and preserve local work already completed. |
| Framework JSON validation bypasses the endpoint mapper | Exercise malformed JSON, missing bodies, and unsupported media types over HTTP. Confirm a uniform Problem Details shape for documented errors. |
| Race test passes by issuing requests serially or hangs | Synchronize independently launched workers at the start, use bounded waits and cancellation at both store and HTTP levels, and assert the committed snapshot. |
| Kestrel leaks resources or tests share state | Use an ephemeral loopback port, isolated state, and deterministic host and client cleanup. |
| CI evidence depends on permission to commit, push, and exercise a pull request | Obtain separate approval before those actions and record actual CI results. Report AC-12 as unverified if no run is available. |
| Clean-checkout evidence depends on an exact SDK and candidate checkout | Document the owner-provisioned SDK and approved restore prerequisites. Preflight the procedure locally and mark AC-14 pending until it has run from a clean checkout. |
| Two-day schedule leaves little recovery time | Protect the end-to-end path and all required checks. Defer Docker and bootstrap automation. Report evidence gaps explicitly. |
