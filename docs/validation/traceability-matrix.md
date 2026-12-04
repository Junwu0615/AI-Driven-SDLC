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
| AC-08 | Enforce lifecycle | [InvalidTransitionsReturnConflictAndPreserveSnapshot](../../tests/ReleaseFlow.Tests/ReleaseHttpTests.cs) and [IR-03 callback boundary](../ai/independent-review-report.md#findings) | Verified for supported commands. Internal callback limitation accepted. |
| AC-09 | Distinguish unknown IDs | [UnknownReleaseReturnsNotFound](../../tests/ReleaseFlow.Tests/ReleaseHttpTests.cs) | Passed locally |
| AC-10 | Resolve competing decisions | [ConcurrentDecisionRequestsReturnOneConflict](../../tests/ReleaseFlow.Tests/ReleaseConcurrencyHttpTests.cs) and [IR-03 callback boundary](../ai/independent-review-report.md#findings) | Verified for competing supported commands. Internal callback limitation accepted. |
| AC-11 | Publish the HTTP contract | [OpenApiDescribesReleaseOperations](../../tests/ReleaseFlow.Tests/ReleaseOpenApiTests.cs) checks the exact method and path set and each operation contract. | Verified locally with the strengthened assertion. |
| AC-12 | Run CI on PRs targeting main | [Published correction job](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47291897397/job/144902039273), [previous PR head job](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47287302449/job/144886973527), and [historical implementation run](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47277675930) | Passed for `479c35b`. See [PR checks](https://github.com/Junwu0615/AI-Driven-SDLC/pull/1/checks) for the documentation head. |
| AC-13 | Trace each criterion | [Compare IDs and resolve evidence](validation-report.md) | Passed locally |
| AC-14 | Reproduce from a checkout | [Published correction clean checkout](validation-report.md#session-004-published-candidate-and-delivery-gate), [prior exact-head checkout](validation-report.md#session-004-clean-checkout-evidence), and [historical T11 evidence](t11-checkout-verification.md) | Verified with 81 tests and POST/GET smoke on `479c35b`. |
