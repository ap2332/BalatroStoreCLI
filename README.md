# Balatro Store CLI

[繁體中文](README.zh-TW.md) · [简体中文](README.zh-CN.md) · [Español](README.es.md) · [Deutsch](README.de.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Français](README.fr.md) · [Português](README.pt.md) · [Русский](README.ru.md) · [Italiano](README.it.md) · [Nederlands](README.nl.md)

Control Microsoft Store Balatro with one command per hand. This experimental external CLI uses screen pixels and mouse input. It leaves the game files and save format alone. Created by ap2332 and Codex with AI-generated content.

## Quick start

Extract the [release ZIP](https://github.com/ap2332/BalatroStoreCLI/releases/latest) on Windows x64 with .NET Framework 4.8. Open the game, then run individual examples in PowerShell from the extracted folder. Keep the entire 16:9 game visible at 960×540 or higher without overlays.

**Play and discard act immediately.** First try select and check the raised cards. Only use hand commands with eight ordinary face-up cards, numbered 1–8 from the left. Specify the complete desired selection of up to five cards. Hold Esc to stop between clicks. Avoid touching the mouse during a command.

```powershell
.\bal.exe status
.\bal.exe shot table.png
.\bal.exe inspect
.\bal.exe select 1,3,4,5,8
.\bal.exe play 1,3,4,5,8 next.png
.\bal.exe discard 2,6
```

Inspect reports raised positions as JSON. Read ranks and suits from the screenshot yourself. Click and hover accept coordinates on a normalized 1920×1080 image, e.g. `bal hover 690 365`. Raw clicks bypass card checks. Append a new PNG filename to capture the result. Animations may still be running. Screenshots can include overlays, so keep them private.

## Verification

Store package detection and title screen capture tested on package 1.0.5.0. Selection detection passed 256 synthetic cases. Live hand submission remains unverified. A failed command may have partially changed the selection or sent input before a screenshot failed. Check the screen before retrying.

Build with `build.cmd` and run `bal test` offline. Choose [MIT-0](LICENSE-mit-0.md), [0BSD](LICENSE-0bsd.md) or [CC0](LICENSE-cc0.md). No game assets included.
