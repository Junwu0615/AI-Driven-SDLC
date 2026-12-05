# ReleaseFlow demo runbook

[ZH Demo Runbook](../zh-TW/demo/README.md) · [EN README](../../README.md)

Use `ec5c191` as the human acceptance baseline. Record your own observations in this runbook or a separate copy. All HTTP status codes, response values, and test totals below are expectations until you run the procedures.

## Prepare the checkout and start the API

From Windows PowerShell, open terminal A at the checkout root in WSL. Use the existing project-local Linux SDK. Package restore requires access to NuGet.org.

```powershell
wsl -d Ubuntu-24.04 --cd /home/pc/github_backup/AI-Driven-SDLC
```

Run each line in order. Stop and record the output if a step fails or the checkout differs from the baseline.

```bash
git status --short --branch
git rev-parse --short HEAD
bash scripts/dotnet.sh --version
bash scripts/dotnet.sh restore ReleaseFlow.slnx --source https://api.nuget.org/v3/index.json
bash scripts/dotnet.sh build ReleaseFlow.slnx --configuration Release --no-restore
bash scripts/dotnet.sh test ReleaseFlow.slnx --configuration Release --no-build --no-restore
```

The checks should show HEAD `ec5c191`, and SDK `10.0.404`. The working tree may list this documentation batch. Confirm that source, tests, workflows, and build configuration are unchanged before continuing. Restore resolves the solution's packages, build produces Release binaries, and test runs the full suite against those binaries. Expect a successful restore, zero build warnings and errors, and 81 tests passed with zero failed and zero skipped.

Start the existing Release build in Development mode. Leave terminal A running after it reports that it is listening on `http://127.0.0.1:5050`.

```bash
bash scripts/dotnet.sh run --project src/ReleaseFlow.Api --configuration Release --no-build --no-launch-profile -- --urls http://127.0.0.1:5050 --environment Development
```

Open terminal B in the same Ubuntu WSL distribution with Bash. Paste the helper block once before running any scenario. It uses curl and standard Ubuntu utilities. The helper prints creation headers and JSON, then captures the UUID as part of the relative path from `Location`. Error responses remain visible for manual verification.

```bash
base=http://127.0.0.1:5050

request() {
  curl --silent --show-error --include --max-time 10 "$@"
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
    printf 'Expected HTTP 201 and a release Location header.\n' >&2
    return 1
  fi
  printf '%s\n' "$path"
}
```

Date / operator / HEAD / SDK: ____ / ____ / ____ / ____  
Restore / build / passed / failed / skipped: ____ / ____ / ____ / ____ / ____

## Scenario 01 · Approve a release

### Business context

The checkout team has completed its checks and requests approval for version `1.0`.

### Prerequisites

Keep the API running in terminal A and load the helper block in terminal B. This scenario creates its own release.

### Commands

```bash
(
  set -e
  release_path=$(create_release '{"applicationName":"checkout","version":"1.0"}')
  request "$base$release_path"
  request -X POST "$base$release_path/submit"
  request -X POST "$base$release_path/approve"
  request "$base$release_path"
)
```

### Expected results

Create returns `201` with `Location` and `Draft`. The first GET returns `200` and the same snapshot. Submit returns `200` and `PendingApproval`. Approve and the final GET return `200` and `Approved`. The `id`, `applicationName` (`checkout`), and `version` (`1.0`) stay the same. The final `rejectionReason` is `null`.

### Verification

Create / first GET / submit / approve / final GET: ____ / ____ / ____ / ____ / ____  
Release ID and final state: ____ / ____  
Outcome and deviations: ____

### Engineering explanation

