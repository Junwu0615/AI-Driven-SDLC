# AI-Driven SDLC — 架構與工程運作模式

ZH Translation · [Canonical EN](../../ai/methodology.md)

這份發行後文件說明 ReleaseFlow v0.1.0 如何實踐 AI 驅動的工程生命週期。核准規格仍是實作契約。[證據登錄表](#evidence-register) 將各項主張連回證據來源與適用範圍。

<a id="sec-01"></a>

## I. 專案動機與目標

主要目標是透過一套完整、可查核的工程生命週期實踐並理解 AI-Driven SDLC。業主選擇小型發行核准流程，讓需求、領域規則、失敗情境、治理決策及交付證據能在單一限界上下文與單一聚合內追溯。兩日原型時程是規劃約束。現有紀錄沒有量測實際投入工時。

| 層級 | 目標 | ReleaseFlow 的定位 |
| --- | --- | --- |
| T1 | AI-Driven SDLC | 探索人工決策、代理人執行、可執行檢查及審查如何產生支持交付的證據。 |
| T2 | Release Approval Workflow | 以五項操作與小型生命週期，驗證工程方法能否產出可查核的結果。 |
| T3 | .NET 技術堆疊 | 以 C#、.NET 10、ASP.NET Core、xUnit、OpenAPI 與 GitHub Actions 為實作手段。本發行後文件援用業主選擇 .NET 以貼近目標職缺需求的定位。 |

業務規則與實作範圍來自核准規格。成果適用於已展示的原型及有紀錄的執行。 [E01](#e01) · [E02](#e02) · [E23](#e23)

<a id="fig-01"></a>

### F01 · 專案目標層級

```mermaid
flowchart TD
    T1["AI-Driven SDLC"]
    T2["發行核准流程"]
    T3[".NET 技術堆疊"]
    T1 -->|透過下列案例驗證| T2
    T2 -->|採用下列手段實作| T3
```

- **用途** — 說明專案目標如何決定原型與技術選擇。
- **架構邊界** — 專案定位，涵蓋研究意圖至實作手段。
- **元件與責任** — T1 定義探索方向，T2 提供可執行案例，T3 負責實現及驗證。
- **關係與流向語意** — 箭頭表示選擇與實現。
- **重點** — 工程生命週期是研究主體。
- **證據引用** — [E02](#e02) · [E23](#e23)
- **投影片對應** — [S01](#s01)

<a id="sec-02"></a>

## II. AI-Driven SDLC 方法論總覽

<a id="executive-walkthrough"></a>

### 快速導讀（Executive Walkthrough）— AC-08

**閱讀時間約 3–5 分鐘。** 審核者已駁回一筆發行紀錄並留下理由。如果有人再次送審，流程應如何處理？ReleaseFlow 必須拒絕命令，並保留原有的駁回紀錄。以下以九個工程環節說明這條規則與相應證據。排列依讀者理解時所需的先後關係，實務上有些工作曾交疊或反覆進行。[完整 AC-08／AC-10 映射](#case-walkthrough)保留更廣的驗證範圍。

1. **業務意圖 — 確認什麼是最終決策。** 業主確認 Approved 與 Rejected 均為終態。代理人在起草需求時提出生命週期及角色資訊的問題。Session 001 保存了納入規格的決策。 [E02](#e02)
2. **SDD — 將意圖變成可驗收的契約。** 代理人撰寫 AC-08，涵蓋三種允許轉移以外、輸入原本有效的所有命令，並要求保留狀態。業主分別核准 Requirements、Design、Tasks。核准設計要求檢查聚合轉移矩陣與 HTTP 衝突，讓領域建模與測試使用共同契約。 [E02](#e02) · [E05](#e05)
3. **DDD — 確定規則由誰執行。** 核准設計將規則放在 `Release`。代理人將轉移建模為不可變快照上的操作。有效操作產生同一 ID 的新快照，輸入有效但禁止執行的命令則回傳 `InvalidState`。領域測試可直接對此結果做斷言，HTTP 邊界也可據以映射回應。 [E05](#e05) · [E06](#e06)
4. **TDD — 讓缺少的規則在測試中顯現。** 代理人先寫案例，再實作轉移。T03 從編譯錯誤 `CS0117`，進展到對 stub 執行時 16 項失敗，實作後 16 項通過。測試包含 12 組狀態／命令配對，以及另外四項駁回輸入驗證。生命週期矩陣涵蓋 AC-08。 [E04](#e04) · [E06](#e06)
5. **代理式程式開發 — 實作規則並接上 API。** 業主核准任務推進後，代理人依 T03 回饋實作及重構轉移。HTTP 層將 `InvalidState` 映射成 HTTP 409 與 `invalid_state`。整合測試執行九組禁止配對，並檢查查詢回傳原快照。 [E03](#e03) · [E04](#e04) · [E06](#e06)
6. **品質關卡 — 在可識別的版本重新檢查。** 代理人將準則連到測試，並執行核准的驗證程序。GitHub Actions 執行 restore、Release build 與 xUnit。推進權限由業主掌握。追溯矩陣與各版本的 CI 結果讓審查者同時看到驗收依據及執行結果。 [E10](#e10) · [E12](#e12) · [E15](#e15)
7. **獨立審查 — 檢視規則的保證範圍。** 獨立 Codex 工作階段檢視儲存庫回呼。Session 004 重現 IR-03：內部呼叫端若違反契約，可能寫回同一 ID 的舊快照。業主接受剩餘風險。受支援的 HTTP 路徑仍對目前快照執行領域操作。 [E07](#e07) · [E08](#e08) · [E09](#e09)
8. **人工驗收 — 從公開介面確認結果。** 代理人準備展示手冊。業主在 `ec5c191` 再次送審已駁回的紀錄，觀察到 HTTP 409 與 `invalid_state`，隨後查詢確認原駁回理由不變。這項觀察是業主核准驗收基準的依據之一。 [E17](#e17)
9. **發行證據 — 將各項結果綁到適用版本。** 正式標籤指向 `a043256`。獨立的 main push 工作檢出相同 SHA，81 項測試通過。業主的 HTTP 觀察仍歸屬 `ec5c191`。查核交付時需同時核對核准準則、業主紀錄及正式發布版本。 [E10](#e10) · [E17](#e17) · [E20](#e20) · [E21](#e21)

### 工程運作模式

人工治理與上下文工程貫穿生命週期。人工治理控制授權及風險決策。上下文工程提供行動所需的指示、核准規格、決策紀錄與版本資訊。代理人在授權內起草、建模、實作及驗證。SDD、DDD 與 TDD 共用證據，遇到歧義時可回到前面的決策。自動化關卡與獨立審查提供不同的驗證訊號。交付將結果及業主決策連到發布版本。 [F02](#fig-02)

三次規格核准依序建立授權。已核准的工作中，測試可促使實作調整，審查也可能改變交付決策。Session 002 因缺少獨立審查紀錄而停止條件式合併。Session 004 在業主核准處置及授權推進後續作。 [E02](#e02) · [E03](#e03) · [E08](#e08) · [E09](#e09)

| 分類 | 適用範圍 |
| --- | --- |
| 觀察證據 (Observed Evidence) | 本發行後審查直接核對的原始碼、Git 或服務證據。 |
| 歷史紀錄 (Historical Record) | 由當時執行者在原 checkpoint 保存的過往執行、核准或決策。 |
| 回顧評估 (Retrospective Assessment) | 在明確範圍內解讀既有證據。 |
| 企業應用提案 (Proposed Enterprise Application) | 需另行授權及驗證的應用假設。 |

### AI-Driven SDLC

- **定義與目的** — 協調核准決策、代理人工作、檢查與交付證據的工程框架。
- **在 AI-Driven SDLC 中的角色** — 在生命週期中串接下列機制。
- **儲存庫實作** — ReleaseFlow 採分別核准的規格、有限範圍的實作、審查、驗證與交付。
- **輸入 → 過程 → 輸出** — 業主意圖 → 受治理的實作與回饋 → 可查核的發行證據。
- **人與代理人的責任** — 業主核准範圍與成果。代理人在權限內起草、實作、驗證及回報。
- **工程產物與證據** — [E01](#e01) · [E02](#e02) · [E08](#e08) · [E10](#e10) · [E21](#e21)
- **觀察結果** — 流程交付了已合併的原型、業主驗收與正式發行。
- **已知限制** — 結果範圍為單一原型與一段工程歷史。
- **企業應用（提案）** — 用此框架定義決策責任人、驗證產出與交付交接。

<a id="fig-02"></a>

### F02 · AI-Driven SDLC 方法論架構

```mermaid
flowchart TD
    subgraph GOV["治理層"]
        H["業主 · 授權與風險"]
    end
    subgraph CTX["上下文層"]
        C["指示 · 規格 · 決策 · 工作階段"]
    end
    subgraph EXE["工程執行層"]
        direction LR
        S["SDD · 核准契約"]
        D["DDD · 領域模型"]
        T["TDD · 可執行預期"]
        W["代理式程式開發 · 貫穿已核准任務"]
        S -->|定義行為| D
        D <-->|模型與測試回饋| T
        T -.->|提出歧義| S
        W -.->|起草與追溯| S
        W -.->|建模與實作| D
        W -.->|執行與調整| T
    end
    subgraph ASSURE["驗證與審查層"]
        Q["自動化品質關卡"]
        R["獨立審查"]
    end
    subgraph DELIVERY["交付與證據"]
        E["版本 · 驗收 · 發行"]
    end
    H -->|設定權限| EXE
    C -->|提供當前上下文| EXE
    C -->|提供範圍與來源| ASSURE
    EXE -->|候選版本與檢查| ASSURE
    ASSURE -.->|失敗與審查發現| EXE
    ASSURE -.->|剩餘風險決策| H
    ASSURE -->|具 SHA 的結果| DELIVERY
    H -->|驗收與授權| DELIVERY
```

- **用途** — 呈現跨階段的授權與上下文，以及工程方法、驗證及交付之間的依賴。
- **架構邊界** — 五個區塊是概念層級，涵蓋從業主意圖到可追溯的發行。實際應用的部署邊界見 [F09](#fig-09)。各概念層級都沒有對應獨立部署服務。
- **元件與責任** — 治理層決策權限與風險，上下文層供應行動依據。工程執行層結合 SDD、DDD 與 TDD，代理人在核准範圍內貫穿三者。驗證與審查層透過 CI 與獨立審查產生證據。交付將驗收及驗證結果連到發行版本。
- **關係與流向語意** — 實線依標籤傳遞授權、工程產出或驗證結果。雙向箭頭連結領域模型與測試預期。虛線表示代理人參與、澄清、驗證回饋或風險呈報。
- **重點** — 以 AC-08 為例，代理人將終態規則連到契約、聚合與測試。IR-03 將審查發現送回業主決策，驗收與 CI 紀錄再進入交付證據。
- **證據引用** — [E01](#e01) · [E02](#e02) · [E04](#e04) · [E08](#e08) · [E09](#e09) · [E10](#e10) · [E21](#e21)
- **投影片對應** — [S02](#s02)

<a id="sec-03"></a>

## III. 上下文工程與代理人治理

恢復上下文先確認權威來源，再核對現況。閱讀 AGENTS.md 與核准規格以確定可執行範圍。閱讀 Decision Log 與最新相關工作階段，取得先前決策、待辦、先決條件及第一個驗證步驟。採取行動前，以 Git 與相關遠端中繼資料核對紀錄。

Session 006 展示了這項區別。其結案紀錄與儲存庫的發行說明草案保留了發布前狀態，包含擬議目標 `ec5c191`。正式 Release 與解析到提交的標籤指出實際目標為 `a043256`。前者是業主驗收基準。紀錄產自不同決策點，因此各自回答不同問題。 [E01](#e01) · [E17](#e17) · [E19](#e19) · [E21](#e21) · [E22](#e22)

### 上下文工程

- **定義與目的** — 選取、維護並傳遞作出已授權工程決策所需的上下文。
- **在 AI-Driven SDLC 中的角色** — 為各階段提供約束、契約、決策歷史及現況。
- **儲存庫實作** — 儲存庫指示、核准規格、Decision Log 與 Session Archives 各有明確用途。
- **輸入 → 過程 → 輸出** — 最新交接與即時 refs → 核對權威來源及現況 → 有明確範圍的下一任務。
- **人與代理人的責任** — 業主決定權限或範圍。代理人閱讀紀錄、查核現況並回報差異。
- **工程產物與證據** — [E01](#e01) · [E02](#e02) · [E17](#e17) · [E21](#e21) · [E22](#e22)
- **觀察結果** — 發行草案與正式目標可在保存歷史紀錄的前提下核對。
- **已知限制** — 封存狀態可能過時。續作需檢查 refs 與外部證據。
- **企業應用（提案）** — 為上下文來源指定維護者與版本識別，並明訂交接驗證。

<a id="fig-03"></a>

### F03 · 上下文工程架構

```mermaid
flowchart LR
    G["AGENTS.md"]
    S["核准規格"]
    D["Decision Log"]
    A["工作階段索引與歸檔"]
    V["Git / CI / Release"]
    R["代理人核對"]
    H["業主"]
    T["下一個有界任務"]
    G -->|規則| R
    S -->|契約| R
    D -->|授權| R
    A -->|交接| R
    V -->|現況| R
    R -.->|歧義| H
    R --> T
```

- **用途** — 展示續作時各來源回答的問題。
- **架構邊界** — 儲存庫上下文與外部版本查核。
- **元件與責任** — AGENTS 定義規則，Specs 定義契約，決策提供授權，歸檔保存歷史，Git／CI 核對候選與執行。
- **關係與流向語意** — 箭頭表示上下文輸入。虛線將歧義送回業主。
- **重點** — 執行前取得授權依據並核對現況。
- **證據引用** — [E01](#e01) · [E02](#e02) · [E03](#e03) · [E17](#e17) · [E21](#e21) · [E22](#e22)
- **投影片對應** — [S03](#s03)

工作階段結案與續作的控制流見 [F08](#fig-08)。

<a id="sec-04"></a>

## IV. 規格驅動開發

初始化規格生成讓意圖可以被審查。代理人起草需求，提出識別碼、重複版本、終態、駁回原因及角色資訊等問題，由業主決定。核准的 Requirements 定義業務規則、範圍與 AC-01–AC-14。Design 將其轉成架構、API 契約、並行行為及驗證方式。Tasks 排定實作順序並定義 T01–T12 的完成檢查，T13–T14 為選配。各階段分別核准後，在 `723287d` 建立開發契約。

AC-08 源自治理業務生命週期的決策：業主指定 Approved 與 Rejected 為終態。規格要求無效轉移保留現有狀態。設計將聚合轉移矩陣與 HTTP 衝突測試配對，任務計畫再將檢查轉化為實作工作。AC-10 進一步要求有效決策競爭時只有一方成功，查詢快照須反映勝方。契約變更須回到業主決策。 [E02](#e02) · [E05](#e05) · [E06](#e06) · [E10](#e10)

### SDD

- **定義與目的** — 以具備核准及可驗證條件的規格建立實作契約。
- **在 AI-Driven SDLC 中的角色** — 讓 DDD、測試設計與代理人任務使用同一套預期行為。
- **儲存庫實作** — Requirements、Design 與 Tasks 分別取得核准。
- **輸入 → 過程 → 輸出** — 意圖與問題 → 起草、澄清、核准、分解 → 版本化契約與檢查。
- **人與代理人的責任** — 業主澄清意圖並核准變更。代理人起草、建立追溯並在契約內實作。
- **工程產物與證據** — [E02](#e02) · [E05](#e05) · [E10](#e10)
- **觀察結果** — 標籤的規格樹與核准基準相同。14 個 AC ID 均可對應檢查。
- **已知限制** — 契約以文件為基礎。追溯與執行仍需各自查驗。
- **企業應用（提案）** — 對規格做版本管理，要求核准變更紀錄與可追溯驗收 ID。

<a id="fig-04"></a>

### F04 · 規格到實作的追溯

```mermaid
flowchart TD
    A08["AC-08"]
    A10["AC-10"]
    D["T03 · Release"]
    R["T04 · ApplyTransition"]
    H08["領域矩陣／HTTP 409"]
    H10["T09 · 競爭與 GET"]
    M["矩陣與驗證報告"]
    A08 --> D --> H08 --> M
    A10 --> R --> H10 --> M
    D -.->|生命週期規則| R
```

- **用途** — 追溯 AC-08、AC-10 到各自的驗證路徑。
- **架構邊界** — 核准準則經程式與檢查連到結果紀錄。
- **元件與責任** — T03 實作領域規則。T04 實作原子儲存。HTTP 檢查觀察外部可見行為。
- **關係與流向語意** — 連線表示證據追溯。右側共用證據可涵蓋兩個案例。
- **重點** — 終態有效性與原子發布需要不同斷言。
- **證據引用** — [E02](#e02) · [E05](#e05) · [E06](#e06) · [E07](#e07) · [E10](#e10) · [E11](#e11)
- **投影片對應** — [S06](#s06) · [S10](#s10)

<a id="sec-05"></a>

## V. 領域驅動設計

發行審核限界上下文包含一個聚合 `Release`。建立 Draft 時產生 UUID，並要求應用程式名稱與版本非空白。相同名稱及版本可有不同識別碼。Submit 將 Draft 轉為 PendingApproval。Approve 與 Reject 將 PendingApproval 轉為終態。Reject 要求非空白原因並原樣保存。成功操作回傳相同識別碼的新不可變快照。輸入有效的其他轉移組合回傳無效狀態。

應用服務協調五項用例，建立時若產生的 ID 發生碰撞會重試。儲存庫轉接器在同一把鎖內，依序查找目前快照、執行領域判斷並發布成功結果。AC-08 驗證聚合及 HTTP 衝突映射。AC-10 同時依賴領域不變量與轉接器的原子操作。單一主機內的儲存操作共用此鎖，範圍涵蓋不同 ID。IR-03 揭露內部回呼契約中，識別碼與快照來源是兩個不同條件。 [E05](#e05) · [E06](#e06) · [E07](#e07) · [E09](#e09)

### DDD

- **定義與目的** — 以限界業務領域的語彙建立行為與不變量模型。
- **在 AI-Driven SDLC 中的角色** — 將核准生命週期需求轉成可脫離 HTTP 測試的程式。
- **儲存庫實作** — Release 管理狀態轉移，Application 協調用例，轉接器原子發布快照。
- **輸入 → 過程 → 輸出** — 業務語彙與規則 → 聚合操作及儲存契約 → 明確結果。
- **人與代理人的責任** — 業主確認領域意義。代理人建模不變量並測試整合邊界。
- **工程產物與證據** — [E02](#e02) · [E05](#e05) · [E06](#e06) · [E07](#e07) · [E09](#e09)
- **觀察結果** — 在有紀錄的測試中，受支援命令保留終態快照，競爭的有效決策只有一方成功。
- **已知限制** — 單一上下文與聚合。儲存保證限於程序內，且依賴回呼提供正確快照來源。
- **企業應用（提案）** — 用聚合表達不變量，依選定的執行邊界設計儲存並行行為。

執行邊界與依賴關係見 [F09](#fig-09)。

<a id="sec-06"></a>

## VI. 測試驅動開發

AI Workflow 與 Session 002 保存了不同強度的測試先行證據。編譯失敗顯示 API 或型別依賴。可執行測試失敗顯示測試確實遇到尚未實作的行為。測試通過則確認該次執行中受到斷言涵蓋的行為。

| 任務 | 歷史 Red | 歷史 Green 與後續 |
| --- | --- | --- |
| T02 · 建立 | 測試編譯時發生 `CS0234`。 | 實作後 9 項通過，重構後同樣 9 項。 |
| T03 · 轉移 | 起初發生 `CS0117`，再對 stub 執行，16 項因 `NotImplementedException` 失敗。 | 實作及重構後 16 項通過，回歸測試共 25 項通過。 |
| T04 · 儲存庫 | 實作儲存庫方法前有 7 項可執行測試失敗。 | 7 項通過，回歸測試共 32 項通過。 |
| T05 · 應用服務 | 對 stub 執行時有 9 項可執行測試失敗。 | 9 項通過，回歸測試共 41 項通過。 |
| T06–T09 · HTTP 與 OpenAPI | 現有紀錄無法完整重建 Red／Green。 | 歷史紀錄涵蓋實際 HTTP、隔離 Kestrel、OpenAPI 與有時間上限的競爭檢查。T09 完整測試有 80 項通過。 |

針對 AC-08，領域測試執行 12 組狀態／命令配對。HTTP 測試執行九組禁止配對，檢查 HTTP 409 `invalid_state` 及快照保留。針對 AC-10，整合測試使用共用起始訊號及有上限的等待時間，再比較最後 GET 與勝方回應。Session 004 的故障注入展示測試能偵測兩項由審查識別的回歸，兩項目標式驗證各有明確來源。 [E04](#e04) · [E06](#e06) · [E09](#e09) · [E11](#e11)

### TDD

- **定義與目的** — 以可執行的預期驅動實作，並在調整過程中進行回歸檢查。
- **在 AI-Driven SDLC 中的角色** — 將選定的核准規則與契約連到代理人實作的回饋。
- **儲存庫實作** — T02–T05 保存上述演進證據。後續工作增加整合與契約檢查。
- **輸入 → 過程 → 輸出** — 預期行為 → 失敗檢查 → 實作與通過的回歸檢查。
- **人與代理人的責任** — 業主核准行為與任務推進。代理人建立檢查、診斷失敗並回報階段。
- **工程產物與證據** — [E04](#e04) · [E06](#e06) · [E11](#e11)
- **觀察結果** — T03–T05 有可執行 Red／Green 證據。T02 有編譯階段 Red 與通過的 Green。
- **已知限制** — T06–T09 缺少可完整重建的 Red／Green 紀錄。通過數字限於該次執行。
- **企業應用（提案）** — 在可追溯版本保存預期的失敗斷言、修正與通過的回歸結果。

<a id="fig-05"></a>

### F05 · SDD／DDD／TDD 整合模型

```mermaid
flowchart TD
    subgraph EXPECT["規格與測試設計"]
        direction LR
        S["SDD · AC-08"]
        D["DDD · Release"]
        T["TDD · 轉移案例"]
        S --> D --> T
    end
    subgraph EXEC["觀察到的 T03 執行"]
        direction LR
        RED["T03 · 16 項 Red"]
        I["代理人 · 實作與重構"]
        GR["T03 · 16 項 Green"]
        RED --> I --> GR
        GR -.->|回歸檢查| I
    end
    EXPECT -->|預期檢查| EXEC
```

- **用途** — 展示 T03 從核准規則到實作及驗證行為的回饋。
- **架構邊界** — T03 聚合轉移工作與有紀錄的測試。
- **元件與責任** — 規格提供規則，DDD 將規則放進 Release，TDD 執行轉移測試，代理人實作並重構。
- **關係與流向語意** — 實線表示交接。虛線表示回歸回饋。Red 數量指 stub 可執行失敗。
- **重點** — 測試回饋將業務不變量連到已檢查的實作。
- **證據引用** — [E02](#e02) · [E04](#e04) · [E05](#e05) · [E06](#e06)
- **投影片對應** — [S06](#s06)

<a id="sec-07"></a>

## VII. 代理式程式開發與執行模式

Codex 先在 T01 驗證環境，再執行核准任務、運行檢查並用證據回報失敗。它在 WSL 使用專案內固定版本的 SDK，並在執行邊界要求時申請許可。套件與發布權限由業主控制。T07 發現請求中繼資料攔截不支援的內容，導致端點無法回傳規格要求的 Problem Details。代理人改用只影響文件的 OpenAPI transformer，再檢查 HTTP 400 與 415。Session 002 因缺少審查紀錄而停止條件式合併。

這些例子展示了核准範圍內的任務執行、依回饋診斷，以及在決策邊界請示，並提供具體工程貢獻。紀錄缺少可量化生產力的受控基線。 [E01](#e01) · [E03](#e03) · [E08](#e08) · [E11](#e11) · [E23](#e23)

### 代理式程式開發

- **定義與目的** — 運用儲存庫上下文與工具回饋，執行有明確範圍的工程任務。
- **在 AI-Driven SDLC 中的角色** — 將核准任務轉為可審查的改動、診斷與驗證紀錄。
- **儲存庫實作** — Codex 執行範圍內的工作，並在觀察到執行失敗後調整 T07 OpenAPI 整合。
- **輸入 → 過程 → 輸出** — 核准任務與允許工具 → 實作、執行、診斷、回報 → 可審查改動與證據。
- **人與代理人的責任** — 業主授權決策與權限。代理人在核准範圍內執行，遇到關卡時停止。
- **工程產物與證據** — [E03](#e03) · [E04](#e04) · [E08](#e08) · [E11](#e11)
- **觀察結果** — T07 修正觀察到的 HTTP 行為。專案在缺少審查紀錄時停止。
- **已知限制** — 工具存取與主機限制需要核准及重試。沒有生產力量測。
- **企業應用（提案）** — 採用任務範圍內的權限、可查閱的執行產出及明確呈報條件。

<a id="fig-06"></a>

### F06 · 人與代理人協作模型

```mermaid
sequenceDiagram
    participant H as 業主
    participant A as 實作代理人
    participant Q as CI
    participant R as 獨立審查者
    H->>A: 核准任務及權限
    A->>Q: 發布已獲授權的候選版本
    Q-->>A: 回傳工作結果
    alt 缺少審查紀錄
        A-->>H: 停止條件式合併
    else 已有獨立審查
        A->>R: 提供候選版本及證據
        R-->>H: 回報發現
        H->>A: 授權處置及推進
    end
```

- **用途** — 辨識各角色的控制、證據與呈報關係。
- **架構邊界** — 核准的實作與合併前審查。
- **元件與責任** — 業主授權、代理人執行、CI 檢查，獨立 Codex 工作階段審查。
- **關係與流向語意** — 循序訊息表示互動。替代路徑表示有紀錄的停止與後續審查處置。
- **重點** — 自動化與審查提供業主推進決策的依據。
- **證據引用** — [E03](#e03) · [E08](#e08) · [E09](#e09) · [E14](#e14) · [E15](#e15) · [E19](#e19)
- **投影片對應** — [S05](#s05)

<a id="sec-08"></a>

## VIII. 人工治理與自動化品質關卡

人工治理控制推進工作的權限。CI 工作在符合條件的事件上依序執行 restore、Release build 與 xUnit。版本庫內的工作流程選用 SDK `10.0.404`，在目標為 main 的 PR 及符合路徑條件的 main push 執行。T10 另模擬 restore、build 與 test 失敗是否會中止流程。專案用觀察到的 CI 結果與業主明確授權作為交付依據。PR #1 的 GitHub 正式 review 清單為空，Session 004 也記錄該 checkpoint 無適用的 branch protection 或 ruleset。

獨立審查提供另一條檢視路徑。Session 003 分兩輪審查 `083f580`。第一輪結合執行與文件核對，重用建置輸出。第二輪聚焦原始碼檢視。Session 004 驗證了精確候選提交的 checkout 證據（IR-01）、修正空白字元（IR-02），並證明強化測試可偵測預設主機共用儲存庫（IR-04）及多出的 OpenAPI 操作（IR-05）。IR-03 重現同 ID 的舊快照發布，並由業主明確接受風險。第二輪發現透過目標式重現與處置，轉成可採取行動的結果。 [E08](#e08) · [E09](#e09) · [E11](#e11) · [E12](#e12) · [E13](#e13) · [E14](#e14) · [E15](#e15) · [E16](#e16) · [E20](#e20)

### 人工治理

- **定義與目的** — 指定誰有權決定範圍、工程選擇、剩餘風險、驗收與發布。
- **在 AI-Driven SDLC 中的角色** — 控制推進，並解決單靠檢查無法裁定的問題。
- **儲存庫實作** — 業主在各紀錄點核准規格、工作、權限、審查處置、合併與驗收。
- **輸入 → 過程 → 輸出** — 擬議行動與證據 → 業主決策 → 授權推進或停在關卡。
- **人與代理人的責任** — 業主決策。代理人揭露不確定事項、提出結果並遵守範圍。
- **工程產物與證據** — [E01](#e01) · [E02](#e02) · [E03](#e03) · [E08](#e08) · [E09](#e09) · [E17](#e17) · [E19](#e19)
- **觀察結果** — 缺少審查時推進停止。業主明確接受已重現的 IR-03 剩餘風險。
- **已知限制** — 對話紀錄提供專案授權。GitHub 正式 review 與分支保護有各自的證據。
- **企業應用（提案）** — 依政策加入可歸責的正式審查、分支保護及例外核准。

### 自動化品質關卡

- **定義與目的** — 執行可驗證檢查，並讓決策者看見失敗訊號。
- **在 AI-Driven SDLC 中的角色** — 為驗證與交付提供特定候選版本的技術證據。
- **儲存庫實作** — CI 依序選用固定 SDK、restore、Release build 與 xUnit。T10 模擬失敗中止。
- **輸入 → 過程 → 輸出** — 符合條件的事件與版本 → 執行檢查 → 具版本歸屬的工作結果。
- **人與代理人的責任** — 業主設定推進條件。代理人查核設定、結果及版本歸屬。
- **工程產物與證據** — [E11](#e11) · [E12](#e12) · [E13](#e13) · [E14](#e14) · [E15](#e15) · [E16](#e16) · [E20](#e20)
- **觀察結果** — 託管檢查在登錄的版本通過。a043256 的建置為零警告、零錯誤，81 項測試通過。
- **已知限制** — 工作成功只量測該次執行。涵蓋範圍、合併強制設定與部署需要各自的證據。
- **企業應用（提案）** — 視需要強制必要檢查，並使用通過與失敗路徑量測管線行為。

### 獨立審查

- **定義與目的** — 以獨立審查上下文檢視假設、證據品質與未涵蓋風險。
- **在 AI-Driven SDLC 中的角色** — 補充可執行關卡，將發現回饋至驗證或人工風險處置。
- **儲存庫實作** — Session 003 使用兩輪 Codex 審查。Session 004 重現風險並處置 IR-01–IR-05。
- **輸入 → 過程 → 輸出** — 候選版本與證據 → 獨立審查 → 發現 → 目標式驗證及處置。
- **人與代理人的責任** — 審查者提出發現。實作代理人驗證修正。業主決定是否接受剩餘風險。
- **工程產物與證據** — [E08](#e08) · [E09](#e09) · [E14](#e14)
- **觀察結果** — IR-04 與 IR-05 的故障注入使強化斷言失敗。業主接受重現的 IR-03 限制。
- **已知限制** — 兩輪都使用 Codex。第一輪重用建置輸出，第二輪僅檢視原始碼。
- **企業應用（提案）** — 依風險引入獨立人員審查，對重大發現要求針對性重現。

<a id="fig-07"></a>

### F07 · 人工治理與品質關卡

```mermaid
flowchart TD
    C["候選版本"]
    Q["CI · 還原／建置／xUnit"]
    V["AC-14 · 全新檢出"]
    R["IR-01–IR-05 處置"]
    H["業主交付決策"]
    M["PR #1 · 019d093"]
    C --> Q --> H
    C --> V --> H
    C --> R -->|含 IR-03 風險| H
    Q -.->|失敗回饋| C
    H -->|明確核准| M
```

- **用途** — 展示實際合併前評估的檢查及核准。
- **架構邊界** — Session 004 候選版本與交付決策。
- **元件與責任** — CI 回報可執行結果，clean checkout 驗證可重現性，審查處置呈現剩餘風險，由業主授權合併。
- **關係與流向語意** — 各項輸入供業主決策。輸出邊表示明確授權。虛線將失敗檢查送回修正。
- **重點** — 技術檢查與人工授權各自提供交付決策的一部分。
- **證據引用** — [E09](#e09) · [E12](#e12) · [E14](#e14) · [E15](#e15) · [E19](#e19)
- **投影片對應** — [S05](#s05) · [S09](#s09)

<a id="fig-08"></a>

### F08 · 工作階段生命週期與交接

```mermaid
flowchart TD
    subgraph ARCHIVE["結案與歸檔"]
        direction LR
        C["工作階段結案"]
        I["工作階段索引 001–006"]
        A["最新相關歸檔"]
        C --> I --> A
    end
    subgraph RESUME["續作"]
        direction LR
        R["核對 Git／規格／證據"]
        P["檢視核准與先決條件"]
        T["首項驗證與下一任務"]
        R --> P --> T
    end
    ARCHIVE -->|已存檔的交接| RESUME
    RESUME -.->|下一次結案| ARCHIVE
```

- **用途** — 說明工程工作封存與續作的交接契約。
- **架構邊界** — 從結案證據到下一個核准任務的工作階段生命週期。
- **元件與責任** — 歸檔保存範圍與證據。索引協助查找。代理人依交接行動前核對 Git 與規格。
- **關係與流向語意** — 箭頭表示控制流。虛線回饋到下一次結案。新遇到的核准關卡由業主裁決。
- **重點** — Checkpoint 保存結案時已知事項，並提供下一階段驗證起點。
- **證據引用** — [E01](#e01) · [E02](#e02) · [E08](#e08) · [E09](#e09) · [E17](#e17) · [E22](#e22) · [E23](#e23)
- **投影片對應** — [S03](#s03) · [S04](#s04)

<a id="sec-09"></a>

## IX. 端到端生命週期與證據映射

矩陣將 AC-01–AC-14 連到具名測試或程序，驗證報告提供對應結果。交付再加入版本來源。PR head 界定提議的修訂，synthetic merge 界定 PR 工作實際檢出的版本，實際合併提交則界定進入 main 的版本。人工驗收基準界定業主執行的版本。文件基準界定已核准的文件。發行目標界定標有版本的原始碼。圖 10 區分 Git 祖先關係、驗證引用與核准引用。 [E10](#e10) · [E14](#e14) · [E15](#e15) · [E17](#e17) · [E18](#e18) · [E19](#e19) · [E20](#e20) · [E21](#e21)

<a id="case-walkthrough"></a>

### 跨方法論案例

每列將證據映射到一項工程關注點，呈現依賴與交接。個別案例可共用一次執行、回訪同一關注點，或採用不同的驗證程序。

| 工程關注點 | 主要案例 AC-08 | 進階案例 AC-10 | 證據 |
| --- | --- | --- | --- |
| 業務意圖 | 保護終態決策，無效請求後保留目前發行紀錄。 | 競爭的有效核准與駁回不能同時成功。 | [E02](#e02) |
| 核准規格 | AC-08 禁止三個允許轉移之外、輸入原本有效的命令／狀態配對。 | AC-10 要求一個成功、一個無效狀態，且查詢符合勝方。 | [E02](#e02) · [E05](#e05) |
| 領域建模 | Release 檢查目前狀態，成功時產生新快照，禁止轉移回傳 InvalidState。 | 儲存庫在查找、以目前聚合評估及發布期間持有鎖。 | [E05](#e05) · [E07](#e07) |
| 測試設計 | 領域 `TransitionEnforcesLifecycle` 涵蓋 12 組。`InvalidTransitionsReturnConflictAndPreserveSnapshot` 涵蓋九組禁止的 HTTP 配對並比較快照。 | `CompetingDecisionsPublishOneCompleteSnapshot` 及 `ConcurrentDecisionRequestsReturnOneConflict` 在儲存與 HTTP 邊界驗證勝方、敗方及回傳快照。 | [E06](#e06) · [E09](#e09) |
| 代理式實作 | T03 從缺少成員到 stub 失敗，再到領域測試通過。API 隨後將 InvalidState 映射至 409。 | T04 實作原子儲存，T05 對傳入的目前快照執行操作，T09 使用設有時間上限的 HTTP 競爭測試。 | [E03](#e03) · [E04](#e04) · [E06](#e06) · [E07](#e07) · [E11](#e11) |
| 自動化驗證 | 回歸測試與 CI 執行領域及 HTTP 契約驗證。AC-13 稽核將準則連到檢查。 | T09 記錄 Approve 200、Reject 409，且 GET 與勝方一致。任一有效決策均可能勝出。 | [E10](#e10) · [E11](#e11) · [E15](#e15) · [E20](#e20) |
| 獨立審查 | IR-03 重現內部回呼違反契約造成 Approved 快照倒退。業主接受剩餘風險。 | IR-03 指出原子操作對呼叫端快照來源的限制。受支援用例在目前快照上呼叫純領域操作。 | [E07](#e07) · [E08](#e08) · [E09](#e09) |
| 人工驗收 | 在 `ec5c191`，業主觀察到終態再次送審衝突，查詢仍回傳原拒絕原因。 | 業主觀察到 Approve 勝出、Reject 衝突，且 GET 相符。請求重疊不在觀察結果內。 | [E17](#e17) |
| 發行證據 | 追溯與驗證連至 PR 與標籤。業主執行與發行目標測試各有獨立證據。 | 同一發行包含受支援的競爭路徑及已公布的 IR-03 限制。`a043256` 的 CI 是獨立觀察到的執行。 | [E10](#e10) · [E15](#e15) · [E17](#e17) · [E19](#e19) · [E20](#e20) · [E21](#e21) |

### 以證據為基礎的交付

- **定義與目的** — 將交付決策與主張連回經審查的需求、結果及版本。
- **在 AI-Driven SDLC 中的角色** — 把技術驗證、人工驗收與發布版本串在一起。
- **儲存庫實作** — 追溯矩陣、驗證報告、PR、CI 工作、驗收及標籤形成可追溯鏈。
- **輸入 → 過程 → 輸出** — 核准準則與有範圍的結果 → 核對版本識別與核准 → 可查核的發行證據。
- **人與代理人的責任** — 業主驗收並授權交付。代理人查驗連結、提交與範圍。
- **工程產物與證據** — [E10](#e10) · [E14](#e14) · [E15](#e15) · [E17](#e17) · [E18](#e18) · [E19](#e19) · [E20](#e20) · [E21](#e21)
- **觀察結果** — 正式目標與其獨立 main push CI 同為 a043256。業主驗收歸屬 ec5c191。
- **已知限制** — 不同基準與歷史 T11 overlay 回答不同驗證問題。
- **企業應用（提案）** — 為每項發行主張附上修訂、實際檢出提交、環境、核准者及證據範圍。

<a id="fig-09"></a>

### F09 · 應用程式分層架構

```mermaid
flowchart TD
    HTTP["HTTP 用戶端／Kestrel 測試端"]
    subgraph HOST["單一 ASP.NET Core 主機"]
        subgraph API["API · 傳輸與組合根"]
            EP["ReleaseEndpoints"]
            ROOT["ReleaseApiHost"]
        end
        subgraph APP["Application · 用例"]
            SVC["ReleaseApplicationService"]
            PORT["IReleaseRepository"]
        end
        subgraph ADAPTER["儲存庫轉接器 · 位於 API 專案"]
            STORE["InMemoryReleaseRepository"]
        end
        subgraph DOMAIN["Domain · 生命週期規則"]
            REL["Release · 不可變快照"]
        end
        EP --> SVC
        SVC -->|建立| REL
        SVC -->|讀取或執行轉移| PORT
        PORT -->|分派至轉接器| STORE
        STORE -->|透過回呼評估目前快照| REL
        ROOT -.->|DI 將 IReleaseRepository 繫結至單例| STORE
    end
    subgraph STATIC["靜態依賴 · 專案參照"]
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

- **用途** — 區分執行階段呼叫、靜態專案依賴及啟動時的 DI 繫結。
- **架構邊界** — 單一 ASP.NET Core 主機執行分層單體。儲存庫轉接器位於 API 專案。HTTP 用戶端在應用程式邏輯邊界之外，測試工具可在同一測試程序啟動 Kestrel。
- **元件與責任** — API 端點映射 HTTP 回應。Application 服務協調用例並依賴儲存介面。Domain 的 Release 負責生命週期規則。儲存庫轉接器在同一把鎖內查找目前快照、呼叫應用服務提供的領域回呼，並寫回成功結果。
- **關係與流向語意** — 細實線表示請求期間的呼叫，包括透過儲存介面分派至實作。虛線表示 ReleaseApiHost 預設將 IReleaseRepository 註冊為主機內的單例轉接器。粗箭頭僅在靜態依賴區使用，從參照專案指向被參照專案。
- **重點** — API 同時參照 Application 與 Domain，Application 參照 Domain。HTTP 處理、儲存協調與啟動組合各自具有明確邊界。
- **證據引用** — [E05](#e05) · [E06](#e06) · [E07](#e07) · [E09](#e09)
- **投影片對應** — [S07](#s07) · [S08](#s08)

<a id="fig-10"></a>

### F10 · 證據與發行追溯

```mermaid
flowchart TD
    C["PR 候選 479c35b"]
    P["最終 PR head 7692cfb"]
    M["實際合併 019d093"]
    N["main · daea6d9"]
    A["驗收基準 ec5c191"]
    D["文件基準 58bb4c0"]
    T["發行目標 a043256"]
    J1["PR CI · 4bbb9d9"]
    J2["PR CI · 05c5ede"]
    J3["main CI · daea6d9"]
    J4["main CI · a043256"]
    H["業主驗收"]
    DH["業主核准文件"]
    R["GitHub Release／Tag v0.1.0"]
    C --> P --> M --> N --> A --> D --> T
    J1 -.->|包含 head| C
    J2 -.->|包含 head| P
    J3 -.->|測試| N
    H -.->|驗收| A
    DH -.->|核准| D
    J4 -.->|測試| T
    R -.->|指向| T
```

- **用途** — 區分 Git 祖先關係、驗證目標與有紀錄的核准。
- **架構邊界** — 從受審 PR 候選版本到正式標籤的交付序列。
- **元件與責任** — PR 工作測試 synthetic merge。main 工作測試 main SHA。業主決策引用執行與文件基準，標籤解析至發行提交。
- **關係與流向語意** — 實線依已確認的祖先關係前進，省略中間提交。虛線如標籤所示為證據、核准或標籤引用。
- **重點** — 人工驗收、PR 檢查與發行目標 CI 各自保留來源。
- **證據引用** — [E13](#e13) · [E14](#e14) · [E15](#e15) · [E16](#e16) · [E17](#e17) · [E18](#e18) · [E19](#e19) · [E20](#e20) · [E21](#e21)
- **投影片對應** — [S10](#s10) · [S11](#s11)

<a id="evidence-register"></a>

### 證據登錄表

SHA 短碼指向儲存庫中的提交，來源連結可查閱完整 SHA。帶箭頭的 PR 列採用「PR head → 實際檢出的 synthetic merge」，其他列的箭頭表示所述的版本關係。 相對連結供目前工作樹的導覽。標為固定 SHA 的連結指向歷史來源版本，其 SHA 代表紀錄所在的提交。實際驗證歸屬以各列「適用 Git SHA／checkpoint」為準。

| ID | 支持的主張 | 來源產物 | 證據分類 | 適用 Git SHA／checkpoint | 驗證範圍 | 結果 | 已知限制 | 來源連結 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| <a id="e01"></a>E01 | 儲存庫治理有明確關卡。 | AGENTS.md | 觀察證據 (Observed Evidence) | `a043256` | 檢視執行指示。 | 定義核准、限制、SDK 慣例與交接。 | 規則文字仍需執行證據。 | [AGENTS.md](../../../AGENTS.md) |
| <a id="e02"></a>E02 | 業主分別核准 Requirements、Design 與 Tasks。 | Session 001／Decision Log／Specs | 歷史紀錄 (Historical Record) | `723287d` | 初始化與核准基準。 | 意圖及 AC-01–AC-14 納入基準。T01–T12 必要，T13–T14 選配。 | 記錄對話核准。 | [001-specification-governance.md](../../../docs/ai/sessions/001-specification-governance.md) · [decision-log.md](../../../docs/ai/decision-log.md) · [tasks.md](../../../specs/001-release-approval/tasks.md) · [固定 SHA · 核准需求](https://github.com/Junwu0615/AI-Driven-SDLC/blob/723287d18e5de9db9e2235ee9be63c90baa44533/specs/001-release-approval/requirements.md) |
| <a id="e03"></a>E03 | 代理人執行核准任務，業主控制權限。 | Decision Log／Session 002 | 歷史紀錄 (Historical Record) | T01–T12 → `4381f13` | 實作推進及依賴權限。 | 有範圍的實作 checkpoint 與代理人回報。 | 執行歷程包含未提交工作。 | [002-implementation-and-validation.md](../../../docs/ai/sessions/002-implementation-and-validation.md) · [decision-log.md](../../../docs/ai/decision-log.md) |
| <a id="e04"></a>E04 | T02–T05 的 TDD 證據強度各異。 | Workflow／Session 002 | 歷史紀錄 (Historical Record) | T02–T05 → `4381f13` | 實作 checkpoint 前的本機中間執行。 | T02 編譯 Red 與 9 項 Green。T03、T04、T05 的可執行 Red → Green 分別為 16、7、9 項。 | 中間執行沒有各自的 SHA。T06–T09 Red／Green 來源不完整。 | [workflow.md](../../../docs/ai/workflow.md) · [002-implementation-and-validation.md](../../../docs/ai/sessions/002-implementation-and-validation.md) · [固定 SHA · TDD 流程紀錄](https://github.com/Junwu0615/AI-Driven-SDLC/blob/4381f130a5fb3702b4c814d05c52827cd87acf09/docs/ai/workflow.md) |
| <a id="e05"></a>E05 | AC-08 以生命週期不變量表達。 | Requirements／Design／Release.cs | 觀察證據 (Observed Evidence) | `723287d` → `a043256` | 比較規格樹及檢視聚合原始碼。 | 規格相同。聚合允許三個轉移，新快照保留識別碼。 | 靜態檢視與核准行為有別於實際測試。 | [requirements.md](../../../specs/001-release-approval/requirements.md) · [design.md](../../../specs/001-release-approval/design.md) · [Release.cs](../../../src/ReleaseFlow.Domain/Release.cs) |
| <a id="e06"></a>E06 | 發行版本包含 AC-08、AC-10 的斷言。 | xUnit 領域與 HTTP 測試 | 觀察證據 (Observed Evidence) | `a043256` | 檢視具名測試及斷言。 | 12 組領域配對、9 組禁止的 HTTP 配對、1 項有時間上限且比較 GET 的 HTTP 決策競爭測試。 | 有上限的協調無法證明在臨界區入口重疊。 | [ReleaseTransitionTests.cs](../../../tests/ReleaseFlow.Tests/ReleaseTransitionTests.cs) · [ReleaseHttpTests.cs](../../../tests/ReleaseFlow.Tests/ReleaseHttpTests.cs) · [ReleaseConcurrencyHttpTests.cs](../../../tests/ReleaseFlow.Tests/ReleaseConcurrencyHttpTests.cs) |
| <a id="e07"></a>E07 | 分層單體在受支援路徑使用程序內原子儲存。 | API／Application／儲存庫轉接器 | 觀察證據 (Observed Evidence) | `a043256` | 檢視原始碼、專案參照、依賴注入及鎖。 | 一個限界上下文、一個聚合、五個業務操作，每個主機一個預設儲存庫。 | 揮發性儲存，快照來源依賴呼叫端契約。 | [ReleaseApiHost.cs](../../../src/ReleaseFlow.Api/ReleaseApiHost.cs) · [ReleaseApplicationService.cs](../../../src/ReleaseFlow.Application/ReleaseApplicationService.cs) · [IReleaseRepository.cs](../../../src/ReleaseFlow.Application/IReleaseRepository.cs) · [InMemoryReleaseRepository.cs](../../../src/ReleaseFlow.Api/Infrastructure/InMemoryReleaseRepository.cs) |
| <a id="e08"></a>E08 | 缺少審查使條件式合併停止，獨立審查後辨識缺口。 | Sessions 002–003／獨立審查 | 歷史紀錄 (Historical Record) | `083f580` reviewed | 獨立 Codex 工作階段與兩輪審查。 | 結案時為通過但有五項低嚴重度發現。 | 第一輪重用建置輸出，第二輪僅檢視原始碼。 | [002-implementation-and-validation.md](../../../docs/ai/sessions/002-implementation-and-validation.md) · [003-independent-review.md](../../../docs/ai/sessions/003-independent-review.md) · [independent-review-report.md](../../../docs/ai/independent-review-report.md) · [固定 SHA · Session 003 歸檔](https://github.com/Junwu0615/AI-Driven-SDLC/blob/a0432560bb92846ccc6758dcde1a68c2639d51c3/docs/ai/sessions/003-independent-review.md) |
| <a id="e09"></a>E09 | 目標式檢查支持審查處置。 | Session 004／驗證報告／儲存庫測試 | 歷史紀錄 (Historical Record) | `52298b0` + local patch → `1f1cc23` → `479c35b` | 精確 checkout、本機修正、分別故障注入與業主風險決策。 | IR-01 已驗證。IR-02 已修正。IR-03 已重現並獲接受。IR-04、IR-05 已修正，偵測到 2 項注入的回歸。 | 故障注入僅在驗證 clone 執行。違反契約的呼叫端仍受 IR-03 限制。 | [004-validation-and-delivery.md](../../../docs/ai/sessions/004-validation-and-delivery.md) · [validation-report.md](../../../docs/validation/validation-report.md#session-004-local-correction-verification) · [InMemoryReleaseRepositoryTests.cs](../../../tests/ReleaseFlow.Tests/InMemoryReleaseRepositoryTests.cs) · [固定 SHA · IR-03 與修正證據](https://github.com/Junwu0615/AI-Driven-SDLC/blob/a0432560bb92846ccc6758dcde1a68c2639d51c3/docs/validation/validation-report.md#session-004-local-correction-verification) |
| <a id="e10"></a>E10 | 每項核准準則都有一個驗證映射。 | Requirements／追溯矩陣／驗證報告 | 觀察證據 (Observed Evidence) | `723287d`, evidence read at `a043256` | 比較 AC ID 並定位具名原始碼測試。 | 14/14 個 ID 在矩陣與結果表各出現一次。定位 11 支具名測試方法。 | 映射完整度無法量測測試有效性。 | [requirements.md](../../../specs/001-release-approval/requirements.md) · [traceability-matrix.md](../../../docs/validation/traceability-matrix.md) · [validation-report.md](../../../docs/validation/validation-report.md) · [固定 SHA · 發行目標的矩陣](https://github.com/Junwu0615/AI-Driven-SDLC/blob/a0432560bb92846ccc6758dcde1a68c2639d51c3/docs/validation/traceability-matrix.md) |
| <a id="e11"></a>E11 | 已執行整合、失敗傳播及 overlay 重現性驗證。 | Session 002／T09、T10、T11 紀錄 | 歷史紀錄 (Historical Record) | T07–T11 uncommitted; T11 `b37c611` + 29 files | 實際 HTTP／OpenAPI、本機 CI 模擬及以候選內容覆蓋的冷啟 clone。 | T07 重驗 400／415。T09 有 80 項測試及 12 個 smoke 請求通過。T10 各次模擬失敗皆中止。T11 有 80 項測試及 POST／GET smoke 通過。 | T11 驗證覆蓋後的候選內容，沒有精確候選提交。 | [002-implementation-and-validation.md](../../../docs/ai/sessions/002-implementation-and-validation.md) · [t09-local-verification.md](../../../docs/validation/t09-local-verification.md) · [t10-local-verification.md](../../../docs/validation/t10-local-verification.md) · [t11-checkout-verification.md](../../../docs/validation/t11-checkout-verification.md) · [固定 SHA · 歷史 overlay 紀錄](https://github.com/Junwu0615/AI-Driven-SDLC/blob/4381f130a5fb3702b4c814d05c52827cd87acf09/docs/validation/t11-checkout-verification.md) |
| <a id="e12"></a>E12 | 管線定義可執行檢查及事件篩選。 | ReleaseFlow CI YAML 與 SDK 固定設定 | 觀察證據 (Observed Evidence) | `a043256` | 檢視工作流程及 SDK 設定。 | 目標為 main 的 PR 及符合路徑條件的 main push。SDK 10.0.404、restore、Release build、xUnit。 | 工作流程設定無法證明分支有必要檢查。 | [ci.yml](../../../.github/workflows/ci.yml) · [global.json](../../../global.json) |
| <a id="e13"></a>E13 | 初次及修正前的 PR 檢查通過。 | 兩筆歷史 PR CI 工作日誌 | 觀察證據 (Observed Evidence) | `4381f13` → `e30a56a`<br>`52298b0` → `3721883` | 各工作從 PR head 對應實際檢出的 synthetic merge。 | 每次工作皆為 80 項通過、0 項失敗、0 項跳過。 | 託管測試計數各歸屬於其 synthetic merge 執行。 | [CI 工作 144855307075](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47277675930/job/144855307075) · [CI 工作 144886973527](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47287302449/job/144886973527) |
| <a id="e14"></a>E14 | AC-14 在已發布的候選版本通過。 | Session 004 精確 checkout | 歷史紀錄 (Historical Record) | `479c35b` | 全新 GitHub clone、空快取與輸出、WSL2、既有固定版 Linux SDK。 | SDK 10.0.404，警告與錯誤各 0，81 項通過、失敗與跳過各 0，OpenAPI 200、POST 201、GET 200 一致、第二個程序 404。 | 候選版本的驗證程序依賴可用的 SDK 與 NuGet.org。 | [validation-report.md](../../../docs/validation/validation-report.md#session-004-published-candidate-and-delivery-gate) · [004-validation-and-delivery.md](../../../docs/ai/sessions/004-validation-and-delivery.md) · [固定 SHA · 精確候選版本 checkout](https://github.com/Junwu0615/AI-Driven-SDLC/blob/7692cfb0446f375c61e4077bbaebfc5db58d309a/docs/validation/validation-report.md#session-004-published-candidate-and-delivery-gate) |
| <a id="e15"></a>E15 | 兩筆合併前 PR 檢查均成功。 | 候選及最終 PR CI 工作日誌 | 觀察證據 (Observed Evidence) | `479c35b` → `4bbb9d9`<br>`7692cfb` → `05c5ede` | 各工作從 PR head 對應實際檢出的 synthetic merge。 | 兩筆均記錄 SDK 10.0.404、0 建置警告／錯誤、81 項通過、0 項失敗、0 項跳過。 | 實際合併為 `019d093`，兩筆工作各在不同提交執行。 | [CI 工作 144902039273](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47291897397/job/144902039273) · [CI 工作 144903784758](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47292429854/job/144903784758) |
| <a id="e16"></a>E16 | 合併後一次 main push 通過 CI。 | main push CI 工作日誌 | 觀察證據 (Observed Evidence) | `daea6d9` | 實際檢出工作流程更新提交。 | SDK 10.0.404、0 建置警告／錯誤、81 項通過、0 項失敗、0 項跳過。 | 適用於此次 main 修訂。 | [CI 工作 144961528400](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47309682442/job/144961528400) |
| <a id="e17"></a>E17 | 業主正式核准已展示的行為。 | Session 006／雙語展示手冊 | 歷史紀錄 (Historical Record) | `ec5c191` | 業主於 2026-12-05 執行 Bash／curl 驗收。 | 20/20 項業務 HTTP 操作符合預期，OpenAPI 200 且有 5/5 項操作，停止後 curl 7。 | 業主執行未提供精確建置／測試計數、實際 404／415、確認伺服器重疊或殘留程序及暫存檔檢查。 | [006-human-acceptance-and-demo-preparation.md](../../../docs/ai/sessions/006-human-acceptance-and-demo-preparation.md#9-verification-and-evidence) · [README.md](../../../docs/demo/README.md) · [README.md](../../../docs/zh-TW/demo/README.md) · [固定 SHA · 業主驗收紀錄](https://github.com/Junwu0615/AI-Driven-SDLC/blob/a0432560bb92846ccc6758dcde1a68c2639d51c3/docs/ai/sessions/006-human-acceptance-and-demo-preparation.md#9-verification-and-evidence) |
| <a id="e18"></a>E18 | 業主另行核准最終雙語文件。 | Session 006 | 歷史紀錄 (Historical Record) | `58bb4c0` | 結案前審查文件。 | 已核准文件基準。 | 核准範圍限於文件。 | [006-human-acceptance-and-demo-preparation.md](../../../docs/ai/sessions/006-human-acceptance-and-demo-preparation.md#5-human-decisions-and-approvals) · [固定 SHA · 文件核准紀錄](https://github.com/Junwu0615/AI-Driven-SDLC/blob/a0432560bb92846ccc6758dcde1a68c2639d51c3/docs/ai/sessions/006-human-acceptance-and-demo-preparation.md#5-human-decisions-and-approvals) |
| <a id="e19"></a>E19 | 最終 PR head 經實際合併提交進入 main。 | PR #1／Git 中繼資料 | 觀察證據 (Observed Evidence) | `7692cfb` → `019d093` | PR 中繼資料、Git 父提交與正式 review 清單。 | 從 `7692cfb` 於 `019d093` 合併。正式 review 清單為空。 | Session 004 另記錄業主授權及結案時的保護狀態。 | [PR #1](https://github.com/Junwu0615/AI-Driven-SDLC/pull/1) · [合併提交](https://github.com/Junwu0615/AI-Driven-SDLC/commit/019d09315bc7373e75cfd04f488eecb91a4ff50c) · [004-validation-and-delivery.md](../../../docs/ai/sessions/004-validation-and-delivery.md) |
| <a id="e20"></a>E20 | 發行目標有獨立且成功的 CI 執行。 | 發行目標的 main push CI 工作日誌 | 觀察證據 (Observed Evidence) | `a0432560bb92846ccc6758dcde1a68c2639d51c3` | main push 工作檢出與發行目標完全相同的 SHA。 | SDK 10.0.404，Release build 0 警告、0 錯誤，xUnit 81 項通過、0 項失敗、0 項跳過。 | 與 `ec5c191` 的業主驗收分開。零失敗與跳過適用於本次執行。 | [CI 工作 145671357428](https://github.com/Junwu0615/AI-Driven-SDLC/actions/runs/47519152651/job/145671357428) |
| <a id="e21"></a>E21 | 正式發行已發布，原始碼目標已核對。 | GitHub Release／附註標籤／Git 差異 | 觀察證據 (Observed Evidence) | `v0.1.0` → `a0432560bb92846ccc6758dcde1a68c2639d51c3` | 正式 Release、本機與遠端解析的標籤及與驗收基準的差異。 | 於台北時間 2026-12-05 20:24 正式發布。`ec5c191` → `a043256` 僅文件有異動。 | 發行中繼資料確立發布及原始碼識別。部署在展示範圍之外。 | [GitHub Release](https://github.com/Junwu0615/AI-Driven-SDLC/releases/tag/v0.1.0) · [版本比較](https://github.com/Junwu0615/AI-Driven-SDLC/compare/ec5c191...a043256) |
| <a id="e22"></a>E22 | 歸檔保存 checkpoint 決策及可執行交接。 | 工作階段索引／範本／發行草案 | 歷史紀錄 (Historical Record) | Sessions 001–006 through `a043256` | 歷史上下文與發布交接。 | Session 006 與草案保存 `ec5c191` 的發布前提案。 | 現行發布狀態以 E21 核對。 | [README.md](../../../docs/ai/sessions/README.md) · [TEMPLATE.md](../../../docs/ai/sessions/TEMPLATE.md) · [v0.1.0.md](../../../docs/release-notes/v0.1.0.md) |
| <a id="e23"></a>E23 | 部分檢查確實改變決策並揭露假設。 | 工程回顧 | 回顧評估 (Retrospective Assessment) | Assessment snapshot `daea6d9`; release evidence later in E21 | 解讀截至 Session 005 的證據。 | 以質性方式記錄具體成果、挫折及恢復成本。 | 沒有受控的時間、成本或生產力基線。回顧的發布狀態反映當時現況。 | [retrospective-report.md](../../../docs/ai/retrospective-report.md) · [固定 SHA · 封存回顧](https://github.com/Junwu0615/AI-Driven-SDLC/blob/ec5c1915db9d64dc109cfecfbe086199e1b0047c/docs/ai/retrospective-report.md) |
| <a id="e24"></a>E24 | 原型提供企業延伸假設。 | 企業適用性規劃 | 企業應用提案 (Proposed Enterprise Application) | — | 第 X 章規劃，參考 E07、E09、E14 與 E23。 | 強化控制與量測成果的候選提案。 | 需要另行設計、授權、實作與驗證。 | [第 X 章](#sec-10) |

<a id="sec-10"></a>

## X. 所學、限制與企業適用性

回顧指出兩項有具體效果的做法。交付在獨立審查紀錄齊備前停止，目標式故障注入則證明強化斷言能偵測兩種特定回歸。相較於 T11 初次 overlay，後續以精確 SHA 驗證讓 checkout 結果更容易稽核。紀錄也顯示 WSL 權限、重試及跨文件核對帶來操作摩擦。現有證據沒有耗時對照、成本基線或正式營運紀錄。 [E08](#e08) · [E09](#e09) · [E11](#e11) · [E14](#e14) · [E23](#e23)

分層單體在主機內使用揮發性儲存與一把鎖。已展示的行為涵蓋受支援的 HTTP 命令，包括受測條件下的 AC-10 結果。IR-03、跨實例一致性、持久性、使用者識別、授權、可歸責稽核歷程與營運就緒仍有範圍限制。此發行版沒有 Azure、MCP、CD 與正式部署的實作證據。 [E07](#e07) · [E09](#e09) · [E17](#e17) · [E21](#e21)

| 企業應用提案 | 可供參考的原型觀察 | 採用前需要的證據 |
| --- | --- | --- |
| 版本化規格、必要檢查與職責分離 | 對話核准控制工作，CI 提供獨立技術訊號。 | 已強制執行的設定、可歸責核准，以及失敗與例外路徑演練。 |
| 以候選版本為單位的證據包 | PR 檢查、全新檢出、業主驗收與 Release 在各自版本回答不同問題。 | 建置輸入、產物與核准的來源證明，以及留存與重演程序。 |
| 持久且可歸責的決策流程 | 聚合及單程序鎖保護受支援的原型路徑。IR-03 揭露信任邊界。 | 持久歷程、授權決策者、儲存並行保證與跨實例復原測試。 |
| 量測工程效能 | 審查與測試敏感度帶來具體可觀察的改善。 | 可比較的投入基線，及預先定義的品質、時間、重工與審查成本指標。 |

以上四列均為企業應用提案。 [E23](#e23) · [E24](#e24)

<a id="presentation-mapping"></a>

### 12 頁簡報內容映射

簡報主題為 **AI-Driven SDLC — Architecture & Engineering Operating Model**。投影片以英文為主，版面 16:9，以架構或工程關係圖為主視覺。內容比重約 T1 75%、T2 17%、T3 8%，用於引導敘事重心。將圖表語意重構為適合投影的版面，投影片可另外繪製。

<a id="s01"></a>

#### S01 · 專案定位

- **核心訊息** — 本專案透過可執行的參考實作研究 AI-Driven SDLC。
- **主視覺** — 三層目標階層。
- **關鍵元件與關係** — T1 目標 → T2 流程 → T3 貼近目標職缺的工具。
- **支持證據** — [E02](#e02) · [E23](#e23)
- **來源章節與圖號** — [第 1 章](#sec-01) · [F01](#fig-01)
- **建議視覺層級** — T1 佔最大區塊，技術名稱集中一行。
- **必要限制** — 兩日為計畫。無工時或生產力量測。

<a id="s02"></a>

#### S02 · 方法論架構

- **核心訊息** — AC-08 展示同一條終態規則如何連結授權、工程回饋與交付證據。
- **主視覺** — F02 五個概念層級，標亮 AC-08 與 IR-03 的證據路徑。
- **關鍵元件與關係** — 業主核准終態規則，規格與決策紀錄提供上下文。代理人在 Release 中實作規則，測試驗證 HTTP 409。獨立審查將 IR-03 送回業主裁決，驗收與 CI 結果綁定各自版本。
- **支持證據** — [E02](#e02) · [E05](#e05) · [E06](#e06) · [E09](#e09) · [E17](#e17) · [E20](#e20) · [E21](#e21)
- **來源章節與圖號** — [第 II 章導讀](#executive-walkthrough) · [F02](#fig-02)
- **建議視覺層級** — 以終態規則的路徑為主，淡化其他連線。突出從 IR-03 回到業主的決策箭頭。
- **必要限制** — 五個層級是概念分組。人工驗收與 CI 測試各有版本，工作可回饋修正。

<a id="s03"></a>

#### S03 · 上下文工程

- **核心訊息** — 代理人恢復授權依據並核對現況後才續作。
- **主視覺** — 上下文來源輸入續作決策的圖。
- **關鍵元件與關係** — AGENTS、Specs、Decision Log、歸檔供核對。Git、CI、Release 提供現況查驗。
- **支持證據** — [E01](#e01) · [E02](#e02) · [E17](#e17) · [E21](#e21) · [E22](#e22)
- **來源章節與圖號** — [第 3 章](#sec-03) · [F03](#fig-03) · [F08](#fig-08)
- **建議視覺層級** — 區分權威及歷史來源，凸顯核對節點。
- **必要限制** — 發布前歸檔及草案保留已由正式發布取代的提案。

<a id="s04"></a>

#### S04 · SDLC 執行模型

- **核心訊息** — 各工作階段在特定 checkpoint 結案，交接以驗證開頭。
- **主視覺** — Session 001–006 時間帶，終點為正式發布。
- **關鍵元件與關係** — 001 規格、002 實作、003 審查、004 驗證與合併、005 回顧、006 驗收與文件，之後為 v0.1.0。
- **支持證據** — [E02](#e02) · [E03](#e03) · [E08](#e08) · [E09](#e09) · [E17](#e17) · [E21](#e21) · [E22](#e22) · [E23](#e23)
- **來源章節與圖號** — [第 3 章](#sec-03) · [第 7 章](#sec-07) · [第 9 章](#sec-09) · [F08](#fig-08) · [F10](#fig-10)
- **建議視覺層級** — 每階段一個里程碑，清楚標出缺少審查的停止點。
- **必要限制** — 工作階段 checkpoint 保存歷史狀態。階段內可反覆迭代。

<a id="s05"></a>

#### S05 · 人工治理

- **核心訊息** — 業主授權在自動化執行中控制工作、合併與驗收。
- **主視覺** — 業主、代理人、審查者與 CI 泳道。
- **關鍵元件與關係** — 核准開啟工作。缺審查時合併停止。審查處置與業主接受風險使工作推進。
- **支持證據** — [E03](#e03) · [E08](#e08) · [E09](#e09) · [E17](#e17) · [E19](#e19)
- **來源章節與圖號** — [第 7 章](#sec-07) · [第 8 章](#sec-08) · [F06](#fig-06) · [F07](#fig-07)
- **建議視覺層級** — 以固定識別呈現明確核准，為 Session 002 放置停止標記。
- **必要限制** — 對話治理。正式 PR review 清單為空，Session 004 記錄無適用保護。

<a id="s06"></a>

#### S06 · SDD／DDD／TDD 整合

- **核心訊息** — AC-08 的禁止狀態轉移證明業務規格如何轉成可測試的領域規則。
- **主視覺** — 用同一個例子貫穿互相連結的 SDD／DDD／TDD。Rejected 再次 Submit 時回傳 HTTP 409，後續 GET 仍顯示原駁回快照。
- **關鍵元件與關係** — SDD 要求無效命令保留狀態。DDD 由 Release 回傳 InvalidState。TDD 在 T03 以 stub 失敗引導轉移實作，後續 HTTP 檢查確認 409 與快照保留。
- **支持證據** — [E02](#e02) · [E04](#e04) · [E05](#e05) · [E06](#e06) · [E10](#e10) · [E17](#e17)
- **來源章節與圖號** — [第 II 章導讀](#executive-walkthrough) · [第 IX 章案例映射](#case-walkthrough) · [F04](#fig-04) · [F05](#fig-05)
- **建議視覺層級** — 將 Rejected 再送審的命令與不變的 GET 並排，讓 T03 Red／Green 成為旁邊的驗證註記。
- **必要限制** — T03 的 16 項 Red／Green 屬整套轉移與駁回驗證。T06–T09 缺少完整 Red／Green 紀錄。

<a id="s07"></a>

#### S07 · 應用架構

- **核心訊息** — 單一主機分隔傳輸、編排、領域規則與儲存。
- **主視覺** — 具主機邊界的分層單體元件圖。
- **關鍵元件與關係** — 端點 → 服務 → 介面，轉接器按主機繫結，Release 管理不變量。
- **支持證據** — [E05](#e05) · [E07](#e07)
- **來源章節與圖號** — [第 5 章](#sec-05) · [F09](#fig-09)
- **建議視覺層級** — 分組 API、Application、Domain，區分組合與依賴及執行呼叫。
- **必要限制** — 儲存限於程序且為揮發性。

<a id="s08"></a>

#### S08 · 領域模型

- **核心訊息** — 不可變聚合控制有效轉移，原子發布解決競爭決策。
- **主視覺** — 四狀態圖搭配短決策競爭時序。
- **關鍵元件與關係** — Draft、PendingApproval、兩種終態、拒絕原因、一把鎖與一致的 GET。
- **支持證據** — [E05](#e05) · [E06](#e06) · [E07](#e07) · [E09](#e09) · [E17](#e17)
- **來源章節與圖號** — [第 5 章](#sec-05) · [第 9 章](#sec-09) · [F04](#fig-04) · [F09](#fig-09)
- **建議視覺層級** — 凸顯終態並標註儲存庫的原子邊界。
- **必要限制** — 任一方可能勝出。IR-03 限制內部回呼快照來源。未主張伺服器端確實重疊。

**四狀態圖繪製藍圖（AC-08）**。由左至右放置 Draft、PendingApproval，右側分成 Approved 與 Rejected 兩個終態。建立產生 Draft。只畫三條成功轉移：Draft 經 Submit 進入 PendingApproval，PendingApproval 經 Approve 進入 Approved，或經帶非空白原因的 Reject 進入 Rejected。在終態下方用「Rejected 再送審 → HTTP 409 → GET 維持原快照」註記禁止轉移，避免以自迴圈暗示命令成功。 [E05](#e05) · [E06](#e06) · [E17](#e17)

**競爭決策時序繪製藍圖（AC-10）**。泳道由左至右為核准請求、駁回請求、API／Application、Repository Adapter、Release。從 PendingApproval 開始。兩個請求各自送出命令，使用兩個依序進入的鎖區塊表達相同儲存庫的互斥。第一個區塊讀取目前快照、執行領域命令、寫回終態，回傳 HTTP 200。第二個區塊讀到新終態，領域操作拒絕且無寫回，回傳 HTTP 409。最後由用戶端 GET 比較勝方回應。上方狀態圖為主，時序置於下方，標示為核准勝出的一個示例。任一方可勝出，起始訊號可協調測試請求，伺服器是否重疊沒有實測證據。IR-03 放在鎖區塊外側註腳，限定為內部回呼違反契約。 [E06](#e06) · [E07](#e07) · [E09](#e09) · [E17](#e17)


<a id="s09"></a>

#### S09 · 自動化品質關卡

- **核心訊息** — 可執行關卡提供與實際檢查版本綁定的可重現證據。
- **主視覺** — 帶有 clean checkout 支線的 CI 管線圖。
- **關鍵元件與關係** — 選 SDK → restore → Release build → xUnit，另有 AC-14 checkout 與 smoke。
- **支持證據** — [E11](#e11) · [E12](#e12) · [E14](#e14) · [E20](#e20)
- **來源章節與圖號** — [第 8 章](#sec-08) · [第 9 章](#sec-09) · [F07](#fig-07) · [F10](#fig-10)
- **建議視覺層級** — 命令與執行 SHA 在同一路徑上。clean checkout 與 CI 並列。
- **必要限制** — T10 失敗模擬於本機執行。工作流程提供檢查，由業主授權合併。

<a id="s10"></a>

#### S10 · 證據追溯

- **核心訊息** — 每項交付主張依其核准、驗證或 Git 身分追溯。
- **主視覺** — 獨立標記 CI 與核准連線的版本圖。
- **關鍵元件與關係** — PR head、synthetic merge、實際合併、驗收基準、文件基準、發行目標及獨立 main push CI。
- **支持證據** — [E10](#e10) · [E13](#e13) · [E14](#e14) · [E15](#e15) · [E16](#e16) · [E17](#e17) · [E18](#e18) · [E19](#e19) · [E20](#e20) · [E21](#e21)
- **來源章節與圖號** — [第 9 章](#sec-09) · [F04](#fig-04) · [F10](#fig-10)
- **建議視覺層級** — 以不同線型表示祖先與證據，分別凸顯 `ec5c191` 及 `a043256`。
- **必要限制** — PR 工作結果歸屬各 synthetic merge。業主驗收與發行目標 CI 各有結果。

<a id="s11"></a>

#### S11 · 工程成果

- **核心訊息** — 有明確範圍的檢查展示追溯與審查如何加強證據。
- **主視覺** — 三張證據卡，每項數據各標來源及範圍。
- **關鍵元件與關係** — 14/14 準則已映射、20/20 業主業務請求符合預期、偵測 2 項注入的回歸。
- **支持證據** — [E09](#e09) · [E10](#e10) · [E17](#e17) · [E20](#e20) · [E23](#e23)
- **來源章節與圖號** — [第 8 章](#sec-08) · [第 9 章](#sec-09) · [第 10 章](#sec-10) · [F07](#fig-07) · [F10](#fig-10)
- **建議視覺層級** — 每張卡標示數量、範圍及證據 ID。需要時以獨立註腳呈現發行目標 CI。
- **必要限制** — 數字量測不同活動，無法推得生產力或正式環境就緒度。

<a id="s12"></a>

#### S12 · 企業適用性與限制

- **核心訊息** — 工程做法可沿用，企業控制需另行驗證。
- **主視覺** — 證據到提案的關係矩陣。
- **關鍵元件與關係** — 版本化契約、證據包、獨立審查、持久及授權流程、營運量測。
- **支持證據** — [E07](#e07) · [E09](#e09) · [E14](#e14) · [E23](#e23) · [E24](#e24)
- **來源章節與圖號** — [第 8 章](#sec-08) · [第 10 章](#sec-10) · [F07](#fig-07) · [F09](#fig-09) · [F10](#fig-10)
- **建議視覺層級** — 以觀察到的做法、現有邊界、擬議控制作三欄。
- **必要限制** — 身分、持久性、稽核、Azure、MCP、CD 與正式部署均超出已展示能力。
