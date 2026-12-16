# Balatro Store CLI · Deutsch

[English](README.md) · [ZIP](https://github.com/ap2332/BalatroStoreCLI/releases/latest)

## 0.3.0 · Live

Direktbefehle lesen den laufenden Spielspeicher. state liest weiterhin den Spielstand. Verwende in JSON die Quelle live und deren Revision.

```powershell
$s = .\bal.exe live | ConvertFrom-Json
$s | Select-Object phase, ante, round, score, target, hands_left, read_ms
$s.hand | Format-Table index, card, suit, highlighted
@{ op="state"; source="live" } | ConvertTo-Json -Compress | .\bal.exe json
```

## WGS
Liest WGS-Spielstände. Enthält KI-generierte Inhalte. Der Spielstand kann verzögert sein und zeigt keine aktuelle Auswahl.

Vorschau für neue Shopangebote. Aktiviere execute nur bei passendem Spielstand und sichtbarem 16:9-Fenster. Direktbefehle wirken sofort. Vor einem erneuten Versuch den Zustand prüfen.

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
