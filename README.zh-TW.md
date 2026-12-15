# Balatro Store CLI · 繁體中文

[English](README.md) · [ZIP](https://github.com/ap2332/BalatroStoreCLI/releases/latest)

商店版 Balatro 的外部控制工具，含 AI 生成內容。

先開啟遊戲，保持 16:9 視窗完整可見。僅支援八張標準明牌，從左至右編號 1 到 8。

依序為偵測、截圖、查看選牌、選牌、出牌與棄牌。後兩項會立即操作，尚未實局驗證。按住 Esc 中止。

```powershell
.\bal.exe status
.\bal.exe shot table.png
.\bal.exe inspect
.\bal.exe select 1,3,4,5,8
.\bal.exe play 1,3,4,5,8 next.png
.\bal.exe discard 2,6
```

Windows x64 · .NET Framework 4.8 · MIT-0 / 0BSD / CC0-1.0
