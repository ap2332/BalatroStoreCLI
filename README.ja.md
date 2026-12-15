# Balatro Store CLI · 日本語

[English](README.md) · [ZIP](https://github.com/ap2332/BalatroStoreCLI/releases/latest)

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
