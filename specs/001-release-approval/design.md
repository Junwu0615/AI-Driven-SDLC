# ReleaseFlow design

**Status: Approved.** The approved requirements and AC-01 through AC-14 define the baseline. The verification procedures below are planned.

## 1. Architecture overview

Release Approval is the sole bounded context. Its boundary begins at the HTTP API and ends at the process-local release store. The Release aggregate controls the lifecycle of one approval record. Other systems can call the API to record or read decisions. Release deployment, identity, authorization, and durable storage are outside this boundary.

| Layer | Responsibility | Location |
| --- | --- | --- |
| Domain | Release identity, state, and lifecycle rules | `src/ReleaseFlow.Domain/` |
| Application | Five use cases, application outcomes, and the repository contract | `src/ReleaseFlow.Application/` |
| Infrastructure | Thread-safe in-memory repository | `src/ReleaseFlow.Api/Infrastructure/` |
| API | HTTP contracts, OpenAPI, and dependency composition | `src/ReleaseFlow.Api/` |
| Tests | Domain, application, repository, and HTTP verification in one xUnit project | `tests/ReleaseFlow.Tests/` |

Use one solution, `ReleaseFlow.slnx`, containing the three production projects and the test project. Infrastructure shares the API project to keep the prototype small. The Domain project depends only on the .NET base library. Application depends on Domain. The API composition root wires the Infrastructure implementation to the Application contract.

```mermaid
flowchart TD
    Client[HTTP caller] --> API[ASP.NET Core API]
    API --> App[Application use cases]
    App --> Domain[Release aggregate]
    App --> Port[Application repository contract]
    API --> Infra[In-memory repository]
    Infra -. implements .-> Port
    Infra --> Domain
```

## 2. Domain design

Model a Release as a sealed, immutable class with a private constructor, a creation method, and explicit `Submit`, `Approve`, and `Reject` operations. Store a `Guid` ID, application name, opaque version text, a `ReleaseStatus` enum value, and a nullable rejection reason. Creation generates the ID and starts in Draft. The repository keys records by ID and inserts without overwriting an existing key. Application name and version can repeat across records.

Expose read-only properties. An allowed transition returns a new snapshot of the same aggregate identity. It preserves the ID, application name, and version. A successful rejection stores the supplied reason as entered. Other states have a null reason. The aggregate checks required text with a null, empty, or whitespace check. Its operations return an explicit success or a validation or invalid-state failure. On failure the original snapshot remains intact.

| Current state | Submit | Approve | Reject with valid reason |
| --- | --- | --- | --- |
| Draft | PendingApproval | Invalid state | Invalid state |
| PendingApproval | Invalid state | Approved | Rejected |
| Approved | Invalid state | Invalid state | Invalid state |
| Rejected | Invalid state | Invalid state | Invalid state |

The API validates transport shape, including JSON parsing and GUID syntax. The aggregate validates business text and state independently of HTTP. For a well-formed command, lookup precedes transition evaluation. On an existing release, rejection validates its reason before checking the state. This makes combined failures deterministic and preserves the AC-08 behavior for otherwise valid input.

## 3. Application design

Use one application service with five methods for Create, Get, Submit, Approve, and Reject. Creation delegates validation and ID generation to the aggregate, then inserts the snapshot. Retrieval reads the current snapshot. The remaining methods pass a synchronous domain operation into the repository's atomic transition method. The service returns the snapshot or a typed failure for HTTP mapping. A duplicate generated ID must never overwrite data. If insertion reports an ID collision, create a fresh aggregate with a new ID and retry insertion.

The application owns `IReleaseRepository`, with operations to try adding a snapshot, find by ID, and apply a transition by ID. The transition accepts a synchronous function from the current Release to a domain decision, and returns the resulting snapshot, a domain failure, or a missing release outcome. There is no separate save operation for state changes. The store publishes only a successful snapshot for the same ID. The callback is limited to pure, synchronous domain work.

Register the in-memory repository as a singleton per host. Register the stateless application service as transient. ASP.NET Core endpoint handlers receive the service through dependency injection. The repository and domain have no HTTP or container dependencies.

## 4. API contract

Use a single endpoint group at `/releases`. JSON properties use camel case. The response DTO contains `id` (UUID string), `applicationName` (string), `version` (string), `status` (one of the four exact state names), and `rejectionReason` (nullable string, null until rejected). Serialize status by name. Use this DTO for every success response.

