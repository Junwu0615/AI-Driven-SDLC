### 確認結構樹 (排除部分資料)
tree -a -I '.git|.dotnet|.dotnet-home|.nuget'

### 精簡檢視工作區檔案變更與目前分支追蹤狀態
git status --short --branch

### 檢視最近 5 筆精簡版提交紀錄
git log --oneline -5

### 列出所有已被 Git 追蹤的檔案清單
git ls-files

### 確認目前分支與修改內容
git branch --show-current
git diff -- docs/prompts/close-session.md

### 確認沒有其他已暫存的檔案
git diff --cached --name-only

### 僅暫存指定文件
git add -- docs/prompts/close-session.md

### 確認本次提交內容
git diff --cached

### 獨立提交
git commit -m "docs: refine session closure prompt"

### 推送至既有功能分支
git push origin feat/release-approval

### 確認最終狀態
git status