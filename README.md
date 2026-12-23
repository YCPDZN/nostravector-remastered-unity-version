# NOSTRAVECTOR Remastered (Unity)

A sci-fi game made in Unity: the Unity version of Nostravector Remastered.

## Open it

1. Install Unity **6000.6.7f1** from Unity Hub.
2. Clone this repository and add the folder in Unity Hub. The first open takes a few minutes while Unity imports the art.
3. Open `Assets/Nostravector/Scenes/MainMenu.unity` and press Play.

## What's in it so far

- Main menu, with settings and credits. **Continue** and **Wanderers** appear once a character exists
- **New Game** opens character creation, including the difficulty: Narrative, Easy, Normal, Hard, Brutal or Hell. It can be changed later under **Wanderers**
- Character creation: Human, Erisian, Chompy, Grek, Taredesiban and Oilkoumene, each as male, female or non-binary, with skin tone and armour colours, and a beard that can be switched off for male and non-binary characters of the bearded species and for bearded human faces
- Human armour, face and hair are chosen separately. Men start in Hawthorne's armour and can switch to Young Thomas's, Darius's, Croxian's, Orion's, Young Orion's, James's jacket or the space suit, with nine faces and eight hair styles. Orion (young, with the eyepatch and old) and Hawthorne can be clean-shaven. Women have Talina's, Inés's and Malia's armour or the space suit, with three faces and five hair styles. Skin, hair, armour and trim colours apply to all of them
- Every species wears a cape, dyed to match the trim colour. James's jacket goes without. In the Nostrapedia Thomas Hawthorne wears a black one; `cape` in `Data/Nostrapedia.json` is its colour. The Erisian cape is cut to fit Humans, Chompy, Grek and Oilkoumene; Taredesibans wear the one on their own model
- The main menu has its own theme (`Audio/Theme_Menu.mp3`). The rest of the game keeps the ambience (`Audio/Music_Menu.wav`), and the two fade into each other
- The character you create takes the astronaut's place on the main menu
- The prologue plays when a new character sets out: the Milky Way, Earth and Antarctica, then the wanderer's collapse and James Brown's rescue. It ends on the Chapter I card and leads into the research station. Space, Enter or a click moves on a line; Esc skips the current part
- The Nostrapedia: 24 files in six sections, each with its character standing on the ridge. All of them are open for now; they can be redacted until their chapters are reached
- **Wanderers**: a save can hold many wanderers, each with their own story. Send one into the world and they become a *resident*: they live on by themselves, gain levels and can never be played again
- Three save slots, as in the browser game: **Save game**, **Load game** and **Delete a save** on the main menu, and in the pause menu (Esc) in the research station and on the ice. A save puts you back exactly where you stood. The game also keeps itself up to date for **Continue**
- The research station: the wanderer comes round in a bunk, talks to James Brown, looks at five things and sleeps. In the dream the leader of their own species speaks: Darius Ancin, Vishara, Hak, Am-Grek, Timpur IV or Tyrotaronus. When they wake James is gone and the hatch is open. E uses things, dragging looks around, Esc leaves and keeps your progress
- Antarctica: once you have gone out through the hatch, **Continue** puts you on the ice beside a lantern, where the residents spend their time. They walk, mine, talk, race, dance, spar and argue, and you can talk to them. WASD or the left stick walks, Shift runs, dragging or the right stick looks around, E or the bottom gamepad button talks, Esc leaves
- The whole Earth: Antarctica is one end of a planet 1,000 km around with the real continents, seas and climates. It can be crossed on foot, by jetpack and swimming, with a 40-minute day. The map (M) shows where you are and how many of the seven continents you have reached
- Finding James: his tracks lead from the station to a meeting with Silas Brennan, an armoured officer of Terra Imperia. Speak to him afterwards and he comes along
- Moving: walk (Ctrl), run, sprint (Shift), jump (Space), jetpack (hold Space), swim, and a three-hit attack (click or F) that breaks stones. The same moves work for all six species
- Crafting: hit rocks, bushes, trees, ore and supply crates, open the bag (C) and make tools, furniture, armour, a teleporter or a rover. Most things need a crafting table or a furnace in reach
- Ore: coal, iron, frost crystal, obsidian, lapis, gold, emerald, ruby, sapphire, diamond, sunstone, lunar ore and bedrock, each in the parts of the Earth that suit it, and each needing a good enough pickaxe. What is mined comes back after some hours. Carax ore makes the best of everything, but it is only found on Carax, which cannot be reached yet
- Weapons: swords, battle axes, spears, naginatas and scythes of stone, metal, gems, sunstone, lunar ore and Carax ore. What you choose is in your right hand, whatever your species, and the pickaxe comes out by itself for ore. Axes fell trees faster. Residents carry their own, and so do some travellers
- Fighting: three quick blows, a heavy one (hold the button), a guard, a roll (V with a direction) and a hop back (V without). The moves work anywhere, for all six species
- Sparring: look at James and press E, or ask anybody else in a conversation. Both sides have health and stamina, and the camera stays on your opponent. Raise your guard just before a blow lands and it is parried, which leaves them open. Strike just before it lands and you go straight through them (a flash counter). The difficulty of the save decides how short those moments are and how well others fight. Armour takes part of every blow. Nobody is hurt, and nothing of a bout is saved. Walk away to end it
- Building (B): floors, walls, doors, windows, roofs, stairs, pillars and railings of wood, stone, metal, solar, lunar, obsidian or bedrock, as many storeys as you like. Beds, chests, mannequins, signs and lanterns stand wherever there is room
- Eleven sets of armour in four pieces, which keep out the cold. A mannequin holds a set and swaps it with yours
- Rovers to drive, and teleporters that all reach each other. One already stands by the station. The cities, the wonders and the camps in the wild answer only after the dream that ends the chapter in Antarctica (`StationProgress.WorldOpen`)
- The camp: a crafting table, a teleporter, James's warning, a shelter, five minutes of super blizzard, and the bed in which Am-Grek speaks. The story stops there
- The map shows your wanderers, residents, homes and teleporters, on the whole Earth or nearby, with a list of who is where. Each layer can be switched off
- Places: New London, New Paris, New Kingston, New Beijing, Harbin, New York, New Los Angeles and New Tokyo; the seven wonders (the Colosseum, the Taj Mahal, Petra, Christ the Redeemer, Machu Picchu, Chichén Itzá and the Great Wall) and the Pyramids of Giza; and camps under Everest, in the Rocky Mountains, in the Sahara and in the Gobi. Each has a teleporter. The Himalayas, the Rockies, the Sahara, the Gobi and the other great landscapes are named on the map and as you enter them
- Animals: 60 kinds in herds, packs and flocks, each where it belongs, from penguins and polar bears to camels, llamas and pigeons. Wild ones keep their distance, tame ones can be stroked, and a dog that has been stroked comes along for a while
- Other people: townsfolk in every city and at every wonder, and travellers on the road between them, of all species except the Oilkoumene. They have names and trades, know their own town, and tell you where to go next. They are not residents and are in no save
- Residents build houses around the lantern with their name and whereabouts on a sign, make friends, and travel to 31 places on Earth, often together. Go there and you meet them
- There are no enemies yet, only people to spar with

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
| `Scripts/Residents`, `Resources/ResidentLines.json` | Residents: who they are, what they do and everything they say |
| `Scripts/Station`, `Art/Station`, `Audio/Station`, `UI/Station.uxml` | The research station and the dream |
| `Scripts/Frontier`, `UI/Frontier.uxml` | The open world: camera, residents, James and the officer, compass and map |
| `Scripts/Crafting`, `Resources/Crafting`, `UI/Craft.uss` | `Items.cs` has every item, recipe, material and set of armour; `Pieces.cs` what can be built; `Builder.cs` the rules of building; `OreField.cs` which ore lies where; `Settlement.cs` what stands in the world; `Arms.cs` the weapons and who carries which; `Pen.cs` draws all of it, so there are no model files |
| `Scripts/Frontier/Camp.cs`, `CampStory.cs`, `Resources/Camp` | What the player does with it, and the story from the camp to the dream, with its voices |
| `Scripts/World` | Cities, wonders and camps: `Sights.cs` lists them, `Mason.cs` builds them, `SightShow.cs` brings them into view. No model files |
| `Scripts/Wildlife` | Animals: `Fauna.cs` says what lives where, `Bodies.cs` shapes them, `Gait.cs` moves them, `Wildlife.cs` decides which are about |
| `Scripts/Folk`, `Resources/FolkLines.json` | Townsfolk and travellers: who they are, and their names, trades and lines |
| `Scripts/Planet`, `Resources/Planet` | The planet: `Terra.cs` is the ground as a function, `Planet.cs` shows it, `PlanetLife.cs` plants it, `PlanetSky.cs` lights it, `Explorer.cs` moves a body over it |
| `Scripts/Characters/Locomotion.cs`, `Wielding.cs`, `Fighting.cs` | Every movement, for every species: how they carry and swing what they hold, roll and guard |
| `Scripts/Combat`, `Scripts/Frontier/Swordplay.cs` | Sparring: `Bout.cs` has the rules and the opponent's judgement, `Foe.cs` who the opponent can be, `Swordplay.cs` the player's side |
| `Editor/ProjectBuilder.cs` | Rebuilds materials, prefabs and scenes |

