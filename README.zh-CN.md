# Balatro Store CLI · 简体中文

[English](README.md) · [ZIP](https://github.com/ap2332/BalatroStoreCLI/releases/latest)

商店版 Balatro 外部控制工具，含 AI 生成内容。

先启动游戏，保持 16:9 窗口完整可见。仅支持八张标准明牌，从左到右编号 1 到 8。

依次为检测、截图、查看选择、选牌、出牌和弃牌。后两项立即执行，未经实战验证。按住 Esc 中止。

```powershell
.\bal.exe status
.\bal.exe shot table.png
.\bal.exe inspect
.\bal.exe select 1,3,4,5,8
.\bal.exe play 1,3,4,5,8 next.png
.\bal.exe discard 2,6
```

Windows x64 · .NET Framework 4.8 · MIT-0 / 0BSD / CC0-1.0
