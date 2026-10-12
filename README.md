# Speed Toggle

Reloaded-II mod for Persona 3 Portable (Steam): press F1 in the game window to
run the game three times as fast, and again to return to normal speed.

## Config

| Option           | Default | Effect                                                |
| ---------------- | ------- | ----------------------------------------------------- |
| Speed Multiplier | 3       | How many times faster the game runs while toggled on. |
| Toggle Key       | F1      | Key that turns the speed-up on and off (F1 to F12).   |

The key only works while the game window is focused. The speed-up starts off
each time the game starts.

## How it works

The engine advances animations and game logic by the frame time it measures each
frame, and multiplies that frame time by a time scale that the shipped game
leaves at 0 (off). The mod sets the time scale to the multiplier while the
speed-up is on. The frame rate and music stay the same; anything the game counts
per frame instead of by frame time keeps its normal speed.

## Build

```sh
RELOADEDIIMODS=<Reloaded-II>/Mods dotnet build -c Release -p:EnableWindowsTargeting=true
```

Then enable `p3ppc.speedToggle` for P3P in Reloaded-II.

## License

[AGPL-3.0-only](LICENSE)