**Tools > Nostravector > Rebuild scenes** regenerates all four scenes and overwrites changes made to them by hand.

## Controls on the ice

| | Keyboard and mouse | Gamepad |
| --- | --- | --- |
| Bag, crafting, armour | C, I or Tab | D-pad up |
| Build, and stop building | B | D-pad right, D-pad left |
| Change what you hold | Q or the wheel | Left shoulder |
| Strike, or hold back for a heavy blow | Click or F | X or right trigger |
| Guard | Hold the right mouse button | Hold the left trigger |
| Dodge | V, or Space in a bout | B |
| Look away from an opponent, and back | Middle mouse button | Press the right stick |
| Place | Click or F | X or right trigger |
| Other piece | Wheel, or 1 and 2 | D-pad up and down |
| Other material, turn, take down | T, R, X | D-pad right, left shoulder, left trigger |
| Use, talk, get into or out of the rover | E | Y |
| Pause | Esc | Start |
| Map | M, then 1 to 4 for its layers and N for nearby | Select |

## Phones and tablets

- Android and iOS, landscape only. Switch platform under **File > Build Profiles** and build as usual. Set your own **Player > Identification > bundle identifier** before publishing; it is still the one from Unity's template.
- The left thumb walks: a stick appears wherever it lands, a light push strolls and pushing past the ring sprints. The right thumb looks around. JUMP (hold to fly) and ATTACK can be dragged on from to look around at the same time. In a bout JUMP becomes DODGE and a GUARD button appears. What E does on a keyboard is a button that appears when there is something to do. A tap moves a line on.
- To try it without a phone, open **Window > General > Device Simulator** and press Play. It has one finger only; walking and looking at the same time needs a real device.
- `Scripts/Core/Mobile.cs` decides what counts as a phone, how large the interface is and what stays clear of the camera cut-out. `Scripts/Core/TouchPad.cs` is the stick and the buttons. `UI/Touch.uss` is the phone layout: a new screen has to include it, call `Mobile.Fit` before building its views, and put long lists in `Mobile.Rows`.
- The game is saved when it leaves the screen, because a phone may close it.

