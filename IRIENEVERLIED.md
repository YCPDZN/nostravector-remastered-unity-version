# IRIENEVERLIED: the longer Chapter IV

Written on 27 December 2026, and kept up to date part by part.

## What the user has said

- Chapter IV is going to be a **significantly longer chapter**. The outline below is theirs, in their order.
- Thomas Hawthorne's Catharsis form does not appear yet, and comes back much later than Lord Zark's menu. They will say when.
- If Croxian was killed and Orion Mascar is left alive, Orion is the **Grand Imperarch**: on the main menu of Chapter III and under Terra Imperia there, on the main menu of Chapter IV and under the Catharsis there (`Era.OrionReigns`). Ad-Nostra does not leave him standing outside: the town helps to drive him off (`Combat/Defenders.cs`).
- Hawthorne's main menu in Chapter III has two states. At his height whoever still serves him stands there (`StationProgress.Guards`); at his lowest, after Silas's rebellion, it is only him, and he breaks the Earth in half (`HawthorneAlone.cs`). With Orion alive there is no ridge between Hawthorne's death and the time skip.
- **Lord Zark does not appear in the story until much later.** On the main menu of Chapter IV it is Darius Ancin who holds the world, alone or with Orion, until the voice in the House of Commons. After that it is Zark with Tajiri Juko, Taravesh and Draven (`Era.ZarkBack(save)`). Hawthorne's Catharsis form is not there yet, and they will say when: `Era.HawthorneBack`.
- The files of those four, and Zark's own, are redacted in the Nostrapedia until the player has met them. When a part of the story brings one of them face to face, call `save.station.Meets("taravesh")`, or `tajiri`, `hawthorne`, `draven`, `zark`.
- In Chapter IV Darius Ancin is with the Catharsis (Lawful Evil), on the main menu and in the Nostrapedia, until they know that he is a fake. In every other chapter he is with the leaders.

- Part 5, in their words: MC Irie calls the wanderer, like Nico did to Orion in Chapter II, and says to meet him in The Salt Lantern. This dismisses Nico, and if Croxian is spared him and Orion leave as well, for a while. Irie says that he devised a plan to defeat Darius Ancin, but first Daniel's affairs have to be taken care of; then come back to him. Daniel's affairs are the story of Orion Brown's true father, from the Remastered browser game.
- Malia's discovery has the fight mechanic: Nico faces her, and Malia has her combat dialogue there. The photo in the version without Croxian is an HD picture of the real models of him and Nico.
- Irie's plan: three markers, in any order. Speak to Tigris on the 2nd floor of Archiostal; speak to Silas Brennan in the old Terra Imperia bunker in the Caloris Basin on Mercury, where Hak killed Thomas; create 5 residents. Silas and Tigris could not be followed in Chapter III, so here they come along and become true companions.
- Part 6, in their words: after all three objectives, enter the House of Commons and fight Darius Ancin. He is level 35. While they battle him, he calls Federation soldiers to attack.
- The Jewel of Archamus jumps further and gets more out of a warp cell than any other ship: 30,000 light years, 10,000 to a cell (`Decks.OfArchamus`, `ShipDesign.perCell`).

## The outline of Chapter IV

The names are the user's. "Browser" is `index.html` in `YCPDZN/nostravector-remastered`, with the line where to begin reading.

