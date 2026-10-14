# YouTube Music Plugin for Ajazz AKP153E

A Stream Deck-style plugin that turns the keys of an **Ajazz AKP153E** (15-key) into a remote control for the
[YouTube Music desktop app](https://github.com/th-ch/youtube-music). It is written in C# (.NET 8) on top of
[BarRaider's `StreamDeck-Tools`](https://github.com/BarRaider/streamdeck-tools) and is deployed to
[OpenDeck](https://github.com/nekename/OpenDeck), which runs Stream Deck plugins on non-Elgato devices.

The plugin does not touch the browser or the app UI. It talks to the app's local HTTP API (`/api/v1/...`).

## Actions

| Action | What it does | Key feedback |
|---|---|---|
| **Play/Pause** | Toggles playback | Icon follows the real player state (play / pause) |
| **Next** | Next song | Tick on success, alert if the request failed |
| **Previous** | Previous song | Tick on success, alert if the request failed |
| **Like** | Likes / un-likes the current song | Icon shows whether the current song is liked |
| **Dislike** | Dislikes the current song | Tick on success, alert if the request failed |
| **Song Panel** | Place on three vertically stacked keys (e.g. the display-only strip): top = title, middle = artist, bottom = views, elapsed/total time and a progress bar | Long title/artist scroll horizontally |
| **Song Info** | Shows title and artist of the current song | Updates on every tick, shows "No Music" when nothing is playing |

Play/Pause, Like and Song Info are kept in sync by polling, so changes made elsewhere (in the app itself, from
another key, when a track ends or changes) show up on the device.

## Requirements

- Ajazz AKP153E, set up in OpenDeck
- YouTube Music desktop app with the **API Server** plugin enabled (default port `26538`)
- Windows 10+ (the plugin is built for `win-x64`)
- .NET 8 SDK to build it

## Settings

Each action has a property inspector with two fields (saved per key):

- **API Port** - port of the YouTube Music API server (defaults to `26538`). Used right away, no restart needed.
- **Icon color** - accent color of the key icons and the Song Panel progress bar (defaults to red `#E53935`).

All key icons share one style (rounded tile + simple glyph) and are drawn by the plugin in the chosen color
(`services/IconRenderer.cs`), so play/pause and liked/not liked always match the real player state. The PNGs in
`assets/images` are only defaults for the action list, generated with the same renderer.

Logging is configured in `appsettings.json` (Serilog, console + `log/plugin.log`, rolling daily).

## Build and install

`deploy.bat` publishes a self-contained single-file release build, copies `assets/` (manifest, images,
property inspector) next to it and installs it into `%APPDATA%\opendeck\plugins\dev.krusna.ytmusic.sdPlugin`,
restarting OpenDeck. `deploy-debug.bat` does the same with the Debug configuration.

```
deploy.bat
```

Then add the actions from the **Youtube music plugin** category in OpenDeck to the keys of the device.

## Project layout

```
actions/    one class per key action; YoutubeMusicActionBase holds the shared behavior
services/   MusicPlayerService (HTTP client for the API), MusicPlayerServiceProvider (one service per port),
            CachedValue (short-lived cache that lets all keys share a single request)
models/     API response models and the settings model
assets/     manifest.json, key icons, property inspector
```

### How state stays correct

- All actions share one `MusicPlayerService` per port, and its reads (`/song`, `/like-state`) are cached for 500 ms.
  Many keys polling at once result in only one request per endpoint.
- Any command (play, like, next, ...) clears that cache, so the read that follows a key press is always fresh.
- Stream Deck flips a two-state key by itself when it is pressed. Play/Pause and Like therefore push the real state
  again after every press, instead of trusting what was shown before.
- A failed read of the like state is ignored (the icon stays as it was) instead of being shown as "not liked".
- Handlers are wrapped so an exception in an `async void` handler is logged instead of crashing the plugin.

### Adding an action

1. Add a class that inherits `YoutubeMusicActionBase` with a `[PluginActionId("dev.krusna.ytmusic.<name>")]`.
2. Use `ExecuteCommand(...)` for one-shot commands (shows tick or alert) and `RunSafe(...)` around any other
   `async void` work.
3. Add the action, with the same UUID, to `assets/manifest.json`, and put its icons in `assets/images/`.

## Notes

- `ToggleMuteAction` exists in code but is not exposed yet: it has no `[PluginActionId]`, no entry in
  `assets/manifest.json` and no icon.
- Key icons are 72x72 PNGs; `LikeActive.png` is the liked variant of `Like.png`.
- `RegisterPluginAndStartStreamDeck.ps1/.sh` are leftovers from the original template and are not used by the
  OpenDeck deploy scripts.
