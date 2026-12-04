# T09 local verification

Executed on December 4, 2026 in the feat/release-approval working tree under Ubuntu 24.04 (WSL2). Commands below ran from the repository root with the project-local SDK wrapper.

```bash
bash scripts/dotnet.sh build ReleaseFlow.slnx --configuration Release --no-restore
bash scripts/dotnet.sh test ReleaseFlow.slnx --configuration Release --no-build --filter FullyQualifiedName~ReleaseConcurrencyHttpTests --logger "console;verbosity=detailed"
bash scripts/dotnet.sh test ReleaseFlow.slnx --configuration Release --no-build --filter FullyQualifiedName~ReleaseOpenApiTests
bash scripts/dotnet.sh test ReleaseFlow.slnx --configuration Release --no-build
bash scripts/dotnet.sh run --project src/ReleaseFlow.Api --configuration Release --no-build --no-launch-profile -- --urls http://127.0.0.1:5050 --environment Development
```

| Check | Observed result |
| --- | --- |
| Release build | Succeeded with zero warnings and zero errors. |
| AC-10 HTTP race | One test passed. Approve returned 200, Reject returned 409 with invalid_state, and GET matched the complete Approved response. Both requests awaited the same start signal with a shared ten-second deadline. |
| AC-11 OpenAPI | One test passed. The live Test host served /openapi/v1.json with all five operations, request and response schemas, required UUID parameters, status values, nullable rejection reason, Location header, and documented error codes and media types. |
| Full suite | 80 passed, zero failed, zero skipped. |
| Local smoke | 12 HTTP requests passed against the separately launched Development host. The host exited with code 0 after shutdown. |

Both smoke records used application name demo and version 1.0. Each POST returned 201 with a distinct ID and matching Location. For each record, GET at Location returned Draft and Submit returned 200 with PendingApproval.

| Release ID | Decision | Repeat Submit | Final GET |
| --- | --- | --- | --- |
| 0c917478-d6e1-4b55-bc91-6e689158bd4c | Approve returned 200 with Approved. | 409 invalid_state | 200 with the complete winning snapshot and a null rejection reason. |
| a8a6b17e-45db-4da0-8907-75b6b32670cc | Reject returned 200 with Rejected and reason "Missing sign-off". | 409 invalid_state | 200 with the complete winning snapshot and the original reason. |

AC-14 clean-checkout verification remains scheduled for T11.