| # | Part | What there is to go by |
|---|------|------------------------|
| 1 | The While You Slept. **Done**: `Slept.json`, `SleptMap.cs` | Browser, 26209: the narrator over the map, CH4NARRATOR1-10. Sets `timeSkip` |
| 2 | Archiostal space station, and obtaining the Jewel of Archamus. **Done**: `SpaceWakes.cs`, `SpaceHosts.cs` | Browser, 26588 (waking, Am-Grek and the voice), 30698 (inside Archiostal), 25969 (the Jewel). The user says the dialogue is there |
| 3 | The Vengeful Mascar: Orion's boss fight of Chapter III. It can be done in Chapter IV **and** V, depending on the ending. **Done**, and on the user's word for Chapters III, IV and V: `MascarFight.cs`, `Vengeful.cs`, `SpaceMascar.cs` | Browser, 19130: three phases. What leaving him alive does to the ending is still to come, with part 15 |
| 4 | Finding Josiah Williams II. **Done**: `Graveside.cs`, `Churchyard.cs`. The user wants him to look like the companion: `CompanionFile.Get("josiah2").Look(catalog)`, with nothing painted over | Browser, 29370 and 29426: at his father's grave |
| 5 | Meeting MC Irie in Ad Nostra, and whose son Orion Brown is. **Done**: `Ferry/Affairs.cs`, `Space/SpaceIrie.cs`, then `Space/SpaceMalia.cs` and `Space/SpacePlan.cs`. The outline is the user's, in "What the user has said" | Browser, 33153 (`nhLines`): the farmhouse, NICOHOUSE1-70 |
| 6 | Fighting Darius Ancin in the House of Commons, New London. **Done**: `Space/SpaceCommons.cs`, `Space/Commons.cs`, `Space/CommonsView.cs` | New. The place: browser, 21838 and 14395, and our own New London |
| 7 | Finding the weapon in Ulmira I, the old capital of the Catharsis, and freeing the true Darius Ancin, who is held captive there | New |
| 8 | The ship gets attacked | Browser, 7715 (`shipClear`, retake the Jewel) and 32734 (Zark's nightmare after the brood) |
| 9 | Return to Hak | Browser, 7715 (`hakMet`: Alphinos, on Aridaxx) |
| 10 | Create 5 species | Browser, 20274 (uplift) |
| 11 | Tamez | Browser, 32690, 29924, 29953: Tyrotaronus's house, and the night there |
| 12 | Xonexi: 10 floors, and the next choice | Browser, 31601 (the outpost), 24105 (destroy it or take it) |
| 13 | Siege of Ulmira I | New |
| 14 | Carax | Browser, 19878, 20063, 20135 |
| 15 | Endings | Browser, 20599 (`ch4Ending`): good, neutral, bad, and as a villain (20705) |

Ask the user before building the part in question, not all at once:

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
8. MC Irie (`station.irieCalled`, `irieMet`, `danielDone`, `irieBack`). A little after Josiah he rings the wanderer, on Earth with a scene and in space over the radio. Nico goes ahead to the farmhouse, and Croxian and Orion with her if Croxian was spared: nobody has them along until it is over (`StationProgress.Ahead`, `Party.Steps`; they keep what they carry). At his table in The Salt Lantern he says he has a plan to defeat Darius Ancin, but Daniel's affairs come first.
9. The farmhouse. With Croxian there it is the browser game's scene, all of it, in the takes for Chapter IV and with Orion: the boy is Croxian's son. Without him (he was killed) Daniel and Nico have eight of the same lines and nothing is revealed, as in the browser. The house has been put in order (`Farmhouse.Mended`, from the escape from New London on), Daniel is at home from Chapter III on and can be visited, and the boy, two years old, sleeps in the back room. All 81 recordings are in `Resources/Daniel/`. Previews: Tools > Nostravector > MC Irie and Daniel Brown.
10. Aboard the ship, the first time after the farmhouse, Malia de Toro finds out (`station.maliaKnows`, `Space/SpaceMalia.cs`). With Croxian alive she has heard it from him; if he was killed she finds a photo of him and Nico (`Resources/Malia/Photo.jpg`, made from the real models). In the middle of it the player is Nico and spars with her with bare hands, win or lose. She shouts her recorded combat lines (`Companions/Malia_Villain_*`); in the photo version she does not say a word, as in the browser. Recordings 1-38 are the browser's. Its last two, Orion's coda, are left out: he speaks of Thomas as if he were alive.
11. MC Irie's plan (`Space/SpacePlan.cs`, from `station.irieBack` on). At his table he asks for three things, in any order: Tigris in the Underward of Archiostal (Echo, one of her people, if she was killed), Silas Brennan in the old bunker in the Caloris Basin on Mercury (`Space/Caloris.cs`, the same drawing as in the film in which Hak kills Thomas), and five new residents (`station.tigrisTold`, `silasTold`, `faces`). Once they have spoken, Tigris and Silas are companions like all the others (`station.company`, `CompanionLines.json`); Echo is not. The outline is the user's, the words are new and recorded by the user. What they say prepares part 6: Ancin sits alone in the House of Commons once a week, Tigris's people leave a door open, and Silas calls the garrison away for a quarter of an hour.
12. The House of Commons, once all three are done (`StationProgress.ToAncin`). In at the door of Parliament in New London (`Ferry/Affairs.cs`, `IntoTheHouse`), which loads the space scene with `SpaceDirector.InHouse`; the save stays before the door, as under the station on the ice. The room is that of the trial without the Table and the front benches. Darius Ancin sits in the Speaker's chair as **his own model** (`CompanionFile.Get("darius").Look`, nothing painted over: the user asked for that), level 35 always. He has a word for Tigris and Silas if they are along. In the fight he calls the guard three times, 3, 4 and 5 soldiers of the Federation, who come in by the doors. Whoever falls starts again at the doors. When the fight begins everybody hears that the player’s realm (its name under Diplomacy) "called a war of vassalisation on the HFOS", once (`station.houseWar`). It is a message only: no war is entered under Diplomacy. Residents whose bio says that they are friends or members of the HFOS come in by the doors and defend him, up to ten (five on phones), the strongest first; they kneel and are never killed (`Loyalists.Friend`, `Rallies_`). A bot with three companions needs about three minutes; alone and clumsy it falls four times. Once he is on his knee the lamps go out and a voice speaks: `????` on the screen, Lord Zark, who does not show himself (`Commons.Enough` to `Commons.Tells`, `Undone`). The user's plot: this Ancin was nothing more than a fake, and the true one is held captive in Ulmira I, where they go for the weapon anyway. There is no choice to spare or kill him: the voice kills him with magic. That sets `station.ancinFake`; a save that has only `ancinBeaten` hears it when it goes in again. **Part 7 comes next.**

## Still open

- Everything said in the House of Commons is recorded (`Resources/Commons`), apart from what the voice and the fake say to each other (`Zark_1` to `Zark_8`, asked for as ZARK1 to 8, and `Ancin_21` and `22`, as DARIUS21 and 22), with what he shouts during the fight (`Commons.Gloats`). The user wants Ancin vile in there, calling himself a dictator to their face and saying that he enjoyed it. His plan, in the user's words: a Terran empire, from Earth to Malana to Aridaxx to Karribassa to Archiostal, and Carax for himself. Orion Mascar answers him (`Commons.Orion`, the user's words), only if he is alive and Croxian was spared.

