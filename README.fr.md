# Balatro Store CLI · Français

[English](README.md) · [ZIP](https://github.com/ap2332/balatro_xgp_aiagent_cli/releases/latest)

## [0.5.1 · ViGEmBus](README.md#background-gamepad-mode)

Le mode en arrière-plan utilise une manette virtuelle. Ne réduisez pas le jeu.

    .\Get-Client.ps1
    .\Start-Background.ps1
    .\bal.exe --background json

Les commandes partagent la manette pendant 5 minutes après la dernière action. pad-status affiche le temps restant, pad-connect relance le délai et pad-disconnect déconnecte la manette.

[Agent CLI · JSONL](AGENT-GUIDE.md)

    .\bal.exe schema

## Live

Les commandes directes lisent la mémoire du jeu. state lit toujours la sauvegarde. En JSON, utilisez la source live avec sa révision.

```powershell
$s = .\bal.exe live | ConvertFrom-Json
$s | Select-Object phase, ante, round, score, target, hands_left, read_ms
$s.hand | Format-Table index, card, suit, highlighted
@{ op="state"; source="live" } | ConvertTo-Json -Compress | .\bal.exe json
```

## WGS
Lit les sauvegardes WGS. Contient du contenu généré par IA. Les données peuvent être en retard et ne montrent pas la sélection actuelle.

Aperçu du renouvellement en boutique. Activez execute uniquement si la partie correspond et si la fenêtre 16:9 est visible. Les commandes directes agissent immédiatement. Vérifiez avant de réessayer.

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
