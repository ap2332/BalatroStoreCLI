# Balatro Store CLI · 한국어

[English](README.md) · [ZIP](https://github.com/ap2332/BalatroStoreCLI/releases/latest)

Microsoft Store용 Balatro 외부 제어 도구입니다. AI 생성 콘텐츠가 포함되어 있습니다.

게임을 실행하고 16:9 화면을 가리지 마세요. 앞면이 보이는 일반 카드 8장을 왼쪽부터 1~8로 셉니다.

순서대로 감지, 캡처, 선택 확인, 선택, 제출, 버리기입니다. 마지막 두 명령은 즉시 실행되며 실전에서 검증되지 않았습니다. Esc를 길게 눌러 멈춥니다.

```powershell
.\bal.exe status
.\bal.exe shot table.png
.\bal.exe inspect
.\bal.exe select 1,3,4,5,8
.\bal.exe play 1,3,4,5,8 next.png
.\bal.exe discard 2,6
```

Windows x64 · .NET Framework 4.8 · MIT-0 / 0BSD / CC0-1.0
