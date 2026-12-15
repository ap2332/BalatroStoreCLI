# Balatro Store CLI · 日本語

[English](README.md) · [ZIP](https://github.com/ap2332/BalatroStoreCLI/releases/latest)

Microsoft Store 版 Balatro の外部操作ツールです。AI 生成コンテンツを含みます。

ゲームを起動し、16:9 の画面全体を表示します。表向きの通常カード8枚を左から1〜8と数えます。

順に検出、撮影、選択確認、選択、プレイ、捨て札です。最後の2つは即時実行され、実戦では未検証です。Esc 長押しで停止します。

```powershell
.\bal.exe status
.\bal.exe shot table.png
.\bal.exe inspect
.\bal.exe select 1,3,4,5,8
.\bal.exe play 1,3,4,5,8 next.png
.\bal.exe discard 2,6
```

Windows x64 · .NET Framework 4.8 · MIT-0 / 0BSD / CC0-1.0
