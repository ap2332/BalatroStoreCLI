# Balatro Store CLI · Nederlands

[English](README.md) · [ZIP](https://github.com/ap2332/balatro_xgp_aiagent_cli/releases/latest)

## [0.5.1 · ViGEmBus](README.md#background-gamepad-mode)

De achtergrondmodus gebruikt een virtuele controller. Minimaliseer het spel niet.

    .\Get-Client.ps1
    .\Start-Background.ps1
    .\bal.exe --background json

De gedeelde controller verbreekt de verbinding na 5 minuten inactiviteit. pad-status toont de resterende tijd, pad-connect herstart de timer en pad-disconnect verbreekt de verbinding direct.

[Agent CLI · JSONL](AGENT-GUIDE.md)

    .\bal.exe schema

## Live

Directe opdrachten lezen het spelgeheugen. state leest het opgeslagen spel. Gebruik in JSON de bron live en de bijbehorende revisie.

```powershell
$s = .\bal.exe live | ConvertFrom-Json
$s | Select-Object phase, ante, round, score, target, hands_left, read_ms
$s.hand | Format-Table index, card, suit, highlighted
@{ op="state"; source="live" } | ConvertTo-Json -Compress | .\bal.exe json
```

## WGS
Leest opgeslagen WGS-spellen. Bevat AI-gegenereerde inhoud. Gegevens kunnen achterlopen en tonen geen actuele selectie.

Voorbeeld van winkelvernieuwing. Zet execute alleen aan bij een overeenkomende spelstatus en zichtbaar 16:9-venster. Directe opdrachten werken meteen. Controleer de status voor je opnieuw probeert.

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
