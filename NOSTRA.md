# The unfinished space update

The user's request (26 December 2026): "make the graphics better, plus add the land/fly from planets/space flight/space combat
(space stations in all world) + pirate stations, where pirate ships will attack you".

They stopped the work part way ("stop the code for now"). **Not merged, not on their PC, and never run in Unity.** Delete this file when it is finished.

## Written (all under `Assets/Nostravector`)

| What | Where |
| --- | --- |
| Shape of a world as a function, and its picture from afar | `Scripts/Space/WorldRelief.cs` |
| Ground tiles that sharpen near the eye, ore to dig | `Scripts/Space/WorldLand.cs` |
| Trees, stones, grass, crystals for each kind of world | `Scripts/Space/WorldGrowth.cs` |
| Landing, walking, jetpack, take-off, day and night light, post effects | `Scripts/Space/SpaceAshore.cs` |
| Raids, dens, bolts, rockets, shields, loot, bounties | `Scripts/Space/SpaceBattle.cs`, `Blasts.cs` |
| Combat display | `Scripts/Space/SpaceGlass.cs`, `SpaceView.cs`, `UI/Space.uss` |
| Materials, shapes and reflections | `Scripts/Space/SpaceSkins.cs` |
| A station at every world but the tiniest moons, 246 pirate dens | `Scripts/Space/Stations.cs`, `Heavens.cs` |
| Three ships at each outpost, raider ships, upgrades, new save fields | `Scripts/Space/Ships.cs` |
| Shaders | `NVOrb.hlsl`, `NVWorldGround`, `NVWorldAir`, `NVWorldGrowth`, `NVDeepSky`, `NVStar`, `NVHullPlate`, `NVSpark` |

Worlds are three times as large as in the browser game (`Heavens.Grand`). Earth is not walkable here: landing there goes to New London as before.
Nobody lands on gas giants. The user's graphics card is an NVIDIA T500, so shaders have to stay cheap.

## Checked

- Runtime and editor code compile against the real Unity 6000.6.7f1 libraries, and the shaders against its URP shader library (with dxc).
- `Tools/SpaceTest` runs the real space code in a stand-in engine: pulse to Mars, land, walk, jetpack, dig, save and load on a world, a raid,
  the den's three waves, docking, trade, a jump, and landing on many kinds of world. 9,348 ships and 2,860 stations, no name twice.

- Pictures of every kind of world (orbit, low flight, on foot, dusk, night), stations, halls, the den, a fight and a jump, drawn by `look.py` with
  the game's own shaders, bloom and tone curve. Not Unity: no shadows and no bodies in them. Put right after looking: haze, dark ground, lava, airless
  worlds, engines too bright, black dots on the hull (points without a direction in `Nostra.bytes`), the hit flash, jets that stuttered.
- The cockpit display, laid out with the real `Space.uss` in a browser: nothing overlaps.

## Left

1. **The user tries it in Unity on their PC.** It has never run there. Things to watch: frame rate on the T500 while flying low, shadows on the ground,
   how the wanderer stands on slopes, sound levels.
2. Commit the `Scenes/Space.unity` that Unity builds, if it changes.
3. Merge when they say so, and delete this file.

## The tools

In `Tools/SpaceTest`, with .NET 8:

- `dotnet build sim3.csproj`, then `sim3.dll test`, `play` or `sit`. `test` compares with `/tmp/oldnames`: the names of ships 1 and 3000 on two lines,
  `Celestra Eclipse` and `Rostra Errant`.
- `python3 look.py <folder> <scene> ...` draws pictures; the scenes are listed at its top. Needs glslang-tools, spirv-cross and node with playwright
  (`NODE_PATH`). `WIDE=2560` makes them larger. It also says so when a shader makes a number that is none.
- `python3 shaders.py <Editor/Data>` compiles every pass of the space shaders with Unity's own compiler against the real URP library. The folder comes
  out of `https://download.unity3d.com/download_unity/b22767f04f04/LinuxEditorInstaller/Unity.tar.xz`; its `Managed/UnityEngine` also serves to compile the C#.
