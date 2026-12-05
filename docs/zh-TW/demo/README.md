# ReleaseFlow 展示操作手冊

[EN README](../../demo/README.md) · [ZH README](../../../README.zh-TW.md)

人工驗收基準為 `ec5c191`。請在本手冊或另存的副本填寫實際觀察。以下 HTTP 狀態碼、回應值及測試數量皆為執行前的預期結果。

## 準備工作目錄並啟動 API

從 Windows PowerShell 開啟終端機 A，進入 WSL 中的專案根目錄。使用既有的專案本機 Linux SDK。套件還原需能存取 NuGet.org。

```powershell
wsl -d Ubuntu-24.04 --cd /home/pc/github_backup/AI-Driven-SDLC
```

依序逐行執行。任一步驟失敗或工作目錄與基準不符時，先停止並保留輸出。

```bash
git status --short --branch
git rev-parse --short HEAD
bash scripts/dotnet.sh --version
bash scripts/dotnet.sh restore ReleaseFlow.slnx --source https://api.nuget.org/v3/index.json
bash scripts/dotnet.sh build ReleaseFlow.slnx --configuration Release --no-restore
bash scripts/dotnet.sh test ReleaseFlow.slnx --configuration Release --no-build --no-restore
```

預期 HEAD 為 `ec5c191`、SDK 為 `10.0.404`。工作樹可能列出這批文件異動。繼續前請確認原始碼、測試、CI 與建置設定無異動。Restore 還原方案套件，build 產出 Release 二進位檔，test 使用該產物執行完整套件。預期還原成功、建置零警告與零錯誤、81 項測試通過且零失敗、零略過。

以 Development 模式啟動既有的 Release 建置。在看到監聽 `http://127.0.0.1:5050` 後，保持終端機 A 執行。

```bash
bash scripts/dotnet.sh run --project src/ReleaseFlow.Api --configuration Release --no-build --no-launch-profile -- --urls http://127.0.0.1:5050 --environment Development
```

在同一個 Ubuntu WSL 發行版開啟終端機 B，使用 Bash。執行情境前貼上下方輔助命令一次。這些命令使用 curl 與 Ubuntu 標準工具。輔助函式顯示建立回應的標頭與 JSON，再從 `Location` 擷取含 UUID 的相對路徑。HTTP 錯誤回應會保留供人工核對。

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
    printf 'Expected HTTP 201 and a release Location header.\n' >&2
    return 1
  fi
  printf '%s\n' "$path"
}
printf '[READY] ReleaseFlow demo helpers initialized.\n'
printf '[INFO] API endpoint: %s\n' "$base"
```

日期／操作者／HEAD／SDK：2026-12-05／PC／ec5c191／10.0.404

還原／建置／通過／失敗／略過：O／O／O／X／X

## Scenario 01 · 核准發行

### 業務情境

結帳服務團隊已完成檢查，替 `1.0` 版提出發行審核。

### 執行前條件

保持終端機 A 的 API 執行中，並在終端機 B 載入輔助命令。此情境會建立自己的發行紀錄。

### 命令

```bash
(
  set -e

  printf '\n===== Step 1: Create Release =====\n'
  release_path=$(create_release '{"applicationName":"checkout","version":"1.0"}')

  printf '\n===== Step 2: Verify Draft =====\n'
  request "$base$release_path"

  printf '\n===== Step 3: Submit Release =====\n'
  request -X POST "$base$release_path/submit"

  printf '\n===== Step 4: Approve Release =====\n'
  request -X POST "$base$release_path/approve"

  printf '\n===== Step 5: Verify Final State =====\n'
  request "$base$release_path"
)
```

### 預期結果

建立回傳 `201`、`Location` 與 `Draft`。第一次 GET 回傳 `200` 與同一快照。送審回傳 `200` 與 `PendingApproval`。核准及最後的 GET 都回傳 `200` 與 `Approved`。`id`、`applicationName`（`checkout`）與 `version`（`1.0`）維持一致，最後的 `rejectionReason` 為 `null`。

### 實際驗證

```
建立／第一次 GET／送審／核准／最後 GET：
201／200／200／200／200

