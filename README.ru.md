# Balatro Store CLI · Русский

[English](README.md) · [ZIP](https://github.com/ap2332/BalatroStoreCLI/releases/latest)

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
