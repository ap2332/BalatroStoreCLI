# Balatro Store CLI

[繁體中文](README.zh-TW.md) · [简体中文](README.zh-CN.md) · [Español](README.es.md) · [Deutsch](README.de.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Français](README.fr.md) · [Português](README.pt.md) · [Русский](README.ru.md) · [Italiano](README.it.md) · [Nederlands](README.nl.md)

Read Microsoft Store Balatro checkpoints and send mouse input from Windows x64. Created by ap2332 and Codex with AI-generated content. Reading state needs no screenshots or running game. The CLI never writes saves.

## Quick start

Extract the [ZIP](https://github.com/ap2332/BalatroStoreCLI/releases/latest) on Windows with .NET Framework 4.8. Open PowerShell there. The last example previews a shop reroll when the latest save is in the shop.

```powershell
.\bal.exe runs
$s = .\bal.exe state | ConvertFrom-Json
$s | Select-Object phase, ante, round, money, revision
$s.hand | Format-Table index, card, rank, suit
$s.shop | Format-Table index, name, cost
@{ op="reroll"; revision=$s.revision; execute=$false } |
  ConvertTo-Json -Compress | .\bal.exe json
```

## Interface

- `state` and `inspect` return the newest WGS checkpoint across profiles. `runs` lists all checkpoints, newest first. `full` includes the entire decoded table in raw. Keep these outputs private. They can expose the seed and undealt cards.
- `status` reports game detection and save count. `wait REV` polls for a different checkpoint. `test` runs offline. Build from source with build.cmd.
- `json` accepts one JSON object per line on stdin and emits one response per line. Use op state, full, runs, wait or an operation below. State responses wrap the checkpoint in state. Provide revision for actions or wait. A saved revision can also select an older snapshot for reading or preview only.
- JSON actions preview by default. Send literal boolean execute=true to act on the latest revision. **Direct commands such as bal play 1,3,4,5,8 execute immediately.** Use JSON for automation.

| op | Additional JSON fields |
|---|---|
| select, play, discard | cards as an array of 1–5 unique one-based positions from left |
| clear, blind, skip, cashout, next, reroll | none |
| sort | by set to rank or suit |
| buy, pack, voucher | index starting at 1 in shop, shop_booster or shop_vouchers |
| click, right, hover | x and y in 1920×1080 coordinates |
| drag | x, y, to_x, to_y |

For example, preview a hand with `{"op":"play","revision":"<replace with current revision>","cards":[1,3,4,5,8]}`. Preview steps are [x,y,kind] with kinds 0 left, 1 right, 2 hover and 3 drag followed by destination coordinates. Use pointer operations for other menus. Only explicit `shot FILE.png` captures pixels.

## Limits and verification

WGS can lag behind the game. **live=false** means saved data only. Selected cards are unknown. Make sure the correct run and screen are open, the game is unobstructed at 16:9 and the card order matches. Hold Escape to interrupt between actions. The CLI focuses the game and uses estimated positions. A matching revision cannot verify the visible screen.

- preview sends nothing. input_sent only means mouse input was issued. checkpoint_changed means the save changed, without proving which action caused it. Check the returned state.
- unconfirmed means no change was seen within timeout_ms (default 4500, maximum 60000). Never retry blindly. Exit codes are 0 for a successful request, 1 for errors and 2 for unconfirmed requests. A stream returns its highest code.
- Tested with real shop and eight-card WGS checkpoints, JSON previews, stale revisions, timeout and live hover. Other gameplay commands remain experimental. No direct live memory access or independent event stream.

Choose [MIT-0](LICENSE-mit-0.md), [0BSD](LICENSE-0bsd.md) or [CC0](LICENSE-cc0.md). No game assets included.
