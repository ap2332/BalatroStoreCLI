# Balatro Store CLI · 日本語

[English](README.md) · [ZIP](https://github.com/ap2332/balatro_xgp_aiagent_cli/releases/latest)

## [0.5.1 · ViGEmBus](README.md#background-gamepad-mode)

バックグラウンド操作には仮想ゲームパッドを使います。ゲームを最小化しないでください。

    .\Get-Client.ps1
    .\Start-Background.ps1
    .\bal.exe --background json

コマンド間でコントローラーを共有し、5 分間操作がないと切断します。pad-status で残り時間を確認し、pad-connect で延長、pad-disconnect で即時切断できます。

[Agent CLI · JSONL](AGENT-GUIDE.md)

    .\bal.exe schema

## Live

直接コマンドはゲームのメモリを読み取ります。state はセーブデータを参照します。JSON では source に live を指定し、対応する revision を使います。

```powershell
$s = .\bal.exe live | ConvertFrom-Json
$s | Select-Object phase, ante, round, score, target, hands_left, read_ms
$s.hand | Format-Table index, card, suit, highlighted
@{ op="state"; source="live" } | ConvertTo-Json -Compress | .\bal.exe json
```

## WGS
WGS のセーブデータを読み取ります。AI 生成コンテンツを含みます。保存内容には遅延があり、現在の選択は取得できません。

ショップ更新のプレビューです。保存内容がゲームと一致し、16:9 画面全体が見える場合のみ execute を有効にしてください。直接コマンドは即時実行されます。再試行前に状態を確認してください。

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
