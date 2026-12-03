# Travellers Rest — BepInEx Mods

Open-source C# and Harmony mods built with [BepInEx](https://github.com/BepInEx/BepInEx) to add quality-of-life improvements and custom mechanics to **Travellers Rest**.

## Included Mods

- **DrinkDispenserLimit**: Adjusts and expands drink dispenser capacity and behavior for smoother tavern management.
- **TigreDaTaverna**: Adds a custom interactive tavern mini-game/slot machine mechanic built with Unity UI and Harmony patches.
- **CowPajamas**: Custom cosmetic/character outfit addition for the player.

## Requirements

- [BepInEx 5.x](https://github.com/BepInEx/BepInEx/releases) (Mono / x64) installed in your *Travellers Rest* game folder.

## Installation

1. Download the compiled `.dll` from the Releases section or build from source using .NET / Visual Studio.
2. Place the `.dll` file inside `Travellers Rest/BepInEx/plugins/`.
3. Launch the game.

## Building from Source

1. Reference `0Harmony.dll`, `BepInEx.dll`, `Assembly-CSharp.dll`, and Unity engine assemblies from your game installation.
2. Compile targeting `.NET Framework 4.7.2` / `.NET Standard 2.0`.

## License

This project is licensed under the MIT License — see the [LICENSE](LICENSE) file for details.
