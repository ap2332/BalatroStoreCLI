# Balatro Store CLI · Español

[English](README.md) · [ZIP](https://github.com/ap2332/balatro_xgp_aiagent_cli/releases/latest)

## [0.5.1 · ViGEmBus](README.md#background-gamepad-mode)

El modo en segundo plano usa un mando virtual. No minimices el juego.

    .\Get-Client.ps1
    .\Start-Background.ps1
    .\bal.exe --background json

Los comandos comparten el mando y se desconecta tras 5 minutos de inactividad. pad-status consulta el tiempo, pad-connect lo reinicia y pad-disconnect desconecta el mando.

[Agent CLI · JSONL](AGENT-GUIDE.md)

    .\bal.exe schema

## Live

Los comandos directos leen la memoria del juego en tiempo real. state sigue leyendo el guardado. En JSON usa source live y su revisión.

```powershell
$s = .\bal.exe live | ConvertFrom-Json
$s | Select-Object phase, ante, round, score, target, hands_left, read_ms
$s.hand | Format-Table index, card, suit, highlighted
@{ op="state"; source="live" } | ConvertTo-Json -Compress | .\bal.exe json
```

## WGS
Lee partidas guardadas en WGS. Incluye contenido generado por IA. Los datos pueden ir por detrás de la pantalla y no indican la selección actual.

Vista previa de renovación en la tienda. Activa execute solo si la partida coincide y la ventana 16:9 está visible. Los comandos directos actúan de inmediato. No repitas una acción sin verificarla.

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