### Keeping up on a phone

- Phones start on Low at 60 frames a second. `Scripts/Core/PhoneGraphics.cs` holds what they leave out: ambient occlusion, film grain, the finer bloom, and on Low also lamp shadows, most of the veils and flakes, and distant plants. High keeps everything except the full shaders. A change of quality is complete from the next scene on.
- The world is drawn with fewer pixels than the interface. When frames come late, `Scripts/Core/Pace.cs` takes away more, and gives them back later. Where that does not help it settles for a steady 30.
- The shaders have shorter versions for phones, marked `NV_PHONE`. They look clouds, snow, sea and the southern lights up in a small picture (`NoiseMap.cs`), so these have other shapes than on a computer. The Device Simulator shows the phone versions only while the project's platform is Android or iOS.
- `Editor/PhoneModels.cs` lets Unity make simpler shapes of the models for further away. It only does so for Android and iOS, so the first switch to them imports every model again and takes a while.

## Prologue

- The prologue scene and its materials are built the first time the project opens without them. Commit `Scenes/Prologue.unity`, `Settings/Prologue` and `ProjectSettings/EditorBuildSettings.asset` afterwards. **Tools > Nostravector > Rebuild prologue** makes them again.
- To watch it again, make a new character or open `Scenes/Prologue.unity` and press Play.
- It plays while `chapter` in the save is below 1, sets it to 1 at the end, then loads `Station`.
- `Scenes/Station.unity` is built the first time the project opens without it. Commit it, `Settings/Station` and `ProjectSettings/EditorBuildSettings.asset` afterwards. **Tools > Nostravector > Rebuild research station** makes it again. The story is in `Scripts/Station/StationDirector.cs`; how far each wanderer got is `station` in the save.
- The words and voices come from the browser game, NOSTRAVECTOR Remastered.