BR-01 assigns a new identity and starts the aggregate in `Draft`. BR-02 permits the two transitions shown here. `Release.Create`, `Submit`, and `Approve` enforce the rules. For AC-01, AC-03, AC-04, and AC-05, see `CreateDuplicateVersionReturnsDistinctDraftIds`, `GetReturnsSnapshotWithoutMutation`, `SubmitDraftThenGetReturnsPendingApproval`, and `ApprovePendingThenGetReturnsApproved`. [Requirements](../../specs/001-release-approval/requirements.md#business-rules) · [Release.cs](../../src/ReleaseFlow.Domain/Release.cs) · [ReleaseHttpTests.cs](../../tests/ReleaseFlow.Tests/ReleaseHttpTests.cs)

### Cleanup

Rerun this block to create a fresh ID. The API has no DELETE operation. Stop the demo host to clear all of its in-memory releases.

## Scenario 02 · Reject a release and protect its terminal state

### Business context

A reviewer attempts to approve version `1.1` before submission. After submission, the reviewer finds incomplete acceptance checks and records a rejection.

### Prerequisites

Keep the API running in terminal A and load the helper block in terminal B. This scenario creates its own release.

### Commands

```bash
(
  set -e
  release_path=$(create_release '{"applicationName":"checkout","version":"1.1"}')
  request -X POST "$base$release_path/approve"
  request "$base$release_path"
  request -X POST "$base$release_path/submit"
  request "$base$release_path/reject" \
    -H 'Content-Type: application/json' --data '{"reason":"   "}'
  request "$base$release_path"
  request "$base$release_path/reject" \
    -H 'Content-Type: application/json' --data '{"reason":"Acceptance checks incomplete"}'
  request "$base$release_path"
  request -X POST "$base$release_path/submit"
  request "$base$release_path"
)
```

### Expected results

Create returns `201` and `Draft`. Approving the draft returns `409` with `code: invalid_state`, and GET returns `200` with `Draft`. Submit returns `200` and `PendingApproval`. A blank reason returns `400` with `code: validation_error` and a `reason` entry under `errors`. GET still returns `200` and `PendingApproval`. Valid rejection and the next GET return `200`, `Rejected`, and `rejectionReason: Acceptance checks incomplete`. Resubmitting returns `409` with `code: invalid_state`. The final GET returns `200` with the same rejected snapshot and reason.

### Verification

Draft approval / following GET: ____ / ____  
Submit / blank rejection / following GET: ____ / ____ / ____  
Valid rejection / following GET / resubmit / final GET: ____ / ____ / ____ / ____  
Release ID, final state, and reason: ____ / ____ / ____  
Outcome and deviations: ____

### Engineering explanation

BR-02 protects both terminal states and BR-03 requires a non-blank reason and preserves the snapshot on failure. `Release.Reject` validates the reason, `Release.Transition` checks the current status, and `ReleaseEndpoints` maps the outcomes. AC-06 through AC-08 are covered by `RejectPendingThenGetReturnsReason`, `RejectInvalidReasonKeepsPendingSnapshot`, and `InvalidTransitionsReturnConflictAndPreserveSnapshot`. [Requirements](../../specs/001-release-approval/requirements.md#business-rules) · [Release.cs](../../src/ReleaseFlow.Domain/Release.cs) · [ReleaseHttpTests.cs](../../tests/ReleaseFlow.Tests/ReleaseHttpTests.cs) · [ReleaseEndpoints.cs](../../src/ReleaseFlow.Api/ReleaseEndpoints.cs)

### Cleanup

Rerun this block to create a fresh ID. The API has no DELETE operation. Stop the demo host to clear all of its in-memory releases.

## Scenario 03 · Compete to decide the same release

### Business context

Two reviewers reach different conclusions about the submitted `1.2` release and send approval and rejection requests for the same ID.

### Prerequisites

Keep the API running in terminal A and load the helper block in terminal B. This scenario creates its own release.

### Commands

```bash
(
  set -e
  release_path=$(create_release '{"applicationName":"checkout","version":"1.2"}')
  request -X POST "$base$release_path/submit"

  response_dir=$(mktemp -d)
  trap 'rm -f -- "$response_dir/approve" "$response_dir/reject"; rmdir -- "$response_dir"' EXIT
  request -X POST "$base$release_path/approve" >"$response_dir/approve" &
  approve_pid=$!
  request "$base$release_path/reject" \
    -H 'Content-Type: application/json' --data '{"reason":"Missing sign-off"}' \
    >"$response_dir/reject" &
  reject_pid=$!

  approve_exit=0
  reject_exit=0
  wait "$approve_pid" || approve_exit=$?
  wait "$reject_pid" || reject_exit=$?
  printf '\nApprove (curl exit %s)\n' "$approve_exit"
  cat "$response_dir/approve"
  printf '\nReject (curl exit %s)\n' "$reject_exit"
  cat "$response_dir/reject"
  printf '\nFinal GET\n'
  request "$base$release_path"
  (( approve_exit == 0 && reject_exit == 0 ))
)
```

### Expected results

Create returns `201` and `Draft`. Submit returns `200` and `PendingApproval`. Exactly one decision returns `200`. The other returns `409` with `code: invalid_state`. Both curl exit codes should be `0` because HTTP errors are displayed as responses. The final GET returns `200` and matches the winner's snapshot, including the same `id` and either `Approved` with `rejectionReason: null` or `Rejected` with `rejectionReason: Missing sign-off`. Either decision may win.

### Verification

Submit / approve HTTP / reject HTTP / final GET: ____ / ____ / ____ / ____  
Release ID, winning state, reason, and whether GET matched: ____ / ____ / ____ / ____  
Outcome and deviations: ____

### Engineering explanation

BR-04 and AC-10 require one winner for two valid competing decisions. `InMemoryReleaseRepository.ApplyTransition` reads the current snapshot, evaluates the domain command, and publishes success under one lock. Background curl requests do not guarantee overlapping attempts to enter the critical section, and the lock allows one operation inside at a time. The primary concurrency evidence is `ConcurrentDecisionRequestsReturnOneConflict`. It releases two HTTP tasks through a shared start signal, asserts one winner and one conflict, and compares the final GET with the winner. `CompetingDecisionsPublishOneCompleteSnapshot` adds repository-level evidence. See the traceability matrix and validation report for the recorded results. [Requirements](../../specs/001-release-approval/requirements.md#business-rules) · [Release.cs](../../src/ReleaseFlow.Domain/Release.cs) · [ReleaseConcurrencyHttpTests.cs](../../tests/ReleaseFlow.Tests/ReleaseConcurrencyHttpTests.cs) · [InMemoryReleaseRepository.cs](../../src/ReleaseFlow.Api/Infrastructure/InMemoryReleaseRepository.cs) · [InMemoryReleaseRepositoryTests.cs](../../tests/ReleaseFlow.Tests/InMemoryReleaseRepositoryTests.cs) · [Traceability matrix](../../docs/validation/traceability-matrix.md) · [Validation report](../../docs/validation/validation-report.md)

### Cleanup

Rerun this block to create a fresh ID. The API has no DELETE operation. Stop the demo host to clear all of its in-memory releases. The command block removes its temporary response files on exit.

## Inspect the contract and delivery evidence

Retrieve the OpenAPI JSON in terminal B. Expect HTTP `200` and five operations under `paths`. Compare the create and reject request bodies and the applicable `201`, `200`, `400`, `404`, `409`, and `415` responses against the runbook.

```bash
request "$base/openapi/v1.json"
```

For AC-11 through AC-14, review the OpenAPI contract test, the historical CI steps, the traceability matrix, and the validation report. The linked main CI run is evidence for `daea6d9`. Use your own restore, build, and test output as evidence for this run. [OpenAPI test](../../tests/ReleaseFlow.Tests/ReleaseOpenApiTests.cs) · [PR #1](https://github.com/Junwu0615/AI-Driven-SDLC/pull/1) · [main CI](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47309682442/job/144961528400) · [Traceability matrix](../../docs/validation/traceability-matrix.md) · [Validation report](../../docs/validation/validation-report.md)

## Stop the API and record acceptance

Press Ctrl+C in terminal A and wait for the Bash prompt. Repeat the command below in terminal B. Expect a connection failure. Record your actual observations and owner decision after completing the run.

```bash
curl --silent --show-error --max-time 3 "$base/openapi/v1.json"
```

OpenAPI status / shutdown observed / owner decision / follow-up: ____ / ____ / ____ / ____
