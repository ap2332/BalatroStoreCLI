# Balatro Store CLI · 简体中文

[English](README.md) · [ZIP](https://github.com/ap2332/balatro_xgp_aiagent_cli/releases/latest)

## [0.5.1 · ViGEmBus](README.md#background-gamepad-mode)

后台模式使用虚拟手柄。请勿最小化游戏。

    .\Get-Client.ps1
    .\Start-Background.ps1
    .\bal.exe --background json

多条命令共用同一个手柄。闲置 5 分钟后自动断开。pad-status 查询剩余时间，pad-connect 重置倒计时，pad-disconnect 立即断开。

[Agent CLI · JSONL](AGENT-GUIDE.md)

    .\bal.exe schema

## Live

实时模式只读游戏内存，直接操作指令默认使用此模式。state 仍读取存档。JSON 操作请指定 source 为 live，并使用对应的 revision。

```powershell
$s = .\bal.exe live | ConvertFrom-Json
$s | Select-Object phase, ante, round, score, target, hands_left, read_ms
$s.hand | Format-Table index, card, suit, highlighted
@{ op="state"; source="live" } | ConvertTo-Json -Compress | .\bal.exe json
```

## WGS
直接读取 Microsoft Store WGS 存档，含 AI 生成内容。state 显示最新存档，runs 列出各局，full 返回原始字段。存档可能落后于画面，无法读取当前选牌。

以下预览商店刷新。仅当游戏与存档一致且 16:9 窗口完整可见时才将 execute 设为 true。直接操作命令会立即执行。超时请勿盲目重试。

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