發行 ID／最終狀態：
86d40e76-84f9-4a7f-9973-cc9bcacaa00f／Approved

判定與差異：
PASS — All observed HTTP responses and domain states
matched the expected results. No functional deviations.
```

### 工程說明

BR-01 為聚合建立新識別碼，初始狀態為 `Draft`。BR-02 允許此處的兩次轉移。規則由 `Release.Create`、`Submit` 與 `Approve` 執行。AC-01、AC-03、AC-04、AC-05 對應 `CreateDuplicateVersionReturnsDistinctDraftIds`、`GetReturnsSnapshotWithoutMutation`、`SubmitDraftThenGetReturnsPendingApproval` 與 `ApprovePendingThenGetReturnsApproved`。 

[需求規格](../../../specs/001-release-approval/requirements.md#business-rules) · [Release.cs](../../../src/ReleaseFlow.Domain/Release.cs) · [ReleaseHttpTests.cs](../../../tests/ReleaseFlow.Tests/ReleaseHttpTests.cs)

### 重演與清理

重跑命令區塊會建立新的 ID。API 沒有 DELETE 操作。停止展示主機會清除該程序中的全部發行紀錄。

## Scenario 02 · 駁回發行並保護終態

### 業務情境

審核者在 `1.1` 版送審前嘗試核准。送審後，審核者發現驗收檢查尚未完成並記錄駁回理由。

### 執行前條件

保持終端機 A 的 API 執行中，並在終端機 B 載入輔助命令。此情境會建立自己的發行紀錄。

### 命令

```bash
(
  set -e

  printf '\n===== Step 01: Create Release =====\n'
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

### 預期結果
建立回傳 `201` 與 `Draft`。直接核准草稿回傳 `409`，`code` 為 `invalid_state`，GET 回傳 `200` 與 `Draft`。送審回傳 `200` 與 `PendingApproval`。空白理由回傳 `400`，`code` 為 `validation_error`，`errors` 包含 `reason`。GET 仍回傳 `200` 與 `PendingApproval`。有效駁回及下一次 GET 回傳 `200`、`Rejected`，`rejectionReason` 為 `Acceptance checks incomplete`。再次送審回傳 `409`，`code` 為 `invalid_state`。最後的 GET 回傳 `200`，駁回快照與理由相同。

### 實際驗證

| Step | 操作 | 預期 HTTP | 實際 HTTP | 實際狀態／結果 | 判定 |
| --- | --- | --- | --- | --- | --- |
| 01 | Create | 201 | 201 | Draft | PASS |
| 02 | Approve Draft | 409 | 409 | invalid_state | PASS |
| 03 | GET | 200 | 200 | Draft | PASS |
| 04 | Submit | 200 | 200 | PendingApproval | PASS |
| 05 | Reject with blank reason | 400 | 400 | validation_error | PASS |
| 06 | GET | 200 | 200 | PendingApproval | PASS |
| 07 | Reject with valid reason | 200 | 200 | Rejected | PASS |
| 08 | GET | 200 | 200 | Rejected | PASS |
| 09 | Resubmit | 409 | 409 | invalid_state | PASS |
| 10 | Final GET | 200 | 200 | Rejected | PASS |

```
草稿核准／後續 GET：409／200
送審／空白理由駁回／後續 GET：200／400／200
有效駁回／後續 GET／再次送審／最後 GET：200／200／409／200
發行 ID／最終狀態／理由：295d1c47-4b83-48f0-9eac-decd62c0dcf6／Rejected／Acceptance checks incomplete
判定與差異：PASS — All 10 HTTP operations matched the expected results. Invalid operations preserved the existing release snapshot. The terminal state and rejection reason remained unchanged. No functional deviations observed.
```

### 工程說明

BR-02 保護兩種終態。BR-03 要求駁回理由含非空白文字，且操作失敗時保留原快照。`Release.Reject` 驗證理由，`Release.Transition` 檢查目前狀態，`ReleaseEndpoints` 將結果轉為 HTTP 回應。AC-06 至 AC-08 對應 `RejectPendingThenGetReturnsReason`、`RejectInvalidReasonKeepsPendingSnapshot` 與 `InvalidTransitionsReturnConflictAndPreserveSnapshot`。

[需求規格](../../../specs/001-release-approval/requirements.md#business-rules) · [Release.cs](../../../src/ReleaseFlow.Domain/Release.cs) · [ReleaseHttpTests.cs](../../../tests/ReleaseFlow.Tests/ReleaseHttpTests.cs) · [ReleaseEndpoints.cs](../../../src/ReleaseFlow.Api/ReleaseEndpoints.cs)

### 重演與清理

重跑命令區塊會建立新的 ID。API 沒有 DELETE 操作。停止展示主機會清除該程序中的全部發行紀錄。

## Scenario 03 · 對同一發行提出競爭決策

### 業務情境

兩位審核者對已送審的 `1.2` 版有不同結論，對同一個 ID 分別送出核准與駁回。

### 執行前條件

保持終端機 A 的 API 執行中，並在終端機 B 載入輔助命令。此情境會建立自己的發行紀錄。

### 命令

```bash
(
  set -e

  printf '\n===== Step 01: Create Release =====\n'
  release_path=$(create_release '{"applicationName":"checkout","version":"1.2"}')

  printf '\n===== Step 02: Submit Release =====\n'
  printf '[EXPECTED] HTTP 200 - PendingApproval\n'
  request -X POST "$base$release_path/submit"

  printf '\n===== Step 03: Initialize Temporary Storage =====\n'
  response_dir=$(mktemp -d)

  trap 'rm -f -- "$response_dir/approve" "$response_dir/reject"; rmdir -- "$response_dir"' EXIT

  printf '[INFO] Temporary directory: %s\n' "$response_dir"

  printf '\n===== Step 04: Launch Competing Decisions =====\n'
  printf '[INFO] Sending Approve and Reject requests in background.\n'
  printf '[EXPECTED] Exactly one HTTP 200 and one HTTP 409.\n'

  request -X POST "$base$release_path/approve" \
    >"$response_dir/approve" &
  approve_pid=$!

  request "$base$release_path/reject" \
    -H 'Content-Type: application/json' \
    --data '{"reason":"Missing sign-off"}' \
    >"$response_dir/reject" &
  reject_pid=$!

  printf '\n===== Step 05: Wait for Both Requests =====\n'

  approve_exit=0
  reject_exit=0

  wait "$approve_pid" || approve_exit=$?
  wait "$reject_pid" || reject_exit=$?

  printf '\n===== Step 06: Approve Result =====\n'
  printf '[INFO] curl exit code: %s\n' "$approve_exit"
  cat "$response_dir/approve"

  printf '\n===== Step 07: Reject Result =====\n'
  printf '[INFO] curl exit code: %s\n' "$reject_exit"
  cat "$response_dir/reject"

  printf '\n===== Step 08: Verify Final State =====\n'
  printf '[EXPECTED] Final state must match the successful decision.\n'
  request "$base$release_path"

  (( approve_exit == 0 && reject_exit == 0 ))

  printf '\n===== Scenario 03 Completed =====\n'
  printf '[INFO] Review HTTP status codes and final state.\n'
  printf '[INFO] Temporary response files will be removed automatically.\n'
)


if [[ ! -e /tmp/tmp.ERDVpo1Swb ]]; then
  printf '[PASS] Temporary directory removed.\n'
else
  printf '[FAIL] Temporary directory still exists.\n'
fi
```

### 預期結果

```mermaid
應補充 mermaid 圖文流程
```

建立回傳 `201` 與 `Draft`。送審回傳 `200` 與 `PendingApproval`。兩個決策恰好一個回傳 `200`，另一個回傳 `409`，`code` 為 `invalid_state`。兩個 curl 結束碼應都是 `0`，因為 curl 會照常顯示 HTTP 錯誤回應。最後的 GET 回傳 `200` 且內容與勝方一致，包括相同的 `id`，以及 `Approved` 搭配 `rejectionReason: null`，或 `Rejected` 搭配 `rejectionReason: Missing sign-off`。任一方都可能先成功。

### 實際驗證

| Step | 操作 | 預期 HTTP | 實際 HTTP | 實際狀態／結果 | 判定 |
| --- | --- | --- | --- | --- | --- |
| 01 | Create | 201 | 201 | Draft | PASS |
| 02 | Submit | 200 | 200 | PendingApproval | PASS |
| 06 | Concurrent Approve | 200 或 409 | 200 | Approved | PASS |
| 07 | Concurrent Reject | 409 或 200 | 409 | invalid_state | PASS |
| 08 | Final GET | 200 | 200 | Approved | PASS |

```
送審／核准 HTTP／駁回 HTTP／最後 GET：200／200／409／200
發行 ID／勝方狀態／理由／GET 是否與勝方一致：13cfd3e7-b1d5-4850-9f3d-07059e38a997／Approved／null／Yes
判定與差異：PASS — All 5 HTTP operations matched the expected results. Exactly one competing decision succeeded, while the other returned HTTP 409 with invalid_state. The final retrieved snapshot matched the successful approval decision. Both curl processes exited with code 0. No functional deviations observed.
Limitation: Actual server-side request overlap and temporary file cleanup were not independently verified.
```

### 工程說明

BR-04 與 AC-10 要求兩個有效決策競爭時只有一方成功。`InMemoryReleaseRepository.ApplyTransition` 在同一把鎖下讀取目前快照、執行領域命令並寫入成功的結果。背景 curl 無法保證兩個請求同時抵達臨界區入口，鎖也只允許一個作業進入。主要並行驗證證據是 `ConcurrentDecisionRequestsReturnOneConflict`。它用共同的起始訊號放行兩個 HTTP 工作，斷言一成功、一衝突，並比較最後的 GET 與勝方。`CompetingDecisionsPublishOneCompleteSnapshot` 提供儲存庫層級的補充證據。實際紀錄見需求追溯矩陣與驗證報告。 

[需求規格](../../../specs/001-release-approval/requirements.md#business-rules) · [Release.cs](../../../src/ReleaseFlow.Domain/Release.cs) · [ReleaseConcurrencyHttpTests.cs](../../../tests/ReleaseFlow.Tests/ReleaseConcurrencyHttpTests.cs) · [InMemoryReleaseRepository.cs](../../../src/ReleaseFlow.Api/Infrastructure/InMemoryReleaseRepository.cs) · [InMemoryReleaseRepositoryTests.cs](../../../tests/ReleaseFlow.Tests/InMemoryReleaseRepositoryTests.cs) · [追溯矩陣](../../../docs/validation/traceability-matrix.md) · [驗證報告](../../../docs/validation/validation-report.md)

### 重演與清理

重跑命令區塊會建立新的 ID。API 沒有 DELETE 操作。停止展示主機會清除該程序中的全部發行紀錄。命令區塊退出時會清除暫存的回應檔案。

## 檢查契約與交付證據

在終端機 B 讀取 OpenAPI JSON。預期 HTTP `200`，且 `paths` 包含五項操作。比對建立與駁回的請求內容，以及各操作適用的 `201`、`200`、`400`、`404`、`409`、`415` 回應。

```bash
request "$base/openapi/v1.json"
```

### 實際驗證結果
| Step | 驗證項目 | 預期結果 | 實際結果 | 判定 |
| --- | --- | --- | --- | --- |
| 01 | OpenAPI Endpoint | HTTP 200 | HTTP 200 | PASS |
| 02 | API Operations | 5 | 5 | PASS |
| 03 | Create Request | applicationName、version 必填 | 符合 | PASS |
| 04 | Reject Request | reason 必填 | 符合 | PASS |
| 05 | Path Parameter | UUID | 符合 | PASS |
| 06 | Success Responses | 200、201 | 符合 | PASS |
| 07 | Error Responses | 400、404、409、415 | 符合 | PASS |
| 08 | Location Header | 建立時回傳資源路徑 | 已定義 | PASS |
| 09 | ReleaseResponse Schema | 完整欄位與狀態列舉 | 符合 | PASS |
| 10 | ProblemDetails Schema | 標準錯誤結構與 code | 符合 | PASS |

### API Endpoint 契約核對
| Method | Endpoint | Success | Error | 判定 |
| --- | --- | --- | --- | --- |
| POST | /releases | 201 | 400、415 | PASS |
| GET | /releases/{id} | 200 | 400、404 | PASS |
| POST | /releases/{id}/submit | 200 | 400、404、409 | PASS |
| POST | /releases/{id}/approve | 200 | 400、404、409 | PASS |
| POST | /releases/{id}/reject | 200 | 400、404、409、415 | PASS |

### Schema 驗證
| Schema | 驗證內容 | 判定 |
| --- | --- | --- |
| ReleaseResponse | ID、名稱、版本、狀態、駁回理由 | PASS |
| Status Enum | Draft、PendingApproval、Approved、Rejected | PASS |
| Rejection Reason | string 或 null | PASS |
| ProblemDetails | type、title、status、code | PASS |
| Validation Errors | 欄位對應錯誤訊息陣列 | PASS |

針對 AC-11 至 AC-14，檢查 OpenAPI 契約測試、歷史 CI 步驟、追溯矩陣與驗證報告。所連結的 main CI 執行對應 `daea6d9`，本輪證據請使用你自己執行的還原、建置與測試輸出。 

[OpenAPI 測試](../../../tests/ReleaseFlow.Tests/ReleaseOpenApiTests.cs) · [PR #1](https://github.com/Junwu0615/AI-Driven-SDLC/pull/1) · [main CI](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47309682442/job/144961528400) · [追溯矩陣](../../../docs/validation/traceability-matrix.md) · [驗證報告](../../../docs/validation/validation-report.md)

## 停止 API 並記錄驗收

在終端機 A 按 Ctrl+C 並等候 Bash 提示符。在終端機 B 執行下方命令，預期連線失敗。操作完畢後由你填寫實際觀察與驗收判定。

```bash
curl --silent --show-error --max-time 3 "$base/openapi/v1.json"
```

> curl: (7) Failed to connect to 127.0.0.1 port 5050 after 0 ms: Couldn't connect to server

### 實際驗證

| Step | 驗證項目 | 預期結果 | 實際結果 | 判定 |
| --- | --- | --- | --- | --- |
| 01 | API 啟動期間 | 可正常連線 | HTTP 200 | PASS |
| 02 | 停止後重新請求 | 無法連線 | Connection failed | PASS |
| 03 | curl Exit Code | 7 | 錯誤代碼 7 | PASS |
| 04 | API Endpoint Availability | Unavailable | Unavailable | PASS |

```
OpenAPI 狀態：200 OK — PASS
停止結果：Connection failed (curl error 7) — PASS
業主判定：Pending final owner approval
後續處理：Finalize human acceptance evidence and release documentation.

OpenAPI Validation: PASS — All five API operations, request schemas, response schemas, and documented HTTP status codes matched the expected contract.
API Shutdown: PASS — The API endpoint became unreachable after shutdown.
Limitation: Residual processes and temporary file cleanup were not independently verified.
```

---

## Engineering Notes / 工程導讀

- **用途與範圍**：ReleaseFlow 在單一限界上下文中追蹤軟體版本的發行決策。申請人與審核者是業務角色，API 沒有身分驗證、授權或職責分離。核准規格也將前端、部署、持久化儲存、微服務、訊息代理與額外生命週期操作列為非目標。 [核准需求](../../../specs/001-release-approval/requirements.md#scope-and-non-goals)
- **三層的職責**：Domain 的 `Release` 建立發行快照並執行規則。Application 的 `ReleaseApplicationService` 協調查找和寫入，將領域命令作用於儲存庫提供的目前快照。API 的 `ReleaseEndpoints` 處理 HTTP 請求與結果映射，`ReleaseApiHost` 註冊實際儲存庫及 OpenAPI。 [Domain](../../../src/ReleaseFlow.Domain/Release.cs) · [Application](../../../src/ReleaseFlow.Application/ReleaseApplicationService.cs) · [API](../../../src/ReleaseFlow.Api/ReleaseEndpoints.cs) · [主機設定](../../../src/ReleaseFlow.Api/ReleaseApiHost.cs)
- **Release 聚合**：建立時產生 UUID，版本是文字，名稱與版本都需有非空白字元。提交將 `Draft` 轉為 `PendingApproval`。核准和駁回分別產生 `Approved` 與 `Rejected` 終態。駁回需要理由，成功時保留原始理由。成功轉移產生同一 ID 的新不可變快照，失敗時保留舊快照。 [領域規則](../../../specs/001-release-approval/requirements.md#business-rules) · [Release 聚合](../../../src/ReleaseFlow.Domain/Release.cs)
- **原子性與 IR-03**：記憶體儲存庫以一把鎖涵蓋查找、執行命令與寫回，也會檢查寫回快照的 ID。合約要求內部回呼是同步純領域操作，並且使用傳入的目前快照。IR-03 的特徵測試證明違反合約的內部回呼可回傳同 ID 的舊快照，將已核准狀態倒退。現有 HTTP 命令透過服務對目前快照執行操作，IR-03 是業主對原型範圍明確接受的內部呼叫限制。 [儲存庫](../../../src/ReleaseFlow.Api/Infrastructure/InMemoryReleaseRepository.cs) · [回呼合約](../../../src/ReleaseFlow.Application/IReleaseRepository.cs) · [審查處置](../../../docs/ai/independent-review-report.md#findings) · [特徵測試](../../../tests/ReleaseFlow.Tests/InMemoryReleaseRepositoryTests.cs)
- **HTTP 結果**：`400 validation_error` 表示請求驗證失敗，例如 UUID 格式或駁回理由無效。`404 release_not_found` 表示 UUID 格式有效，但沒有該發行紀錄。`409 invalid_state` 表示發行存在，但目前狀態不允許命令。用回應的 `code` 辨識原因，再以 GET 檢查狀態。 [HTTP 映射](../../../src/ReleaseFlow.Api/ReleaseEndpoints.cs) · [HTTP 測試](../../../tests/ReleaseFlow.Tests/ReleaseHttpTests.cs)
- **契約與驗證**：OpenAPI 列出五個操作、輸入與回應。xUnit 驗證領域規則、HTTP 契約及併發。GitHub Actions 在對 `main` 的 PR 執行還原、Release 建置與測試，`main` push 則排除純 `docs/**` 與 `README.md` 變更。追溯矩陣把 AC-01 至 AC-14 對應到具名測試或程序，驗證報告記錄實際結果及所用版本。 [OpenAPI 測試](../../../tests/ReleaseFlow.Tests/ReleaseOpenApiTests.cs) · [CI 設定](../../../.github/workflows/ci.yml) · [追溯矩陣](../../../docs/validation/traceability-matrix.md) · [驗證報告](../../../docs/validation/validation-report.md)
- **正式企業環境的證據缺口**：目前資料隨程序結束而消失，鎖的協調範圍限於單一程序。正式部署所需的資料持久性、多執行個體一致性、身分與授權、稽核能力及營運驗證皆未建立或驗證。現有證據涵蓋核准的單程序原型範圍。 [核准設計](../../../specs/001-release-approval/design.md) · [回顧報告](../../../docs/ai/retrospective-report.md)
