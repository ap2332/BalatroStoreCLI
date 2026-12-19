# Balatro Store CLI

[繁體中文](README.zh-TW.md) · [简体中文](README.zh-CN.md) · [Español](README.es.md) · [Deutsch](README.de.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Français](README.fr.md) · [Português](README.pt.md) · [Русский](README.ru.md) · [Italiano](README.it.md) · [Nederlands](README.nl.md)

Read Microsoft Store Balatro directly from its running process or from WGS checkpoints. Windows x64. Created by ap2332 and Codex with AI-generated content.

## Agent quick start

Run `bal schema` for machine-readable operations, arguments and examples. See the [agent guide](AGENT-GUIDE.md) for safe previews, field filters and recovery. Use `bal --background json` with a live game and send one request per line.

    {"op":"live","fields":["phase","score","money"],"request_id":"read-1"}

Responses retain revision, source and live. request_id correlates replies and does not prevent duplicate actions.

## Background gamepad mode

Extract the [release ZIP](https://github.com/ap2332/balatro_xgp_aiagent_cli/releases/latest) on Windows x64 with .NET Framework 4.8. Run Get-Client.ps1 once before building or using 0.5.1. It downloads the MIT-licensed [ViGEm client](https://www.nuget.org/packages/Nefarius.ViGEm.Client/1.21.256) and checks its DLL hash. The client is not bundled. Background input requires [ViGEmBus 1.22.0](https://github.com/nefarius/ViGEmBus/releases/tag/v1.22.0), a retired third-party driver.

With Balatro closed, use the launcher below. It temporarily sets SDL_JOYSTICK_ALLOW_BACKGROUND_EVENTS for the current user and restores it on exit. Other SDL apps launched during this interval may inherit it. Let the script finish. Keep the game behind other windows without minimizing it.

    .\Get-Client.ps1
    .\Start-Background.ps1
    .\bal.exe --background input-info
    .\bal.exe live

With a hand open, select and clear without playing.

    .\bal.exe --background select 1,3,5
    .\bal.exe --background clear

Specify --background on each input command. No mouse fallback. Virtual Xbox 360 buttons may affect other controller-aware apps. Keep the mouse outside the game. Hold Escape to stop between taps. Selection may be partial after interruption.

- play and discard verify the selection and X or Y binding before submitting. Background selection, clearing, play and discard have been tested on a live hand.
- Use pad followed by Up, Down, Left, Right, A, B, X, Y, LeftShoulder, RightShoulder, Start or Back for menus. Check focus first. Raw buttons can change the run.
- Run `bal --background json` to reuse the reader and controller. Closing stdin ends the reader. The gamepad stays connected until the idle timeout. Background JSON defaults to live data. Send `{"op":"live"}` then `{"op":"select","cards":[1,3,5],"revision":"<current revision>","execute":true}`. For pad use button instead of cards. Check focus_area, focus_index, focus_button, selected and shortcuts before retrying. read_ms excludes startup, input and animation.

### Five-minute idle timeout

Background input automatically starts one local controller host for your Windows user and session. Separate commands reuse the device. After 300 seconds without a controller command the host disconnects it and exits. The next action reconnects automatically. The first connection needs about two seconds. No service or startup task is installed by the CLI.

| Command | Behavior |
|---|---|
| `bal pad-status` | Read remaining_ms and host_pid without extending the timeout |
| `bal pad-connect` | Connect with Balatro running or restart the countdown without pressing a button |
| `bal pad-disconnect` | Release the device immediately, for example before switching games or replacing the executable |

Live reads and previews do not reset the timer. The driver stays installed when the virtual device disconnects. Do not run simultaneous gameplay commands. If a response is lost, check the game before retrying.

## Live mode

Extract the [ZIP](https://github.com/ap2332/balatro_xgp_aiagent_cli/releases/latest) on Windows with .NET Framework 4.8. Open the Store game and run PowerShell in the extracted folder.

```powershell
$s = .\bal.exe live | ConvertFrom-Json
$s | Select-Object phase, ante, round, score, target, hands_left, read_ms
$s.hand | Format-Table index, card, suit, highlighted
@{ op="state"; source="live" } | ConvertTo-Json -Compress | .\bal.exe json
```

Live mode requests query and read access to the PlayStack.Balatro package, locates the game table in the LuaJIT GC64 runtime and reads game fields. It never injects code, writes game memory or forces a save. Default input uses the mouse unless --background is specified. No screenshots are needed. A build with a different runtime layout may fail. Close the CLI and use state for offline access if that happens.

Direct gameplay commands now use live data. JSON keeps the WGS default for compatibility. Use source live on every live request and pass the revision from the same source. This hand example previews only.

```powershell
@{ op="play"; source="live"; revision=$s.revision; cards=@(1,2,3,4,5); execute=$false } |
  ConvertTo-Json -Compress | .\bal.exe json
```

Use live-wait REV or JSON wait with source live to poll. The default live timeout is 9500 ms. live_changed requires two matching changed snapshots in a recognized phase. For play or discard returning to the hand, the corresponding counter must decrease and the cards must change. Verify the response before another input. Animation time is separate from read_ms. A timeout does not mean a retry is safe.

Verified on Store package 1.0.5.1 at game over. Live score, cards, counters, jokers, timeout and rejection of hand actions were tested. Foreground play has also been tested on live hands. Older saves can differ from live results. Runtime layout reference: [LuaJIT object definitions](https://github.com/LuaJIT/LuaJIT/blob/v2.1/src/lj_obj.h).

## Offline WGS mode

The following examples use the most recent saved checkpoint. The last one previews a shop reroll if that checkpoint is in a shop.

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

WGS can lag behind the game. **live=false** means saved data only. Selected cards are unknown in WGS mode. Make sure the correct run and screen are open, the game is unobstructed at 16:9 and the card order matches. Hold Escape to interrupt between actions. The CLI focuses the game and uses estimated positions. A matching revision cannot verify the visible screen.

- preview sends nothing. input_sent only means mouse input was issued. checkpoint_changed means the save changed, without proving which action caused it. Check the returned state.
- unconfirmed means no change was seen within timeout_ms (default 4500, maximum 60000). Never retry blindly. Exit codes are 0 for a successful request, 1 for errors and 2 for unconfirmed requests. A stream returns its highest code.
- Tested with real shop and eight-card WGS checkpoints, JSON previews, stale revisions, timeout and live hover. Other gameplay commands remain experimental. No direct live memory access or independent event stream.

Choose [MIT-0](LICENSE-mit-0.md), [0BSD](LICENSE-0bsd.md) or [CC0](LICENSE-cc0.md). No game assets included.
