<h1 align="center">
<a href="https://github.com/mesrefoglu/NextLevelButton/releases/latest/download/NextLevelButton.dll">
    <img align="left" alt="Icon" height="90" src="Icon.png">
    <img align="right" alt="Download" height="75" src="https://raw.githubusercontent.com/gurrenm3/BTD-Mod-Helper/master/BloonsTD6%20Mod%20Helper/Resources/DownloadBtn.png">
</a>
Next Level Button
</h1>

Adds a blue **Next Level** button to the BTD6 victory screen. Pressing it starts the next standard mode on the same map, progressing through the usual difficulty track until CHIMPS.

## Progression

The button advances through:

`Easy Standard -> Primary Only -> Deflation -> Medium Standard -> Military Only -> Apopalypse -> Reverse -> Hard Standard -> Magic Only -> Double HP MOABs -> Half Cash -> Alternate Bloons Rounds -> Impoppable -> CHIMPS`

The button is hidden on CHIMPS.

## Installation

1. Install [BTD6 Mod Helper](https://github.com/gurrenm3/BTD-Mod-Helper#readme).
2. Download `NextLevelButton.dll` from the [latest release](https://github.com/mesrefoglu/NextLevelButton/releases/latest).
3. Put `NextLevelButton.dll` in your BTD6 `Mods` folder.

## Building

This project uses the standard BTD6 Mod Helper `btd6.targets` setup. Place the repo in your `Documents/BTD6 Mod Sources` folder, then run:

```powershell
dotnet build .\NextLevelButton.csproj
```

The included GitHub Actions workflow builds the mod on every push and publishes `NextLevelButton.dll` when a tag is pushed.

[![Requires BTD6 Mod Helper](https://raw.githubusercontent.com/gurrenm3/BTD-Mod-Helper/master/banner.png)](https://github.com/gurrenm3/BTD-Mod-Helper#readme)
