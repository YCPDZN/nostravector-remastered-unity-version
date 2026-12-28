# IRIENEVERLIED: the longer Chapter IV

Written on 27 December 2026, and kept up to date part by part.

## What the user has said

- Chapter IV is going to be a **significantly longer chapter**. The outline below is theirs, in their order.
- Thomas Hawthorne's Catharsis form does not appear yet, and comes back much later, together with Lord Zark. They will say when.
- If Croxian was killed and Orion Mascar is left alive, Orion is the **Grand Imperarch**: on the main menu of Chapter III and under Terra Imperia there, on the main menu of Chapter IV and under the Catharsis there (`Era.OrionReigns`). Ad-Nostra does not leave him standing outside: the town helps to drive him off (`Combat/Defenders.cs`).
- Hawthorne's main menu in Chapter III has two states. At his height whoever still serves him stands there (`StationProgress.Guards`); at his lowest, after Silas's rebellion, it is only him, and he breaks the Earth in half (`HawthorneAlone.cs`). With Orion alive there is no ridge between Hawthorne's death and the time skip.
- **Lord Zark does not appear until much later.** On the main menu of Chapter IV it is Darius Ancin who holds the world, alone or with Orion. When Zark comes, Taravesh, Tajiri Juko, Draven and Hawthorne's Catharsis form stand with him. They will say when. The switch is `Era.ZarkBack`.
- The files of those four, and Zark's own, are redacted in the Nostrapedia until the player has met them. When a part of the story brings one of them face to face, call `save.station.Meets("taravesh")`, or `tajiri`, `hawthorne`, `draven`, `zark`.
- In Chapter IV Darius Ancin is with the Catharsis (Lawful Evil), on the main menu and in the Nostrapedia. In every other chapter he is with the leaders.

## The outline of Chapter IV

The names are the user's. "Browser" is `index.html` in `YCPDZN/nostravector-remastered`, with the line where to begin reading.

