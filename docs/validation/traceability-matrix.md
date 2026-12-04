# ReleaseFlow acceptance traceability

Baseline: [approved requirements](../../specs/001-release-approval/requirements.md). See the [validation report](validation-report.md) for observed outcomes, review findings and remaining evidence.

| ID | Acceptance focus | Test or verification procedure | Status |
| --- | --- | --- | --- |
| AC-01 | Create distinct drafts | [CreateDuplicateVersionReturnsDistinctDraftIds](../../tests/ReleaseFlow.Tests/ReleaseHttpTests.cs) | Passed locally |
| AC-02 | Reject invalid creation | [CreateRejectsMissingEmptyOrBlankFields](../../tests/ReleaseFlow.Tests/ReleaseHttpTests.cs) | Passed locally |
| AC-03 | Read without mutation | [GetReturnsSnapshotWithoutMutation](../../tests/ReleaseFlow.Tests/ReleaseHttpTests.cs) | Passed locally |
| AC-04 | Submit a draft | [SubmitDraftThenGetReturnsPendingApproval](../../tests/ReleaseFlow.Tests/ReleaseHttpTests.cs) | Passed locally |
| AC-05 | Approve a pending release | [ApprovePendingThenGetReturnsApproved](../../tests/ReleaseFlow.Tests/ReleaseHttpTests.cs) | Passed locally |
| AC-06 | Reject with a reason | [RejectPendingThenGetReturnsReason](../../tests/ReleaseFlow.Tests/ReleaseHttpTests.cs) | Passed locally |
| AC-07 | Validate rejection reason | [RejectInvalidReasonKeepsPendingSnapshot](../../tests/ReleaseFlow.Tests/ReleaseHttpTests.cs) | Passed locally |
| AC-08 | Enforce lifecycle | [InvalidTransitionsReturnConflictAndPreserveSnapshot](../../tests/ReleaseFlow.Tests/ReleaseHttpTests.cs) | Passed locally |
| AC-09 | Distinguish unknown IDs | [UnknownReleaseReturnsNotFound](../../tests/ReleaseFlow.Tests/ReleaseHttpTests.cs) | Passed locally |
| AC-10 | Resolve competing decisions | [ConcurrentDecisionRequestsReturnOneConflict](../../tests/ReleaseFlow.Tests/ReleaseConcurrencyHttpTests.cs) | Passed locally |
| AC-11 | Publish the HTTP contract | [OpenApiDescribesReleaseOperations](../../tests/ReleaseFlow.Tests/ReleaseOpenApiTests.cs) | Passed locally |
| AC-12 | Run CI on PRs targeting main | [Inspect PR #1 checks](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47277675930) | Passed on GitHub Actions |
| AC-13 | Trace each criterion | [Compare IDs and resolve evidence](validation-report.md) | Passed locally |
| AC-14 | Reproduce from a checkout | [Follow README in a fresh candidate checkout](t11-checkout-verification.md) | Passed locally |
