# Balatro Store CLI · Italiano

[English](README.md) · [ZIP](https://github.com/ap2332/balatro_xgp_aiagent_cli/releases/latest)

## [0.5.1 · ViGEmBus](README.md#background-gamepad-mode)

La modalità in background usa un controller virtuale. Non ridurre il gioco a icona.

    .\Get-Client.ps1
    .\Start-Background.ps1
    .\bal.exe --background json

Il controller condiviso si disconnette dopo 5 minuti di inattività. pad-status mostra il tempo residuo, pad-connect lo reimposta e pad-disconnect disconnette subito.

[Agent CLI · JSONL](AGENT-GUIDE.md)

    .\bal.exe schema

## Live

I comandi diretti leggono la memoria del gioco. state legge il salvataggio. In JSON usa la sorgente live con la sua revisione.

```powershell
$s = .\bal.exe live | ConvertFrom-Json
$s | Select-Object phase, ante, round, score, target, hands_left, read_ms
$s.hand | Format-Table index, card, suit, highlighted
@{ op="state"; source="live" } | ConvertTo-Json -Compress | .\bal.exe json
```

## WGS
Legge i salvataggi WGS. Include contenuti generati da IA. I dati possono essere in ritardo e non mostrano la selezione attuale.

Anteprima del rinnovo del negozio. Attiva execute solo se la partita corrisponde e la finestra 16:9 è visibile. I comandi diretti sono immediati. Verifica prima di riprovare.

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
