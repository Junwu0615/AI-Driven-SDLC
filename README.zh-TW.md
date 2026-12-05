# AI-Driven-SDLC

[EN README](./README.md) · [ZH Demo Runbook](docs/zh-TW/demo/README.md)

本專案示範以 AI 驅動軟體工程，結合規格驅動開發、領域驅動設計、測試驅動開發與代理式程式開發，並以人工治理與自動化驗證為把關機制。

## ReleaseFlow 本機設定

ReleaseFlow 是 .NET 10 API，可建立、查詢、送審、核准及駁回發行紀錄。紀錄存在 API 程序的記憶體中，執行時無須外部服務。人工驗收基準為 `ec5c191`。

### 執行前條件

- Windows 環境使用 Ubuntu 24.04 WSL2，在 WSL 的專案根目錄執行後續 Bash 命令。
- 請業主事先在 `.dotnet/` 放置 Linux .NET SDK **10.0.404**。`global.json` 固定此版本，wrapper 使用專案本機的 SDK、CLI 主目錄及 NuGet 套件目錄。
- 套件還原需能存取 NuGet.org。HTTP 範例使用 curl。

從 Windows PowerShell 進入既有工作目錄。若工作目錄不同，請調整路徑。

```powershell
wsl -d Ubuntu-24.04 --cd /home/pc/github_backup/AI-Driven-SDLC
```

Codex 沙箱若拒絕 WSL 命令，依工程指引核准該次呼叫。 [AGENTS.md](AGENTS.md)

### 還原、建置與測試

```bash
bash scripts/dotnet.sh --version
bash scripts/dotnet.sh restore ReleaseFlow.slnx --source https://api.nuget.org/v3/index.json
bash scripts/dotnet.sh build ReleaseFlow.slnx --configuration Release --no-restore
bash scripts/dotnet.sh test ReleaseFlow.slnx --configuration Release --no-build --no-restore
```

### 啟動 API 並檢查

```bash
bash scripts/dotnet.sh run --project src/ReleaseFlow.Api --configuration Release --no-build --no-launch-profile -- --urls http://127.0.0.1:5050 --environment Development
```

在第二個 WSL 終端機建立發行紀錄。

```bash
curl --include --max-time 10 http://127.0.0.1:5050/releases \
  --header 'Content-Type: application/json' \
  --data '{"applicationName":"demo","version":"1.0"}'
```

預期收到 `201 Created`、含新紀錄路徑的 `Location` 標頭，以及狀態為 `Draft` 的 JSON。取出標頭路徑的 UUID，替換下方的 `<id>`。

```bash
curl --include --max-time 10 'http://127.0.0.1:5050/releases/<id>'
```

預期收到 `200 OK` 與相同的發行快照。Development 主機也會提供 OpenAPI 文件。按 Ctrl+C 停止 API。 [OpenAPI JSON](http://127.0.0.1:5050/openapi/v1.json)

## 展示與驗證證據

雙語手冊收錄三個可重演情境與業主於 `2026-12-05` 在 `ec5c191` 的觀察。20 項業務 HTTP 操作符合預期，業主已正式核准 `ec5c191` 的人工驗收。 [ZH Demo Runbook](docs/zh-TW/demo/README.md) · [追溯矩陣](docs/validation/traceability-matrix.md) · [驗證報告](docs/validation/validation-report.md) · [v0.1.0 發行說明草案](docs/release-notes/v0.1.0.md)

---

## Engineering Notes / 工程導讀

- **用途與範圍**：ReleaseFlow 在單一限界上下文中追蹤軟體版本的發行決策。申請人與審核者是業務角色，API 沒有身分驗證、授權或職責分離。核准規格也將前端、部署、持久化儲存、微服務、訊息代理與額外生命週期操作列為非目標。 [核准需求](specs/001-release-approval/requirements.md#scope-and-non-goals)
- **三個專案層級與 Infrastructure 實作**：Domain 的 `Release` 建立發行快照並執行規則。Application 的 `ReleaseApplicationService` 協調查找和寫入，將領域命令作用於儲存庫提供的目前快照。API 的 `ReleaseEndpoints` 處理 HTTP 請求與結果映射，`ReleaseApiHost` 註冊實際儲存庫及 OpenAPI。Infrastructure 的記憶體儲存庫實作位於 API 專案內。 [Domain](src/ReleaseFlow.Domain/Release.cs) · [Application](src/ReleaseFlow.Application/ReleaseApplicationService.cs) · [API](src/ReleaseFlow.Api/ReleaseEndpoints.cs) · [主機設定](src/ReleaseFlow.Api/ReleaseApiHost.cs)
- **Release 聚合**：建立時產生 UUID，版本是文字，名稱與版本都需有非空白字元。提交將 `Draft` 轉為 `PendingApproval`。核准和駁回分別產生 `Approved` 與 `Rejected` 終態。駁回需要理由，成功時保留原始理由。成功轉移產生同一 ID 的新不可變快照，失敗時保留舊快照。 [領域規則](specs/001-release-approval/requirements.md#business-rules) · [Release 聚合](src/ReleaseFlow.Domain/Release.cs)
- **原子性與 IR-03**：記憶體儲存庫以一把鎖涵蓋查找、執行命令與寫回，也會檢查寫回快照的 ID。合約要求內部回呼是同步純領域操作，並且使用傳入的目前快照。IR-03 的特徵測試證明違反合約的內部回呼可回傳同 ID 的舊快照，將已核准狀態倒退。現有 HTTP 命令透過服務對目前快照執行操作，IR-03 是業主對原型範圍明確接受的內部呼叫限制。 [儲存庫](src/ReleaseFlow.Api/Infrastructure/InMemoryReleaseRepository.cs) · [回呼合約](src/ReleaseFlow.Application/IReleaseRepository.cs) · [審查處置](docs/ai/independent-review-report.md#findings) · [特徵測試](tests/ReleaseFlow.Tests/InMemoryReleaseRepositoryTests.cs)
- **HTTP 結果**：`400 validation_error` 表示請求驗證失敗，例如 UUID 格式或駁回理由無效。`404 release_not_found` 表示 UUID 格式有效，但沒有該發行紀錄。`409 invalid_state` 表示發行存在，但目前狀態不允許命令。用回應的 `code` 辨識原因，再以 GET 檢查狀態。 [HTTP 映射](src/ReleaseFlow.Api/ReleaseEndpoints.cs) · [HTTP 測試](tests/ReleaseFlow.Tests/ReleaseHttpTests.cs)
- **契約與驗證**：OpenAPI 列出五個操作、輸入與回應。xUnit 驗證領域規則、HTTP 契約及併發。GitHub Actions 在對 `main` 的 PR 執行還原、Release 建置與測試，`main` push 則排除純 `docs/**` 與 `README.md` 變更。追溯矩陣把 AC-01 至 AC-14 對應到具名測試或程序，驗證報告記錄實際結果及所用版本。 [OpenAPI 測試](tests/ReleaseFlow.Tests/ReleaseOpenApiTests.cs) · [CI 設定](.github/workflows/ci.yml) · [追溯矩陣](docs/validation/traceability-matrix.md) · [驗證報告](docs/validation/validation-report.md)
- **正式企業環境的證據缺口**：目前資料隨程序結束而消失，鎖的協調範圍限於單一程序。正式部署所需的資料持久性、多執行個體一致性、身分與授權、稽核能力及營運驗證皆未建立或驗證。現有證據涵蓋核准的單程序原型範圍。 [核准設計](specs/001-release-approval/design.md) · [回顧報告](docs/ai/retrospective-report.md)
