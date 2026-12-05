# AI-Driven SDLC — Architecture & Engineering Operating Model

Canonical EN · [ZH Translation](../zh-TW/ai/methodology.md)

This post-release account explains how ReleaseFlow v0.1.0 exercised an AI-driven engineering lifecycle. The approved specifications remain the implementation contract. The [Evidence Registry](#evidence-register) binds claims to their source and scope.

<a id="sec-01"></a>

## I. Project Motivation & Objectives

The primary objective was to practice and understand AI-Driven SDLC through a complete, inspectable engineering lifecycle. The owner chose a small release approval workflow so that requirements, domain rules, failure cases, governance decisions, and delivery evidence could be traced through one bounded context and one aggregate. The two-day prototype window was a planning constraint. The records supply no measured engineering effort.

| Tier | Objective | ReleaseFlow interpretation |
| --- | --- | --- |
| T1 | AI-Driven SDLC | Study how human decisions, agent execution, executable checks, and review produce evidence that supports delivery. |
| T2 | Release Approval Workflow | Use five operations and a small lifecycle to test whether the engineering approach produces an inspectable result. |
| T3 | .NET technology stack | Use C#, .NET 10, ASP.NET Core, xUnit, OpenAPI, and GitHub Actions as implementation tools. The .NET choice reflects the owner's target-role requirements for this post-release account. |

The business rules and implementation scope come from the approved specifications. Outcomes apply to the demonstrated prototype and recorded runs. [E01](#e01) · [E02](#e02) · [E23](#e23)

<a id="fig-01"></a>

### F01 · Project Objective Hierarchy

```mermaid
flowchart TD
    T1["AI-Driven SDLC"]
    T2["Release Approval Workflow"]
    T3[".NET stack"]
    T1 -->|validated through| T2
    T2 -->|implemented with| T3
```

- **Purpose** — Show how the project objective determines the prototype and stack.
- **Architecture boundary** — Project positioning, from research intent to implementation means.
- **Components and responsibilities** — T1 defines the investigation, T2 supplies an executable example, and T3 implements and verifies it.
- **Relationships and flow semantics** — Arrows express selection and realization.
- **Key takeaway** — The engineering lifecycle is the object of study.
- **Evidence references** — [E02](#e02) · [E23](#e23)
- **Slide mapping** — [S01](#s01)

<a id="sec-02"></a>

## II. AI-Driven SDLC Methodology Overview

<a id="executive-walkthrough"></a>

### Executive Walkthrough — AC-08

**Read in 3–5 minutes.** A reviewer has rejected a release and recorded a reason. If someone submits that release again, what should the workflow do? ReleaseFlow must refuse the command and keep the rejected record intact. This walkthrough follows the rule through nine engineering decisions and their evidence. It follows the dependencies a reader needs to understand. Several activities overlapped or repeated in practice. The [full AC-08 and AC-10 mapping](#case-walkthrough) records the wider verification scope.

1. **Human Intent — Decide what a final decision means.** The owner confirmed that Approved and Rejected are terminal. The agent surfaced questions about lifecycle and actor information while drafting the requirements. Session 001 records the decision that became an input to the specification. [E02](#e02)
2. **SDD — Turn intent into an acceptance contract.** The agent wrote AC-08 to cover every otherwise valid command outside the three allowed transitions and require state preservation. The owner approved Requirements, Design and Tasks separately. The approved design calls for an aggregate transition matrix and an HTTP conflict check, giving modeling and testing a shared contract. [E02](#e02) · [E05](#e05)
3. **DDD — Locate the rule in the model.** The approved design puts the rule in `Release`. The agent modeled transitions as operations on an immutable snapshot. A valid operation returns a new snapshot with the same ID. A forbidden command with valid input yields `InvalidState`. This outcome can be asserted in the domain and mapped at the HTTP boundary. [E05](#e05) · [E06](#e06)
4. **TDD — Make a missing rule visible.** The agent wrote cases before implementing the transition behavior. T03 progressed from compiler error `CS0117` to 16 executable failures against stubs and then 16 passes. The suite includes 12 state/command pairs and four additional rejection-validation cases. AC-08 is exercised by the lifecycle matrix. [E04](#e04) · [E06](#e06)
5. **Agentic Coding — Implement and connect the behavior.** With task progression approved by the owner, the agent used feedback from T03 to implement and refactor the transitions. The HTTP layer maps `InvalidState` to HTTP 409 with `invalid_state`. The integration test exercises nine forbidden pairs and checks that retrieval returns the original snapshot. [E03](#e03) · [E04](#e04) · [E06](#e06)
6. **Quality Gates — Recheck the behavior at a named revision.** The agent connected the criterion to its tests and ran the approved verification path. GitHub Actions ran restore, Release build and xUnit. The owner retained authority over progression. The traceability matrix and revision-specific CI results give the reviewer both the acceptance argument and executed results. [E10](#e10) · [E12](#e12) · [E15](#e15)
7. **Independent Review — Examine the boundaries of the guarantee.** A separate Codex session inspected the repository callback. Session 004 reproduced IR-03: an internal caller violating the callback contract could republish a stale snapshot with the same ID. The owner accepted that residual risk. Supported HTTP handlers still route domain operations through the current snapshot. [E07](#e07) · [E08](#e08) · [E09](#e09)
8. **Human Acceptance — Confirm the outcome through the public interface.** The agent prepared the demo runbook. At `ec5c191`, the owner resubmitted a Rejected release, observed HTTP 409 with `invalid_state`, then retrieved the unchanged rejection reason. That observation forms part of the owner's approval for the acceptance baseline. [E17](#e17)
9. **Release Evidence — Bind each result to the version it covers.** The published tag points to `a043256`, whose dedicated main-push job checked out that same SHA and passed 81 tests. The owner's HTTP observations remain attached to `ec5c191`. Evidence recovery checks the approved criterion, the owner record and the released revision together. [E10](#e10) · [E17](#e17) · [E20](#e20) · [E21](#e21)

### Operating Model

Governance and context span the lifecycle. Human Governance controls authorization and risk decisions. Context Engineering supplies the instructions, approved specifications, decisions, and revision context needed to act. Agents draft, model, implement, and verify within that authority. SDD, DDD, and TDD share evidence and can send work back for clarification. Automated gates and independent review produce distinct verification signals. Delivery binds those results and owner decisions to the published revision. [F02](#fig-02)

The three specification approvals establish authority in order. Within approved work, a test can send implementation back for refinement and a review can change the release decision. Session 002 stopped a conditional merge when the independent review record was missing. Session 004 resumed after the owner approved dispositions and authorized progression. [E02](#e02) · [E03](#e03) · [E08](#e08) · [E09](#e09)

| Classification | Scope |
| --- | --- |
| Observed Evidence | Source, Git or service evidence directly inspected during the post-release review. |
| Historical Record | Prior execution, approval or decision preserved by its original actor and checkpoint. |
| Retrospective Assessment | An interpretation of recorded evidence with an explicit scope. |
| Proposed Enterprise Application | An application hypothesis requiring separate authorization and verification. |

### AI-Driven SDLC

- **Definition & purpose** — An engineering framework that coordinates approved decisions, agent work, checks, and delivery evidence.
- **Role within AI-Driven SDLC** — Connects the mechanisms below throughout the lifecycle.
- **Repository implementation** — ReleaseFlow uses separately approved specs, bounded implementation, review, validation, and delivery.
- **Input → process → output** — Owner intent → governed implementation and feedback → inspectable release evidence.
- **Human and agent responsibilities** — The owner approves scope and outcomes. Agents draft, implement, verify, and report within authority.
- **Artifacts and evidence** — [E01](#e01) · [E02](#e02) · [E08](#e08) · [E10](#e10) · [E21](#e21)
- **Observed outcome** — The workflow reached a merged prototype, owner acceptance, and a published release.
- **Known limitation** — One prototype and one project history delimit the results.
- **Enterprise application (proposed)** — Use the framework to define decision owners, verification outputs, and delivery handoffs.

<a id="fig-02"></a>

### F02 · AI-Driven SDLC Methodology Architecture

```mermaid
flowchart TD
    subgraph GOV["Governance Plane"]
        H["Owner · authority and risk"]
    end
    subgraph CTX["Context Plane"]
        C["Instructions · specs · decisions · sessions"]
    end
    subgraph EXE["Engineering Execution Plane"]
        direction LR
        S["SDD · approved contract"]
        D["DDD · domain model"]
        T["TDD · executable expectations"]
        W["Agentic Coding · approved tasks throughout"]
        S -->|defines behavior| D
        D <-->|model and test feedback| T
        T -.->|surface ambiguity| S
        W -.->|draft and trace| S
        W -.->|model and implement| D
        W -.->|run and refine| T
    end
    subgraph ASSURE["Assurance Plane"]
        Q["Automated quality gates"]
        R["Independent review"]
    end
    subgraph DELIVERY["Delivery & Evidence"]
        E["Revision · acceptance · release"]
    end
    H -->|sets authority| EXE
    C -->|supplies current context| EXE
    C -->|supplies scope and provenance| ASSURE
    EXE -->|candidate and checks| ASSURE
    ASSURE -.->|failures and findings| EXE
    ASSURE -.->|residual risk decision| H
    ASSURE -->|results with SHA| DELIVERY
    H -->|accepts and authorizes| DELIVERY
```

- **Purpose** — Show authority and context across phases, and the dependencies among engineering, assurance, and delivery.
- **Architecture boundary** — The five groupings are conceptual and span owner intent through traceable release. See [F09](#fig-09) for the application deployment boundary. The planes have no separate service deployments.
- **Components and responsibilities** — Governance owns authority and risk, and context supplies inputs for action. Engineering combines SDD, DDD, and TDD, with agents working across all three within scope. Assurance gathers CI and independent review evidence. Delivery binds acceptance and verification to the released revision.
- **Relationships and flow semantics** — Solid lines carry the labeled authority, artifact, or result. The two-way edge connects domain modeling with test expectations. Dashed lines show agent participation, clarification, assurance feedback, or risk escalation.
- **Key takeaway** — In AC-08, the agent connects the terminal-state rule to the contract, aggregate, and tests. IR-03 sends an assurance finding back to the owner. Acceptance and CI records then support the release.
- **Evidence references** — [E01](#e01) · [E02](#e02) · [E04](#e04) · [E08](#e08) · [E09](#e09) · [E10](#e10) · [E21](#e21)
- **Slide mapping** — [S02](#s02)

<a id="sec-03"></a>

## III. Context Engineering & Agent Governance

Context recovery starts with authority and then reconciles state. Read AGENTS.md and the approved specifications to determine what is allowed. Read the Decision Log and latest relevant session to recover prior decisions, pending actions, prerequisites, and the first verification step. Compare those records to Git and the relevant remote metadata before taking action.

Session 006 illustrates the distinction. Its closure and the repository release-notes draft preserve the pre-publication state, including the proposed target `ec5c191`. The published Release and peeled tag identify `a043256` as the actual target. The former is the owner acceptance baseline. The records answer different questions because they were produced at different decision points. [E01](#e01) · [E17](#e17) · [E19](#e19) · [E21](#e21) · [E22](#e22)

### Context Engineering

- **Definition & purpose** — Selects, maintains, and transfers the context needed to make an authorized engineering decision.
- **Role within AI-Driven SDLC** — Supplies constraints, contract, decision history, and current state to each phase.
- **Repository implementation** — Repository instructions, approved Specs, Decision Log, and Session Archives serve distinct purposes.
- **Input → process → output** — Latest handoff and live refs → reconcile authority and state → bounded next task.
- **Human and agent responsibilities** — The owner resolves authority or scope. The agent reads the records, checks current state, and reports inconsistencies.
- **Artifacts and evidence** — [E01](#e01) · [E02](#e02) · [E17](#e17) · [E21](#e21) · [E22](#e22)
- **Observed outcome** — The release draft and published target can be reconciled while preserving the historical record.
- **Known limitation** — Archived status can age. Recovery requires checking current refs and external evidence.
- **Enterprise application (proposed)** — Assign owners and version identifiers to context sources and make handoff verification explicit.

<a id="fig-03"></a>

### F03 · Context Engineering Architecture

```mermaid
flowchart LR
    G["AGENTS.md"]
    S["Approved specs"]
    D["Decision Log"]
    A["Session index and archives"]
    V["Git / CI / Release"]
    R["Agent reconciliation"]
    H["Owner"]
    T["Bounded next task"]
    G -->|rules| R
    S -->|contract| R
    D -->|authority| R
    A -->|handoff| R
    V -->|current state| R
    R -.->|ambiguity| H
    R --> T
```

- **Purpose** — Show which source answers each question at resumption.
- **Architecture boundary** — Repository context and external revision verification.
- **Components and responsibilities** — AGENTS defines rules, Specs define the contract, decisions give authority, archives preserve history, and Git/CI confirm the candidate and run.
- **Relationships and flow semantics** — Arrows are context inputs. The dotted path returns ambiguities to the owner.
- **Key takeaway** — Recover authority and confirm current state before execution.
- **Evidence references** — [E01](#e01) · [E02](#e02) · [E03](#e03) · [E17](#e17) · [E21](#e21) · [E22](#e22)
- **Slide mapping** — [S03](#s03)

See [F08](#fig-08) for the session closure and resumption control flow.

<a id="sec-04"></a>

## IV. Specification-Driven Development

Initial specification generation made intent reviewable. The agent drafted requirements and raised questions about identity, duplicate versions, terminal states, rejection reasons, and actor information. The owner resolved them. The approved Requirements define business rules, scope, and AC-01–AC-14. Design translates them into architecture, API contracts, concurrency behavior, and verification. Tasks order implementation and define completion checks for T01–T12, with T13–T14 optional. Separate approvals established the contract at `723287d`.

For AC-08 the owner chose terminal Approved and Rejected states. The specification requires invalid transition pairs to preserve the current state. Design pairs an aggregate transition matrix with HTTP conflict tests. The task plan turns those checks into implementation work. AC-10 adds the requirement that competing valid decisions have one winner and the retrieved snapshot reflects that winner. Changes to that contract return to the owner. [E02](#e02) · [E05](#e05) · [E06](#e06) · [E10](#e10)

### SDD

- **Definition & purpose** — Uses approved, verifiable specifications as an implementation contract.
- **Role within AI-Driven SDLC** — Gives DDD, test design, and agent tasks a shared statement of expected behavior.
- **Repository implementation** — Requirements, Design, and Tasks received separate approvals.
- **Input → process → output** — Intent and questions → draft, clarify, approve, decompose → versioned contract and checks.
- **Human and agent responsibilities** — The owner resolves intent and approves changes. The agent drafts, traces, and implements within the contract.
- **Artifacts and evidence** — [E02](#e02) · [E05](#e05) · [E10](#e10)
- **Observed outcome** — The specification tree at the tag matches the approved baseline. All 14 AC IDs map to checks.
- **Known limitation** — The contract is document-based. Traceability and execution require separate verification.
- **Enterprise application (proposed)** — Version specifications and require approved change records with traceable acceptance IDs.

<a id="fig-04"></a>

### F04 · Specification-to-Implementation Traceability

```mermaid
flowchart TD
    A08["AC-08"]
    A10["AC-10"]
    D["T03 · Release"]
    R["T04 · ApplyTransition"]
    H08["Domain matrix / HTTP 409"]
    H10["T09 · Race + GET"]
    M["Matrix + validation report"]
    A08 --> D --> H08 --> M
    A10 --> R --> H10 --> M
    D -.->|lifecycle rule| R
```

- **Purpose** — Trace AC-08 and AC-10 into distinct verification paths.
- **Architecture boundary** — Approved criteria through code and checks to recorded results.
- **Components and responsibilities** — T03 implements domain rules. T04 implements atomic storage. HTTP checks observe externally visible behavior.
- **Relationships and flow semantics** — Edges are traceability links. Shared evidence at the right can contain both cases.
- **Key takeaway** — Terminal-state validity and atomic publication require different assertions.
- **Evidence references** — [E02](#e02) · [E05](#e05) · [E06](#e06) · [E07](#e07) · [E10](#e10) · [E11](#e11)
- **Slide mapping** — [S06](#s06) · [S10](#s10)

<a id="sec-05"></a>

## V. Domain-Driven Design

The Release Approval bounded context has one aggregate, `Release`. It creates a Draft with a generated UUID and non-blank application name and version. Duplicate name/version pairs can have distinct identities. Submit moves Draft to PendingApproval. Approve and Reject move PendingApproval to terminal states. Reject requires a non-blank reason and preserves it as entered. A successful operation returns a new immutable snapshot with the same identity. Other transition pairs with valid input return invalid state.

The application service coordinates the five use cases and retries generated ID collisions on creation. The repository adapter serializes current-snapshot lookup, domain evaluation, and successful publication under one shared lock. AC-08 exercises the aggregate and the HTTP conflict mapping. AC-10 relies on both the domain invariant and the adapter's atomic operation. The lock serializes store operations across IDs within one host. IR-03 exposes the identity/provenance distinction in the internal callback contract. [E05](#e05) · [E06](#e06) · [E07](#e07) · [E09](#e09)

### DDD

- **Definition & purpose** — Models behavior and invariants in the language of the bounded business domain.
- **Role within AI-Driven SDLC** — Turns approved lifecycle requirements into code that can be tested without HTTP.
- **Repository implementation** — Release owns the state transitions. Application orchestrates use cases. The adapter publishes snapshots atomically.
- **Input → process → output** — Business vocabulary and rules → aggregate operations and storage contract → explicit outcomes.
- **Human and agent responsibilities** — The owner confirms domain meaning. The agent models invariants and tests the integration boundary.
- **Artifacts and evidence** — [E02](#e02) · [E05](#e05) · [E06](#e06) · [E07](#e07) · [E09](#e09)
- **Observed outcome** — Supported commands preserve terminal snapshots and competing valid decisions produce one winner in the recorded tests.
- **Known limitation** — One context and one aggregate. Store guarantees are process-local and depend on callback provenance.
- **Enterprise application (proposed)** — Use aggregates to express invariants and design storage concurrency around the chosen runtime boundary.

See [F09](#fig-09) for runtime boundaries and dependencies.

<a id="sec-06"></a>

## VI. Test-Driven Development

The workflow and Session 002 preserve different strengths of test-first evidence. A compiler failure establishes an API or type dependency. A failing executable test establishes that the test encounters the missing implementation. A passing suite establishes the behavior covered by its assertions in that run.

| Task | Historical Red | Historical Green and follow-up |
| --- | --- | --- |
| T02 · Creation | Test compilation failed with `CS0234`. | 9 passed after implementation and 9 passed after refactoring. |
| T03 · Transitions | `CS0117` at first, then 16 executable failures with `NotImplementedException` against stubs. | 16 passed after implementation and refactoring, with 25 regression passes. |
| T04 · Repository | 7 executable failures before repository methods were implemented. | 7 passed, with 32 regression passes. |
| T05 · Application | 9 executable failures against stubs. | 9 passed, with 41 regression passes. |
| T06–T09 · HTTP and OpenAPI | A complete Red/Green sequence cannot be reconstructed. | Historical live HTTP, isolated Kestrel, OpenAPI and bounded competition checks are recorded. The T09 full run passed 80 cases. |

For AC-08 the domain suite exercises 12 state/command pairs. HTTP tests exercise the nine forbidden pairs and check HTTP 409 `invalid_state` and snapshot preservation. For AC-10 the integration test uses a shared start signal and a bounded deadline, then compares the final GET to the winning response. The Session 004 fault injections demonstrate sensitivity to two review-identified regressions. They provide targeted verification with their own provenance. [E04](#e04) · [E06](#e06) · [E09](#e09) · [E11](#e11)

### TDD

- **Definition & purpose** — Uses executable expectations to drive implementation, followed by regression checks during refinement.
- **Role within AI-Driven SDLC** — Links selected approved rules and contracts to the agent's implementation feedback.
- **Repository implementation** — T02–T05 record the progression shown above. Later work adds integration and contract checks.
- **Input → process → output** — Expected behavior → failing check → implementation and passing regression checks.
- **Human and agent responsibilities** — The owner approves behavior and task progression. The agent authors checks, diagnoses failures, and reports the stage.
- **Artifacts and evidence** — [E04](#e04) · [E06](#e06) · [E11](#e11)
- **Observed outcome** — T03–T05 have executable Red/Green evidence. T02 has compile-stage Red and a passing Green.
- **Known limitation** — T06–T09 lack a complete reproducible Red/Green record. Passing counts describe run scope.
- **Enterprise application (proposed)** — Capture the intended failing assertion, correction, and passing regression at a traceable revision.

<a id="fig-05"></a>

### F05 · SDD / DDD / TDD Integration Model

```mermaid
flowchart TD
    subgraph EXPECT["Specification and test design"]
        direction LR
        S["SDD · AC-08"]
        D["DDD · Release"]
        T["TDD · Transition cases"]
        S --> D --> T
    end
    subgraph EXEC["Observed T03 execution"]
        direction LR
        RED["T03 · 16 Red"]
        I["Agent · Implement and refactor"]
        GR["T03 · 16 Green"]
        RED --> I --> GR
        GR -.->|regression check| I
    end
    EXPECT -->|executable expectation| EXEC
```

- **Purpose** — Show selected T03 feedback from approved rule to implementation and checked behavior.
- **Architecture boundary** — T03 aggregate transition work and its recorded tests.
- **Components and responsibilities** — Specification supplies the rule, DDD locates it in Release, TDD exercises transitions, and the agent implements and refactors.
- **Relationships and flow semantics** — Solid edges show handoffs. The dotted edge shows regression feedback. Red counts refer to executable stub failures.
- **Key takeaway** — The test feedback connects a business invariant to a checked implementation.
- **Evidence references** — [E02](#e02) · [E04](#e04) · [E05](#e05) · [E06](#e06)
- **Slide mapping** — [S06](#s06)

<a id="sec-07"></a>

## VII. Agentic Coding & Execution Model

Codex progressed from T01 environment verification through approved tasks, ran checks, and reported failures with evidence. It used the pinned project-local SDK in WSL and requested permission where the execution boundary required it. The owner controlled dependency and publication permissions. In T07, request metadata intercepted unsupported content before the endpoint could return the specified Problem Details. The agent replaced the runtime-affecting metadata with a document-only OpenAPI transformer and rechecked HTTP 400 and 415. In Session 002 the missing review record stopped a conditional merge.

These examples show execution within an approved scope, diagnosis from feedback, and escalation at a decision boundary. They supply specific engineering contributions. The records contain no controlled baseline for quantifying productivity. [E01](#e01) · [E03](#e03) · [E08](#e08) · [E11](#e11) · [E23](#e23)

### Agentic Coding

- **Definition & purpose** — Executes bounded engineering tasks using repository context and feedback from tools.
- **Role within AI-Driven SDLC** — Turns approved tasks into changes, diagnostics, and verification records for review.
- **Repository implementation** — Codex implemented scoped work and adjusted the T07 OpenAPI integration after a live failure.
- **Input → process → output** — Approved task and allowed tools → implement, run, diagnose, report → reviewable change and evidence.
- **Human and agent responsibilities** — The owner authorizes decisions and permissions. The agent acts within approved scope and stops at gates.
- **Artifacts and evidence** — [E03](#e03) · [E04](#e04) · [E08](#e08) · [E11](#e11)
- **Observed outcome** — T07 corrected observed HTTP behavior. The project stopped at the missing review record.
- **Known limitation** — Tool access and host constraints required approvals and retries. No productivity measurement exists.
- **Enterprise application (proposed)** — Use task-specific privileges, recorded outputs, and explicit escalation conditions.

<a id="fig-06"></a>

### F06 · Human-Agent Collaboration Model

```mermaid
sequenceDiagram
    participant H as Owner
    participant A as Implementation agent
    participant Q as CI
    participant R as Independent reviewer
    H->>A: Approve task and permissions
    A->>Q: Authorized candidate publication
    Q-->>A: Report job outcome
    alt Review record missing
        A-->>H: Stop conditional merge
    else Independent review available
        A->>R: Provide candidate and evidence
        R-->>H: Report findings
        H->>A: Authorize dispositions and progression
    end
```

- **Purpose** — Identify control, evidence, and escalation across roles.
- **Architecture boundary** — Approved implementation and pre-merge review.
- **Components and responsibilities** — Owner grants authority, agent executes, CI checks, and a separate Codex session reviews.
- **Relationships and flow semantics** — Sequence messages show interactions. The alternative path represents the documented stop and later review disposition.
- **Key takeaway** — Automation and review inform the owner's decision to proceed.
- **Evidence references** — [E03](#e03) · [E08](#e08) · [E09](#e09) · [E14](#e14) · [E15](#e15) · [E19](#e19)
- **Slide mapping** — [S05](#s05)

<a id="sec-08"></a>

## VIII. Human Governance & Automated Quality Gates

Human governance controls authority to proceed. The CI job enforces ordered restore, Release build, and xUnit execution on eligible events. The checked-in workflow selects SDK `10.0.404`, runs for PRs targeting main, and also runs for main pushes subject to its path filters. T10 separately simulated failure propagation for restore, build, and test. The project used observed CI plus explicit owner authorization for delivery. PR #1 has an empty formal GitHub review list, and Session 004 recorded no applicable branch protection or ruleset at that checkpoint.

Independent Review contributes a separate inspection path. Session 003 reviewed `083f580` in two rounds. The first combined runtime and documentary checks and reused build outputs. The second used focused source inspection. Session 004 verified exact-candidate checkout evidence (IR-01), corrected whitespace (IR-02), and demonstrated that strengthened tests detect default hosts sharing a store (IR-04) and an extra OpenAPI operation (IR-05). IR-03 reproduced stale same-ID publication and received explicit owner risk acceptance. Round-two concerns became actionable through targeted reproduction and disposition. [E08](#e08) · [E09](#e09) · [E11](#e11) · [E12](#e12) · [E13](#e13) · [E14](#e14) · [E15](#e15) · [E16](#e16) · [E20](#e20)

### Human Governance

- **Definition & purpose** — Assigns authority for scope, engineering decisions, residual risk, acceptance, and release.
- **Role within AI-Driven SDLC** — Controls progression and resolves questions that checks alone cannot settle.
- **Repository implementation** — The owner approved specifications, work, permissions, review disposition, merge, and acceptance at recorded checkpoints.
- **Input → process → output** — Proposed action and evidence → owner decision → authorized progression or a stopped gate.
- **Human and agent responsibilities** — The owner decides. The agent surfaces uncertainty, presents results, and observes scope.
- **Artifacts and evidence** — [E01](#e01) · [E02](#e02) · [E03](#e03) · [E08](#e08) · [E09](#e09) · [E17](#e17) · [E19](#e19)
- **Observed outcome** — The missing review blocked progression. The owner explicitly accepted reproduced IR-03 residual risk.
- **Known limitation** — Conversation records provide the project authority. GitHub formal review and branch protection evidence are separate.
- **Enterprise application (proposed)** — Add attributable formal reviews, protected branches, and exception approvals where policy requires.

### Automated Quality Gates

- **Definition & purpose** — Apply executable checks and make failure visible to decision makers.
- **Role within AI-Driven SDLC** — Provide candidate-specific technical evidence for validation and delivery.
- **Repository implementation** — CI orders pinned SDK selection, restore, Release build, and xUnit. T10 simulated failure propagation.
- **Input → process → output** — Eligible event and revision → run checks → revision-bound job outcome.
- **Human and agent responsibilities** — The owner sets progression criteria. The agent verifies configuration, results, and attribution.
- **Artifacts and evidence** — [E11](#e11) · [E12](#e12) · [E13](#e13) · [E14](#e14) · [E15](#e15) · [E16](#e16) · [E20](#e20)
- **Observed outcome** — Hosted checks passed at the listed revisions. At a043256, build had 0 warnings and 0 errors and 81 tests passed.
- **Known limitation** — Job success measures that run. Coverage, merge enforcement, and deployment require their own evidence.
- **Enterprise application (proposed)** — Enforce required checks where appropriate and measure pipeline behavior using both pass and fail paths.

### Independent Review

- **Definition & purpose** — Uses a separate review context to examine assumptions, evidence quality, and uncovered risks.
- **Role within AI-Driven SDLC** — Complements executable gates and sends findings back to validation or human risk disposition.
- **Repository implementation** — Session 003 used two Codex review rounds. Session 004 reproduced risks and disposed of IR-01–IR-05.
- **Input → process → output** — Candidate and evidence → separate review → findings → targeted verification and disposition.
- **Human and agent responsibilities** — The reviewer raises findings. The implementation agent verifies corrections. The owner accepts or rejects residual risk.
- **Artifacts and evidence** — [E08](#e08) · [E09](#e09) · [E14](#e14)
- **Observed outcome** — IR-04 and IR-05 fault injections failed the strengthened assertions. The reproduced IR-03 limit was accepted.
- **Known limitation** — Both review rounds used Codex. The first reused build outputs, and the second was source-only.
- **Enterprise application (proposed)** — Use independent human reviewers where risk warrants and require targeted reproduction of material findings.

<a id="fig-07"></a>

### F07 · Human Governance & Quality Gates

```mermaid
flowchart TD
    C["Candidate"]
    Q["CI · Restore / Build / xUnit"]
    V["AC-14 · Cold checkout"]
    R["IR-01–IR-05 dispositions"]
    H["Owner delivery decision"]
    M["PR #1 · 019d093"]
    C --> Q --> H
    C --> V --> H
    C --> R -->|includes IR-03 risk| H
    Q -.->|failure feedback| C
    H -->|explicit approval| M
```

- **Purpose** — Show the checks and approvals considered before actual merge.
- **Architecture boundary** — Session 004 candidate and delivery decision.
- **Components and responsibilities** — CI reports executable results, clean checkout verifies reproducibility, review dispositions expose residual risk, and the owner authorizes merge.
- **Relationships and flow semantics** — Inputs feed the owner decision. The outgoing edge represents explicit authorization. The dotted edge returns failed checks for correction.
- **Key takeaway** — Technical checks and human authorization supply different parts of the delivery decision.
- **Evidence references** — [E09](#e09) · [E12](#e12) · [E14](#e14) · [E15](#e15) · [E19](#e19)
- **Slide mapping** — [S05](#s05) · [S09](#s09)

<a id="fig-08"></a>

### F08 · Session Lifecycle & Handoff

```mermaid
flowchart TD
    subgraph ARCHIVE["Closure and archive"]
        direction LR
        C["Close session"]
        I["Session index 001–006"]
        A["Latest relevant archive"]
        C --> I --> A
    end
    subgraph RESUME["Resumption"]
        direction LR
        R["Verify Git / specs / evidence"]
        P["Evaluate approval and prerequisites"]
        T["First verification and next task"]
        R --> P --> T
    end
    ARCHIVE -->|recorded handoff| RESUME
    RESUME -.->|next closure| ARCHIVE
```

- **Purpose** — Explain the archive and resumption contract for engineering work.
- **Architecture boundary** — Session lifecycle from closure evidence to the next approved task.
- **Components and responsibilities** — Archive captures scope and evidence. Index directs discovery. The agent reconciles Git and specs before acting on the handoff.
- **Relationships and flow semantics** — Arrows represent control flow. The dotted edge feeds the next closure. The owner resolves newly encountered approval gates.
- **Key takeaway** — A checkpoint records what was known at closure and gives the next session a verification starting point.
- **Evidence references** — [E01](#e01) · [E02](#e02) · [E08](#e08) · [E09](#e09) · [E17](#e17) · [E22](#e22) · [E23](#e23)
- **Slide mapping** — [S03](#s03) · [S04](#s04)

<a id="sec-09"></a>

## IX. End-to-End Lifecycle & Evidence Mapping

The matrix connects AC-01–AC-14 to named tests or procedures and the validation report supplies corresponding results. Delivery adds version provenance. A PR head identifies a proposed revision, its synthetic merge identifies what the PR job checked out, and the actual merge identifies what joined main. The Human Acceptance Baseline identifies the owner's execution. The Documentation Baseline identifies the approved documentation. The Release Target identifies the versioned source. Figure 10 separates Git ancestry from verification and approval references. [E10](#e10) · [E14](#e14) · [E15](#e15) · [E17](#e17) · [E18](#e18) · [E19](#e19) · [E20](#e20) · [E21](#e21)

<a id="case-walkthrough"></a>

### Cross-methodology walkthrough

Each row maps evidence to an engineering concern. The rows capture dependencies and handoffs. The cases can share a run, revisit a concern, or use a different verification procedure.

| Engineering concern | Primary case AC-08 | Advanced case AC-10 | Evidence |
| --- | --- | --- | --- |
| Human intent | Protect terminal decisions and retain the current release after an invalid request. | Competing valid approval and rejection must never both succeed. | [E02](#e02) |
| Approved specification | AC-08 forbids all otherwise valid command/state pairs outside the three allowed transitions. | AC-10 requires one success, one invalid state, and retrieval matching the winner. | [E02](#e02) · [E05](#e05) |
| Domain modeling | Release checks current state, returns a new snapshot on success, and supplies InvalidState for forbidden transitions. | The repository holds its lock across lookup, evaluation on the current aggregate and publication. | [E05](#e05) · [E07](#e07) |
| Test design | Domain `TransitionEnforcesLifecycle` covers 12 pairs. `InvalidTransitionsReturnConflictAndPreserveSnapshot` covers nine forbidden HTTP pairs and compares snapshots. | `CompetingDecisionsPublishOneCompleteSnapshot` and `ConcurrentDecisionRequestsReturnOneConflict` check the winner, the loser, and returned snapshots at storage and HTTP boundaries. | [E06](#e06) · [E09](#e09) |
| Agentic implementation | T03 progressed from a missing member to stub failures to passing domain tests. The API later mapped InvalidState to 409. | T04 implemented atomic storage, T05 applied operations to the supplied snapshot, and T09 used bounded HTTP competition. | [E03](#e03) · [E04](#e04) · [E06](#e06) · [E07](#e07) · [E11](#e11) |
| Automated validation | Regression tests and CI exercise the domain and HTTP contract. AC-13 audit links the criterion to its check. | The T09 recorded race had Approve 200 and Reject 409, with GET matching the winner. Either valid decision may win. | [E10](#e10) · [E11](#e11) · [E15](#e15) · [E20](#e20) |
| Independent review | IR-03 reproduced rollback of an Approved snapshot through a contract-violating internal callback. Owner accepted the residual risk. | IR-03 qualifies caller provenance for the atomic operation. Supported use cases invoke pure domain operations on the current snapshot. | [E07](#e07) · [E08](#e08) · [E09](#e09) |
| Human acceptance | At `ec5c191`, the owner observed terminal resubmission conflict and the original rejection reason on retrieval. | The owner observed an Approve winner and Reject conflict with matching GET. Request overlap was outside the observed result. | [E17](#e17) |
| Release evidence | Traceability and validation lead to the PR and tag. The owner run and the release-target test run have independent evidence. | The same release includes the supported competition path and published IR-03 limitation. CI on `a043256` is a separately observed run. | [E10](#e10) · [E15](#e15) · [E17](#e17) · [E19](#e19) · [E20](#e20) · [E21](#e21) |

### Evidence-Based Delivery

- **Definition & purpose** — Binds a delivery decision and its claims to reviewed requirements, results, and revisions.
- **Role within AI-Driven SDLC** — Connects technical verification, human acceptance, and the published version.
- **Repository implementation** — The matrix, validation report, PR, CI jobs, acceptance record, and tag form a traceable chain.
- **Input → process → output** — Approved criteria and scoped results → reconcile identities and approvals → inspectable release evidence.
- **Human and agent responsibilities** — The owner accepts and authorizes delivery. The agent verifies links, commits, and scope.
- **Artifacts and evidence** — [E10](#e10) · [E14](#e14) · [E15](#e15) · [E17](#e17) · [E18](#e18) · [E19](#e19) · [E20](#e20) · [E21](#e21)
- **Observed outcome** — The published target and its dedicated main-push run share a043256. Owner acceptance remains attached to ec5c191.
- **Known limitation** — The separate baselines and the historical T11 overlay answer different verification questions.
- **Enterprise application (proposed)** — Attach revision, checked-out commit, environment, approval actor, and evidence scope to each release claim.

<a id="fig-09"></a>

### F09 · Application Layered Architecture

```mermaid
flowchart TD
    HTTP["HTTP client / Kestrel test caller"]
    subgraph HOST["One ASP.NET Core host"]
        subgraph API["API · transport and composition"]
            EP["ReleaseEndpoints"]
            ROOT["ReleaseApiHost"]
        end
        subgraph APP["Application · use cases"]
            SVC["ReleaseApplicationService"]
            PORT["IReleaseRepository"]
        end
        subgraph ADAPTER["Repository Adapter · inside API project"]
            STORE["InMemoryReleaseRepository"]
        end
        subgraph DOMAIN["Domain · lifecycle rules"]
            REL["Release · immutable snapshot"]
        end
        EP --> SVC
        SVC -->|create| REL
        SVC -->|read or apply transition| PORT
        PORT -->|dispatch to adapter| STORE
        STORE -->|evaluate current snapshot via callback| REL
        ROOT -.->|DI binds IReleaseRepository to singleton| STORE
    end
    subgraph STATIC["Static Dependency · project references"]
        direction LR
        PA["ReleaseFlow.Api"]
        PP["ReleaseFlow.Application"]
        PD["ReleaseFlow.Domain"]
        PA ==> PP
        PA ==> PD
        PP ==> PD
    end
    HTTP --> EP
```

- **Purpose** — Distinguish runtime calls, static project dependencies, and startup DI binding.
- **Architecture boundary** — One ASP.NET Core host runs the Layered Monolith. The repository adapter belongs to the API project. The HTTP client sits outside the logical application boundary. The harness can start Kestrel inside the test process.
- **Components and responsibilities** — API endpoints map HTTP responses. The Application service coordinates use cases through a repository port. The Domain aggregate owns lifecycle rules. Under one lock, the adapter looks up the current snapshot, invokes the domain callback supplied by the Application service, and publishes a successful result.
- **Relationships and flow semantics** — Thin solid arrows are request-time calls, including dispatch through the repository port. The dashed arrow marks ReleaseApiHost's default binding of IReleaseRepository to the per-host singleton adapter. Thick arrows are confined to the static inset and run from the referencing project to its dependency.
- **Key takeaway** — API references Application and Domain, and Application references Domain. HTTP handling, storage coordination, and startup composition have explicit boundaries.
- **Evidence references** — [E05](#e05) · [E06](#e06) · [E07](#e07) · [E09](#e09)
- **Slide mapping** — [S07](#s07) · [S08](#s08)

<a id="fig-10"></a>

### F10 · Evidence & Release Traceability

```mermaid
flowchart TD
    C["PR candidate 479c35b"]
    P["Final PR head 7692cfb"]
    M["Actual merge 019d093"]
    N["main · daea6d9"]
    A["Acceptance baseline ec5c191"]
    D["Docs baseline 58bb4c0"]
    T["Release target a043256"]
    J1["PR CI · 4bbb9d9"]
    J2["PR CI · 05c5ede"]
    J3["main CI · daea6d9"]
    J4["main CI · a043256"]
    H["Owner acceptance"]
    DH["Owner docs approval"]
    R["GitHub Release / Tag v0.1.0"]
    C --> P --> M --> N --> A --> D --> T
    J1 -.->|includes head| C
    J2 -.->|includes head| P
    J3 -.->|tests| N
    H -.->|accepts| A
    DH -.->|approves| D
    J4 -.->|tests| T
    R -.->|points to| T
```

- **Purpose** — Separate Git ancestry, verification targets, and recorded approvals.
- **Architecture boundary** — Delivery series from the reviewed PR candidate to the published tag.
- **Components and responsibilities** — PR jobs check synthetic merges. Main jobs check main SHAs. Owner decisions reference runtime and documentation baselines, and the tag resolves to the release commit.
- **Relationships and flow semantics** — Solid arrows follow confirmed ancestry with intermediate commits omitted. Dotted arrows are evidence, approval, or tag references as labeled.
- **Key takeaway** — Acceptance, PR checks, and release-target CI retain independent provenance.
- **Evidence references** — [E13](#e13) · [E14](#e14) · [E15](#e15) · [E16](#e16) · [E17](#e17) · [E18](#e18) · [E19](#e19) · [E20](#e20) · [E21](#e21)
- **Slide mapping** — [S10](#s10) · [S11](#s11)

<a id="evidence-register"></a>

### Evidence Registry

Short SHAs identify repository commits. Use the linked evidence for full SHAs. PR rows with arrows use PR head → checked-out synthetic merge. Other arrows express the revision relationship stated in the row. Relative links navigate the current checkout. Links marked pinned SHA resolve to the revision that contains the historical record. The applicable Git SHA / checkpoint column identifies what the verification covered.

| ID | Supported claim | Source artifact | Evidence classification | Applicable Git SHA / checkpoint | Verification scope | Result | Known limitations | Source links |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| <a id="e01"></a>E01 | Repository governance has explicit gates. | AGENTS.md | Observed Evidence | `a043256` | Instruction inspection. | Approvals, limits, SDK convention, and handoff are defined. | Policy text requires execution evidence. | [AGENTS.md](../../AGENTS.md) |
| <a id="e02"></a>E02 | Owner approved Requirements, Design and Tasks separately. | Session 001 / Decision Log / Specs | Historical Record | `723287d` | Bootstrap and approved baseline. | Intent and AC-01–AC-14 entered the baseline. T01–T12 required, T13–T14 optional. | Records conversational approvals. | [001-specification-governance.md](../../docs/ai/sessions/001-specification-governance.md) · [decision-log.md](../../docs/ai/decision-log.md) · [tasks.md](../../specs/001-release-approval/tasks.md) · [Pinned SHA · Approved requirements](https://github.com/Junwu0615/AI-Driven-SDLC/blob/723287d18e5de9db9e2235ee9be63c90baa44533/specs/001-release-approval/requirements.md) |
| <a id="e03"></a>E03 | Agent executed approved tasks and owner controlled permissions. | Decision Log / Session 002 | Historical Record | T01–T12 → `4381f13` | Implementation progression and dependency permissions. | Scoped implementation checkpoint and agent reports. | Execution history includes uncommitted work. | [002-implementation-and-validation.md](../../docs/ai/sessions/002-implementation-and-validation.md) · [decision-log.md](../../docs/ai/decision-log.md) |
| <a id="e04"></a>E04 | T02–T05 have differing strengths of TDD evidence. | Workflow / Session 002 | Historical Record | T02–T05 → `4381f13` | Intermediate local runs before the implementation checkpoint. | T02 compile Red and 9 Green. T03, T04, T05 executable Red → Green: 16, 7, 9 cases respectively. | Intermediate runs lack individual SHAs. T06–T09 have incomplete Red/Green provenance. | [workflow.md](../../docs/ai/workflow.md) · [002-implementation-and-validation.md](../../docs/ai/sessions/002-implementation-and-validation.md) · [Pinned SHA · TDD workflow record](https://github.com/Junwu0615/AI-Driven-SDLC/blob/4381f130a5fb3702b4c814d05c52827cd87acf09/docs/ai/workflow.md) |
| <a id="e05"></a>E05 | AC-08 is expressed in lifecycle invariants. | Requirements / Design / Release.cs | Observed Evidence | `723287d` → `a043256` | Spec tree comparison and aggregate source inspection. | Specs match. The aggregate permits three transitions and retains identity on new snapshots. | Static inspection and approved behavior are distinct from a test run. | [requirements.md](../../specs/001-release-approval/requirements.md) · [design.md](../../specs/001-release-approval/design.md) · [Release.cs](../../src/ReleaseFlow.Domain/Release.cs) |
| <a id="e06"></a>E06 | AC-08 and AC-10 assertions exist at the released revision. | xUnit domain and HTTP tests | Observed Evidence | `a043256` | Named test and assertion inspection. | 12 domain pairs, 9 forbidden HTTP pairs, one bounded competing-decision HTTP test with GET comparison. | Bounded coordination cannot establish critical-section overlap. | [ReleaseTransitionTests.cs](../../tests/ReleaseFlow.Tests/ReleaseTransitionTests.cs) · [ReleaseHttpTests.cs](../../tests/ReleaseFlow.Tests/ReleaseHttpTests.cs) · [ReleaseConcurrencyHttpTests.cs](../../tests/ReleaseFlow.Tests/ReleaseConcurrencyHttpTests.cs) |
| <a id="e07"></a>E07 | A Layered Monolith uses an atomic process-local store on supported paths. | API / Application / repository adapter | Observed Evidence | `a043256` | Source, project references, dependency injection and lock inspection. | One bounded context, one aggregate, five business operations, and one default store per host. | Volatile storage and a caller-dependent snapshot provenance contract. | [ReleaseApiHost.cs](../../src/ReleaseFlow.Api/ReleaseApiHost.cs) · [ReleaseApplicationService.cs](../../src/ReleaseFlow.Application/ReleaseApplicationService.cs) · [IReleaseRepository.cs](../../src/ReleaseFlow.Application/IReleaseRepository.cs) · [InMemoryReleaseRepository.cs](../../src/ReleaseFlow.Api/Infrastructure/InMemoryReleaseRepository.cs) |
| <a id="e08"></a>E08 | A missing review stopped a conditional merge and a separate review identified gaps. | Sessions 002–003 / Independent Review | Historical Record | `083f580` reviewed | Separate Codex session, two review rounds. | Pass with five low-severity findings at closure. | First round reused build outputs. Second round was source-only. | [002-implementation-and-validation.md](../../docs/ai/sessions/002-implementation-and-validation.md) · [003-independent-review.md](../../docs/ai/sessions/003-independent-review.md) · [independent-review-report.md](../../docs/ai/independent-review-report.md) · [Pinned SHA · Session 003 archive](https://github.com/Junwu0615/AI-Driven-SDLC/blob/a0432560bb92846ccc6758dcde1a68c2639d51c3/docs/ai/sessions/003-independent-review.md) |
| <a id="e09"></a>E09 | Targeted checks supported review dispositions. | Session 004 / Validation Report / repository tests | Historical Record | `52298b0` + local patch → `1f1cc23` → `479c35b` | Exact checkout, local correction, separate fault injections, and owner risk decision. | IR-01 verified. IR-02 fixed. IR-03 reproduced and accepted. IR-04 and IR-05 fixed with 2 injected regressions detected. | Fault injections ran only in a verification clone. IR-03 persists for a contract-violating caller. | [004-validation-and-delivery.md](../../docs/ai/sessions/004-validation-and-delivery.md) · [validation-report.md](../../docs/validation/validation-report.md#session-004-local-correction-verification) · [InMemoryReleaseRepositoryTests.cs](../../tests/ReleaseFlow.Tests/InMemoryReleaseRepositoryTests.cs) · [Pinned SHA · IR-03 and correction evidence](https://github.com/Junwu0615/AI-Driven-SDLC/blob/a0432560bb92846ccc6758dcde1a68c2639d51c3/docs/validation/validation-report.md#session-004-local-correction-verification) |
| <a id="e10"></a>E10 | Each approved criterion has a verification mapping. | Requirements / Traceability Matrix / Validation Report | Observed Evidence | `723287d`, evidence read at `a043256` | Compare AC IDs and locate named source tests. | 14/14 IDs present once each in the matrix and results table. 11 named test methods located. | Mapping completeness does not measure test effectiveness. | [requirements.md](../../specs/001-release-approval/requirements.md) · [traceability-matrix.md](../../docs/validation/traceability-matrix.md) · [validation-report.md](../../docs/validation/validation-report.md) · [Pinned SHA · Release-target matrix](https://github.com/Junwu0615/AI-Driven-SDLC/blob/a0432560bb92846ccc6758dcde1a68c2639d51c3/docs/validation/traceability-matrix.md) |
| <a id="e11"></a>E11 | Integration, failure propagation and overlay reproducibility were exercised. | Session 002 / T09, T10, T11 records | Historical Record | T07–T11 uncommitted; T11 `b37c611` + 29 files | Live HTTP/OpenAPI, local CI simulation, and a cold clone with candidate overlay. | T07 rechecked 400/415. T09 80 tests and 12 smoke requests passed. T10 stopped on each simulated failure. T11 80 tests and POST/GET smoke passed. | T11 verifies the overlaid candidate, with no exact candidate commit. | [002-implementation-and-validation.md](../../docs/ai/sessions/002-implementation-and-validation.md) · [t09-local-verification.md](../../docs/validation/t09-local-verification.md) · [t10-local-verification.md](../../docs/validation/t10-local-verification.md) · [t11-checkout-verification.md](../../docs/validation/t11-checkout-verification.md) · [Pinned SHA · Historical overlay record](https://github.com/Junwu0615/AI-Driven-SDLC/blob/4381f130a5fb3702b4c814d05c52827cd87acf09/docs/validation/t11-checkout-verification.md) |
| <a id="e12"></a>E12 | The pipeline defines executable checks and event filters. | ReleaseFlow CI YAML and SDK pin | Observed Evidence | `a043256` | Workflow and SDK configuration inspection. | PRs targeting main and main pushes subject to path filters. SDK 10.0.404, restore, Release build, xUnit. | Workflow configuration does not establish required branch checks. | [ci.yml](../../.github/workflows/ci.yml) · [global.json](../../global.json) |
| <a id="e13"></a>E13 | Initial and pre-correction PR checks passed. | Two historical PR CI job logs | Observed Evidence | `4381f13` → `e30a56a`<br>`52298b0` → `3721883` | PR head → checked-out synthetic merge for each job. | 80 passed in each job, with 0 failed and 0 skipped. | Hosted counts belong to the respective synthetic merge runs. | [CI job 144855307075](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47277675930/job/144855307075) · [CI job 144886973527](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47287302449/job/144886973527) |
| <a id="e14"></a>E14 | AC-14 passed at the published candidate. | Session 004 exact checkout | Historical Record | `479c35b` | Fresh GitHub clone, empty caches and outputs, WSL2, existing pinned Linux SDK. | SDK 10.0.404, 0 warnings and errors each, 81 passed, 0 failed/skipped, OpenAPI 200, POST 201, matching GET 200, second process 404. | Candidate-specific procedure relied on available SDK and NuGet.org. | [validation-report.md](../../docs/validation/validation-report.md#session-004-published-candidate-and-delivery-gate) · [004-validation-and-delivery.md](../../docs/ai/sessions/004-validation-and-delivery.md) · [Pinned SHA · Exact-candidate checkout](https://github.com/Junwu0615/AI-Driven-SDLC/blob/7692cfb0446f375c61e4077bbaebfc5db58d309a/docs/validation/validation-report.md#session-004-published-candidate-and-delivery-gate) |
| <a id="e15"></a>E15 | Both pre-merge PR checks succeeded. | Candidate and final PR CI job logs | Observed Evidence | `479c35b` → `4bbb9d9`<br>`7692cfb` → `05c5ede` | PR head → checked-out synthetic merge for each job. | Each logged SDK 10.0.404, 0 build warnings/errors, 81 passed, 0 failed, 0 skipped. | The actual merge was `019d093`. These jobs ran on different commits. | [CI job 144902039273](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47291897397/job/144902039273) · [CI job 144903784758](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47292429854/job/144903784758) |
| <a id="e16"></a>E16 | A post-merge main push passed CI. | Main push CI job log | Observed Evidence | `daea6d9` | Actual checkout on workflow-update commit. | SDK 10.0.404, 0 build warnings/errors, 81 passed, 0 failed, 0 skipped. | Applies to this main revision. | [CI job 144961528400](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47309682442/job/144961528400) |
| <a id="e17"></a>E17 | The owner formally accepted the demonstrated behavior. | Session 006 / bilingual demo runbooks | Historical Record | `ec5c191` | Owner-run Bash/curl acceptance on 2026-12-05. | 20/20 business HTTP operations, OpenAPI 200 with 5/5 operations, post-shutdown curl 7. | No exact build/test counts, live 404/415, confirmed server overlap, or residual process/temporary file checks in the owner run. | [006-human-acceptance-and-demo-preparation.md](../../docs/ai/sessions/006-human-acceptance-and-demo-preparation.md#9-verification-and-evidence) · [README.md](../../docs/demo/README.md) · [README.md](../../docs/zh-TW/demo/README.md) · [Pinned SHA · Owner acceptance record](https://github.com/Junwu0615/AI-Driven-SDLC/blob/a0432560bb92846ccc6758dcde1a68c2639d51c3/docs/ai/sessions/006-human-acceptance-and-demo-preparation.md#9-verification-and-evidence) |
| <a id="e18"></a>E18 | Owner separately approved the final bilingual documentation. | Session 006 | Historical Record | `58bb4c0` | Review of documentation before closure. | Documentation baseline approved. | Approval scope was documentation. | [006-human-acceptance-and-demo-preparation.md](../../docs/ai/sessions/006-human-acceptance-and-demo-preparation.md#5-human-decisions-and-approvals) · [Pinned SHA · Documentation approval record](https://github.com/Junwu0615/AI-Driven-SDLC/blob/a0432560bb92846ccc6758dcde1a68c2639d51c3/docs/ai/sessions/006-human-acceptance-and-demo-preparation.md#5-human-decisions-and-approvals) |
| <a id="e19"></a>E19 | Final PR head became part of main via an actual merge commit. | PR #1 / Git metadata | Observed Evidence | `7692cfb` → `019d093` | PR metadata, Git parents and formal review list. | Merged from `7692cfb` at `019d093`. The formal review list was empty. | Session 004 separately records owner authorization and protection status at closure. | [PR #1](https://github.com/Junwu0615/AI-Driven-SDLC/pull/1) · [Merge commit](https://github.com/Junwu0615/AI-Driven-SDLC/commit/019d09315bc7373e75cfd04f488eecb91a4ff50c) · [004-validation-and-delivery.md](../../docs/ai/sessions/004-validation-and-delivery.md) |
| <a id="e20"></a>E20 | The release target has its own successful CI run. | Release-target main push CI job log | Observed Evidence | `a0432560bb92846ccc6758dcde1a68c2639d51c3` | Main push job checked out the exact release-target SHA. | SDK 10.0.404, Release build 0 warnings, 0 errors, xUnit 81 passed, 0 failed, 0 skipped. | Separate from owner acceptance at `ec5c191`. Zero failures and skips apply to this run. | [CI job 145671357428](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47519152651/job/145671357428) |
| <a id="e21"></a>E21 | The release is published and the source target is verified. | GitHub Release / annotated tag / Git diff | Observed Evidence | `v0.1.0` → `a0432560bb92846ccc6758dcde1a68c2639d51c3` | Published Release, local and remote peeled tag, diff from acceptance baseline. | Published 2026-12-05 20:24 Taipei time. `ec5c191` → `a043256` changes documentation only. | Release metadata establishes publication and source identity. Deployment is outside the demonstrated scope. | [GitHub Release](https://github.com/Junwu0615/AI-Driven-SDLC/releases/tag/v0.1.0) · [Compare revisions](https://github.com/Junwu0615/AI-Driven-SDLC/compare/ec5c191...a043256) |
| <a id="e22"></a>E22 | Archives preserve checkpoint decisions and actionable handoff. | Session index / template / draft release notes | Historical Record | Sessions 001–006 through `a043256` | Historical context and publication handoff. | Session 006 and the draft preserve the pre-release proposal for `ec5c191`. | Determine current release status using E21. | [README.md](../../docs/ai/sessions/README.md) · [TEMPLATE.md](../../docs/ai/sessions/TEMPLATE.md) · [v0.1.0.md](../../docs/release-notes/v0.1.0.md) |
| <a id="e23"></a>E23 | Some checks demonstrably changed decisions and exposed assumptions. | Engineering Retrospective | Retrospective Assessment | Assessment snapshot `daea6d9`; release evidence later in E21 | Interpretation of evidence through Session 005. | Records specific outcomes, setbacks and recovery costs qualitatively. | No controlled time, cost or productivity baseline. Release status in the report reflects its date. | [retrospective-report.md](../../docs/ai/retrospective-report.md) · [Pinned SHA · Archived assessment](https://github.com/Junwu0615/AI-Driven-SDLC/blob/ec5c1915db9d64dc109cfecfbe086199e1b0047c/docs/ai/retrospective-report.md) |
| <a id="e24"></a>E24 | The prototype informs enterprise hypotheses. | Enterprise applicability plan | Proposed Enterprise Application | — | Plan in Section X, informed by E07, E09, E14, and E23. | Candidate proposals for stronger controls and measurable outcomes. | Requires separate design, authorization, implementation and verification. | [Section X](#sec-10) |

<a id="sec-10"></a>

## X. Lessons Learned, Limitations & Enterprise Applicability

The retrospective identifies two practices with concrete effects. The independent review stopped delivery until its record existed, and targeted fault injection showed that stronger assertions could detect two specific regressions. Exact-SHA validation made the later checkout results easier to audit than the initial T11 overlay. The records also show WSL permissions, retries, and reconciliation across evidence files as operating friction. They contain no elapsed-time comparison, cost baseline, or production operating record. [E08](#e08) · [E09](#e09) · [E11](#e11) · [E14](#e14) · [E23](#e23)

The Layered Monolith uses volatile storage and one lock within a host. Its demonstrated behavior covers supported HTTP commands, including the AC-10 outcome under the tested conditions. IR-03, cross-instance consistency, durability, identity, authorization, attributable audit history, and operational readiness remain relevant limitations. Azure, MCP, CD and production deployment have no implementation evidence in this release. [E07](#e07) · [E09](#e09) · [E17](#e17) · [E21](#e21)

| Proposed enterprise application | Prototype observation that informs it | Evidence needed for adoption |
| --- | --- | --- |
| Versioned specifications, required checks, and separation of duties | Conversational approvals controlled work, and CI supplied a distinct technical signal. | Enforced policy settings, attributable approvals, and exercise of failure and exception paths. |
| Candidate-level evidence bundles | PR checks, cold checkout, owner acceptance and Release each answer different questions at specific revisions. | Provenance of build inputs, artifacts and approvals, with retention and replay procedures. |
| Durable, attributable decision workflows | The aggregate and single-process lock protect the supported prototype path. IR-03 exposed a trust boundary. | Persistent history, authorized decision makers, storage concurrency guarantees, and recovery tests across instances. |
| Measured engineering effectiveness | Review and test sensitivity produced specific observable improvements. | A comparable effort baseline and predeclared measures for quality, time, rework and review cost. |

All four rows are proposed enterprise applications. [E23](#e23) · [E24](#e24)

<a id="presentation-mapping"></a>

### 12-slide Presentation Content Mapping

Use **AI-Driven SDLC — Architecture & Engineering Operating Model** as the deck title. Use English as the primary language and 16:9 slides led by architecture or engineering relationships. Target approximately T1 75%, T2 17%, and T3 8% as editorial weights. Redraw the diagram semantics for projection as needed.

<a id="s01"></a>

#### S01 · Project Positioning

- **Core message** — The project studies AI-Driven SDLC through an executable reference implementation.
- **Primary visual** — Three-tier objective hierarchy.
- **Key components and relationships** — T1 objective → T2 workflow → T3 tools chosen for target-role relevance.
- **Supporting evidence** — [E02](#e02) · [E23](#e23)
- **Source sections and figure IDs** — [Section 1](#sec-01) · [F01](#fig-01)
- **Suggested visual hierarchy** — Give T1 the largest area. Group the stack names in one line.
- **Essential limitations** — Two days was a plan. No effort or productivity measure.

<a id="s02"></a>

#### S02 · Methodology Architecture

- **Core message** — AC-08 connects one terminal-state rule to authority, engineering feedback, and delivery evidence.
- **Primary visual** — F02's five conceptual planes with the AC-08 and IR-03 evidence path highlighted.
- **Key components and relationships** — The owner approves the terminal-state rule, and specs and decisions supply context. The agent implements the rule in Release and tests the HTTP 409 outcome. Independent review sends IR-03 back to the owner. Acceptance and CI results keep their own revisions.
- **Supporting evidence** — [E02](#e02) · [E05](#e05) · [E06](#e06) · [E09](#e09) · [E17](#e17) · [E20](#e20) · [E21](#e21)
- **Source sections and figure IDs** — [Section II walkthrough](#executive-walkthrough) · [F02](#fig-02)
- **Suggested visual hierarchy** — Foreground the terminal-state rule's path. Mute the other links and highlight the IR-03 escalation to the owner.
- **Essential limitations** — The planes are conceptual groupings. Acceptance and CI have separate revisions, and feedback can reopen engineering work.

<a id="s03"></a>

#### S03 · Context Engineering

- **Core message** — An agent recovers authority and verifies state before resuming work.
- **Primary visual** — Context sources feeding the resumption decision.
- **Key components and relationships** — AGENTS, Specs, Decision Log and archive feed reconciliation. Git, CI and Release provide current verification.
- **Supporting evidence** — [E01](#e01) · [E02](#e02) · [E17](#e17) · [E21](#e21) · [E22](#e22)
- **Source sections and figure IDs** — [Section 3](#sec-03) · [F03](#fig-03) · [F08](#fig-08)
- **Suggested visual hierarchy** — Separate authoritative inputs from historical ones. Highlight the reconciliation node.
- **Essential limitations** — The pre-release archive and draft preserve a superseded proposal.

<a id="s04"></a>

#### S04 · SDLC Execution Model

- **Core message** — Each session closed at a specific checkpoint with a verification-led handoff.
- **Primary visual** — Session 001–006 timeline ending in the published release.
- **Key components and relationships** — 001 specs, 002 implementation, 003 review, 004 validation and merge, 005 retrospective, 006 acceptance and docs, then v0.1.0.
- **Supporting evidence** — [E02](#e02) · [E03](#e03) · [E08](#e08) · [E09](#e09) · [E17](#e17) · [E21](#e21) · [E22](#e22) · [E23](#e23)
- **Source sections and figure IDs** — [Section 3](#sec-03) · [Section 7](#sec-07) · [Section 9](#sec-09) · [F08](#fig-08) · [F10](#fig-10)
- **Suggested visual hierarchy** — Use one milestone per session and a visible stop at the missing review.
- **Essential limitations** — Session checkpoints preserve historical status. Work within a phase can iterate.

<a id="s05"></a>

#### S05 · Human Governance

- **Core message** — Owner authority governs work, merge and acceptance throughout automated execution.
- **Primary visual** — Human, agent, reviewer, and CI swimlanes.
- **Key components and relationships** — Approval opens work. Missing review stops merge. Review dispositions and owner risk acceptance enable progression.
- **Supporting evidence** — [E03](#e03) · [E08](#e08) · [E09](#e09) · [E17](#e17) · [E19](#e19)
- **Source sections and figure IDs** — [Section 7](#sec-07) · [Section 8](#sec-08) · [F06](#fig-06) · [F07](#fig-07)
- **Suggested visual hierarchy** — Use one visual token for explicit approval and one stop marker for Session 002.
- **Essential limitations** — Conversation governance, with an empty formal PR review list and the recorded absence of applicable protection in Session 004.

<a id="s06"></a>

#### S06 · SDD / DDD / TDD Integration

- **Core message** — An AC-08 forbidden transition shows how a business rule becomes a testable domain invariant.
- **Primary visual** — One example across SDD, DDD, and TDD. Submitting a Rejected release again returns HTTP 409, and GET still shows the original rejected snapshot.
- **Key components and relationships** — SDD requires state preservation after an invalid command. DDD makes Release return InvalidState. TDD uses T03 stub failures to guide transition implementation. Later HTTP checks verify 409 and snapshot preservation.
- **Supporting evidence** — [E02](#e02) · [E04](#e04) · [E05](#e05) · [E06](#e06) · [E10](#e10) · [E17](#e17)
- **Source sections and figure IDs** — [Section II walkthrough](#executive-walkthrough) · [Section IX case mapping](#case-walkthrough) · [F04](#fig-04) · [F05](#fig-05)
- **Suggested visual hierarchy** — Place the Rejected resubmission and unchanged GET side by side. Use T03 Red/Green as an evidence annotation.
- **Essential limitations** — The 16 T03 Red/Green cases span the transition and rejection-validation suite. T06–T09 lack a complete Red/Green record.

<a id="s07"></a>

#### S07 · Application Architecture

- **Core message** — One host separates transport, orchestration, domain rules, and storage.
- **Primary visual** — Layered Monolith component diagram with host boundary.
- **Key components and relationships** — Endpoint → service → port, adapter binds per host, and Release owns invariants.
- **Supporting evidence** — [E05](#e05) · [E07](#e07)
- **Source sections and figure IDs** — [Section 5](#sec-05) · [F09](#fig-09)
- **Suggested visual hierarchy** — Group API, Application and Domain. Distinguish composition and dependency from runtime calls.
- **Essential limitations** — The store is process-local and volatile.

<a id="s08"></a>

#### S08 · Domain Model

- **Core message** — An immutable aggregate controls valid transitions while atomic publication resolves competing decisions.
- **Primary visual** — Four-state diagram with a short competing decision sequence.
- **Key components and relationships** — Draft, PendingApproval, two terminal outcomes, rejection reason, one lock, and matching GET.
- **Supporting evidence** — [E05](#e05) · [E06](#e06) · [E07](#e07) · [E09](#e09) · [E17](#e17)
- **Source sections and figure IDs** — [Section 5](#sec-05) · [Section 9](#sec-09) · [F04](#fig-04) · [F09](#fig-09)
- **Suggested visual hierarchy** — Emphasize terminal states and label the store's atomic boundary.
- **Essential limitations** — Either outcome can win. IR-03 limits internal callback provenance. No server-overlap claim.

**Four-state drawing blueprint (AC-08).** Place Draft and PendingApproval left to right, with Approved and Rejected branching at the right as terminal states. Creation produces Draft. Draw only the three successful transitions: Submit from Draft to PendingApproval, then Approve to Approved or Reject with a non-blank reason to Rejected. Put “resubmit Rejected → HTTP 409 → GET retains original snapshot” beside the terminal states as an error annotation. A self-loop would imply a successful transition. [E05](#e05) · [E06](#e06) · [E17](#e17)

**Competing-decision sequence blueprint (AC-10).** Set lanes left to right as Approve request, Reject request, API/Application, Repository Adapter, and Release. Start at PendingApproval. Show separate requests and two serialized lock regions for the same store. In the first region, read the current snapshot, evaluate the domain command, publish the terminal snapshot, and return HTTP 200. In the second, read the new terminal state, reject the domain command with no write, and return HTTP 409. Finish with the client's GET matching the winner. Make the state diagram primary and place the sequence below it as one possible approval-winning outcome. Either decision can win. A shared start signal coordinates the test requests, while server overlap remains unverified. Put IR-03 outside the lock region as a footnote about an internal caller violating the contract. [E06](#e06) · [E07](#e07) · [E09](#e09) · [E17](#e17)


<a id="s09"></a>

#### S09 · Automated Quality Gates

- **Core message** — Executable gates give reproducible evidence tied to the revision actually checked.
- **Primary visual** — CI pipeline with a clean-checkout branch.
- **Key components and relationships** — SDK selection → restore → Release build → xUnit, plus separate AC-14 checkout and smoke.
- **Supporting evidence** — [E11](#e11) · [E12](#e12) · [E14](#e14) · [E20](#e20)
- **Source sections and figure IDs** — [Section 8](#sec-08) · [Section 9](#sec-09) · [F07](#fig-07) · [F10](#fig-10)
- **Suggested visual hierarchy** — Place commands and the run SHA on the same path. Place clean checkout alongside CI.
- **Essential limitations** — T10 failure simulation was local. The workflow supplies checks, and owner authority governs merge.

<a id="s10"></a>

#### S10 · Evidence Traceability

- **Core message** — Every delivery claim follows its own approval, verification, or Git identity.
- **Primary visual** — Revision graph with separately labeled CI and approval edges.
- **Key components and relationships** — PR head, synthetic merge, actual merge, acceptance baseline, docs baseline, release target and dedicated main-push CI.
- **Supporting evidence** — [E10](#e10) · [E13](#e13) · [E14](#e14) · [E15](#e15) · [E16](#e16) · [E17](#e17) · [E18](#e18) · [E19](#e19) · [E20](#e20) · [E21](#e21)
- **Source sections and figure IDs** — [Section 9](#sec-09) · [F04](#fig-04) · [F10](#fig-10)
- **Suggested visual hierarchy** — Use one line style for ancestry and another for evidence. Emphasize `ec5c191` and `a043256` separately.
- **Essential limitations** — PR job outcomes belong to their synthetic merges. Owner acceptance and tag-target CI have separate results.

<a id="s11"></a>

#### S11 · Engineering Outcomes

- **Core message** — Scoped checks show how traceability and review improved the strength of evidence.
- **Primary visual** — Three evidence cards with one source and scope per count.
- **Key components and relationships** — 14/14 criteria mapped, 20/20 owner business requests matched expectations, and 2 injected regressions detected.
- **Supporting evidence** — [E09](#e09) · [E10](#e10) · [E17](#e17) · [E20](#e20) · [E23](#e23)
- **Source sections and figure IDs** — [Section 8](#sec-08) · [Section 9](#sec-09) · [Section 10](#sec-10) · [F07](#fig-07) · [F10](#fig-10)
- **Suggested visual hierarchy** — Give the count, scope, and evidence ID on each card. Use an independent tag-CI footnote if needed.
- **Essential limitations** — Counts measure different activities. They supply no productivity or production-readiness metric.

<a id="s12"></a>

#### S12 · Enterprise Applicability & Limitations

- **Core message** — The engineering practices can be reused with separately verified enterprise controls.
- **Primary visual** — Evidence-to-proposal relationship matrix.
- **Key components and relationships** — Versioned contracts, evidence bundles, independent review, durable authorized workflows, operating measurement.
- **Supporting evidence** — [E07](#e07) · [E09](#e09) · [E14](#e14) · [E23](#e23) · [E24](#e24)
- **Source sections and figure IDs** — [Section 8](#sec-08) · [Section 10](#sec-10) · [F07](#fig-07) · [F09](#fig-09) · [F10](#fig-10)
- **Suggested visual hierarchy** — Use observed practice, remaining boundary, and proposed control as three columns.
- **Essential limitations** — Identity, durability, auditability, Azure, MCP, CD, and production deployment remain outside demonstrated capability.
