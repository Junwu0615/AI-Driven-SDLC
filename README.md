# AI-Driven SDLC

This project studies how human decisions, AI agent execution, and automated checks produce evidence for software delivery. **ReleaseFlow** is the reference application used to exercise that engineering model.

**Language** · **EN** · [ZH](README.zh-TW.md)\
**Author** · [PC](https://github.com/Junwu0615)\
**Architecture presentation** · **[EN PDF](docs/architecture/ai-driven-sdlc-architecture.pdf)** · [ZH PDF](docs/architecture/ai-driven-sdlc-architecture.zh-TW.pdf)

## Project Motivation & Objectives

A small release approval workflow makes it possible to follow one business rule from an owner decision through implementation, testing, review, and delivery.

- **T1 · AI-Driven SDLC.** Study how approved specifications, bounded agent execution, and revision-specific evidence support delivery decisions.
- **T2 · Release Approval Workflow.** Exercise the method through ReleaseFlow, a reference application with one bounded context and one core aggregate.
- **T3 · .NET Technology Stack.** Implement and verify the workflow with C#, .NET 10, ASP.NET Core, xUnit, OpenAPI, and GitHub Actions.

## AI-Driven SDLC Architecture

Governance and context carry across the lifecycle. Test failures and review findings feed back into engineering, and the owner decides whether to accept residual risk and authorize progression.

```mermaid
flowchart TD
    G["Human governance<br/>Approval and risk decisions"]
    C["Context engineering<br/>Instructions, specs, decisions, handoffs"]
    E["Engineering execution<br/>SDD, DDD, TDD, and agentic coding"]
    Q["Assurance<br/>Automated quality gates and independent review"]
    D["Delivery and evidence<br/>Revision, human acceptance, release"]

    G -->|authorizes| E
    C -->|supplies context| E
    C -->|establishes scope| Q
    E -->|candidate and checks| Q
    Q -.->|failures and findings| E
    Q -.->|residual risk| G
    G -->|accepts and authorizes| D
    Q -->|results tied to a SHA| D
```

## Engineering Methodology

- **Human Governance and Context Engineering.** The owner approves Requirements, Design, and Tasks at separate gates. The agent uses repository instructions, approved specifications, decisions, and session records to recover context, then checks the current revision before resuming work.
- **SDD, DDD, and TDD.** Specification-Driven Development defines the acceptance contract. Domain-Driven Design puts the lifecycle rules in the `Release` aggregate. Test-Driven Development uses failing checks to guide implementation and passing checks to verify the resulting behavior.
- **Agentic Coding and Automated Quality Gates.** Codex drafts, implements, and verifies approved work. GitHub Actions runs restore, Release build, and xUnit. A separate Codex review examines assumptions and raises findings for owner disposition. In Session 002, a missing independent review record stopped a conditional merge. [Engineering workflow](docs/ai/workflow.md) · [Decision log](docs/ai/decision-log.md) · [Independent review](docs/ai/independent-review-report.md)

## AC-08 End-to-End Walkthrough

**What happens when a rejected release is submitted again?**

1. **Approved contract.** The owner confirmed that `Approved` and `Rejected` are terminal. AC-08 requires forbidden transitions with otherwise valid input to preserve the existing record. [Requirements](specs/001-release-approval/requirements.md#functional-requirements)
2. **Domain and tests.** `Release` returns `InvalidState` for the forbidden transition. `TransitionEnforcesLifecycle` tests the state and command combinations. `InvalidTransitionsReturnConflictAndPreserveSnapshot` checks the HTTP mapping and unchanged snapshot. [Aggregate](src/ReleaseFlow.Domain/Release.cs) · [Domain tests](tests/ReleaseFlow.Tests/ReleaseTransitionTests.cs) · [HTTP tests](tests/ReleaseFlow.Tests/ReleaseHttpTests.cs)
3. **Observed outcome.** At `ec5c191`, the owner resubmitted a `Rejected` release and observed HTTP `409` with `invalid_state`. A subsequent GET returned the same snapshot, including the original rejection reason. Independent review separately identified the IR-03 boundary for internal repository callers. [Demo scenario](docs/demo/README.md#iv-scenario-02--rejection--terminal-state-protection) · [IR-03 disposition](docs/ai/independent-review-report.md#findings)

## Selected Engineering Evidence

| Evidence | Observed result and scope |
| --- | --- |
| Specification traceability | **14/14** approved criteria map to named checks or verification procedures. The specification baseline is `723287d`, and the linked matrix is pinned to the release revision `a043256`. [Traceability matrix](https://github.com/Junwu0615/AI-Driven-SDLC/blob/a0432560bb92846ccc6758dcde1a68c2639d51c3/docs/validation/traceability-matrix.md) |
| Automated verification | **81 passed, 0 failed, 0 skipped** in the main-push CI job that checked out `a043256`, the `v0.1.0` source target. The AC-14 clean-checkout and HTTP smoke evidence belongs to candidate `479c35b`. [Release-target CI](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47519152651/job/145671357428) · [AC-14 record](https://github.com/Junwu0615/AI-Driven-SDLC/blob/7692cfb0446f375c61e4077bbaebfc5db58d309a/docs/validation/validation-report.md#session-004-published-candidate-and-delivery-gate) |
| Human acceptance | **20/20** business HTTP operations matched expectations in the owner-run demo at `ec5c191`. The owner approved acceptance for that revision. [Session 006 acceptance evidence](https://github.com/Junwu0615/AI-Driven-SDLC/blob/a0432560bb92846ccc6758dcde1a68c2639d51c3/docs/ai/sessions/006-human-acceptance-and-demo-preparation.md#9-verification-and-evidence) |
| Fault injection detection | **2** targeted faults were detected in a validation clone at `52298b0` with local corrections applied. The strengthened assertions caught shared state across default hosts (IR-04) and an extra OpenAPI operation (IR-05). The corrections were committed at `1f1cc23`. [Fault injection record](https://github.com/Junwu0615/AI-Driven-SDLC/blob/a0432560bb92846ccc6758dcde1a68c2639d51c3/docs/validation/validation-report.md#session-004-local-correction-verification) |

The owner reviewed the earlier bilingual documentation at `58bb4c0`. The methodology and presentations belong to the later documentation baseline at `f060b59`. Runtime results and owner acceptance retain the execution revisions above. [Evidence registry](docs/ai/methodology.md#evidence-register) · [Published v0.1.0 release](https://github.com/Junwu0615/AI-Driven-SDLC/releases/tag/v0.1.0)

## ReleaseFlow Reference Implementation

One ASP.NET Core host exposes five operations: create, retrieve, submit, approve, and reject. The API maps HTTP requests and responses, Application coordinates the use cases, and Domain enforces lifecycle rules in the immutable `Release` aggregate. A process-local repository uses one lock to evaluate supported commands against the current snapshot and publish successful changes. [Approved design](specs/001-release-approval/design.md)

<a name="releaseflow-local-setup"></a>

To run ReleaseFlow locally, start with the [Demo Runbook](docs/demo/README.md#ii-environment-preparation). It covers Windows and WSL setup, the project-local SDK pinned to `10.0.404`, build and test commands, and three runnable scenarios.

## Repository Structure

| Path | Role |
| --- | --- |
| [`specs/`](specs/) | Approved requirements, design, and task plan |
| [`docs/`](docs/) | Methodology, architecture presentations, runbooks, and evidence |
| [`src/`](src/) | Domain, Application, and API projects, with the repository adapter in the API project |
| [`tests/`](tests/) | xUnit domain, application, repository, HTTP, and OpenAPI checks |
| [`scripts/dotnet.sh`](scripts/dotnet.sh) · [`.github/workflows/ci.yml`](.github/workflows/ci.yml) | Project-local SDK wrapper and hosted CI workflow |

## Documentation & Evidence Navigation

- **Study the engineering model.** [English Methodology](docs/ai/methodology.md) is canonical. [繁中 Methodology](docs/zh-TW/ai/methodology.md) follows it.
- **Audit the delivery.** Start from the [traceability matrix](docs/validation/traceability-matrix.md), then follow the [validation report](docs/validation/validation-report.md), [session archive](docs/ai/sessions/README.md), and [engineering retrospective](docs/ai/retrospective-report.md).
- **Run the demo or inspect the release.** [English Runbook](docs/demo/README.md) · [繁中 Runbook](docs/zh-TW/demo/README.md) · [Published v0.1.0 release](https://github.com/Junwu0615/AI-Driven-SDLC/releases/tag/v0.1.0) · [Historical pre-publication draft](docs/release-notes/v0.1.0.md)

## Limitations & Enterprise Applicability

The prototype uses volatile storage in one process. IR-03 records an accepted limitation: an internal callback that violates its contract can republish an older snapshot with the same ID. The project evidence covers the supported command paths in the tested environment. Azure, MCP, continuous delivery (CD), microservices, and production deployment are outside the verified scope of this project.

Versioned specifications, revision-bound evidence, and explicit decisions about residual risk are practices that can transfer to enterprise work. Durable storage, cross-instance consistency, authentication, authorization, attributable audit, and production operations require separate implementation and verification. The project records contain no measured productivity or cost baseline. [Limitations and enterprise applicability](docs/ai/methodology.md#sec-10)