- Malia's scene, the plan and the House of Commons have been tested and drawn with stand-ins, never watched in Unity: Tools > Nostravector > MC Irie's plan.
- The fights with Orion Mascar have only been played by a bot, never watched in Unity: Tools > Nostravector > The vengeful Mascar. How hard he hits and how long he lasts are at the top of `MascarFight.cs` (`Afoot_`, `Hull_`, `Blow`, `Shot`).
- The last version of `Landfall.json` (Archamus no longer bows, so his staff stays whole) has not been watched in Unity.
- Everything in the war and the siege is voiced, apart from Vishara_1 (`War.cs`) and Bye_1-3 (`Siege.cs`). The user wants those four to stay text only: do not ask for them again.

## How it was made and tested

- Films are JSON in `Resources/Nightmare/`, written by `Tools/Films/war.py` and `loss.py`. Places are drawn in `NightmareSets` (`NightmareLoss.cs` and its neighbours).
- `cd Tools/SpaceTest && dotnet build sim3.csproj -v q -o /tmp/sim`, then `dotnet /tmp/sim/sim3.dll loss`, `war chain`, `war previews`. `all.sh` is the full round. The full round was not run again after the loss of the Nostra; `loss` and `war` pass.
- Look at it in Unity: Tools > Nostravector > The loss of the Nostra. Never stop or change anything while the user is playing. They like live previews, not recordings, and they like it quick.
- Their project on the PC is not a git clone: changed files are copied there, and what Unity makes is copied back.
