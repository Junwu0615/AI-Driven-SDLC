# T11 checkout verification

Executed on December 4, 2026 under Ubuntu 24.04 (WSL2). A temporary local clone initially had a clean working tree at baseline b37c611. Because the candidate had no commit, verification overlaid 29 changed and untracked candidate files byte-for-byte, including the updated README. The checkout started without build outputs, CLI home, or NuGet packages. The owner-provisioned Linux SDK was linked at .dotnet, and NuGet used a separate empty HTTP cache.

| Check | Observed result |
| --- | --- |
| SDK | The project wrapper reported 10.0.404. |
| NuGet restore | All four projects restored from the configured NuGet.org source. |
| Release build | Succeeded with zero warnings and zero errors. |
| xUnit | 80 passed, zero failed, and zero skipped. |
| Development startup | The API listened on http://127.0.0.1:5050. |
| Create | POST /releases with application name demo and version 1.0 returned 201 and Location /releases/a87b7960-86e8-4e78-8b8a-44e9c24b3bcf. The body contained the generated ID, Draft status, and a null rejection reason. |
| Retrieve | GET at Location returned 200 and the same JSON snapshot. |
| Shutdown | The API exited with code 0 and the temporary checkout was removed. |

The build and HTTP checks used the commands in [README.md](../../README.md). The evidence covers local AC-14 reproducibility for the current uncommitted candidate. GitHub-hosted PR verification remains pending for AC-12.