| # | Part | What there is to go by |
|---|------|------------------------|
| 1 | The While You Slept. **Done**: `Slept.json`, `SleptMap.cs` | Browser, 26209: the narrator over the map, CH4NARRATOR1-10. Sets `timeSkip` |
| 2 | Archiostal space station, and obtaining the Jewel of Archamus. **Done**: `SpaceWakes.cs`, `SpaceHosts.cs` | Browser, 26588 (waking, Am-Grek and the voice), 30698 (inside Archiostal), 25969 (the Jewel). The user says the dialogue is there |
| 3 | The Vengeful Mascar: Orion's boss fight of Chapter III. It can be done in Chapter IV **and** V, depending on the ending. **Done**, and on the user's word for Chapters III, IV and V: `MascarFight.cs`, `Vengeful.cs`, `SpaceMascar.cs` | Browser, 19130: three phases. What leaving him alive does to the ending is still to come, with part 15 |
| 4 | Finding Josiah Williams II. **Done**: `Graveside.cs`, `Churchyard.cs`. The user wants him to look like the companion: `CompanionFile.Get("josiah2").Look(catalog)`, with nothing painted over | Browser, 29370 and 29426: at his father's grave |
| 5 | Meeting MC Irie in Ad Nostra | Browser, 13714 has a cantina fight with Irie; the Ad Nostra repos |
| 6 | Fighting Darius Ancin in the House of Commons, New London | New. The place: browser, 21838 and 14395, and our own New London |
| 7 | Finding the weapon in Ulmira I, the old capital of the Catharsis | New |
| 8 | The ship gets attacked | Browser, 7715 (`shipClear`, retake the Jewel) and 32734 (Zark's nightmare after the brood) |
| 9 | Return to Hak | Browser, 7715 (`hakMet`: Alphinos, on Aridaxx) |
| 10 | Create 5 species | Browser, 20274 (uplift) |
| 11 | Tamez | Browser, 32690, 29924, 29953: Tyrotaronus's house, and the night there |
| 12 | Xonexi: 10 floors, and the next choice | Browser, 31601 (the outpost), 24105 (destroy it or take it) |
| 13 | Siege of Ulmira I | New |
| 14 | Carax | Browser, 19878, 20063, 20135 |
| 15 | Endings | Browser, 20599 (`ch4Ending`): good, neutral, bad, and as a villain (20705) |

Ask the user before building the part in question, not all at once:

- 5: does it take place in the Ad Nostra game's own places, or is Irie met somewhere in this one? He can already be a companion here.
- 6: what happens to Ancin afterwards, and is it a choice that counts? His lines have to be written and recorded.
- 7: what is the weapon, and who is it for?
- 13: who holds Ulmira I, and who comes along?

## Where the story stands

1. Sol is free, five jumps in the Nostra, something is aboard, the escape pod, the Nostra is lost (`SpaceNostra.cs`).
2. Darius Ancin's betrayal, "CHAPTER IV" (`Betrayal.json`). `save.chapter` is 4 from here, and the party waits in `station.parted`.
3. Adrift in the pod, the first landing, the wanderer dies, Archamus comes, "TO BE CONTINUED" (`Landfall.json`). `station.landfall` is set. Then the main menu.
4. The two years while they slept (`Slept.json`), which set `station.timeSkip`: from then on Darius Ancin holds the main menu, and the Catharsis section is there. The game goes straight on from there.
5. Waking on the bier in the gardens of Archiostal, and Am-Grek (`station.woken`). A little later the interface turns blood red and the voice without a name speaks (`station.nameless`, 11 when it is through). Archamus by the lake: the meeting, the galaxy over his hand, the Jewel (`archMet`, `archShown`, `jewelGiven`).
6. The Vengeful Mascar, a side quest, for whoever killed Croxian (`station.mascar`, in `Core/Vengeance.cs`; when, in `StationProgress.Avenged`). It opens in Chapter III once the War of Restoration is called, as in the browser, is silent from the loss of the Nostra until they wake, and stays open in Chapters IV and V until he is dead. In Chapter III his level follows theirs (`Taunts.LevelFor`). He waits at his house on the road outside Ad-Nostra, in the open world, as the user asked: on foot, then in the Mascar Frame, then in space, where he takes a system every 75 seconds, though never the one the player is in. Moves, words, voices and both songs are the browser game's. He looks like the companion Orion, as the user asked, not in the crimson of the browser. Killing him is one of the choices that count.
7. Josiah Williams II at his father's grave, in the churchyard of Uxbridge outside New London, in the open world (`Scripts/Ferry/Graveside.cs`, `Scripts/World/Churchyard.cs`). Asking about the Catharsis sends the player away, and they can come back; telling him about their own two years brings him along as a companion (`station.josiahMet`, `josiahLight`). The grave is there once `timeSkip` is set. Words and all 25 recordings (`Resources/Josiah/`) are the browser game's. Preview: Tools > Nostravector > Josiah at the grave. In the browser he is also on Earth in Chapter III, without the grave and with one line (`josiah_ch3`); that is not in here.
8. **Nothing yet after that.** The goal says "The first world of the Catharsis, to be continued": he has told them where the ships are. Next is part 5, MC Irie in Ad Nostra; ask the question below first.

## Still open

- The fights with Orion Mascar have only been played by a bot, never watched in Unity: Tools > Nostravector > The vengeful Mascar. How hard he hits and how long he lasts are at the top of `MascarFight.cs` (`Afoot_`, `Hull_`, `Blow`, `Shot`).
- The last version of `Landfall.json` (Archamus no longer bows, so his staff stays whole) has not been watched in Unity.
- Not recorded yet: Silas_1-13, Alexia_11-15, Vishara_1 and Hawthorne_1-10 for `Resources/War/`, Young_1-6 and Bye_1-3 for `Resources/Siege/`. The words are in `War.cs` and the siege's files. Without a recording a line is only written.

## How it was made and tested

- Films are JSON in `Resources/Nightmare/`, written by `Tools/Films/war.py` and `loss.py`. Places are drawn in `NightmareSets` (`NightmareLoss.cs` and its neighbours).
- `cd Tools/SpaceTest && dotnet build sim3.csproj -v q -o /tmp/sim`, then `dotnet /tmp/sim/sim3.dll loss`, `war chain`, `war previews`. `all.sh` is the full round. The full round was not run again after the loss of the Nostra; `loss` and `war` pass.
- Look at it in Unity: Tools > Nostravector > The loss of the Nostra. Never stop or change anything while the user is playing. They like live previews, not recordings, and they like it quick.
- Their project on the PC is not a git clone: changed files are copied there, and what Unity makes is copied back.
