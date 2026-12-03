### A.　確認目前位於專案根目錄
```
cd ~/github_backup/AI-Driven-SDLC
```

### B.　下載官方安裝腳本
```
mkdir -p .dotnet

curl -fsSL https://dot.net/v1/dotnet-install.sh \
    -o .dotnet/dotnet-install.sh
```

### C.　安裝 .NET 10 SDK
```
bash .dotnet/dotnet-install.sh \
    --channel 10.0 \
    --quality GA \
    --architecture x64 \
    --install-dir "$PWD/.dotnet" \
    --no-path
```

### D.　驗證安裝結果
```
./.dotnet/dotnet --info
```