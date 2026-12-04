# T10 local CI verification

Executed on December 4, 2026 from the feat/release-approval working tree under Ubuntu 24.04 (WSL2).

| Check | Observed result |
| --- | --- |
| Workflow configuration | YAML parsed successfully. The event filters pull requests by the main base branch. The SDK setup step reads global.json. The run steps execute in sequence without step conditions or continue-on-error overrides. |
| SDK selection | The repository wrapper reported 10.0.404, matching the version in global.json with roll-forward disabled. |
| Restore | Exit code 0. The solution was up to date with NuGet.org selected as the package source. |
| Release build | Exit code 0. Zero warnings and zero errors. |
| xUnit | Exit code 0. 80 passed, zero failed, and zero skipped. |
| Failure propagation | In a local simulation, the Bash wrapper returned exit code 17 for restore, build, and test in three separate runs. The simulation stopped at the failing step each time. |
| GitHub-hosted PR run | Pending separate authorization for the pull request. AC-12 remains pending. |

The local check extracted the workflow commands and ran them from the repository root through the project SDK wrapper.

```bash
bash scripts/dotnet.sh --version
bash scripts/dotnet.sh restore ReleaseFlow.slnx --source https://api.nuget.org/v3/index.json
bash scripts/dotnet.sh build ReleaseFlow.slnx --configuration Release --no-restore
bash scripts/dotnet.sh test ReleaseFlow.slnx --configuration Release --no-build --no-restore
```
