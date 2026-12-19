# Balatro Store CLI · 한국어

[English](README.md) · [ZIP](https://github.com/ap2332/BalatroStoreCLI/releases/latest)

## [0.4.0 · ViGEmBus](README.md#background-gamepad-mode)

백그라운드 모드는 가상 게임패드를 사용합니다. 게임을 최소화하지 마세요.

    .\Get-Client.ps1
    .\Start-Background.ps1
    .\bal.exe --background json

## Live

직접 명령은 게임 메모리를 읽습니다. state는 저장 데이터를 읽습니다. JSON에서 source를 live로 지정하고 해당 revision을 사용하세요.

```powershell
$s = .\bal.exe live | ConvertFrom-Json
$s | Select-Object phase, ante, round, score, target, hands_left, read_ms
$s.hand | Format-Table index, card, suit, highlighted
@{ op="state"; source="live" } | ConvertTo-Json -Compress | .\bal.exe json
```

## WGS
WGS 저장 데이터를 읽습니다. AI 생성 콘텐츠가 포함되어 있습니다. 저장이 지연될 수 있으며 현재 선택은 표시되지 않습니다.

상점 갱신 미리보기입니다. 저장 상태가 일치하고 16:9 창이 모두 보일 때만 execute를 켜세요. 직접 명령은 즉시 실행됩니다. 재시도 전에 상태를 확인하세요.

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
