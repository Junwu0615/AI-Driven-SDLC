# ReleaseFlow demo runbook

[ZH Demo Runbook](../zh-TW/demo/README.md) · [EN README](../../README.md)

**Contents**

- [I. Overview](#i-overview)
- [II. Environment Preparation](#ii-environment-preparation)
- [III. Scenario 01 — Release Approval](#iii-scenario-01--release-approval)
- [IV. Scenario 02 — Rejection & Terminal State Protection](#iv-scenario-02--rejection--terminal-state-protection)
- [V. Scenario 03 — Concurrent Decisions](#v-scenario-03--concurrent-decisions)
- [VI. OpenAPI Contract Validation](#vi-openapi-contract-validation)
- [VII. API Shutdown & Cleanup](#vii-api-shutdown--cleanup)
- [VIII. Human Acceptance Summary](#viii-human-acceptance-summary)
- [IX. Engineering Notes](#ix-engineering-notes)

## I. Overview

This runbook demonstrates the ReleaseFlow approval lifecycle locally. The owner executed the recorded run on `2026-12-05` as `PC`, using acceptance baseline `ec5c191` and SDK `10.0.404`. The current documents can be reviewed from a later documentation commit. The runtime baseline remains `ec5c191`. See section VIII for the evidence boundaries and approval status.

## II. Environment Preparation

### A. Prepare terminal A

**Figure 01. Environment preparation**

```mermaid
flowchart LR
    A["WSL checkout and SDK"] --> B["Restore packages"]
    B --> C["Build Release"]
    C --> D["Run full xUnit suite"]
    D --> E["Start Development API"]
    E --> F["Initialize helpers in terminal B"]
```

Step 01. From Windows PowerShell, open Ubuntu 24.04 WSL at the checkout root. The owner-provisioned Linux SDK is under `.dotnet/`. Restore requires NuGet.org access. Keep the working tree and confirm the intended baseline before starting.

```powershell
wsl -d Ubuntu-24.04 --cd /home/pc/github_backup/AI-Driven-SDLC
```

Step 02. In Bash, run each line in order. If the checkout differs from the baseline, use a separate checkout of `ec5c191` with the pinned SDK for an exact replay. Stop and retain any failed command output. The commands confirm HEAD and SDK, restore packages, build Release, and test the resulting binaries.

```bash
git status --short --branch
git rev-parse --short HEAD
bash scripts/dotnet.sh --version
bash scripts/dotnet.sh restore ReleaseFlow.slnx --source https://api.nuget.org/v3/index.json
bash scripts/dotnet.sh build ReleaseFlow.slnx --configuration Release --no-restore
bash scripts/dotnet.sh test ReleaseFlow.slnx --configuration Release --no-build --no-restore
```

Step 03. Start the Development API and keep terminal A open. Expect `http://127.0.0.1:5050` to be listening.

```bash
bash scripts/dotnet.sh run --project src/ReleaseFlow.Api --configuration Release --no-build --no-launch-profile -- --urls http://127.0.0.1:5050 --environment Development
```

### B. Initialize terminal B

Step 04. Open a second Bash terminal in the same WSL distribution and paste the helpers once. `[READY]` confirms function definitions only. The create helper checks `201` and extracts the UUID path from `Location`. curl preserves `400` and `409` responses and appends a newline. A nonzero curl exit code indicates a curl failure, such as a timeout or failed connection.

```bash
base=http://127.0.0.1:5050

request() {
  curl --silent --show-error --include --max-time 10 \
    --write-out '\n' "$@"
}

create_release() {
  local response path
  response=$(request "$base/releases" \
    -H 'Content-Type: application/json' --data "$1") || return 1
  printf '%s\n' "$response" >&2
  path=$(printf '%s\n' "$response" |
    sed -nE 's/^[Ll][Oo][Cc][Aa][Tt][Ii][Oo][Nn]: *(\/releases\/[[:xdigit:]-]{36})\r?$/\1/p' |
    head -n 1)
  if [[ ! "$response" =~ ^HTTP/[^[:space:]]+[[:space:]]201[[:space:]] || -z "$path" ]]; then
    printf '[FAIL] Expected HTTP 201 and a release Location header.\n' >&2
    return 1
  fi
  printf '%s\n' "$path"
}
printf '[READY] ReleaseFlow demo helpers initialized.\n'
printf '[INFO] API endpoint: %s\n' "$base"
```

### C. Owner environment record

**Table 01. Environment and setup observations**

| Item | Owner observation |
| --- | --- |
| Date / operator | `2026-12-05` / `PC` |
| HEAD / SDK | `ec5c191` / `10.0.404` |
| Restore | Completed (O) |
| Release build | Completed (O). Exact warning and error counts were not supplied. |
| xUnit pass / fail / skip | Owner marked O / X / X. Exact test counts were not supplied. |

## III. Scenario 01 — Release Approval

### A. Business Context

The checkout team has completed its checks and requests approval for version `1.0`.

Verify BR-01 and BR-02 through creation, submission, and approval.

### B. Execution Flow

Keep terminal A running and load the helpers in terminal B. Each run starts with a new release ID.

**Figure 02. Normal approval sequence**

```mermaid
sequenceDiagram
    participant C as Client
    participant A as ReleaseFlow API
    C->>A: POST /releases
    A-->>C: 201 Draft and Location
    C->>A: GET release
    A-->>C: 200 Draft
    C->>A: POST submit
    A-->>C: 200 PendingApproval
    C->>A: POST approve
    A-->>C: 200 Approved
    C->>A: GET release
    A-->>C: 200 Approved
```

### C. Execution Commands

```bash
(
  set -e

  printf '\n===== Step 01: Create Release =====\n'
  printf '[EXPECTED] HTTP 201 - Draft\n'
  release_path=$(create_release '{"applicationName":"checkout","version":"1.0"}')

  printf '\n===== Step 02: Verify Draft =====\n'
  printf '[EXPECTED] HTTP 200 - Draft\n'
  request "$base$release_path"

  printf '\n===== Step 03: Submit Release =====\n'
  printf '[EXPECTED] HTTP 200 - PendingApproval\n'
  request -X POST "$base$release_path/submit"

  printf '\n===== Step 04: Approve Release =====\n'
  printf '[EXPECTED] HTTP 200 - Approved\n'
  request -X POST "$base$release_path/approve"

  printf '\n===== Step 05: Verify Final State =====\n'
  printf '[EXPECTED] HTTP 200 - Approved\n'
  request "$base$release_path"
  printf '\n===== Scenario 01 Completed =====\n'
  printf '[INFO] Review actual responses against expected results.\n'
)
```

### D. Expected & Actual Results

Create returns `201` with `Location` and `Draft`. The first GET returns `200` and the same snapshot. Submit returns `200` and `PendingApproval`. Approve and the final GET return `200` and `Approved`. The `id`, `applicationName` (`checkout`), and `version` (`1.0`) stay the same. The final `rejectionReason` is `null`.

**Table 02. Owner-observed HTTP operations**

| Step | Operation | Expected HTTP | Actual HTTP | Actual State / Result | Verdict |
| --- | --- | --- | --- | --- | --- |
| 01 | Create | 201 | 201 | `Draft` | PASS |
| 02 | GET Draft | 200 | 200 | `Draft` | PASS |
| 03 | Submit | 200 | 200 | `PendingApproval` | PASS |
| 04 | Approve | 200 | 200 | `Approved` | PASS |
| 05 | Final GET | 200 | 200 | `Approved` | PASS |

Owner-observed release ID `86d40e76-84f9-4a7f-9973-cc9bcacaa00f`. Final state `Approved`. Five operations matched expectations, with zero functional deviations.

### E. Engineering Explanation

BR-01 assigns a new identity and starts the aggregate in `Draft`. BR-02 permits the two transitions shown here. `Release.Create`, `Submit`, and `Approve` enforce the rules. For AC-01, AC-03, AC-04, and AC-05, see `CreateDuplicateVersionReturnsDistinctDraftIds`, `GetReturnsSnapshotWithoutMutation`, `SubmitDraftThenGetReturnsPendingApproval`, and `ApprovePendingThenGetReturnsApproved`. [Requirements](../../specs/001-release-approval/requirements.md#business-rules) · [Release.cs](../../src/ReleaseFlow.Domain/Release.cs) · [ReleaseHttpTests.cs](../../tests/ReleaseFlow.Tests/ReleaseHttpTests.cs) [Traceability matrix](../../docs/validation/traceability-matrix.md) · [Validation report](../../docs/validation/validation-report.md)

### F. Limitations & Cleanup

Rerun the block to create a fresh ID. The API has no DELETE operation. Stop the host to clear its in-memory records. `Completed` marks the end of the command block. Use Table 02 to compare the actual responses.

## IV. Scenario 02 — Rejection & Terminal State Protection

### A. Business Context

A reviewer attempts to approve version `1.1` before submission. After submission, the reviewer finds incomplete acceptance checks and records a rejection.

Verify that invalid requests preserve the snapshot, including the rejection reason after a terminal decision.

### B. Execution Flow

Keep terminal A running and load the helpers in terminal B. Each run starts with a new release ID.

**Figure 03. Invalid transitions and rejection (selected calls)**

```mermaid
sequenceDiagram
    participant C as Client
    participant A as ReleaseFlow API
    C->>A: Approve Draft
    A-->>C: 409 invalid_state
    C->>A: Submit Draft
    A-->>C: 200 PendingApproval
    C->>A: Reject with blank reason
    A-->>C: 400 validation_error
    C->>A: Reject with valid reason
    A-->>C: 200 Rejected with reason
    C->>A: Resubmit Rejected
    A-->>C: 409 invalid_state
    C->>A: GET release
    A-->>C: 200 Rejected with original reason
```

### C. Execution Commands

```bash
(
  set -e

  printf '\n===== Step 01: Create Release =====\n'
  printf '[EXPECTED] HTTP 201 - Draft\n'
  release_path=$(create_release '{"applicationName":"checkout","version":"1.1"}')

  printf '\n===== Step 02: Attempt Invalid Approval =====\n'
  printf '[EXPECTED] HTTP 409 - invalid_state\n'
  request -X POST "$base$release_path/approve"

  printf '\n===== Step 03: Verify Draft Unchanged =====\n'
  printf '[EXPECTED] HTTP 200 - Draft\n'
  request "$base$release_path"

  printf '\n===== Step 04: Submit Release =====\n'
  printf '[EXPECTED] HTTP 200 - PendingApproval\n'
  request -X POST "$base$release_path/submit"

  printf '\n===== Step 05: Reject with Blank Reason =====\n'
  printf '[EXPECTED] HTTP 400 - validation_error\n'
  request "$base$release_path/reject" \
    -H 'Content-Type: application/json' \
    --data '{"reason":"   "}'

  printf '\n===== Step 06: Verify Pending State Unchanged =====\n'
  printf '[EXPECTED] HTTP 200 - PendingApproval\n'
  request "$base$release_path"

  printf '\n===== Step 07: Reject with Valid Reason =====\n'
  printf '[EXPECTED] HTTP 200 - Rejected\n'
  request "$base$release_path/reject" \
    -H 'Content-Type: application/json' \
    --data '{"reason":"Acceptance checks incomplete"}'

  printf '\n===== Step 08: Verify Rejection =====\n'
  printf '[EXPECTED] HTTP 200 - Rejected\n'
  request "$base$release_path"

  printf '\n===== Step 09: Attempt Invalid Resubmission =====\n'
  printf '[EXPECTED] HTTP 409 - invalid_state\n'
  request -X POST "$base$release_path/submit"

  printf '\n===== Step 10: Verify Terminal State =====\n'
  printf '[EXPECTED] HTTP 200 - Rejected\n'
  request "$base$release_path"

  printf '\n===== Scenario 02 Completed =====\n'
  printf '[INFO] Review actual responses against expected results.\n'
)
```

### D. Expected & Actual Results

Create returns `201` and `Draft`. Approving the draft returns `409` with `code: invalid_state`, and GET returns `200` with `Draft`. Submit returns `200` and `PendingApproval`. A blank reason returns `400` with `code: validation_error` and a `reason` entry under `errors`. GET still returns `200` and `PendingApproval`. Valid rejection and the next GET return `200`, `Rejected`, and `rejectionReason: Acceptance checks incomplete`. Resubmitting returns `409` with `code: invalid_state`. The final GET returns `200` with the same rejected snapshot and reason.

**Table 03. Owner-observed HTTP operations**

| Step | Operation | Expected HTTP | Actual HTTP | Actual State / Result | Verdict |
| --- | --- | --- | --- | --- | --- |
| 01 | Create | 201 | 201 | `Draft` | PASS |
| 02 | Approve Draft | 409 | 409 | `invalid_state` | PASS |
| 03 | GET | 200 | 200 | `Draft` | PASS |
| 04 | Submit | 200 | 200 | `PendingApproval` | PASS |
| 05 | Reject with blank reason | 400 | 400 | `validation_error` | PASS |
| 06 | GET | 200 | 200 | `PendingApproval` | PASS |
| 07 | Reject with valid reason | 200 | 200 | `Rejected` | PASS |
| 08 | GET | 200 | 200 | `Rejected` | PASS |
| 09 | Resubmit | 409 | 409 | `invalid_state` | PASS |
| 10 | Final GET | 200 | 200 | `Rejected` | PASS |

Owner-observed release ID `295d1c47-4b83-48f0-9eac-decd62c0dcf6`. Final state `Rejected`. The rejection reason remained `Acceptance checks incomplete` after resubmission. All ten operations matched expectations, with zero functional deviations.

### E. Engineering Explanation

BR-02 protects both terminal states and BR-03 requires a non-blank reason and preserves the snapshot on failure. `Release.Reject` validates the reason, `Release.Transition` checks the current status, and `ReleaseEndpoints` maps the outcomes. AC-06 through AC-08 are covered by `RejectPendingThenGetReturnsReason`, `RejectInvalidReasonKeepsPendingSnapshot`, and `InvalidTransitionsReturnConflictAndPreserveSnapshot`. [Requirements](../../specs/001-release-approval/requirements.md#business-rules) · [Release.cs](../../src/ReleaseFlow.Domain/Release.cs) · [ReleaseHttpTests.cs](../../tests/ReleaseFlow.Tests/ReleaseHttpTests.cs) · [ReleaseEndpoints.cs](../../src/ReleaseFlow.Api/ReleaseEndpoints.cs) [Traceability matrix](../../docs/validation/traceability-matrix.md) · [Validation report](../../docs/validation/validation-report.md)

### F. Limitations & Cleanup

Rerun the block to create a fresh ID. The API has no DELETE operation. Stop the host to clear its in-memory records. `Completed` marks the end of the command block. Use Table 03 to compare the actual responses.

## V. Scenario 03 — Concurrent Decisions

### A. Business Context

Two reviewers reach different conclusions about the submitted `1.2` release and send approval and rejection requests for the same ID.

Verify one committed decision and a final snapshot that agrees with it.

### B. Execution Flow

Keep terminal A running and load the helpers in terminal B. Each run starts with a new release ID.

**Figure 04. Competing decisions (logical order under the lock)**

```mermaid
sequenceDiagram
    participant C as Bash curl jobs
    participant A as API
    participant S as Application Service
    participant R as Repository
    participant D as Release aggregate
    par Background approve
        C->>A: POST approve for pending ID
    and Background reject
        C->>A: POST reject for same ID
    end
    Note over A,R: Either decision may acquire the lock first
    A->>S: Pass decision that will acquire lock first
    S->>R: ApplyTransition with domain callback
    Note over R,D: Lock held from lookup through successful write
    R->>R: Read PendingApproval snapshot
    R->>D: Invoke callback on current snapshot
    D-->>R: Successful terminal snapshot
    R->>R: Publish snapshot and release lock
    R-->>S: Successful snapshot
    S-->>A: Success
    A-->>C: 200 with winning snapshot
    A->>S: Process competing decision
    S->>R: ApplyTransition with domain callback
    Note over R,D: Lock held during lookup and evaluation
    R->>R: Read winning terminal snapshot
    R->>D: Invoke callback on current snapshot
    D-->>R: InvalidState
    R-->>S: Release lock without write
    S-->>A: InvalidState
    A-->>C: 409 invalid_state
    C->>A: GET same ID after both requests finish
    A-->>C: 200 with winning snapshot
```

### C. Execution Commands

```bash
(
  set -e

  printf '\n===== Step 01: Create Release =====\n'
  printf '[EXPECTED] HTTP 201 - Draft\n'
  release_path=$(create_release '{"applicationName":"checkout","version":"1.2"}')

  printf '\n===== Step 02: Submit Release =====\n'
  printf '[EXPECTED] HTTP 200 - PendingApproval\n'
  request -X POST "$base$release_path/submit"

  printf '\n[INFO] Preparing temporary response files.\n'
  response_dir=$(mktemp -d)

  trap 'rm -f -- "$response_dir/approve" "$response_dir/reject"; rmdir -- "$response_dir"' EXIT

  printf '[INFO] Temporary directory: %s\n' "$response_dir"

  printf '\n===== Step 03: Start Approval Request =====\n'
  printf '[INFO] Sending Approve and Reject requests in background.\n'
  printf '[EXPECTED] Exactly one HTTP 200 and one HTTP 409.\n'

  request -X POST "$base$release_path/approve" \
    >"$response_dir/approve" &
  approve_pid=$!

  printf '\n===== Step 04: Start Rejection Request =====\n'
  request "$base$release_path/reject" \
    -H 'Content-Type: application/json' \
    --data '{"reason":"Missing sign-off"}' \
    >"$response_dir/reject" &
  reject_pid=$!

  printf '\n[INFO] Waiting for both requests.\n'

  approve_exit=0
  reject_exit=0

  wait "$approve_pid" || approve_exit=$?
  wait "$reject_pid" || reject_exit=$?

  printf '\n[INFO] Step 03 approval result\n'
  printf '[INFO] curl exit code: %s\n' "$approve_exit"
  cat "$response_dir/approve"

  printf '\n[INFO] Step 04 rejection result\n'
  printf '[INFO] curl exit code: %s\n' "$reject_exit"
  cat "$response_dir/reject"

  printf '\n===== Step 05: Verify Final State =====\n'
  printf '[EXPECTED] Final state must match the successful decision.\n'
  request "$base$release_path"

  if (( approve_exit != 0 || reject_exit != 0 )); then
    printf '[FAIL] At least one decision request had a curl transport error.\n' >&2
    exit 1
  fi

  printf '\n===== Scenario 03 Completed =====\n'
  printf '[INFO] Review HTTP status codes and final state.\n'
  printf '[INFO] The EXIT trap attempts to remove temporary response files.\n'
)
```

### D. Expected & Actual Results

Create returns `201` and `Draft`. Submit returns `200` and `PendingApproval`. Exactly one decision returns `200`. The other returns `409` with `code: invalid_state`. Both curl exit codes should be `0` because HTTP errors are displayed as responses. The final GET returns `200` and matches the winner's snapshot, including the same `id` and either `Approved` with `rejectionReason: null` or `Rejected` with `rejectionReason: Missing sign-off`. Either decision may win.

**Table 04. Owner-observed HTTP operations**

| Step | Operation | Expected HTTP | Actual HTTP | Actual State / Result | Verdict |
| --- | --- | --- | --- | --- | --- |
| 01 | Create | 201 | 201 | `Draft` | PASS |
| 02 | Submit | 200 | 200 | `PendingApproval` | PASS |
| 03 | Concurrent Approve | 200 / 409 | 200 | `Approved` | PASS |
| 04 | Concurrent Reject | 200 / 409 | 409 | `invalid_state` | PASS |
| 05 | Final GET | 200 | 200 | `Approved` | PASS |

Owner-observed release ID `13cfd3e7-b1d5-4850-9f3d-07059e38a997`. Approve won with `Approved` and `rejectionReason: null`. Final GET matched the winner. Both curl processes returned `0`. All five operations matched expectations, with zero functional deviations. These rows correspond to historical output steps 01, 02, 06, 07, and 08.

### E. Engineering Explanation

BR-04 and AC-10 require one winner for two valid competing decisions. `InMemoryReleaseRepository.ApplyTransition` reads the current snapshot, evaluates the domain command, and publishes success under one lock. Background curl requests do not guarantee overlapping attempts to enter the critical section, and the lock allows one operation inside at a time. The primary concurrency evidence is `ConcurrentDecisionRequestsReturnOneConflict`. It releases two HTTP tasks through a shared start signal, asserts one winner and one conflict, and compares the final GET with the winner. `CompetingDecisionsPublishOneCompleteSnapshot` adds repository-level evidence. See the traceability matrix and validation report for the recorded results. [Requirements](../../specs/001-release-approval/requirements.md#business-rules) · [Release.cs](../../src/ReleaseFlow.Domain/Release.cs) · [ReleaseConcurrencyHttpTests.cs](../../tests/ReleaseFlow.Tests/ReleaseConcurrencyHttpTests.cs) · [InMemoryReleaseRepository.cs](../../src/ReleaseFlow.Api/Infrastructure/InMemoryReleaseRepository.cs) · [InMemoryReleaseRepositoryTests.cs](../../tests/ReleaseFlow.Tests/InMemoryReleaseRepositoryTests.cs) · [Traceability matrix](../../docs/validation/traceability-matrix.md) · [Validation report](../../docs/validation/validation-report.md) [Traceability matrix](../../docs/validation/traceability-matrix.md) · [Validation report](../../docs/validation/validation-report.md)

### F. Limitations & Cleanup

Rerun the block to create a fresh ID. The API has no DELETE operation. Stop the host to clear its in-memory records. `Completed` marks the end of the command block. Use Table 04 to compare the actual responses.

The block captures both `wait` statuses explicitly so `set -e` does not abort on the first failed background job. The `EXIT` trap attempts to remove the two response files and their per-run `mktemp` directory. The owner’s original notes referenced `/tmp/tmp.ERDVpo1Swb` for that particular run. Temporary file cleanup and server-side request overlap were not independently verified.

## VI. OpenAPI Contract Validation

### A. Retrieve the document

From terminal B, retrieve the OpenAPI JSON for the Development host. The owner observed OpenAPI `3.1.1`. Tables 05–07 describe the contract inspection, including documented `404` and `415` responses. Those two errors were not sent as live requests during this acceptance run.

```bash
request "$base/openapi/v1.json"
```

### B. Owner contract inspection

**Table 05. Contract checklist**

| Step | Item | Expected result | Observed result | Verdict |
| --- | --- | --- | --- | --- |
| 01 | OpenAPI Endpoint | HTTP 200 | HTTP 200 | PASS |
| 02 | API Operations | 5 | 5 | PASS |
| 03 | Create Request | Required `applicationName`, `version` | Matched | PASS |
| 04 | Reject Request | Required `reason` | Matched | PASS |
| 05 | Path Parameter | UUID | Matched | PASS |
| 06 | Success Responses | 200, 201 | Matched | PASS |
| 07 | Error Responses | 400, 404, 409, 415 | Matched | PASS |
| 08 | Location Header | Resource path on creation | Defined | PASS |
| 09 | ReleaseResponse Schema | Complete fields and status enum | Matched | PASS |
| 10 | ProblemDetails Schema | Standard error structure and `code` | Matched | PASS |

**Table 06. Documented operations and responses**

| Method | Endpoint | Success | Error | Verdict |
| --- | --- | --- | --- | --- |
| POST | `/releases` | 201 | 400, 415 | PASS |
| GET | `/releases/{id}` | 200 | 400, 404 | PASS |
| POST | `/releases/{id}/submit` | 200 | 400, 404, 409 | PASS |
| POST | `/releases/{id}/approve` | 200 | 400, 404, 409 | PASS |
| POST | `/releases/{id}/reject` | 200 | 400, 404, 409, 415 | PASS |

**Table 07. Schema checks**

| Schema | Item | Verdict |
| --- | --- | --- |
| ReleaseResponse | `id`, `applicationName`, `version`, `status`, `rejectionReason` | PASS |
| Status Enum | `Draft`, `PendingApproval`, `Approved`, `Rejected` | PASS |
| Rejection Reason | `string` / `null` | PASS |
| ProblemDetails | `type`, `title`, `status`, `code` | PASS |
| Validation Errors | Array of messages per field | PASS |

For AC-11, compare the documented operations with `OpenApiDescribesReleaseOperations`. For the relationship with CI and traceability, see section IX.

[ReleaseOpenApiTests.cs](../../tests/ReleaseFlow.Tests/ReleaseOpenApiTests.cs)

## VII. API Shutdown & Cleanup

### A. Stop the host

Step 01. Press Ctrl+C in terminal A and wait for the Bash prompt. Step 02. Run the following command in terminal B. The expected result is a failed connection to the loopback endpoint.

```bash
curl --silent --show-error --max-time 3 "$base/openapi/v1.json"
```

### B. Owner shutdown observations

> curl: (7) Failed to connect to 127.0.0.1 port 5050 after 0 ms: Couldn't connect to server

**Table 08. Shutdown and connectivity**

| Step | Item | Expected result | Observed result | Verdict |
| --- | --- | --- | --- | --- |
| 01 | During API execution | Reachable | HTTP 200 | PASS |
| 02 | Request after shutdown | Connection fails | Connection failed | PASS |
| 03 | curl Exit Code | 7 | 7 | PASS |
| 04 | API Endpoint Availability | Unavailable | Unavailable | PASS |

The evidence covers endpoint reachability. Residual processes and temporary file cleanup were not independently verified.

## VIII. Human Acceptance Summary

### A. Owner-Executed Evidence

**Table 09. Owner observations on 2026-12-05**

| Item | Observed result |
| --- | --- |
| Scenario 01 | 5/5 |
| Scenario 02 | 10/10 |
| Scenario 03 | 5/5 |
| Total business HTTP operations matched | 20/20 |
| Observed functional deviations | 0 |
| OpenAPI Endpoint | HTTP 200 |
| OpenAPI Version | 3.1.1 |
| OpenAPI Operations | 5/5 |
| API shutdown connectivity | curl error 7 — connection failed |
| Human Acceptance | Approved by the owner for `ec5c191` |

Release Delivery is Pending Owner Authorization. See the [Session 006 archive](../ai/sessions/006-human-acceptance-and-demo-preparation.md).

### B. Evidence boundaries

**Table 10. Evidence provenance and limitations**

| Category | Scope |
| --- | --- |
| Owner-Executed Evidence | Tables 01–09 record the owner's setup marks, HTTP observations, OpenAPI inspection, and shutdown connectivity at `ec5c191`. |
| Historical Automated Validation Evidence | The clean-checkout validation at `479c35b` and the main CI run at `daea6d9` recorded 81 passing tests each. |
| Current Agent Verification | Documentation checks cover structure, Bash snippets, local links, and Git scope. Owner runtime observations remain attributed to the owner. |
| Expected Results | Scenario and contract expectations derive from approved requirements, design, and code. |
| Known Limitations | Single-process volatile storage and IR-03 apply. Either concurrent decision may win. |
| NOT EVALUATED | Owner-run exact build and test statistics, live 404 and 415 requests, server-side request overlap, residual processes, and temporary cleanup have no independently confirmed evidence in this run. |

[Validation report](../../docs/validation/validation-report.md#session-004-published-candidate-and-delivery-gate) · [main CI](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47309682442/job/144961528400)

## IX. Engineering Notes

### A. Scope and project boundaries

ReleaseFlow records approval decisions for software releases in one bounded context. Requester and reviewer are business roles. The prototype scope excludes frontend, authenticated identity, authorization, separation of duties, deployment, durable storage, microservices, and message brokers.

**Figure 05. Layered architecture**

```mermaid
flowchart LR
    C["HTTP caller"] --> A["API project: endpoints and composition"]
    A --> S["Application project: use cases"]
    S --> P["Application contract: IReleaseRepository"]
    S --> D["Domain project: Release aggregate"]
    A --> I["Infrastructure in API project: in-memory store"]
    I -.->|implements| P
    I --> D
```

**Table 11. Project and implementation responsibilities**

| Component | Responsibility |
| --- | --- |
| API | Endpoints map HTTP to application use cases. The composition root registers OpenAPI and the repository implementation. |
| Application | Coordinates use cases and owns `IReleaseRepository`. It applies domain operations to the supplied current snapshot. |
| Domain | Owns the immutable `Release` aggregate and its lifecycle rules. |
| Infrastructure | Implements process-local storage inside the API project. The repository depends on the Application contract and Domain types. |

[Approved requirements](../../specs/001-release-approval/requirements.md#scope-and-non-goals) · [Approved design](../../specs/001-release-approval/design.md#1-architecture-overview) · [ReleaseApiHost.cs](../../src/ReleaseFlow.Api/ReleaseApiHost.cs)

### B. Aggregate and immutable snapshots

**Figure 06. Release lifecycle**

```mermaid
stateDiagram-v2
    [*] --> Draft: Create
    Draft --> PendingApproval: Submit
    PendingApproval --> Approved: Approve
    PendingApproval --> Rejected: Reject with non-blank reason
```

Creation assigns a UUID and requires nonblank application name and version. Version is opaque text and may repeat. A successful transition returns a new immutable snapshot with the same identity, name, and version. A valid rejection stores the original reason. Other states have a null reason. A failed operation preserves the previous snapshot.

[Release.cs](../../src/ReleaseFlow.Domain/Release.cs)

### C. Atomic transitions and IR-03

One repository lock covers lookup, execution of the domain callback, and publication of a successful snapshot. The lock serializes transitions across IDs within the host. JSON serialization can happen after the lock is released because a captured snapshot cannot change. Figure 04 illustrates the same guarantee for competing decisions.

IR-03 covers callers that violate the repository contract. The repository checks identity. A callback returning an older snapshot with the same ID can still roll back a terminal state. `CallbackContractViolationCanRepublishAnOlderSameIdSnapshot` demonstrates this accepted limitation. The supported HTTP path uses synchronous, pure domain operations on the current snapshot.

[IReleaseRepository.cs](../../src/ReleaseFlow.Application/IReleaseRepository.cs) · [InMemoryReleaseRepository.cs](../../src/ReleaseFlow.Api/Infrastructure/InMemoryReleaseRepository.cs) · [InMemoryReleaseRepositoryTests.cs](../../tests/ReleaseFlow.Tests/InMemoryReleaseRepositoryTests.cs) · [IR-03 disposition](../../docs/ai/independent-review-report.md#findings)

### D. HTTP and OpenAPI

**Table 12. Problem Details codes**

| HTTP | code | Meaning |
| --- | --- | --- |
| 400 | `validation_error` | Request validation failed, such as a malformed ID or blank rejection reason. |
| 404 | `release_not_found` | The ID is valid but no record exists. |
| 409 | `invalid_state` | The current state disallows the command. |
| 415 | `unsupported_media_type` | The request body uses an unsupported media type or encoding. |

The API maps failures to `application/problem+json` with a stable `code` and optional field-level `errors`. Development and Test hosts expose the generated OpenAPI JSON. Section VI records the owner’s contract inspection.

[ReleaseEndpoints.cs](../../src/ReleaseFlow.Api/ReleaseEndpoints.cs) · [ReleaseOpenApi.cs](../../src/ReleaseFlow.Api/ReleaseOpenApi.cs)

### E. Engineering quality gates

**Figure 07. Engineering quality gates and evidence**

```mermaid
flowchart LR
    R["Approved requirements and ACs"] --> D["Approved design and tasks"]
    D --> T["TDD and xUnit verification"]
    T --> C["GitHub Actions: restore, build, test"]
    R --> M["Traceability matrix"]
    T --> M
    C --> V["Validation report"]
    M --> V
    V --> H["Owner acceptance decision"]
    O["Owner-executed observations"] --> H
```

SDD supplies approved requirements and acceptance criteria. DDD places lifecycle rules in the aggregate. TDD and xUnit exercise those rules, HTTP behavior, and the repository boundary. GitHub Actions restores, builds, and tests PRs targeting `main`. The `main` push trigger ignores changes limited to `docs/**` and `README.md`. AC-12 covers CI, AC-13 links each criterion to evidence, and AC-14 covers checkout reproducibility.

[Approved task plan](../../specs/001-release-approval/tasks.md) · [CI](../../.github/workflows/ci.yml) · [PR #1](https://github.com/Junwu0615/AI-Driven-SDLC/pull/1) · [Traceability matrix](../../docs/validation/traceability-matrix.md)

### F. Production evidence gaps

The evidence covers a local prototype with a volatile store and a process-local lock. A production deployment claim would require evidence for durable records, consistency across instances, authenticated and authorized decisions, auditability, and operational readiness.

[Retrospective](../../docs/ai/retrospective-report.md)