## Residents

- `Scenes/Antarctica.unity` is built the first time the project opens without it. Commit it, and `ProjectSettings/EditorBuildSettings.asset`, afterwards. **Tools > Nostravector > Rebuild Antarctica** makes it again.
- Residents gain a level every 30 minutes of real time, up to 110. Where they are, whom they like and what they have built follows from the clock and who they are, so it goes on while the game is closed and nothing of it is saved. The rules are in `Scripts/Residents/ResidentLives.cs`: journeys of 40 minutes, about half of their time; a house of up to 80 residents, a piece every 40 seconds, larger from level 25 and 60. `Neighbourhood.cs` puts the houses up. Up to six are shown at once, or three on the lowest quality.
- Personalities are read from the player's own words by `Personality.cs`. To teach it a trait, add its words there and lines for it in `ResidentLines.json`.
- The lines come from the browser game. Swearing, and lines about empires, guilds, bases and space flight, are left out because those are not in this version.
- Every playable body has the same 15 bones (the Oilkoumene also have a tail), so a movement written once in `Locomotion.cs` works for everybody. Models of the story cast that are not playable keep the older, stiffer rig.

## Human wardrobe

- `maleWardrobe` and `femaleWardrobe` in `Data/Species.json` list the armour, faces and hair, in menu order. The first of each is the default. Run **Tools > Nostravector > Rebuild species** after a change.
- A new hair style needs one mesh per face in `Art/Human/Heads.fbx`, named `Hair_Style_Face`. A new face needs `Face_Name`, plus every hair style fitted to it. A bearded face also needs `Shaven_Name` and a `shaven` material in `Species.json`; that turns the Beard option on for it.
- Every head faces straight ahead around the same point, so an outfit's `neck` only sets position and size.
- Heads and hair have their own textures in `Art/Human` (`Head_Name`, `Hair_Name`). Darius's, Talina's, Inés's and Malia's armour and the women's hair still use the story characters' textures in `Art/Cast`, so keep those files.

## Difficulty

`Scripts/Core/Difficulty.cs` holds the browser game's multipliers. `Exposure` sets how fast the super blizzard takes the suit's heat. Nothing deals damage yet; when something does, pass the raw number through `Difficulties.DamageTaken`, `DamageDealt`, `Exposure`, `AirUsed` or `Experience`.

## Nostrapedia

- Every file is open while **Declassify All** is ticked on `Data/Nostrapedia.asset`, in builds too. Untick it to redact them by chapter.
- With it unticked, a file opens when `chapter` in the save reaches the file's own `chapter`. To open them, set `save.chapter` and call `SaveSystem.Write(save)` when a chapter begins.
- To add or change a file, edit `Data/Nostrapedia.json`, then run **Tools > Nostravector > Rebuild Nostrapedia**. A new character needs `Name.fbx`, `Name_BaseColor.jpg` and `Name_Surface.png` in `Art/Cast`, with bones named Chest, Head, Arm_L and Arm_R.
- Silas Brennan has no model of his own. `"helmet": true` in his file puts Croxian's armour from `Art/Human` in his colours under a closed helmet. The colours and the helmet are in `Scripts/Frontier/JamesMeeting.cs`, so he looks the same on the ice.
- Vishara, Nyrexia, Alexia, Am-Grek, Timpur IV, Khazglar, Charon and Kizna have only the five bones they breathe and look around with. The three sisters share one model and differ only in `_BaseColor.jpg`. Kizna is Charon's model, slimmer (0.84 wide, 0.9 deep), with her own paint from Nostra Tactics 2.
- The other story characters have a full skeleton for animation. Turn on **Hide faces between limbs** (`_Posed`) on their material before moving their arms: their hands are modelled joined to their thighs.
