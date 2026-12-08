# Speed Toggle

Reloaded-II mod for Persona 3 Portable (Steam). Press F1 in the game window to run the game three times as fast. Press
it again to return to normal speed.

## Install

1. Install [Reloaded-II](https://github.com/Reloaded-Project/Reloaded-II/releases/latest) and add `P3P.exe` to it.
2. Drag the mod archive into Reloaded-II.
3. Enable **Speed Toggle** for P3P and start the game from Reloaded-II.

The mod needs the Reloaded Hooks (`reloaded.sharedlib.hooks`) and Memory SigScan (`Reloaded.Memory.SigScan.ReloadedII`)
library mods.

## Config

| Option           | Default | Effect                                                |
| ---------------- | ------- | ----------------------------------------------------- |
| Speed Multiplier | 3       | How many times faster the game runs while toggled on. |
| Toggle Key       | F1      | Key that turns the speed-up on and off (F1 to F12).   |

The key works only while the game window has focus. Each time you start the game, the speed-up is off.

## How it works

Each frame, the engine measures the frame time and advances animations and game logic by it. Before that, it multiplies
the frame time by a time scale. The shipped game leaves the time scale at 0, which turns the multiplication off. The mod
sets the time scale to the multiplier while the speed-up is on.

The frame rate and the music stay at normal speed. Things that the game counts in frames, not in frame time, also stay
at normal speed.

## Build

```sh
RELOADEDIIMODS=<Reloaded-II>/Mods dotnet build -c Release -p:EnableWindowsTargeting=true
```

Then enable `p3ppc.speedToggle` for P3P in Reloaded-II.

## License

[AGPL-3.0-only](LICENSE)
