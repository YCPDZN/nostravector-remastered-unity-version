# Checking space without Unity

In this folder, with .NET 8:

- `dotnet build sim3.csproj`, then `sim3.dll test`, `play`, `sit`, `keys` or `folk` (`folk 1` to `folk 8` for one part of it: who lives where, talking and sparring, Terra Imperia, towns, cabins, speed, the Catharsis, the other realms). `test` compares with `/tmp/oldnames`: the names of ships 1 and 3000 on two lines,
  `Celestra Eclipse` and `Rostra Errant`.
- `python3 look.py <folder> <scene> ...` draws pictures; the scenes are listed at its top. Needs glslang-tools, spirv-cross and node with playwright
  (`NODE_PATH`). `WIDE=2560` makes them larger. It also says so when a shader makes a number that is none.
- `python3 shaders.py <Editor/Data>` compiles every pass of the space shaders with Unity's own compiler against the real URP library. The folder comes
  out of `https://download.unity3d.com/download_unity/b22767f04f04/LinuxEditorInstaller/Unity.tar.xz`; its `Managed/UnityEngine` also serves to compile the C#.

`turnt [moves|who|party|ride|storm [carax]|poses <file>]`: the party in the player's house: how they move, who is turnt up, what goes on there, a ride on the roof of a rover, and what they do in a storm. `moves.py` draws the poses.

`nature [words|lines|crowd|talk|idol|hoe]`: what residents are (rude, homeless, a police officer, ...): what makes them so, what they say, what they do to each other, alms and rehab, and the autograph. `lodge` takes a homeless one in.

`homes`: companions, building, orders, rovers and teleporters on other worlds and in stations. The classes are the ones of the Earth.

`new`: residents who are made in the middle of the game, and who comes along when an older save is loaded.

`mountain`: Khazglar on Olympus Mons. `mountain guild` for the residents' part in the fights; `GUILD=6` takes that many of them along on `mountain climb` and `mountain throne`.
`james coup`: the fall of Eris after James Brown, with Nyrexia in the crew and without, and who holds the court afterwards.

`diplomacy [rules|sheet|space|ground]`: the realms, wars and what comes of them, colonies and governors, lent companions, patrols in space and the garrison of a world.

`cygnus [decks|storm|bridge|kill|ship]`: the Cygnus Terra Imperius, from the hangar to her helm, and flying her. `cygnus fight .6 4` for Tigris alone (skill and seed), as `james fight .6 4` for James Brown.
`mascar [taunts|conquest|ground|space|chapters|town|fights]`: Orion Mascar at his house, in the Mascar Frame and in space. `mascar fight .65 1` for one fight on the Earth, with a bot of that skill and seed.
`menus`: who stands on the main menu of Chapter III at each step of the story, and Hawthorne at his lowest. `look.py` draws them as `menu-<height|risen|orion|reigns|alone|zark>[-<seconds>]`.
`far [charon|eris|fate]`: Charon and Kizna, Nyrexia on Eris, and the choices that are remembered.
`mountain talk` for what the companions say in those fights and how often, `mountain sol` for when Hawthorne comes down on Mars and whether his film has all its recordings.
`decks 1`, `decks 2` and `decks 3`: the inside of the ships. The plans of 242 ships, going aboard, the lift, who stays aboard, saving, and the ramp in a station and on the ground. `decks plan` and `decks planjewel` print a plan as JSON.
`look.py` draws a deck as `deck-<nostra|jewel|number>-<deck>[-<place>[-<turn>]]`, with `m90` for a turn of -90.

`saves back`: a game that is saved and loaded goes on exactly where it was, in flight, in stations, aboard, on worlds and in the mountain.

`grave`: Josiah Williams II at his father's grave: the churchyard, the whole scene with both answers, and the way there from space. `look.py` draws it as `yard-<road|above|walk|stone>`, and `yard-0` to `yard-21` for the view of each line.

`affairs`: MC Irie rings, his table in The Salt Lantern, Daniel Brown's farmhouse with and without Croxian Mascar, who is away meanwhile, and all of it from space, in the real rooms. `look.py` draws it as `ring-0` to `ring-4`, `plan-room`, `plan-0` to `plan-7`, `house-<out|room|boy>` and `house-0` to `house-40`.

`malia ships`, `scene`, `dead` or `skip`: Malia de Toro and Nico aboard, and the fight in the middle of it. `plan ground`, `faces`, `her`, `echo`, `him` or `looks`: MC Irie's three errands, the bunker on Mercury and the previews. Each part can run at the same time as the others. For `look.py`: `malia-1-jewel-30` (Croxian alive, which ship, tenths of a second; `f40` into the fight, `a15` after it), `bunker-far`, `door`, `in`, `back`, `talk-20`, `informant-room`, `informant-30`.

`commons door`, `room`, `fight3`, `alone`, `orion`, `sworn` (residents who defend him), `voice` (what comes after the fight), `flight` or `preview`: Darius Ancin in the House of Commons, from the door in New London and back to it. For `look.py`: `house2-empty`, `house2-back`, `house2-talk-<seconds>`, `house2-fight-<seconds>`, `house2-knee`.

`hall <file>` writes the throne room of Zark's nightmare to a file, to look at it with something else. `hold dream`: how it takes them aboard, and how they come to.

`fists [moves|bout|war|learn|crowd]`: the martial arts. Every move and string by itself, the keys in a bout, whole bouts in every style against somebody who fights back, learning a style, and residents who fight each other. `fists poses <file>` writes where every joint is during each move, and `python3 moves.py <file> <picture> [<part of a name>...] [turn=<degrees>]` draws it (needs pillow).

`rifle [moves|lesson|bout|arms]`: Orion's way with the carapace rifle, with and without his lesson, the lesson itself, and a bout. `rifle poses <file>` writes where every joint is during each move. Pictures: `lesson-20`, `lesson-365` (tenths of a second into it).

`hold layout`, `city`, `sneak`, `fight` or `ship`: the hold under Ulmira I, from the door in the city to the way out, and the ship that the Catharsis have taken. `hold big` lists whatever is large around the player down there. Pictures: `hold-yard`, `hold-stand`, `hold-cell-30`, `hold-fight-24`, `hold-rifle`, `hold-deck-45`, `hold-mouth`.
`lines`: one press shows all the words of a line and leaves the voice alone, the second goes on, and a scene is skipped by pressing Esc twice.

`./decls.sh`: looks through every script of the game, also those the simulator leaves out, for names that are used twice. Run it before anything goes to Unity.

`bastion course`, `old`, `road`, `sworn`, `malia`, `boss 2` to `boss 5`, `orion`, `home` or `preview`: the siege of Carax, from the map to the city. `look.py` draws it as `tower-<0 to 5>-<metres in>-<turn>-<tilt>`.

`cozy <folder>`: a plain house and the home of `ShowHome.cs`, each piece of them held against the rules in `Builder.cs`: `Cozy3.cs`. `node cozy.js <folder> <three from npm> house-out cozy-out cozy-in cozy-garden cozy-side cozy-room` draws them, with three.js and not with Unity. `garden`: what one can do with a home, with the keys: groups, copying and taking back, sitting, picking, cooking, lamps, chests that pay, stages, and residents by the fire (`Garden3.cs`).
