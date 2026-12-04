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

## Trace verification procedure

Extract all acceptance IDs from the approved requirements and compare them with the first column of the matrix and results table. Require exactly one row per ID in each table. Resolve each matrix link relative to the matrix file and confirm each linked test method exists in its target source. Inspect the hosted CI row for the run and observed outcome.
