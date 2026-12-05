# AI-Driven SDLC

本專案研究如何將人工決策、AI 代理人執行與自動化檢查結合，產生可供軟體交付決策使用的證據。**ReleaseFlow** 是用來驗證這套工程運作模式的參考應用。

**語言** · [EN](README.md) · **ZH**\
**作者** · [PC](https://github.com/Junwu0615)\
**架構簡報** · [EN PDF](docs/architecture/ai-driven-sdlc-architecture.pdf) · **[ZH PDF](docs/architecture/ai-driven-sdlc-architecture.zh-TW.pdf)**

## 專案動機與目標

透過小型發行核准流程，可以從一項業務規則的業主決策出發，追蹤實作、測試、審查與交付。

- **T1 · AI-Driven SDLC。** 研究核准規格、在授權範圍內的代理人執行，以及綁定版本的證據，如何支援交付決策。
- **T2 · 發行核准流程。** 以 ReleaseFlow 驗證這套方法。參考應用包含一個限界上下文與一個核心聚合。
- **T3 · .NET 技術堆疊。** 使用 C#、.NET 10、ASP.NET Core、xUnit、OpenAPI 及 GitHub Actions 實作並驗證流程。

## AI-Driven SDLC 架構

人工治理與上下文工程貫穿生命週期。測試失敗與審查發現會回饋給工程執行，剩餘風險是否接受及工作能否推進由業主決定。

```mermaid
flowchart TD
    G["人工治理<br/>核准與風險決策"]
    C["上下文工程<br/>指引、規格、決策、交接"]
    E["工程執行<br/>SDD、DDD、TDD 與代理式程式開發"]
    Q["品質驗證與審查<br/>自動化品質關卡與獨立審查"]
    D["交付與證據<br/>版本、人工驗收、發行"]

    G -->|授權| E
    C -->|提供上下文| E
    C -->|確立範圍| Q
    E -->|候選版本與檢查| Q
    Q -.->|失敗與發現| E
    Q -.->|剩餘風險| G
    G -->|驗收與授權| D
    Q -->|結果綁定 SHA| D
```

## 工程方法

- **人工治理與上下文工程。** 業主在不同關卡分別核准需求、設計與任務。代理人依儲存庫指引、核准規格、決策與工作階段紀錄恢復上下文，並在續作前核對目前版本。
- **SDD、DDD 與 TDD。** 規格驅動開發定義驗收契約。領域驅動設計將生命週期規則放在 `Release` 聚合。測試驅動開發以失敗的檢查引導實作，再以通過的檢查驗證行為。
- **代理式程式開發與自動化品質關卡。** Codex 起草、實作並驗證已核准的工作。GitHub Actions 執行還原、Release 建置與 xUnit。另一次獨立的 Codex 審查檢查假設，並將發現交由業主處置。Session 002 因獨立審查紀錄尚未齊備，停止有條件的合併。 [工程流程](docs/ai/workflow.md) · [決策紀錄](docs/ai/decision-log.md) · [獨立審查](docs/ai/independent-review-report.md)

## AC-08 端到端案例

**已駁回的發行紀錄再次送審時，會發生什麼事？**

1. **核准契約。** 業主確認 `Approved` 和 `Rejected` 都是終態。依 AC-08，輸入有效但不允許轉移時，必須保留原有紀錄。 [核准需求](specs/001-release-approval/requirements.md#functional-requirements)
2. **領域規則與測試。** `Release` 對禁止的轉移回傳 `InvalidState`。`TransitionEnforcesLifecycle` 驗證狀態與命令的組合，`InvalidTransitionsReturnConflictAndPreserveSnapshot` 核對 HTTP 映射及快照維持原樣。 [聚合](src/ReleaseFlow.Domain/Release.cs) · [領域測試](tests/ReleaseFlow.Tests/ReleaseTransitionTests.cs) · [HTTP 測試](tests/ReleaseFlow.Tests/ReleaseHttpTests.cs)
3. **觀察結果。** 業主於 `ec5c191` 對 `Rejected` 紀錄再次送審，收到 HTTP `409` 與 `invalid_state`。後續 GET 回傳原快照，保留原駁回原因。獨立審查另外指出 IR-03 的內部儲存庫呼叫邊界。 [展示情境](docs/zh-TW/demo/README.md#iv-scenario-02--駁回與終態保護) · [IR-03 處置](docs/ai/independent-review-report.md#findings)

## 精選工程證據

| 證據 | 觀察結果與適用範圍 |
| --- | --- |
| 規格追溯 | **14/14** 項核准準則對應具名檢查或驗證程序。規格基線為 `723287d`，連結指向發行版本 `a043256` 的矩陣。 [追溯矩陣](https://github.com/Junwu0615/AI-Driven-SDLC/blob/a0432560bb92846ccc6758dcde1a68c2639d51c3/docs/validation/traceability-matrix.md) |
| 自動化驗證 | main push CI 檢出 `v0.1.0` 原始碼目標 `a043256`，**81 項通過、0 失敗、0 跳過**。AC-14 全新檢出及 HTTP 冒煙測試的證據歸屬候選版本 `479c35b`。 [發行目標 CI](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47519152651/job/145671357428) · [AC-14 紀錄](https://github.com/Junwu0615/AI-Driven-SDLC/blob/7692cfb0446f375c61e4077bbaebfc5db58d309a/docs/validation/validation-report.md#session-004-published-candidate-and-delivery-gate) |
| 人工驗收 | 業主於 `ec5c191` 執行展示，**20/20** 項業務 HTTP 操作符合預期，並核准該版本的驗收。 [Session 006 驗收證據](https://github.com/Junwu0615/AI-Driven-SDLC/blob/a0432560bb92846ccc6758dcde1a68c2639d51c3/docs/ai/sessions/006-human-acceptance-and-demo-preparation.md#9-verification-and-evidence) |
| 故障注入偵測 | 在 `52298b0` 加上本機修正的驗證複製庫中，偵測到 **2 項**目標式注入故障。強化後的斷言捕捉到預設主機共用狀態（IR-04）與額外 OpenAPI 操作（IR-05）。修正納入 `1f1cc23`。 [故障注入紀錄](https://github.com/Junwu0615/AI-Driven-SDLC/blob/a0432560bb92846ccc6758dcde1a68c2639d51c3/docs/validation/validation-report.md#session-004-local-correction-verification) |

業主於 `58bb4c0` 審查先前的雙語文件。方法論與架構簡報屬後續的 `f060b59` 文件基線。執行結果與業主驗收仍歸屬上表各自的版本。 [證據登錄表](docs/zh-TW/ai/methodology.md#evidence-register) · [正式發布的 v0.1.0](https://github.com/Junwu0615/AI-Driven-SDLC/releases/tag/v0.1.0)

## ReleaseFlow 參考實作

單一 ASP.NET Core 主機提供五項操作：建立、查詢、送審、核准及駁回。API 負責 HTTP 請求與回應映射，Application 協調用例，Domain 透過不可變的 `Release` 聚合執行生命週期規則。程序內儲存庫使用一把鎖，對目前快照判定受支援的命令，並寫回成功的變更。 [核准設計](specs/001-release-approval/design.md)

本機執行請從[展示操作手冊](docs/zh-TW/demo/README.md#ii-環境準備)開始。手冊涵蓋 Windows 與 WSL 環境、固定為 `10.0.404` 的專案本機 SDK、建置及測試命令，以及三個可重演情境。

## 儲存庫結構

| 路徑 | 角色 |
| --- | --- |
| [`specs/`](specs/) | 核准的需求、設計及任務計畫 |
| [`docs/`](docs/) | 方法論、架構簡報、操作手冊及工程證據 |
| [`src/`](src/) | Domain、Application 及 API 專案，儲存庫轉接器位於 API 專案 |
| [`tests/`](tests/) | xUnit 領域、應用、儲存庫、HTTP 及 OpenAPI 檢查 |
| [`scripts/dotnet.sh`](scripts/dotnet.sh) · [`.github/workflows/ci.yml`](.github/workflows/ci.yml) | 專案本機 SDK wrapper 與託管 CI 工作流程 |

## 文件與證據導覽

- **深入工程模式。** [英文 Methodology](docs/ai/methodology.md) 為主檔，[繁中 Methodology](docs/zh-TW/ai/methodology.md) 維持語意等價。
- **查核交付證據。** 由[追溯矩陣](docs/validation/traceability-matrix.md)開始，再查看[驗證報告](docs/validation/validation-report.md)、[工作階段歸檔](docs/ai/sessions/README.md)與[工程回顧](docs/ai/retrospective-report.md)。
- **執行展示或查看發行。** [繁中操作手冊](docs/zh-TW/demo/README.md) · [英文操作手冊](docs/demo/README.md) · [正式發布的 v0.1.0](https://github.com/Junwu0615/AI-Driven-SDLC/releases/tag/v0.1.0) · [發布前歷史草案](docs/release-notes/v0.1.0.md)

## 限制與企業適用性

原型採用單程序內的揮發性儲存。IR-03 記錄一項已接受的限制：內部回呼若違反契約，可能寫回相同 ID 的較舊快照。專案證據涵蓋受測環境中受支援的命令路徑。Azure、MCP、持續交付（CD）、微服務及正式環境部署均超出本專案已驗證的範圍。

規格版控、與版本綁定的證據，以及明確記錄剩餘風險的決策，均可沿用至企業開發。持久性儲存、跨執行個體一致性、身分驗證、授權、可歸責的稽核及正式營運都需要另行實作與驗證。專案紀錄未提供生產力或成本的量測基準。 [限制與企業適用性](docs/zh-TW/ai/methodology.md#sec-10)