| Operation | Method and path | Request | Success | Expected client errors |
| --- | --- | --- | --- | --- |
| Create | `POST /releases` | JSON with `applicationName` and `version` | `201 Created`, release DTO, and `Location: /releases/{id}` | 400, 415 |
| Retrieve | `GET /releases/{id}` | UUID path parameter | `200 OK` with current release DTO | 400, 404 |
| Submit | `POST /releases/{id}/submit` | UUID path parameter | `200 OK` with committed release DTO | 400, 404, 409 |
| Approve | `POST /releases/{id}/approve` | UUID path parameter | `200 OK` with committed release DTO | 400, 404, 409 |
| Reject | `POST /releases/{id}/reject` | UUID path parameter and JSON with `reason` | `200 OK` with committed release DTO | 400, 404, 409, 415 |

Create and Reject accept JSON request DTOs. Submit and Approve require only an ID. The route captures the ID as text and the handler parses it so malformed IDs return 400 and syntactically valid unknown IDs return 404.

| Status | Stable error code | Condition |
| --- | --- | --- |
| 400 | `validation_error` | Missing or malformed JSON, malformed ID, or missing, empty, or blank required text |
| 404 | `release_not_found` | A valid ID has no stored release |
| 409 | `invalid_state` | A command is incompatible with the current state |
| 415 | `unsupported_media_type` | A request body uses an unsupported media type |

Use ASP.NET Core Problem Details responses with `application/problem+json`, `type`, `title`, `status`, and a stable `code` extension. Supply field-level messages in an `errors` extension when available. Keep internal exception details out of the response. Use a shared response mapper for application failures and explicitly handle transport parse failures so framework defaults do not produce an empty or differently shaped error for the documented cases.

Use ASP.NET Core OpenAPI generation with a JSON document available at `/openapi/v1.json` in the development and test hosts. Declare operation names, UUID path parameters, required request fields, enum strings, nullable response fields, response schemas, and media types through endpoint metadata or document transformations. Document the Location header for creation and the stable error codes. Verify the generated JSON directly. An interactive documentation UI is outside prototype scope.

## 5. Concurrency and storage

Use a single private lock on a repository instance and a dictionary keyed by `Guid`. Add and Get take the same lock as transitions. For a transition, hold the lock from lookup through domain evaluation and, on success, replace the dictionary entry with the complete new snapshot before releasing the lock. Return the committed snapshot directly. Failures leave the dictionary untouched. Keep JSON parsing and serialization outside the lock. The domain callback performs no I/O or asynchronous work.

A reader captures either the old or new immutable snapshot. Releasing the lock before serialization is safe because no writer can change that snapshot. Rejection status and its reason are therefore observed together. Transitions on different records serialize briefly under this lock.

For BR-04 and AC-10, valid approval and rejection requests start from the same pending record as competitors. The first to enter the critical section commits one terminal snapshot. The second evaluates the newly stored state, fails with `invalid_state`, and receives HTTP 409. Exactly one returns HTTP 200. A later GET returns the winning state and, for rejection, its stored reason. A state check followed by a separate dictionary write would leave a race even with a thread-safe dictionary. A per-record lock or compare-and-swap loop could increase throughput, with additional coordination complexity beyond this prototype.

## 6. Testing and quality gates

- Use xUnit domain tests for creation invariants, reason validation, identity preservation, and immutability. Use a parameterized 4-state by 3-command matrix with valid command inputs. Verify the three valid transitions and all nine invalid combinations.
- Exercise the application service against a fresh real in-memory store. Verify missing IDs, failure rollback, and complete snapshots. Synchronize two independent decision tasks at a start barrier and capture both outcomes with a bounded timeout. Test both serial decision orders separately for deterministic coverage of each terminal outcome. The concurrent test accepts either winner.
- Exercise the ASP.NET Core host over HTTP using a loopback Kestrel host with an ephemeral port and the platform `HttpClient`. Use the same composition as the API and a fresh host for tests that need isolation. This avoids introducing a separate test-host dependency. Cover status codes, Location, DTOs, Problem Details, and OpenAPI. Release two HTTP calls against the same pending ID and verify one 200, one 409, and a matching GET result. During the store race test, assert that readers can observe only a pending snapshot or a complete terminal snapshot.
- Configure GitHub Actions to run on pull requests to the default branch. Configure an exact SDK from `global.json` on the runner, restore dependencies, build Release configuration, and run the xUnit suite against that build. Each failed command fails the workflow. Capture actual CI and local verification evidence for the validation report and use AI-assisted review to check acceptance coverage and scope before delivery.

## 7. Development environment and reproducibility

Local work uses PowerShell 5.1 and WSL2 `Ubuntu-24.04` with the existing project-local SDK `10.0.404`. The wrapper configures the local SDK, CLI home, and NuGet packages path. `global.json` enforces the exact version. In a fresh checkout, the documented prerequisite is the approved Linux SDK provisioned at `.dotnet/` by the owner. The SDK, CLI home, and cache are ignored. A fresh package cache needs access to the approved package sources to restore. There is no required local service to provision. An installer script is outside this design.

