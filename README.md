# NOSTRAVECTOR Remastered (Unity)

A sci-fi game made in Unity: the Unity version of Nostravector Remastered.

## Open it

1. Install Unity **6000.6.7f1** from Unity Hub.
2. Clone this repository and add the folder in Unity Hub. The first open takes a few minutes while Unity imports the art.
3. Open `Assets/Nostravector/Scenes/MainMenu.unity` and press Play.

## What's in it so far

- Main menu, with settings and credits. **Continue** and **Wanderer** appear once a character exists
- **New Game** opens character creation, including the difficulty: Narrative, Easy, Normal, Hard, Brutal or Hell. It can be changed later under **Wanderer**
- Character creation: Human, Erisian, Chompy, Grek, Taredesiban and Oilkoumene, each as male, female or non-binary, with skin tone and armour colours, and a beard that can be switched off for male and non-binary characters of the bearded species and for bearded human faces
- Human armour, face and hair are chosen separately. Men start in Hawthorne's armour and can switch to Young Thomas's, Darius's, Croxian's, Orion's, Young Orion's, James's jacket or the space suit, with nine faces and eight hair styles. Orion (young, with the eyepatch and old) and Hawthorne can be clean-shaven. Women have Talina's, Inés's and Malia's armour or the space suit, with three faces and five hair styles. Skin, hair, armour and trim colours apply to all of them
- Every species wears a cape, dyed to match the trim colour. James's jacket goes without. The Erisian cape is cut to fit Humans, Chompy, Grek and Oilkoumene; Taredesibans wear the one on their own model
- The character you create takes the astronaut's place on the main menu
- The prologue plays when a new character sets out: the Milky Way, Earth and Antarctica, then the wanderer's collapse and James Brown's rescue. It ends on the Chapter I card. Space, Enter or a click moves on a line; Esc skips the current part
- The Nostrapedia: 18 files in six sections, each with its character standing on the ridge. All of them are open for now; they can be redacted until their chapters are reached
- `Expedition` is a placeholder scene; there is no gameplay yet

## Where things are

| Folder in `Assets/Nostravector` | Contents |
| --- | --- |
| `Scripts` | Menu, character creation, saves, audio |
| `Shaders` | Sky, planet, cloud sea, rock, vector field, characters |
| `Art`, `Audio`, `Fonts` | Models, textures, music and sounds, Lexend (OFL) |
| `Data/Species.json` | Species, builds and colour choices |
| `Data/Nostrapedia.json` | Nostrapedia files, the chapter that opens each one, and which model it shows |
| `Art/Cape` | The Erisian cape, with one mesh per body, named after the body it fits |
| `Art/Human` | The human wardrobe: headless armour, and `Heads.fbx` with every face and every hair style fitted to each face |
| `Art/Cast` | Story characters, converted from Nostra Tactics 2 |
| `Scripts/Prologue`, `Art/Prologue`, `Audio/Prologue` | The prologue: its timeline is `PrologueDirector.cs` |
| `Editor/ProjectBuilder.cs` | Rebuilds materials, prefabs and scenes |

**Tools > Nostravector > Rebuild scenes** regenerates all three scenes and overwrites changes made to them by hand.

## Prologue

- The prologue scene and its materials are built the first time the project opens without them. Commit `Scenes/Prologue.unity`, `Settings/Prologue` and `ProjectSettings/EditorBuildSettings.asset` afterwards. **Tools > Nostravector > Rebuild prologue** makes them again.
- To watch it again, make a new character or open `Scenes/Prologue.unity` and press Play.
- It plays while `chapter` in the save is below 1, sets it to 1 at the end, then loads `Expedition`.
- The words and voices come from the browser game, NOSTRAVECTOR Remastered.

## Human wardrobe

- `maleWardrobe` and `femaleWardrobe` in `Data/Species.json` list the armour, faces and hair, in menu order. The first of each is the default. Run **Tools > Nostravector > Rebuild species** after a change.
- A new hair style needs one mesh per face in `Art/Human/Heads.fbx`, named `Hair_Style_Face`. A new face needs `Face_Name`, plus every hair style fitted to it. A bearded face also needs `Shaven_Name` and a `shaven` material in `Species.json`; that turns the Beard option on for it.
- Every head faces straight ahead around the same point, so an outfit's `neck` only sets position and size.
- Heads and hair have their own textures in `Art/Human` (`Head_Name`, `Hair_Name`). Darius's, Talina's, Inés's and Malia's armour and the women's hair still use the story characters' textures in `Art/Cast`, so keep those files.

## Difficulty

`Scripts/Core/Difficulty.cs` holds the browser game's multipliers. Nothing in the game deals damage yet; when something does, pass the raw number through `Difficulties.DamageTaken`, `DamageDealt`, `Exposure`, `AirUsed` or `Experience`.

## Nostrapedia

- Every file is open while **Declassify All** is ticked on `Data/Nostrapedia.asset`, in builds too. Untick it to redact them by chapter.
- With it unticked, a file opens when `chapter` in the save reaches the file's own `chapter`. To open them, set `save.chapter` and call `SaveSystem.Write(save)` when a chapter begins.
- To add or change a file, edit `Data/Nostrapedia.json`, then run **Tools > Nostravector > Rebuild Nostrapedia**. A new character needs `Name.fbx`, `Name_BaseColor.jpg` and `Name_Surface.png` in `Art/Cast`, with bones named Chest, Head, Arm_L and Arm_R.
- Story characters have a full skeleton for animation. Turn on **Hide faces between limbs** (`_Posed`) on their material before moving their arms: their hands are modelled joined to their thighs.
