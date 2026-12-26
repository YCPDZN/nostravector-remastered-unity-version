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

## Left

1. **Look at it.** No picture has been drawn with the new shaders. Colours, brightness, clouds, station halls and ships all need a look.
2. `SpaceView` and `SpaceGlass` only compile: the stand-in replaces them. Check the layout of the shield, hull and rocket display.
3. `Jetpack.Wear` in `SpaceAshore.Ashore` is never given its `Tick(dt)`, so its flames and sound do not show.
4. README: controls in space, features, file table.
5. Copy it to the PC, let the user try it in Unity, and merge only when they say so.

## The tests

`Tools/SpaceTest/sim3.csproj` has absolute paths to a clone at `/home/claude/nostravector-remastered-unity-version`; change them if it lies elsewhere.
`dotnet build`, then `sim3.dll test`, `play` or `sit`. The `test` run compares with `/tmp/oldnames`: the names of ships 1 and 3000 on two lines, `Celestra Eclipse` and `Rostra Errant`.
`shaders.py` needs dxc and the ShaderLibrary folders of the URP and core packages from the PC's `Library/PackageCache`.
