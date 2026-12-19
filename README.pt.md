# Balatro Store CLI · Português

[English](README.md) · [ZIP](https://github.com/ap2332/balatro_xgp_aiagent_cli/releases/latest)

## [0.5.1 · ViGEmBus](README.md#background-gamepad-mode)

O modo em segundo plano usa um controle virtual. Não minimize o jogo.

    .\Get-Client.ps1
    .\Start-Background.ps1
    .\bal.exe --background json

O controle compartilhado se desconecta após 5 minutos de inatividade. pad-status mostra o tempo restante, pad-connect reinicia a contagem e pad-disconnect desconecta imediatamente.

[Agent CLI · JSONL](AGENT-GUIDE.md)

    .\bal.exe schema

## Live

Os comandos diretos leem a memória do jogo. state lê o arquivo salvo. Em JSON, use a fonte live com a revisão correspondente.

```powershell
$s = .\bal.exe live | ConvertFrom-Json
$s | Select-Object phase, ante, round, score, target, hands_left, read_ms
$s.hand | Format-Table index, card, suit, highlighted
@{ op="state"; source="live" } | ConvertTo-Json -Compress | .\bal.exe json
```

## WGS
Lê partidas salvas no WGS. Inclui conteúdo gerado por IA. Os dados podem estar atrasados e não mostram a seleção atual.

Prévia da renovação da loja. Ative execute apenas se a partida corresponder e a janela 16:9 estiver visível. Os comandos diretos são imediatos. Confira antes de repetir.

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