From the WSL repository root, run the following commands once the solution exists. From PowerShell, use the WSL invocation in AGENTS.md. Request explicit approval for a blocked command through the supported permission mechanism.

```bash
bash scripts/dotnet.sh --version
bash scripts/dotnet.sh restore ReleaseFlow.slnx
bash scripts/dotnet.sh build ReleaseFlow.slnx --configuration Release --no-restore
bash scripts/dotnet.sh test ReleaseFlow.slnx --configuration Release --no-build
bash scripts/dotnet.sh run --project src/ReleaseFlow.Api --configuration Release --no-build --no-launch-profile -- --urls http://127.0.0.1:5050 --environment Development
```

For AC-14, follow the published setup from a clean checkout, confirm the pinned version, record build and test exit codes, start the API, and exercise a create and retrieve request against loopback. CI uses its runner-managed SDK at the same pin. The local SDK version and WSL-native Git status were verified previously. Build, test, API startup, and CI results are pending implementation.

## 8. Requirement traceability

The proposed checks below are the starting point for the validation traceability matrix. Record observed results and evidence in the validation report after execution.

| Criterion | Design component | Proposed verification |
| --- | --- | --- |
| AC-01 | Release creation, repository insertion, Create endpoint | `CreateDuplicateVersionReturnsDistinctDraftIds` checks two 201 responses, distinct IDs and Locations, and both records. |
| AC-02 | Request binding and aggregate creation validation | `CreateRejectsMissingEmptyOrBlankFields` varies fields and values, checks 400, and uses a recording repository in the HTTP test host to verify no insertion. |
| AC-03 | Snapshot retrieval and response mapper | `GetReturnsSnapshotWithoutMutation` verifies all fields, including the rejection reason, on repeated reads. |
| AC-04 | Submit domain operation and endpoint | `SubmitDraftThenGetReturnsPendingApproval` checks 200 and subsequent retrieval. |
| AC-05 | Approve domain operation and endpoint | `ApprovePendingThenGetReturnsApproved` checks 200 and subsequent retrieval. |
| AC-06 | Reject domain operation and endpoint | `RejectPendingThenGetReturnsReason` checks 200 and the unchanged reason on retrieval. |
| AC-07 | Domain reason validation and error mapping | `RejectInvalidReasonKeepsPendingSnapshot` checks omitted, empty, and whitespace-only reasons, verifies 400, and compares snapshots before and after. |
| AC-08 | Domain transition table and error mapping | `TransitionMatrixEnforcesLifecycle` covers all 12 pairs. `InvalidTransitionsReturnConflictAndPreserveSnapshot` covers the nine invalid HTTP combinations, including retries and resubmission. |
| AC-09 | Repository lookup and error mapping | `UnknownReleaseReturnsNotFound` checks 404 and its code across all four ID-based operations. |
| AC-10 | Atomic transition and immutable snapshots | `CompetingDecisionsCommitExactlyOne` and `ConcurrentDecisionRequestsReturnOneConflict` check the winner, loser, and retrieved snapshot. |
| AC-11 | Generated OpenAPI contract | `OpenApiDescribesReleaseOperations` inspects all five operations, input schemas, and documented success and error responses. |
| AC-12 | GitHub Actions build and test jobs | Inspect the pull request trigger, SDK pin, and failure propagation, then verify build and test outcomes on a pull request run. |
| AC-13 | Traceability matrix and validation report | Audit all 14 rows for a named test or procedure and a result with its evidence. |
| AC-14 | SDK pin, CLI wrapper, and local instructions | Follow the documented clean-checkout procedure in Section 7 and record version, build, test, startup, and smoke check results. |

## 9. Architecture decisions and limitations

| Decision | Rationale and trade-off |
| --- | --- |
| One bounded context and three production projects | Compile-time boundaries keep domain and application independent of ASP.NET Core. Hosting the in-memory adapter with the API removes an extra assembly at the cost of physical separation between those two concerns. |
| Immutable aggregate snapshots | A transition validates and constructs a replacement before publication. Snapshot allocation is a small cost for safe reads and simpler rollback. |
| Singleton dictionary with one lock | A single lock yields a straightforward atomic operation for BR-04. Decision throughput is limited to one writer at a time per process. |
| Explicit application outcomes and Problem Details | Expected failures are visible in the contract and map to stable HTTP codes. DTOs and outcome mapping require small amounts of dedicated code. |
| Minimal dependency footprint | Use ASP.NET Core and its approved OpenAPI support, the .NET base library, and xUnit with its test tooling. Additional dependencies require explicit approval. |

Records disappear on restart and each process has its own store. Correctness under contention is limited to callers reaching the same running instance. The prototype has no authenticated approval trail, durable history, or release deployment. The design assumes a local development and demonstration environment.
