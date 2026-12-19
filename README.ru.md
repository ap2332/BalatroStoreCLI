# Balatro Store CLI · Русский

[English](README.md) · [ZIP](https://github.com/ap2332/balatro_xgp_aiagent_cli/releases/latest)

## [0.5.1 · ViGEmBus](README.md#background-gamepad-mode)

В фоновом режиме используется виртуальный геймпад. Не сворачивайте игру.

    .\Get-Client.ps1
    .\Start-Background.ps1
    .\bal.exe --background json

Общий контроллер отключается через 5 минут бездействия. pad-status показывает оставшееся время, pad-connect сбрасывает таймер, pad-disconnect отключает устройство сразу.

[Agent CLI · JSONL](AGENT-GUIDE.md)

    .\bal.exe schema

## Live

Прямые команды читают память игры. state читает сохранение. Для JSON используйте источник live и соответствующую ревизию.

```powershell
$s = .\bal.exe live | ConvertFrom-Json
$s | Select-Object phase, ante, round, score, target, hands_left, read_ms
$s.hand | Format-Table index, card, suit, highlighted
@{ op="state"; source="live" } | ConvertTo-Json -Compress | .\bal.exe json
```

## WGS
Читает сохранения WGS. Содержит материалы, созданные ИИ. Данные могут отставать и не показывают текущее выделение.

Предпросмотр обновления магазина. Включайте execute только при совпадении состояния и видимом окне 16:9. Прямые команды выполняются сразу. Проверяйте результат перед повтором.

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
