# AI-Driven-SDLC

[ZH README](README.zh-TW.md) · [EN Demo Runbook](docs/demo/README.md)

A reference implementation of AI-driven software engineering integrating Spec-Driven Development, Domain-Driven Design, Test-Driven Development, and agentic coding with human governance and automated validation.


## ReleaseFlow local setup

ReleaseFlow is a .NET 10 API for creating, retrieving, submitting, approving, and rejecting releases. It stores records in memory for the lifetime of the API process and requires no external service.

### Prerequisites

- On Windows, use WSL2 with Ubuntu 24.04. Run the commands below from the checkout root inside WSL.
- Ask the project owner to provision the Linux .NET SDK **10.0.404** at `.dotnet/` in the checkout. `global.json` pins that exact version. The wrapper uses the project-local SDK, CLI home, and NuGet package directory.
- Allow access to NuGet.org for package restore. The HTTP examples use `curl`.

From Windows PowerShell, enter the existing checkout with the following command. Adjust the path for a different checkout.

```powershell
wsl -d Ubuntu-24.04 --cd /home/pc/github_backup/AI-Driven-SDLC
```

If the Codex sandbox denies a WSL command, approve that invocation through the permission prompt described in [AGENTS.md](AGENTS.md).

### Restore, build, and test

```bash
bash scripts/dotnet.sh --version
bash scripts/dotnet.sh restore ReleaseFlow.slnx --source https://api.nuget.org/v3/index.json
bash scripts/dotnet.sh build ReleaseFlow.slnx --configuration Release --no-restore
bash scripts/dotnet.sh test ReleaseFlow.slnx --configuration Release --no-build --no-restore
```

### Start the API and check it locally

```bash
bash scripts/dotnet.sh run --project src/ReleaseFlow.Api --configuration Release --no-build --no-launch-profile -- --urls http://127.0.0.1:5050 --environment Development
```

In a second WSL terminal, create a release.

```bash
curl --include --max-time 10 http://127.0.0.1:5050/releases \
  --header 'Content-Type: application/json' \
  --data '{"applicationName":"demo","version":"1.0"}'
```

Expect `201 Created`, a `Location` header with the new release path, and a JSON body with status `Draft`. Use the path from that header, replacing `<id>` with its actual UUID.

```bash
curl --include --max-time 10 'http://127.0.0.1:5050/releases/<id>'
```

Expect `200 OK` and the same release snapshot. The Development host also serves the [OpenAPI document](http://127.0.0.1:5050/openapi/v1.json). Press Ctrl+C in the API terminal to stop it.

## Demo and verification evidence

The bilingual runbook includes three repeatable scenarios and the owner's observations from `2026-12-05` at `ec5c191`. The 20 business HTTP operations matched expectations. The owner formally approved human acceptance for `ec5c191`. [Demo runbook](docs/demo/README.md) · [Traceability matrix](docs/validation/traceability-matrix.md) · [Validation report](docs/validation/validation-report.md) · [v0.1.0 draft release notes](docs/release-notes/v0.1.0.md)
