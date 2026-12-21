# NOSTRAVECTOR Remastered (Unity)

A sci-fi game made in Unity: the Unity version of Nostravector Remastered.

## Open it

1. Install Unity **6000.6.7f1** from Unity Hub.
2. Clone this repository and add the folder in Unity Hub. The first open takes a few minutes while Unity imports the art.
3. Open `Assets/Nostravector/Scenes/MainMenu.unity` and press Play.

## What's in it so far

- Main menu, with settings and credits
- Character creation: Human, Erisian, Chompy, Grek, Taredesiban and Oilkoumene, each as male, female or non-binary, with skin tone and armour colours, and beards for male and non-binary characters of the bearded species
- The character you create takes the astronaut's place on the main menu
- `Expedition` is a placeholder scene; there is no gameplay yet

## Where things are

| Folder in `Assets/Nostravector` | Contents |
| --- | --- |
| `Scripts` | Menu, character creation, saves, audio |
| `Shaders` | Sky, planet, cloud sea, rock, vector field, characters |
| `Art`, `Audio`, `Fonts` | Models, textures, music and sounds, Lexend (OFL) |
| `Data/Species.json` | Species, builds and colour choices |
| `Editor/ProjectBuilder.cs` | Rebuilds materials, prefabs and scenes |

**Tools > Nostravector > Rebuild scenes** regenerates both scenes and overwrites changes made to them by hand.
