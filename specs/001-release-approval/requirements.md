# ReleaseFlow requirements

**Status: Draft for final human approval.** This draft incorporates the project owner's confirmed business decisions. Design begins after the owner explicitly approves this specification.

## Objectives

Deliver a small, working release approval API and demonstrate context engineering, specification-driven development, DDD, TDD, agentic coding, human approval gates, AI-assisted review, automated validation, and requirement-to-test traceability. Keep specification, design, and core implementation within December 4, 2026, subject to approval and SDK readiness. Reserve December 5 for testing, review, CI/CD, and delivery, and December 6 for presentation preparation.

## Scope and non-goals

Support creating, retrieving, submitting, approving, and rejecting releases in one bounded context with one Release aggregate. The proposed stack is C#, .NET 10 LTS, ASP.NET Core Web API, lightweight layering, xUnit, in-memory storage, OpenAPI, and GitHub Actions. Docker is optional.

Frontend, approver identity (including self-reported names), authentication, authorization, separation of duties, deployment, durable storage, microservices, message brokers, and additional lifecycle operations are outside scope.

## Ubiquitous language

| Term | Meaning |
| --- | --- |
| Release | A record for a software version that can receive an approval decision. |
| Release ID | The unique identifier for an individual release record. |
| Draft | The initial state of a release. |
| PendingApproval | The state of a submitted release awaiting a decision. |
| Approved | The state reached after a positive decision. |
| Rejected | The state reached after a negative decision. |
| Rejection reason | The explanation recorded with a rejection. |
| Requester / reviewer | Business roles for initiating a release and deciding on it, respectively. |

## User stories

| ID | Story |
| --- | --- |
| US-01 | As a requester, I want to create a release so I can track a software version through approval. |
| US-02 | As a requester or reviewer, I want to retrieve a release so I can see its current status. |
| US-03 | As a requester, I want to submit a draft so a reviewer can decide on it. |
| US-04 | As a reviewer, I want to approve a pending release so the positive decision is recorded. |
| US-05 | As a reviewer, I want to reject a pending release with a reason so the requester can see the decision and explanation. |

## Business rules

- BR-01. A release starts in Draft with a unique system-generated ID. Application name and version are required and must contain non-whitespace text. Version is treated as opaque text. Separate release records may share the same application name and version.
- BR-02. Submit changes Draft to PendingApproval. Approve changes PendingApproval to Approved. Reject changes PendingApproval to Rejected. These are the only allowed transitions. Approved and Rejected are terminal. A requester may create a new release record after rejection.
- BR-03. An unsuccessful operation leaves the stored release unchanged. A successful rejection records a non-blank reason.
- BR-04. At most one decision may succeed when approval and rejection compete for the same pending release.

## Functional requirements

| Requirement | Story | Acceptance criterion |
| --- | --- | --- |
| FR-01 Create | US-01 | AC-01. Given a valid application name and version, creation returns a system-generated ID and Draft status. Creating twice with the same application name and version yields two different IDs. |
| FR-01 Create | US-01 | AC-02. If either field is omitted, empty, or whitespace-only, creation returns a validation error and stores no release. |
| FR-02 Retrieve | US-02 | AC-03. Retrieving a known ID returns the ID, application name, version, current status, and the stored reason when rejected. Retrieval does not modify the release. |
| FR-03 Submit | US-03 | AC-04. Submitting a Draft succeeds and the next retrieval returns PendingApproval. |
| FR-04 Approve | US-04 | AC-05. Approving a PendingApproval release succeeds and the next retrieval returns Approved. |
| FR-05 Reject | US-05 | AC-06. Rejecting a PendingApproval release with a non-blank reason succeeds and the next retrieval returns Rejected and that reason. |
| FR-05 Reject | US-05 | AC-07. Rejecting a PendingApproval release with an omitted, empty, or whitespace-only reason returns a validation error and leaves the record unchanged. |
| FR-06 Enforce lifecycle | US-03 to US-05 | AC-08. For each release status and transition command, every pair outside the three allowed transitions returns an invalid-state error for otherwise valid input and leaves the record unchanged. This includes repeated commands after success and attempts to resubmit a Rejected release. |
| FR-07 Report missing releases | US-02 to US-05 | AC-09. Retrieving, submitting, approving, or rejecting a valid but unknown ID returns a missing-release error, distinct from invalid-state and validation errors. |
| FR-08 Resolve competing decisions | US-04, US-05 | AC-10. When valid approval and rejection requests compete for a PendingApproval release, one succeeds and the other returns an invalid-state error. Retrieval reflects the successful decision, including its reason if rejected. |

## Non-functional requirements

| Requirement | Acceptance criterion |
| --- | --- |
| NFR-01 API discoverability | AC-11. The generated OpenAPI document exposes all five operations and documents their inputs and expected success and error responses. |
| NFR-02 Automated validation | AC-12. GitHub Actions runs a .NET 10 build and xUnit tests on pull requests to the default branch. Failure of either check makes the workflow fail. |
| NFR-03 Traceability | AC-13. Every approved acceptance criterion maps to a named test or documented verification procedure. The validation report records the observed outcome for each check. |
| NFR-04 Reproducibility | AC-14. From a checkout with the documented prerequisites, a reviewer can build, test, and start the API using documented commands without provisioning external services. |

## Design follow-up

Design must specify how state transitions are made atomic and how competing decisions are handled to satisfy BR-04 and AC-10.

## Known limitations

- In-memory records are lost when the process restarts and are local to a single API instance.
- A caller with API access can invoke decision operations. The prototype provides no authenticated approval trail.
- The API records decisions. It performs no release deployment.
- The implementation environment must have a verified .NET 10 SDK before coding begins.
