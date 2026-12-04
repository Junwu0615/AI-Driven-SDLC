# ReleaseFlow engineering workflow

The owner approved requirements, design and task planning separately. The [decision log](decision-log.md) records these gates and the implementation approvals. The [approved task plan](../../specs/001-release-approval/tasks.md) defines task scope and acceptance checks.

| Stage | Session evidence |
| --- | --- |
| T01 environment | SDK 10.0.404, approved NuGet.org restore, four net10.0 projects, and a successful Release build. |
| T02 creation TDD | Red reached compiler error CS0234 before the Domain types existed. Green passed nine tests. Refactoring field names to use nameof retained all nine passes. |
| T03 transition TDD | The initial test compile failed with CS0117. After adding signatures, all 16 tests failed with NotImplementedException. Implementing and then factoring the transition logic produced 16 passes and 25 total regression passes. |
| T04 repository TDD | Seven executable tests failed before the repository methods were implemented. All seven then passed, with 32 total regression passes. |
| T05 application TDD | Nine tests failed against the method stubs, then passed with the real repository and application service. The full suite passed 41 cases. |
| T06 through T09 HTTP and OpenAPI | Live HTTP checks, isolated Kestrel tests and bounded competition checks covered transport, contract and concurrency. The suite reached 80 passes. See the [local regression evidence](../validation/t09-local-verification.md). |
| T10 and T11 automation and reproducibility | The owner approved local CI evidence and the checkout procedure. The hosted PR check remains pending. |
| T12 review and validation | AI-assisted review compared the implementation, tests and verification records with all 14 approved criteria. See the [validation report](../validation/validation-report.md) and [matrix](../validation/traceability-matrix.md). Final owner review is pending. |
