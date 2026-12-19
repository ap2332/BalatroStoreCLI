# Balatro Store CLI · 繁體中文

[English](README.md) · [ZIP](https://github.com/ap2332/balatro_xgp_aiagent_cli/releases/latest)

## [0.5.1 · ViGEmBus](README.md#background-gamepad-mode)

背景手把模式可讓你繼續使用滑鼠。先安裝用戶端，遊戲關閉時再執行啟動器。它會暫設使用者環境變數並還原。需安裝已停止維護的 ViGEmBus 驅動，其他程式也可能收到手把輸入。請不要最小化遊戲。已在背景實測選牌、取消、出牌及棄牌。

    .\Get-Client.ps1
    .\Start-Background.ps1
    .\bal.exe --background json

跨指令共用同一支手把。最後一次手把操作後閒置 5 分鐘會自動斷線。pad-status 查看倒數，不延長連線。pad-connect 重設倒數，pad-disconnect 立即斷線。

[Agent CLI · JSONL](AGENT-GUIDE.md)

    .\bal.exe schema

## Live

即時模式會唯讀遊戲記憶體，直接操作指令預設使用此模式。state 仍讀取存檔。JSON 操作請指定 source 為 live，並使用 live 回傳的 revision。live_changed 代表狀態已變動，請檢查結果再繼續。

```powershell
$s = .\bal.exe live | ConvertFrom-Json
$s | Select-Object phase, ante, round, score, target, hands_left, read_ms
$s.hand | Format-Table index, card, suit, highlighted
@{ op="state"; source="live" } | ConvertTo-Json -Compress | .\bal.exe json
```

## WGS
直接讀取 Microsoft Store 的 WGS 存檔，含 AI 生成內容。state 顯示最新存檔，runs 列出各局，full 包含全部原始欄位。資料可能落後畫面，無法得知當下選牌。

以下僅預覽重新整理商店的操作，適用於商店存檔。只有在遊戲與存檔一致、16:9 視窗完整可見時才設定 execute 為 true。直接下達出牌等簡短指令會立即執行。逾時請勿直接重試。

```powershell
.\bal.exe runs
$s = .\bal.exe state | ConvertFrom-Json
$s | Select-Object phase, ante, round, money, revision
$s.hand | Format-Table index, card, rank, suit
$s.shop | Format-Table index, name, cost
@{ op="reroll"; revision=$s.revision; execute=$false } |
  ConvertTo-Json -Compress | .\bal.exe json
```

[JSON API](README.md#interface) · Windows x64 · .NET Framework 4.8 · MIT-0 / 0BSD / CC0-1.0
