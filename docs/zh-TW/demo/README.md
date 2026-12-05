# ReleaseFlow 展示操作手冊

[EN README](../../demo/README.md) · [ZH README](../../../README.zh-TW.md)

**目錄**

- [I. 概覽](#i-概覽)
- [II. 環境準備](#ii-環境準備)
- [III. Scenario 01 — 發行核准](#iii-scenario-01--發行核准)
- [IV. Scenario 02 — 駁回與終態保護](#iv-scenario-02--駁回與終態保護)
- [V. Scenario 03 — 競爭決策](#v-scenario-03--競爭決策)
- [VI. OpenAPI 契約驗證](#vi-openapi-契約驗證)
- [VII. 停止 API 與清理](#vii-停止-api-與清理)
- [VIII. 人工驗收摘要](#viii-人工驗收摘要)
- [IX. 工程導讀](#ix-工程導讀)

## I. 概覽

本手冊在本機展示 ReleaseFlow 審核生命週期。業主於 `2026-12-05` 以 `PC` 操作，基準為 `ec5c191`，SDK 為 `10.0.404`。文件可在後續文件提交中審查，執行基準仍為 `ec5c191`。證據範圍及核准狀態見第 VIII 節。

## II. 環境準備

### A. 準備終端機 A

**圖 01. 環境準備流程**

```mermaid
flowchart LR
    A["WSL checkout and SDK"] --> B["Restore packages"]
    B --> C["Build Release"]
    C --> D["Run full xUnit suite"]
    D --> E["Start Development API"]
    E --> F["Initialize helpers in terminal B"]
```

Step 01。從 Windows PowerShell 開啟 Ubuntu 24.04 WSL 並進入專案根目錄。業主配置的 Linux SDK 位於 `.dotnet/`；還原需能存取 NuGet.org。開始前保留工作樹並確認預定基準。

```powershell
wsl -d Ubuntu-24.04 --cd /home/pc/github_backup/AI-Driven-SDLC
```

Step 02。在 Bash 中依序逐行執行。若目前檢出版本與基準不同，請以另行檢出的 `ec5c191` 及固定 SDK 精確重演。命令失敗時停止並保留輸出。這些命令確認 HEAD 與 SDK、還原套件、建置 Release 並測試產物。

```bash
git status --short --branch
git rev-parse --short HEAD
bash scripts/dotnet.sh --version
bash scripts/dotnet.sh restore ReleaseFlow.slnx --source https://api.nuget.org/v3/index.json
bash scripts/dotnet.sh build ReleaseFlow.slnx --configuration Release --no-restore
bash scripts/dotnet.sh test ReleaseFlow.slnx --configuration Release --no-build --no-restore
```

Step 03。啟動 Development API 並保留終端機 A，預期監聽 `http://127.0.0.1:5050`。

```bash
bash scripts/dotnet.sh run --project src/ReleaseFlow.Api --configuration Release --no-build --no-launch-profile -- --urls http://127.0.0.1:5050 --environment Development
```

### B. 初始化終端機 B

Step 04。在同一 WSL 發行版開啟第二個 Bash 終端機，貼上輔助函式一次。`[READY]` 只確認函式已定義。建立函式檢查 `201`，並從 `Location` 擷取含 UUID 的路徑。curl 保留 `400`、`409` 回應並加上換行。curl 結束碼非零表示 curl 執行失敗，例如逾時或連線失敗。

```bash
base=http://127.0.0.1:5050

request() {
  curl --silent --show-error --include --max-time 10 \
    --write-out '\n' "$@"
}

create_release() {
  local response path
  response=$(request "$base/releases" \
    -H 'Content-Type: application/json' --data "$1") || return 1
  printf '%s\n' "$response" >&2
  path=$(printf '%s\n' "$response" |
    sed -nE 's/^[Ll][Oo][Cc][Aa][Tt][Ii][Oo][Nn]: *(\/releases\/[[:xdigit:]-]{36})\r?$/\1/p' |
    head -n 1)
  if [[ ! "$response" =~ ^HTTP/[^[:space:]]+[[:space:]]201[[:space:]] || -z "$path" ]]; then
    printf '[FAIL] Expected HTTP 201 and a release Location header.\n' >&2
    return 1
  fi
  printf '%s\n' "$path"
}
printf '[READY] ReleaseFlow demo helpers initialized.\n'
printf '[INFO] API endpoint: %s\n' "$base"
```

### C. 業主環境紀錄

**表 01. 環境與設定觀察**

| 項目 | 業主觀察 |
| --- | --- |
| 日期／操作者 | `2026-12-05` / `PC` |
| HEAD / SDK | `ec5c191` / `10.0.404` |
| 還原 | 已完成（O） |
| Release 建置 | 已完成（O）。未提供確切警告與錯誤數。 |
| xUnit 通過／失敗／略過 | 業主標記 O／X／X。未提供確切測試數。 |

## III. Scenario 01 — 發行核准

### A. 業務情境

結帳服務團隊已完成檢查，替 `1.0` 版提出發行審核。

透過建立、送審與核准驗證 BR-01 及 BR-02。

### B. 執行流程

保持終端機 A 執行並在終端機 B 載入輔助函式。每次操作都會建立新的發行 ID。

**圖 02. 正常核准時序**

```mermaid
sequenceDiagram
    participant C as Client
    participant A as ReleaseFlow API
    C->>A: POST /releases
    A-->>C: 201 Draft and Location
    C->>A: GET release
    A-->>C: 200 Draft
    C->>A: POST submit
    A-->>C: 200 PendingApproval
    C->>A: POST approve
    A-->>C: 200 Approved
    C->>A: GET release
    A-->>C: 200 Approved
```

### C. 執行命令

```bash
(
  set -e

  printf '\n===== Step 01: Create Release =====\n'
  printf '[EXPECTED] HTTP 201 - Draft\n'
  release_path=$(create_release '{"applicationName":"checkout","version":"1.0"}')

  printf '\n===== Step 02: Verify Draft =====\n'
  printf '[EXPECTED] HTTP 200 - Draft\n'
  request "$base$release_path"

  printf '\n===== Step 03: Submit Release =====\n'
  printf '[EXPECTED] HTTP 200 - PendingApproval\n'
  request -X POST "$base$release_path/submit"

  printf '\n===== Step 04: Approve Release =====\n'
  printf '[EXPECTED] HTTP 200 - Approved\n'
  request -X POST "$base$release_path/approve"

  printf '\n===== Step 05: Verify Final State =====\n'
  printf '[EXPECTED] HTTP 200 - Approved\n'
  request "$base$release_path"
  printf '\n===== Scenario 01 Completed =====\n'
  printf '[INFO] Review actual responses against expected results.\n'
)
```

### D. 預期與實測結果

建立回傳 `201`、`Location` 與 `Draft`。第一次 GET 回傳 `200` 與同一快照。送審回傳 `200` 與 `PendingApproval`。核准及最後的 GET 都回傳 `200` 與 `Approved`。`id`、`applicationName`（`checkout`）與 `version`（`1.0`）維持一致，最後的 `rejectionReason` 為 `null`。

**表 02. 業主實測 HTTP 操作**

| Step | 操作 | 預期 HTTP | 實際 HTTP | 實際狀態／結果 | 判定 |
| --- | --- | --- | --- | --- | --- |
| 01 | Create | 201 | 201 | `Draft` | PASS |
| 02 | GET Draft | 200 | 200 | `Draft` | PASS |
| 03 | Submit | 200 | 200 | `PendingApproval` | PASS |
| 04 | Approve | 200 | 200 | `Approved` | PASS |
| 05 | Final GET | 200 | 200 | `Approved` | PASS |

業主實測發行 ID `86d40e76-84f9-4a7f-9973-cc9bcacaa00f`. 最終狀態為 `Approved`。五項操作符合預期，功能偏差為零。

### E. 工程說明

BR-01 為聚合建立新識別碼，初始狀態為 `Draft`。BR-02 允許此處的兩次轉移。規則由 `Release.Create`、`Submit` 與 `Approve` 執行。AC-01、AC-03、AC-04、AC-05 對應 `CreateDuplicateVersionReturnsDistinctDraftIds`、`GetReturnsSnapshotWithoutMutation`、`SubmitDraftThenGetReturnsPendingApproval` 與 `ApprovePendingThenGetReturnsApproved`。

[需求規格](../../../specs/001-release-approval/requirements.md#business-rules) · [Release.cs](../../../src/ReleaseFlow.Domain/Release.cs) · [ReleaseHttpTests.cs](../../../tests/ReleaseFlow.Tests/ReleaseHttpTests.cs) [追溯矩陣](../../../docs/validation/traceability-matrix.md) · [驗證報告](../../../docs/validation/validation-report.md)

### F. 限制與清理

重跑命令會建立新 ID。API 沒有 DELETE 操作。停止主機可清除該程序中的記憶體資料。`Completed` 表示命令流程走完，實際回應請對照表 02。

## IV. Scenario 02 — 駁回與終態保護

### A. 業務情境

審核者在 `1.1` 版送審前嘗試核准。送審後，審核者發現驗收檢查尚未完成並記錄駁回理由。

確認非法請求保留既有快照，包括終態決策後的駁回理由。

### B. 執行流程

保持終端機 A 執行並在終端機 B 載入輔助函式。每次操作都會建立新的發行 ID。

**圖 03. 非法轉移與駁回（節錄請求）**

```mermaid
sequenceDiagram
    participant C as Client
    participant A as ReleaseFlow API
    C->>A: Approve Draft
    A-->>C: 409 invalid_state
    C->>A: Submit Draft
    A-->>C: 200 PendingApproval
    C->>A: Reject with blank reason
    A-->>C: 400 validation_error
    C->>A: Reject with valid reason
    A-->>C: 200 Rejected with reason
    C->>A: Resubmit Rejected
    A-->>C: 409 invalid_state
    C->>A: GET release
    A-->>C: 200 Rejected with original reason
```

### C. 執行命令

```bash
(
  set -e

  printf '\n===== Step 01: Create Release =====\n'
  printf '[EXPECTED] HTTP 201 - Draft\n'
  release_path=$(create_release '{"applicationName":"checkout","version":"1.1"}')

  printf '\n===== Step 02: Attempt Invalid Approval =====\n'
  printf '[EXPECTED] HTTP 409 - invalid_state\n'
  request -X POST "$base$release_path/approve"

  printf '\n===== Step 03: Verify Draft Unchanged =====\n'
  printf '[EXPECTED] HTTP 200 - Draft\n'
  request "$base$release_path"

  printf '\n===== Step 04: Submit Release =====\n'
  printf '[EXPECTED] HTTP 200 - PendingApproval\n'
  request -X POST "$base$release_path/submit"

  printf '\n===== Step 05: Reject with Blank Reason =====\n'
  printf '[EXPECTED] HTTP 400 - validation_error\n'
  request "$base$release_path/reject" \
    -H 'Content-Type: application/json' \
    --data '{"reason":"   "}'

  printf '\n===== Step 06: Verify Pending State Unchanged =====\n'
  printf '[EXPECTED] HTTP 200 - PendingApproval\n'
  request "$base$release_path"

  printf '\n===== Step 07: Reject with Valid Reason =====\n'
  printf '[EXPECTED] HTTP 200 - Rejected\n'
  request "$base$release_path/reject" \
    -H 'Content-Type: application/json' \
    --data '{"reason":"Acceptance checks incomplete"}'

  printf '\n===== Step 08: Verify Rejection =====\n'
  printf '[EXPECTED] HTTP 200 - Rejected\n'
  request "$base$release_path"

  printf '\n===== Step 09: Attempt Invalid Resubmission =====\n'
  printf '[EXPECTED] HTTP 409 - invalid_state\n'
  request -X POST "$base$release_path/submit"

  printf '\n===== Step 10: Verify Terminal State =====\n'
  printf '[EXPECTED] HTTP 200 - Rejected\n'
  request "$base$release_path"

  printf '\n===== Scenario 02 Completed =====\n'
  printf '[INFO] Review actual responses against expected results.\n'
)
```

### D. 預期與實測結果

建立回傳 `201` 與 `Draft`。直接核准草稿回傳 `409`，`code` 為 `invalid_state`，GET 回傳 `200` 與 `Draft`。送審回傳 `200` 與 `PendingApproval`。空白理由回傳 `400`，`code` 為 `validation_error`，`errors` 包含 `reason`。GET 仍回傳 `200` 與 `PendingApproval`。有效駁回及下一次 GET 回傳 `200`、`Rejected`，`rejectionReason` 為 `Acceptance checks incomplete`。再次送審回傳 `409`，`code` 為 `invalid_state`。最後的 GET 回傳 `200`，駁回快照與理由相同。

**表 03. 業主實測 HTTP 操作**

| Step | 操作 | 預期 HTTP | 實際 HTTP | 實際狀態／結果 | 判定 |
| --- | --- | --- | --- | --- | --- |
| 01 | Create | 201 | 201 | `Draft` | PASS |
| 02 | Approve Draft | 409 | 409 | `invalid_state` | PASS |
| 03 | GET | 200 | 200 | `Draft` | PASS |
| 04 | Submit | 200 | 200 | `PendingApproval` | PASS |
| 05 | Reject with blank reason | 400 | 400 | `validation_error` | PASS |
| 06 | GET | 200 | 200 | `PendingApproval` | PASS |
| 07 | Reject with valid reason | 200 | 200 | `Rejected` | PASS |
| 08 | GET | 200 | 200 | `Rejected` | PASS |
| 09 | Resubmit | 409 | 409 | `invalid_state` | PASS |
| 10 | Final GET | 200 | 200 | `Rejected` | PASS |

業主實測發行 ID `295d1c47-4b83-48f0-9eac-decd62c0dcf6`. 最終狀態為 `Rejected`。嘗試再次送審後駁回理由仍是 `Acceptance checks incomplete`。十項操作符合預期，功能偏差為零。

### E. 工程說明

BR-02 保護兩種終態。BR-03 要求駁回理由含非空白文字，且操作失敗時保留原快照。`Release.Reject` 驗證理由，`Release.Transition` 檢查目前狀態，`ReleaseEndpoints` 將結果轉為 HTTP 回應。AC-06 至 AC-08 對應 `RejectPendingThenGetReturnsReason`、`RejectInvalidReasonKeepsPendingSnapshot` 與 `InvalidTransitionsReturnConflictAndPreserveSnapshot`。

[需求規格](../../../specs/001-release-approval/requirements.md#business-rules) · [Release.cs](../../../src/ReleaseFlow.Domain/Release.cs) · [ReleaseHttpTests.cs](../../../tests/ReleaseFlow.Tests/ReleaseHttpTests.cs) · [ReleaseEndpoints.cs](../../../src/ReleaseFlow.Api/ReleaseEndpoints.cs) [追溯矩陣](../../../docs/validation/traceability-matrix.md) · [驗證報告](../../../docs/validation/validation-report.md)

### F. 限制與清理

重跑命令會建立新 ID。API 沒有 DELETE 操作。停止主機可清除該程序中的記憶體資料。`Completed` 表示命令流程走完，實際回應請對照表 03。

## V. Scenario 03 — 競爭決策

### A. 業務情境

兩位審核者對已送審的 `1.2` 版有不同結論，對同一個 ID 分別送出核准與駁回。

確認恰好提交一個決策，且最後讀回的快照與該決策一致。

### B. 執行流程

保持終端機 A 執行並在終端機 B 載入輔助函式。每次操作都會建立新的發行 ID。

**圖 04. 競爭決策（依鎖內邏輯順序）**

```mermaid
sequenceDiagram
    participant C as Bash curl jobs
    participant A as API
    participant S as Application Service
    participant R as Repository
    participant D as Release aggregate
    par Background approve
        C->>A: POST approve for pending ID
    and Background reject
        C->>A: POST reject for same ID
    end
    Note over A,R: Either decision may acquire the lock first
    A->>S: Pass decision that will acquire lock first
    S->>R: ApplyTransition with domain callback
    Note over R,D: Lock held from lookup through successful write
    R->>R: Read PendingApproval snapshot
    R->>D: Invoke callback on current snapshot
    D-->>R: Successful terminal snapshot
    R->>R: Publish snapshot and release lock
    R-->>S: Successful snapshot
    S-->>A: Success
    A-->>C: 200 with winning snapshot
    A->>S: Process competing decision
    S->>R: ApplyTransition with domain callback
    Note over R,D: Lock held during lookup and evaluation
    R->>R: Read winning terminal snapshot
    R->>D: Invoke callback on current snapshot
    D-->>R: InvalidState
    R-->>S: Release lock without write
    S-->>A: InvalidState
    A-->>C: 409 invalid_state
    C->>A: GET same ID after both requests finish
    A-->>C: 200 with winning snapshot
```

### C. 執行命令

```bash
(
  set -e

  printf '\n===== Step 01: Create Release =====\n'
  printf '[EXPECTED] HTTP 201 - Draft\n'
  release_path=$(create_release '{"applicationName":"checkout","version":"1.2"}')

  printf '\n===== Step 02: Submit Release =====\n'
  printf '[EXPECTED] HTTP 200 - PendingApproval\n'
  request -X POST "$base$release_path/submit"

  printf '\n[INFO] Preparing temporary response files.\n'
  response_dir=$(mktemp -d)

  trap 'rm -f -- "$response_dir/approve" "$response_dir/reject"; rmdir -- "$response_dir"' EXIT

  printf '[INFO] Temporary directory: %s\n' "$response_dir"

  printf '\n===== Step 03: Start Approval Request =====\n'
  printf '[INFO] Sending Approve and Reject requests in background.\n'
  printf '[EXPECTED] Exactly one HTTP 200 and one HTTP 409.\n'

  request -X POST "$base$release_path/approve" \
    >"$response_dir/approve" &
  approve_pid=$!

  printf '\n===== Step 04: Start Rejection Request =====\n'
  request "$base$release_path/reject" \
    -H 'Content-Type: application/json' \
    --data '{"reason":"Missing sign-off"}' \
    >"$response_dir/reject" &
  reject_pid=$!

  printf '\n[INFO] Waiting for both requests.\n'

  approve_exit=0
  reject_exit=0

  wait "$approve_pid" || approve_exit=$?
  wait "$reject_pid" || reject_exit=$?

  printf '\n[INFO] Step 03 approval result\n'
  printf '[INFO] curl exit code: %s\n' "$approve_exit"
  cat "$response_dir/approve"

  printf '\n[INFO] Step 04 rejection result\n'
  printf '[INFO] curl exit code: %s\n' "$reject_exit"
  cat "$response_dir/reject"

  printf '\n===== Step 05: Verify Final State =====\n'
  printf '[EXPECTED] Final state must match the successful decision.\n'
  request "$base$release_path"

  if (( approve_exit != 0 || reject_exit != 0 )); then
    printf '[FAIL] At least one decision request had a curl transport error.\n' >&2
    exit 1
  fi

  printf '\n===== Scenario 03 Completed =====\n'
  printf '[INFO] Review HTTP status codes and final state.\n'
  printf '[INFO] The EXIT trap attempts to remove temporary response files.\n'
)
```

### D. 預期與實測結果

建立回傳 `201` 與 `Draft`。送審回傳 `200` 與 `PendingApproval`。兩個決策恰好一個回傳 `200`，另一個回傳 `409`，`code` 為 `invalid_state`。兩個 curl 結束碼應都是 `0`，因為 curl 會照常顯示 HTTP 錯誤回應。最後的 GET 回傳 `200` 且內容與勝方一致，包括相同的 `id`，以及 `Approved` 搭配 `rejectionReason: null`，或 `Rejected` 搭配 `rejectionReason: Missing sign-off`。任一方都可能先成功。

**表 04. 業主實測 HTTP 操作**

| Step | 操作 | 預期 HTTP | 實際 HTTP | 實際狀態／結果 | 判定 |
| --- | --- | --- | --- | --- | --- |
| 01 | Create | 201 | 201 | `Draft` | PASS |
| 02 | Submit | 200 | 200 | `PendingApproval` | PASS |
| 03 | Concurrent Approve | 200 / 409 | 200 | `Approved` | PASS |
| 04 | Concurrent Reject | 200 / 409 | 409 | `invalid_state` | PASS |
| 05 | Final GET | 200 | 200 | `Approved` | PASS |

業主實測發行 ID `13cfd3e7-b1d5-4850-9f3d-07059e38a997`. Approve 獲勝，狀態為 `Approved`，`rejectionReason` 為 `null`。最後 GET 與勝方一致，兩個 curl 程序皆回傳 `0`。五項操作符合預期，功能偏差為零。這些列對應歷史輸出的步驟 01、02、06、07、08。

### E. 工程說明

BR-04 與 AC-10 要求兩個有效決策競爭時只有一方成功。`InMemoryReleaseRepository.ApplyTransition` 在同一把鎖下讀取目前快照、執行領域命令並寫入成功的結果。背景 curl 無法保證兩個請求同時抵達臨界區入口，鎖也只允許一個作業進入。主要並行驗證證據是 `ConcurrentDecisionRequestsReturnOneConflict`。它用共同的起始訊號放行兩個 HTTP 工作，斷言一成功、一衝突，並比較最後的 GET 與勝方。`CompetingDecisionsPublishOneCompleteSnapshot` 提供儲存庫層級的補充證據。實際紀錄見需求追溯矩陣與驗證報告。

[需求規格](../../../specs/001-release-approval/requirements.md#business-rules) · [Release.cs](../../../src/ReleaseFlow.Domain/Release.cs) · [ReleaseConcurrencyHttpTests.cs](../../../tests/ReleaseFlow.Tests/ReleaseConcurrencyHttpTests.cs) · [InMemoryReleaseRepository.cs](../../../src/ReleaseFlow.Api/Infrastructure/InMemoryReleaseRepository.cs) · [InMemoryReleaseRepositoryTests.cs](../../../tests/ReleaseFlow.Tests/InMemoryReleaseRepositoryTests.cs) · [追溯矩陣](../../../docs/validation/traceability-matrix.md) · [驗證報告](../../../docs/validation/validation-report.md) [追溯矩陣](../../../docs/validation/traceability-matrix.md) · [驗證報告](../../../docs/validation/validation-report.md)

### F. 限制與清理

重跑命令會建立新 ID。API 沒有 DELETE 操作。停止主機可清除該程序中的記憶體資料。`Completed` 表示命令流程走完，實際回應請對照表 04。

命令明確擷取兩個 `wait` 的結束碼，讓 `set -e` 不會在第一個背景工作失敗時提前中止。`EXIT` trap 嘗試移除兩個回應檔與本輪 `mktemp` 建立的目錄。業主原始紀錄的 `/tmp/tmp.ERDVpo1Swb` 是該次執行的路徑。暫存檔清理及伺服器端請求重疊均未經獨立驗證。

## VI. OpenAPI 契約驗證

### A. 讀取文件

在終端機 B 讀取 Development 主機的 OpenAPI JSON。業主觀察到 OpenAPI `3.1.1`。表 05–07 記錄契約檢視，包括文件列出的 `404` 和 `415` 回應；本次人工驗收未實際送出這兩種錯誤請求。

```bash
request "$base/openapi/v1.json"
```

### B. 業主契約核對

**表 05. 契約核對清單**

| Step | 項目 | 預期結果 | 觀察結果 | 判定 |
| --- | --- | --- | --- | --- |
| 01 | OpenAPI Endpoint | HTTP 200 | HTTP 200 | PASS |
| 02 | API Operations | 5 | 5 | PASS |
| 03 | Create Request | `applicationName`、`version` 必填 | 符合 | PASS |
| 04 | Reject Request | `reason` 必填 | 符合 | PASS |
| 05 | Path Parameter | UUID | 符合 | PASS |
| 06 | Success Responses | 200, 201 | 符合 | PASS |
| 07 | Error Responses | 400, 404, 409, 415 | 符合 | PASS |
| 08 | Location Header | 建立時回傳資源路徑 | 已定義 | PASS |
| 09 | ReleaseResponse Schema | 完整欄位與狀態列舉 | 符合 | PASS |
| 10 | ProblemDetails Schema | 標準錯誤結構與 `code` | 符合 | PASS |

**表 06. 文件中的操作與回應**

| Method | Endpoint | Success | Error | 判定 |
| --- | --- | --- | --- | --- |
| POST | `/releases` | 201 | 400, 415 | PASS |
| GET | `/releases/{id}` | 200 | 400, 404 | PASS |
| POST | `/releases/{id}/submit` | 200 | 400, 404, 409 | PASS |
| POST | `/releases/{id}/approve` | 200 | 400, 404, 409 | PASS |
| POST | `/releases/{id}/reject` | 200 | 400, 404, 409, 415 | PASS |

**表 07. Schema 核對**

| Schema | 項目 | 判定 |
| --- | --- | --- |
| ReleaseResponse | `id`, `applicationName`, `version`, `status`, `rejectionReason` | PASS |
| Status Enum | `Draft`, `PendingApproval`, `Approved`, `Rejected` | PASS |
| Rejection Reason | `string` / `null` | PASS |
| ProblemDetails | `type`, `title`, `status`, `code` | PASS |
| Validation Errors | 每個欄位對應錯誤訊息陣列 | PASS |

AC-11 可將契約列出的操作與 `OpenApiDescribesReleaseOperations` 對照。與 CI 及追溯的關係見第 IX 節。

[ReleaseOpenApiTests.cs](../../../tests/ReleaseFlow.Tests/ReleaseOpenApiTests.cs)

## VII. 停止 API 與清理

### A. 停止主機

Step 01。在終端機 A 按 Ctrl+C 並等候 Bash 提示符。Step 02。在終端機 B 執行下方命令，預期無法連線至 loopback 端點。

```bash
curl --silent --show-error --max-time 3 "$base/openapi/v1.json"
```

### B. 業主停止後觀察

> curl: (7) Failed to connect to 127.0.0.1 port 5050 after 0 ms: Couldn't connect to server

**表 08. 停止與連線結果**

| Step | 項目 | 預期結果 | 觀察結果 | 判定 |
| --- | --- | --- | --- | --- |
| 01 | API 啟動期間 | 可正常連線 | HTTP 200 | PASS |
| 02 | 停止後重新請求 | 無法連線 | Connection failed | PASS |
| 03 | curl Exit Code | 7 | 7 | PASS |
| 04 | API Endpoint Availability | Unavailable | Unavailable | PASS |

此證據涵蓋端點可達性。殘留程序與暫存檔清理均未經獨立驗證。

## VIII. 人工驗收摘要

### A. 業主執行證據

**表 09. 2026-12-05 業主觀察**

| 項目 | 觀察結果 |
| --- | --- |
| Scenario 01 | 5/5 |
| Scenario 02 | 10/10 |
| Scenario 03 | 5/5 |
| 業務 HTTP 操作符合預期總數 | 20/20 |
| 觀察到的功能偏差 | 0 |
| OpenAPI Endpoint | HTTP 200 |
| OpenAPI Version | 3.1.1 |
| OpenAPI Operations | 5/5 |
| 停止後的 API 連線 | curl error 7 — connection failed |
| Human Acceptance | 業主已正式核准 `ec5c191` |

發行交付仍待業主授權。見 [Session 006 歸檔](../../ai/sessions/006-human-acceptance-and-demo-preparation.md)。

### B. 證據涵蓋範圍

**表 10. 證據來源與限制**

| 分類 | 範圍 |
| --- | --- |
| 業主執行證據 | 表 01–09 記錄業主在 `ec5c191` 的環境標記、HTTP 實測、OpenAPI 檢視及停止後連線結果。 |
| 歷史自動驗證證據 | `479c35b` 的乾淨檢出驗證及 `daea6d9` 的 main CI 各記錄 81 項測試通過。 |
| 本輪代理驗證 | 文件檢查涵蓋結構、Bash 片段、本機連結及 Git 範圍。執行期觀察歸屬業主。 |
| 預期結果 | 情境及契約預期值源自核准需求、設計及程式碼。 |
| 已知限制 | 適用單程序揮發性儲存與 IR-03。競爭決策任一方都可能勝出。 |
| NOT EVALUATED | 本輪缺少可獨立確認的業主建置與測試精確統計、實際 404／415 請求、伺服器端請求重疊、殘留程序及暫存清理證據。 |

[驗證報告](../../../docs/validation/validation-report.md#session-004-published-candidate-and-delivery-gate) · [main CI](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47309682442/job/144961528400)

## IX. 工程導讀

### A. 用途與專案邊界

ReleaseFlow 在單一限界上下文內記錄軟體發行的審核決策。申請人和審核者是業務角色。原型範圍排除前端、身分驗證、授權、職責分離、部署、持久化儲存、微服務與訊息代理。

**圖 05. 分層架構**

```mermaid
flowchart LR
    C["HTTP caller"] --> A["API project: endpoints and composition"]
    A --> S["Application project: use cases"]
    S --> P["Application contract: IReleaseRepository"]
    S --> D["Domain project: Release aggregate"]
    A --> I["Infrastructure in API project: in-memory store"]
    I -.->|implements| P
    I --> D
```

**表 11. 專案與實作職責**

| 元件 | 職責 |
| --- | --- |
| API | 端點將 HTTP 對應到應用用例。組合根註冊 OpenAPI 與儲存庫實作。 |
| Application | 協調用例並擁有 `IReleaseRepository`，對傳入的目前快照執行領域操作。 |
| Domain | 擁有不可變的 `Release` 聚合與生命週期規則。 |
| Infrastructure | 在 API 專案內實作程序內儲存。儲存庫依賴 Application 合約與 Domain 型別。 |

[核准需求](../../../specs/001-release-approval/requirements.md#scope-and-non-goals) · [核准設計](../../../specs/001-release-approval/design.md#1-architecture-overview) · [ReleaseApiHost.cs](../../../src/ReleaseFlow.Api/ReleaseApiHost.cs)

### B. 聚合與不可變快照

**圖 06. Release 生命週期**

```mermaid
stateDiagram-v2
    [*] --> Draft: Create
    Draft --> PendingApproval: Submit
    PendingApproval --> Approved: Approve
    PendingApproval --> Rejected: Reject with non-blank reason
```

建立時產生 UUID，應用名稱與版本都須包含非空白文字。版本是可重複的原樣文字。成功轉移產生同一識別碼、名稱與版本的新不可變快照。有效駁回保存原始理由，其餘狀態理由為 null。失敗操作保留原快照。

[Release.cs](../../../src/ReleaseFlow.Domain/Release.cs)

### C. 原子轉移與 IR-03

儲存庫的一把鎖涵蓋查找、領域回呼執行及成功快照的寫回。鎖在同一主機內序列化不同 ID 的轉移。已讀取的快照不可變，因此 JSON 序列化可以在解鎖後執行。圖 04 示範同一保證如何適用於競爭決策。

IR-03 適用於違反儲存庫合約的呼叫端。儲存庫檢查識別碼，但回呼若回傳同 ID 的舊快照，仍可使終態倒退。`CallbackContractViolationCanRepublishAnOlderSameIdSnapshot` 示範這項已接受的限制。受支援的 HTTP 路徑對目前快照執行同步、純領域操作。

[IReleaseRepository.cs](../../../src/ReleaseFlow.Application/IReleaseRepository.cs) · [InMemoryReleaseRepository.cs](../../../src/ReleaseFlow.Api/Infrastructure/InMemoryReleaseRepository.cs) · [InMemoryReleaseRepositoryTests.cs](../../../tests/ReleaseFlow.Tests/InMemoryReleaseRepositoryTests.cs) · [IR-03 處置](../../../docs/ai/independent-review-report.md#findings)

### D. HTTP 與 OpenAPI

**表 12. Problem Details 代碼**

| HTTP | code | 意義 |
| --- | --- | --- |
| 400 | `validation_error` | 請求驗證失敗，例如 ID 格式有誤或駁回理由空白。 |
| 404 | `release_not_found` | ID 格式有效，但查無紀錄。 |
| 409 | `invalid_state` | 目前狀態不允許該命令。 |
| 415 | `unsupported_media_type` | 請求本文使用不支援的媒體類型或編碼。 |

API 將失敗對應到 `application/problem+json`，提供穩定的 `code` 及適用的欄位級 `errors`。Development 與 Test 主機提供產生的 OpenAPI JSON。第 VI 節記錄業主契約檢視。

[ReleaseEndpoints.cs](../../../src/ReleaseFlow.Api/ReleaseEndpoints.cs) · [ReleaseOpenApi.cs](../../../src/ReleaseFlow.Api/ReleaseOpenApi.cs)

### E. 工程品質關卡

**圖 07. 工程品質關卡與證據**

```mermaid
flowchart LR
    R["Approved requirements and ACs"] --> D["Approved design and tasks"]
    D --> T["TDD and xUnit verification"]
    T --> C["GitHub Actions: restore, build, test"]
    R --> M["Traceability matrix"]
    T --> M
    C --> V["Validation report"]
    M --> V
    V --> H["Owner acceptance decision"]
    O["Owner-executed observations"] --> H
```

SDD 提供已核准的需求與驗收條件。DDD 將生命週期規則放入聚合。TDD 與 xUnit 檢驗領域規則、HTTP 行為與儲存庫邊界。GitHub Actions 對以 `main` 為目標的 PR 執行還原、建置及測試。`main` push 觸發條件會排除僅修改 `docs/**` 與 `README.md` 的情況。AC-12 涵蓋 CI，AC-13 將各條件連到證據，AC-14 涵蓋從檢出環境重現。

[核准任務計畫](../../../specs/001-release-approval/tasks.md) · [CI](../../../.github/workflows/ci.yml) · [PR #1](https://github.com/Junwu0615/AI-Driven-SDLC/pull/1) · [追溯矩陣](../../../docs/validation/traceability-matrix.md)

### F. 正式部署的證據缺口

現有證據涵蓋採揮發性儲存及程序內鎖的本機原型。若要宣稱可正式部署，仍需驗證資料持久性、跨執行個體一致性、決策的身分驗證與授權、可稽核性及營運就緒。

[工程回顧](../../../docs/ai/retrospective-report.md)
