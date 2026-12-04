# ReleaseFlow validation report

## Candidate and disposition

On December 4, 2026, T12 reviewed the uncommitted candidate on `feat/release-approval`. The approved specification directory matched baseline `723287d`. Thirteen criteria have local evidence. AC-12 passed on GitHub Actions. Delivery awaits owner review.

## T12 execution

In Ubuntu 24.04 under WSL2, the following commands completed successfully from the repository root.

```bash
bash scripts/dotnet.sh --version
bash scripts/dotnet.sh build ReleaseFlow.slnx --configuration Release --no-restore
bash scripts/dotnet.sh test ReleaseFlow.slnx --configuration Release --no-build --no-restore
```

The SDK reported 10.0.404. Release build produced zero warnings and zero errors. The full xUnit run passed 80 cases with zero failures and zero skips. Earlier live and checkout results retain their original provenance in the [T09 race and smoke record](t09-local-verification.md), [T10 local CI record](t10-local-verification.md) and [T11 checkout record](t11-checkout-verification.md).

## AI-assisted review findings

- **Scope and lifecycle.** The API exposes five release operations in one bounded context. Release owns validation and state changes. Each successful transition constructs a new snapshot with the original identity. The service retries a generated-ID collision through a fresh aggregate.
- **Atomic decisions.** The singleton repository holds its private lock across lookup, domain evaluation and publication. Readers take the same lock. Validation and state failures leave the stored reference intact. The store tests cover both serial decision orders and concurrent readers. The HTTP race uses a shared start gate and cancellation deadline and compares the full GET payload to the winner.
- **HTTP errors.** Malformed JSON and IDs, unsupported media types, missing records and invalid states have distinct tested mappings where required. T07 found that request metadata intercepted the 415 response before the endpoint. The document-only transformer corrected that behavior. The HTTP and OpenAPI tests passed again in T12.
- **Evidence boundary.** T11 started from a clean local clone at `b37c611` and overlaid 29 candidate files because implementation had no commit. Its cold restore and smoke results apply to that candidate. Storage is process-local. The release scope provides neither durable decisions nor authenticated reviewers.
- **Hosted CI.** The owner authorized publication after T12 review. [PR #1](https://github.com/Junwu0615/AI-Driven-SDLC/pull/1) targeted main. [ReleaseFlow CI](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47277675930) completed successfully on December 4, 2026 for PR head `4381f130a5fb3702b4c814d05c52827cd87acf09`. The runner reported SDK 10.0.404. Restore succeeded, Release build reported zero warnings and errors, and xUnit reported 80 passed, zero failed and zero skipped. The build-and-test job succeeded. T10 records the local failure propagation simulations.

## Results by criterion

The [traceability matrix](traceability-matrix.md) identifies the test or procedure for each row.

| ID | Observed result |
| --- | --- |
| AC-01 | Two creations with identical input returned 201, distinct generated IDs and matching Locations. Both records were readable as Draft. |
| AC-02 | Six omitted, empty and blank field cases returned 400. The recording repository observed zero insert attempts. |
| AC-03 | Repeated GETs returned the complete rejected DTO and reason. The store retained the same snapshot. |
| AC-04 | Submit returned 200 and GET returned the same PendingApproval snapshot. |
| AC-05 | Approve returned 200 and GET returned the same Approved snapshot. |
| AC-06 | Reject returned 200 and GET retained the complete Rejected snapshot and reason including whitespace. |
| AC-07 | Omitted, empty and blank reasons produced field-level validation errors and left the pending snapshot intact. |
| AC-08 | All nine forbidden pairs returned 409 invalid_state and preserved the prior snapshot. Domain tests also covered all 12 pairs. |
| AC-09 | Get, Submit, Approve and Reject returned 404 release_not_found for unknown IDs. Malformed IDs returned 400 in separate tests. |
| AC-10 | The bounded HTTP race passed. The recorded T09 run observed approval 200, rejection 409 and a GET matching the winner. |
| AC-11 | The live Test host served a document covering five operations, schemas, UUIDs, Location, status names, nullability and all expected responses. |
| AC-12 | [GitHub Actions](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47277675930) passed SDK selection, restore, Release build and all 80 xUnit tests on PR #1. T10 records the local failure propagation simulations. |
| AC-13 | All 14 approved IDs have a unique matrix row, a named test or procedure, and a reported outcome. Evidence links and named test methods were checked. |
| AC-14 | T11 restored four projects, built Release, passed 80 tests, started the API, created a release (201) and retrieved the same DTO (200). |

## Session 004 clean checkout evidence

AC-14 was verified at PR #1 head `52298b0e263f9fe7730ce13e6b338e35aaa8c075` on December 4, 2026. The local HEAD, remote PR head and GitHub check revision matched. The [hosted job](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47287302449/job/144886973527) built synthetic merge revision `372188396b20ae814907c169b0ffdccbeab445ee` with SDK 10.0.404 and passed 80 tests. The clean checkout tested the exact PR head in Ubuntu 24.04 under WSL2.

The successful run started with an independent Git object store, a detached HEAD, empty project-local CLI and NuGet directories, and no `bin` or `obj` outputs. The SDK symlink pointed to the owner-provisioned Linux SDK. The checkout received no working-tree source or build outputs. The principal commands were:

```bash
git clone --no-local --no-checkout /home/pc/github_backup/AI-Driven-SDLC /tmp/releaseflow-ac14.u7q3mcr6/checkout
cd /tmp/releaseflow-ac14.u7q3mcr6/checkout
git checkout --detach 52298b0e263f9fe7730ce13e6b338e35aaa8c075
ln -s /home/pc/github_backup/AI-Driven-SDLC/.dotnet .dotnet
bash scripts/dotnet.sh --version
bash scripts/dotnet.sh restore ReleaseFlow.slnx --source https://api.nuget.org/v3/index.json
bash scripts/dotnet.sh build ReleaseFlow.slnx --configuration Release --no-restore
bash scripts/dotnet.sh test ReleaseFlow.slnx --configuration Release --no-build --no-restore
bash scripts/dotnet.sh run --project src/ReleaseFlow.Api --configuration Release --no-build --no-launch-profile -- --urls http://127.0.0.1:5050 --environment Development
```

The wrapper reported SDK 10.0.404. Restore completed for all four projects. Release build completed with zero warnings and errors. xUnit reported 80 passed, zero failed and zero skipped. The Development host listened on WSL loopback. After a readiness retry, OpenAPI returned 200. A `curl --include` POST to `/releases` with `{"applicationName":"demo","version":"1.0"}` returned 201 and `Location: /releases/396fdd23-8d0e-4582-8d5e-afe055050543`. GET of that Location returned 200. The JSON bodies matched, including `Draft` status and a null rejection reason. An additional default API process returned 404 for that ID. Both process groups exited successfully and both listeners closed. The temporary clone was removed and the primary worktree remained clean.

The first run also passed the build, tests and smoke assertions, but its final Git check saw the temporary SDK symlink as untracked and the script exited 1. The successful run removed the symlink before the final clean status check and exited 0. The [earlier T11 result](t11-checkout-verification.md) retains its original provenance as an overlaid, uncommitted candidate. NuGet.org and the owner-provisioned SDK were prerequisites for the clean checkout run.

## Session 004 local correction verification

The owner authorized the local corrections on December 4, 2026. The validation clone checked out `52298b0e263f9fe7730ce13e6b338e35aaa8c075` and applied the local Git diff. This run covers the uncommitted code and test changes. The exact-head clean checkout above covers the published revision.

Using the same README commands, SDK 10.0.404 restored four projects from NuGet.org. Release build completed with zero warnings and errors. xUnit reported 81 passed, zero failed and zero skipped before and after fault injection. The Development host returned OpenAPI 200, POST 201 with `Location: /releases/a374180e-8372-4636-9a68-f86d2d8fe1c7`, and matching GET 200 with a Draft snapshot. The listener closed and the clone was removed. The first verification script stopped after the IR-04 assertion failed as expected because `rg` was unavailable in WSL. The successful rerun used `grep` and exited 0.

| Finding | Disposition | Verification |
| --- | --- | --- |
| IR-01 | **VERIFIED** | Exact-head results appear in the preceding section and are linked from AC-14. Earlier T11 evidence remains available. |
| IR-02 | **FIXED** | `git diff --check b37c61162eecd8b959cc8a24b7a7dd4464706c47` exited 0 against the local working tree, which includes the published PR changes and the uncommitted corrections. |
| IR-03 | **ACCEPTED LIMITATION** | `CallbackContractViolationCanRepublishAnOlderSameIdSnapshot` confirmed that an internal callback can replace an Approved snapshot with an older PendingApproval snapshot of the same ID. The store checks identity. The callback owns provenance. The full suite passed the HTTP lifecycle and concurrency cases that apply domain commands to the current snapshot. |
| IR-04 | **FIXED** | `SeparateHostsDoNotShareReleaseData` passed with two default hosts in one process. A temporary shared repository produced `Expected: NotFound` and `Actual: OK`. |
| IR-05 | **FIXED** | `OpenApiDescribesReleaseOperations` passed with the exact five operations. A temporary `DELETE /releases/{id}` produced an unexpected method and path in the collection assertion. |

Both fault injections ran only in the validation clone. After restoration, the clone diff matched the original patch and the full test suite passed again.

## Session 004 published candidate and delivery gate

The owner approved the corrections, explicitly accepted the IR-03 residual risk, and authorized publication to `origin/feat/release-approval`. The program contract and test commit is `1f1cc234ee64a363e6f5198db881db17f13b0185`. The published validation candidate is `479c35b485fd12e4580149a6aed0d9d699447fa7`. Its PR head and remote branch matched. The [candidate CI job](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47291897397/job/144902039273) built synthetic merge revision `4bbb9d95414d59775abf5ea566e3d9201b334808` with SDK 10.0.404, zero build warnings or errors, and 81 passed, zero failed and zero skipped. GitGuardian also succeeded.

AC-14 passed on December 4, 2026 after cloning directly from GitHub with `git clone --no-local --no-checkout --single-branch --branch feat/release-approval` and checking out `479c35b485fd12e4580149a6aed0d9d699447fa7` in detached mode. The checkout started with no build outputs or package cache. The existing Linux SDK was linked at `.dotnet`. The README commands above selected SDK 10.0.404, restored four projects from NuGet.org, built Release with zero warnings and errors, and passed all 81 tests with zero failures and skips. The Development host returned OpenAPI 200, POST 201 with `Location: /releases/6c9f0425-dc5f-4cb7-86b0-6578a42642cb`, and GET 200 with the same Draft DTO and null rejection reason. A second API process returned 404 for that ID. Both listeners closed, the temporary checkout was removed, and the PR whitespace check passed against base `b37c61162eecd8b959cc8a24b7a7dd4464706c47`.

GitHub reported `main` as unprotected, no applicable branch rules or repository rulesets, and no configured required status checks in the branch protection response. PR #1 showed no formal reviews, review requests, or review decision. The owner approved the independent AI review in conversation. Final delivery remains subject to the owner's explicit approval.

The follow-up evidence commit covers documentation only. AC-14 evidence is pinned to `479c35b`; verify that the evidence commit changes only the delivery records and confirm hosted checks for its exact SHA on the [PR checks page](https://github.com/Junwu0615/AI-Driven-SDLC/pull/1/checks). Rerun the full clean checkout procedure if executable, test, workflow, dependency, or setup inputs change.

## Trace verification procedure

Extract all acceptance IDs from the approved requirements and compare them with the first column of the matrix and results table. Require exactly one row per ID in each table. Resolve each matrix link relative to the matrix file and confirm each linked test method exists in its target source. Inspect the hosted CI row for the run and observed outcome.
