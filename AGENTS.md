# ReleaseFlow engineering instructions

- Communicate with the owner in Traditional Chinese (zh-TW). Write source code, technical documentation, specifications, and commit messages in professional English.
- Follow Bootstrap → Requirements → Human Approval → Design → Human Approval → Tasks → Human Approval → Implementation → Review → Validation → Delivery. Wait for explicit owner approval at each gate.
- Use approved specifications as the source of truth. Surface ambiguities and obtain explicit review before changing approved requirements.
- Keep the two-day prototype focused on one bounded context and one core aggregate. Enforce release lifecycle rules in the domain. Verify the SDK and execution environment before implementation.
- Obtain approval before committing, pushing, installing external dependencies, changing the technology stack, or expanding scope.
- Use TDD for domain rules, AI-assisted review, and automated quality gates. Trace acceptance criteria to verification and report only observed results. Disclose failures and checks that could not run.
- Create artifacts incrementally. Resume from the latest approved phase and inspect repository state before editing.

## Local development environment

- Codex Desktop runs on Windows PowerShell 5.1. The repository and project-local .NET SDK reside in WSL2 (`Ubuntu-24.04`). The SDK is pinned to `10.0.404` in `global.json`.
- Run local .NET commands from PowerShell through the project wrapper:

  ```powershell
  wsl -d Ubuntu-24.04 -- bash -lc 'cd ~/github_backup/AI-Driven-SDLC && bash scripts/dotnet.sh <arguments>'
  ```

- Use WSL-native Git from the repository root for all Git operations.
- Default sandbox execution of `wsl.exe` may fail with `Wsl/E_ACCESSDENIED`. If sandbox restrictions block a command, request explicit approval for that command through the supported permission mechanism. Avoid repeating known blocked calls. Prior approvals apply only to the commands they covered. Keep the sandbox and global settings intact.
- Single-command approval allowed the SDK version and Git status checks to pass. Build and test execution remain unverified. Attribute owner-provided evidence to the owner. If WSL execution remains unavailable, report the limitation and provide commands for manual verification.
- Preserve the existing SDK and Git metadata. Avoid sudo, apt, snap, and changes to global PATH, shell profiles, or Windows environment variables. Keep `.dotnet/`, `.dotnet-home/`, and `.nuget/packages/` out of Git.

## Session Lifecycle

- On resumption, read the latest relevant record in the [session index](docs/ai/sessions/README.md) and verify the recorded state against the actual repository and approved specifications.
- When the owner requests closure, use the [session template](docs/ai/sessions/TEMPLATE.md), assign the next sequential session ID, and update the index. Preserve historical session records.
- Record observed evidence and include an actionable handoff with the next task, prerequisites, and first verification step. Session records preserve history. Approved specifications govern implementation.
