# NOSTRAVECTOR Remastered (Unity)

A sci-fi game made in Unity: the Unity version of Nostravector Remastered.

## Open it

1. Install Unity **6000.6.7f1** from Unity Hub.
2. Clone this repository and add the folder in Unity Hub. The first open takes a few minutes while Unity imports the art.
3. Open `Assets/Nostravector/Scenes/MainMenu.unity` and press Play.

## What's in it so far

- Main menu, with settings and credits. **Continue** and **Wanderers** appear once a character exists
- **New Game** opens character creation, including the difficulty: Narrative, Easy, Normal, Hard, Brutal or Hell. It can be changed later under **Wanderers**
- Character creation: Human, Erisian, Chompy, Grek, Taredesiban, Oilkoumene, Hamadalian, Minotaurus, Grob and Conqrix, each as male, female or non-binary, with skin tone and armour colours, and a beard that can be switched off for male and non-binary characters of the bearded species and for bearded human faces
- Human armour, face and hair are chosen separately. Men start in Hawthorne's armour and can switch to Young Thomas's, Darius's, Croxian's, Orion's, Young Orion's, James's jacket or the space suit, with nine faces and eight hair styles. Orion (young, with the eyepatch and old) and Hawthorne can be clean-shaven. Women have Talina's, Inés's, Malia's and Nico's clothes or the space suit, with four faces and six hair styles. The women's faces are only for women and for non-binary wanderers of that build
- Soldiers: the armour of the Human Federation of Sol (blue and gold) and of Terra Imperia (black and cyan), for men and women, with every face, skin tone and colour. Each has a helmet with and without goggles among the hair styles. They carry a pack of their own, and the jetpack uses it. The guards in Ad-Nostra, The Salt Lantern and New London wear it, each with a face of their own, and a sergeant of Terra Imperia walks through Ad-Nostra
- The Oilkoumene are black. Their model is coloured for Tyrotaronus, the only blue one, so even their first skin tone is painted on (`dyedSkin` in `Data/Species.json`)
- The Minotaurus fly on their own wings instead of a jetpack. Their skins are the colours of Horpmala's officers in Nostra Tactics 1, and their trim colour is the fire in their hide
- Every species wears a cape, dyed to match the trim colour. James's jacket goes without. In the Nostrapedia Thomas Hawthorne wears a black one; `cape` in `Data/Nostrapedia.json` is its colour. The Erisian cape is cut to fit Humans, Chompy, Grek and Oilkoumene; Taredesibans, Hamadalians and Grob wear the cape or coat on their own model, the Minotaurus have wings instead, and the Conqrix have chimneys. A body whose shape changed since has its cape in a file of its own, as in `Art/Cape/Cape_Oilkoumene.fbx`
- The main menu has its own theme (`Audio/Theme_Menu.mp3`). The research station has its own song (`Audio/Music_Menu.wav`). The open world and the prologue have the four Antarctica tracks (`Audio/Antarctica_1.mp3` to `_4`), shuffled with 9 to 25 seconds of quiet between them. They step back for scenes, voices and the pause menu, and each scene's music fades into the next
- The character you create takes the astronaut's place on the main menu
- A villain's main menu: from alignment -34 on, the ridge is gone. The wanderer stands in the dark with a burning Earth between their hands, twitches, laughs and says the villain lines of the browser game, a hundred for each species and a hundred for anybody (25 for each of the four newest species so far; `Resources/Menu/Villain.json`); nobody is named before the story has named them. **Reduced motion** leaves out the blackouts, the jolts and the shocks. **Tools > Nostravector > Preview the villain's menu** shows it for any wanderer, until it is switched off again or Unity is closed. **Tools > Nostravector > Preview a dream** starts the game in the dream of any species, without touching a save
- The prologue plays when a new character sets out: the Milky Way, Earth and Antarctica, then the wanderer's collapse and James Brown's rescue. It ends on the Chapter I card and leads into the research station. Space, Enter or a click moves on a line; Esc skips the current part
- The Nostrapedia: 27 files in six sections, each with its character standing on the ridge. They are redacted until their chapters are reached: bars instead of words, and a black outline on the ridge. In Chapter I that is all of them
- **Wanderers**: a save can hold many wanderers, each with their own story. Send one into the world and they become a *resident*: they live on by themselves, gain levels and can never be played again
- **Import a character**, under **Wanderers**: brings young Thomas Hawthorne over from ORION, in the model he has there, Javek from the browser game, or Lord Sevirrus, the usurper prince of the Chompy Empire, the last two with their voices, as companions. Choosing somebody again lets them go. *The Project BC characters are coming in a later update*
- Three save slots, as in the browser game: **Save game**, **Load game** and **Delete a save** on the main menu, and in the pause menu (Esc) in the research station and on the ice. A save puts you back exactly where you stood. The game also keeps itself up to date for **Continue**. A new game never costs you the old one: it goes into an empty slot first, and when all three are full you choose which one it takes
- The research station: the wanderer comes round in a bunk, talks to James Brown, looks at five things and sleeps. In the dream the leader of their own species speaks: Darius Ancin, Vishara, Hak, Am-Grek, Timpur IV, Tyrotaronus, Horpmala, Javek, or Flandra and Flacario together. The Conqrix do not dream of the dark: they see Steca, its blue plains and red rivers, and Obsidnia speaks to them out of his prison cell there. When they wake James is gone and the hatch is open. E uses things, dragging looks around, Esc leaves and keeps your progress
- Antarctica: once you have gone out through the hatch, **Continue** puts you on the ice beside a lantern, where the residents spend their time. They walk, mine, talk, race, dance, spar and argue, and you can talk to them. WASD or the left stick walks, Shift runs, dragging or the right stick looks around, E or the bottom gamepad button talks, Esc leaves
- The whole Earth: Antarctica is one end of a planet 1,000 km around with the real continents, seas and climates. It can be crossed on foot, by jetpack and swimming, with a 40-minute day. The world has a time of its own, shown under the name of the place: it only goes on while you play, and it is kept in the save. The Nostraphone shows the real time. The map (M) shows where you are and how many of the seven continents you have reached
- Finding James: his tracks lead from the station to a meeting with Silas Brennan, an armoured officer of Terra Imperia. Speak to him afterwards and he comes along
- Levels, as in the browser game: a wanderer learns from the story, from new places and continents, from mining, felling, crafting, building and walking, and from sparring, more so against somebody better. The first level takes 200 XP, the highest is 100, and the difficulty has its say. Each level brings 2 more health and 1% harder blows, in a bout as well as against Croxian and the lions. Levels 20, 50 and 80 make mining and felling faster. The level and its bar are in the corner of the screen. Companions come with a level of their own and rise with you from the day you met. A save from before there were levels gets what its wanderer has already lived through, and a wanderer who is sent into the world goes on from the level they had
- Give orders: every companion takes them, James, Thomas, Javek and Sevirrus alike. Press G (d-pad left, or ORDERS on a phone), or walk up to one of them and press E. Mine, Explore, Meet me back at base, Wander around, Follow me, or Build a house near me; keys 1 to 5 give the first five straight away. Orders go to one of them or to everyone, and each answers in their own voice. What they dig up goes into your bag. *More companions will be added in a later update*
- Trading weapons: every companion can carry whatever the wanderer can, in the same way. Each brings a weapon of their own: James an ice axe, Thomas a service sabre, Javek the Collective glaive, Sevirrus his black sword and Orion the Lion of Harbin, an energy sword with a blade of blue light as in Nostra Tactics 2. Choose "Trade weapons" in a companion's orders to give them one out of your bag for the one they carry, theirs included, and hold it yourself. They draw when you do. Against the lions of Chapter II everybody who came along fights with what they carry. In sparring a companion's weapon counts as made of the same stuff as yours, so a bout stays fair. When James leaves, or somebody imported is let go, what you gave them is back in your bag and their own weapon goes with them
- Combat lines: companions speak when a bout begins, when they are hit, when they win one, when you are in trouble and when you win. Heroes and villains have different ones, and which a companion uses follows their alignment. James has a single set in Chapter I
- Alignment, as in Knights of the Old Republic: you and your companions start neutral, and what you do moves you between Awakened Villain (−100) and Enlightened Hero (+100). Sharing supplies, giving to somebody who is cold and leaving lights are good deeds; intimidating, robbing and hitting harmless animals are evil ones. Heroic companions approve of good deeds and villainous ones of evil deeds. If they approve they move towards your side, if not they move away from it. Clothes darken on the way down. Press L for the chart, or choose Alignment in the pause menu or the orders. Nobody can read James
- Moving: walk (Ctrl), run, sprint (Shift), jump (Space), jetpack (hold Space), swim, and a three-hit attack (click or F) that breaks stones. The same moves work for all ten species
- Crafting: hit rocks, bushes, trees, ore and supply crates, open the bag (C) and make tools, furniture, armour, a teleporter or a rover. Most things need a crafting table or a furnace in reach
- Ore: coal, iron, frost crystal, obsidian, lapis, gold, emerald, ruby, sapphire, diamond, sunstone, lunar ore and bedrock, each in the parts of the Earth that suit it, and each needing a good enough pickaxe. What is mined comes back after some hours. Carax ore makes the best of everything, but it is only found on Carax, which cannot be reached yet
- Weapons: swords, battle axes, spears, naginatas and scythes of stone, metal, gems, sunstone, lunar ore and Carax ore. What you choose is in your right hand, whatever your species, and the pickaxe comes out by itself for ore. Axes fell trees faster. Residents carry their own, and so do some travellers
- Fighting: three quick blows, a heavy one (hold the button), a guard, a roll (V with a direction) and a hop back (V without). The moves work anywhere, for all ten species
- Sparring: choose "Care to spar?" at the end of a companion's orders, or ask anybody else in a conversation. Both sides have health and stamina, and the camera stays on your opponent. Raise your guard just before a blow lands and it is parried, which leaves them open. Strike just before it lands and you go straight through them (a flash counter). The difficulty of the save decides how short those moments are and how well others fight. Armour takes part of every blow. Nobody is hurt, and all that is kept of a bout is the experience. Walk away to end it
- Building (B): floors, walls, doors, windows, roofs, stairs, pillars and railings of wood, stone, metal, solar, lunar, obsidian or bedrock, as many storeys as you like. Beds, chests, mannequins, signs and lanterns stand wherever there is room
- Sleeping: in any bed. From nine at night until five in the morning, by the sun where you are, you drift into a dreamless sleep of seven to eight hours; by day it is a nap of three. Nobody has to sleep: from ten at night the game suggests it once, and staying up costs nothing. Not in the super blizzard or a fight, nor while Nico is waiting for you
- Eleven sets of armour in four pieces, which keep out the cold. A mannequin holds a set and swaps it with yours
- Rovers to drive, and teleporters that all reach each other. One already stands by the station. The cities, the wonders and the camps in the wild answer only after the end of Chapter I, and until then nobody walks, drives or flies out of Antarctica (`StationProgress.WorldOpen`). A wanderer who had already seen other continents before this update keeps the open world and can still play the ending
- Living faces: people blink, and their lips follow what they say, by ear when there is a recording and by the letters when there is none. The models have no lids or jaw, so `NVCharacter.shader` makes them, from the measurements of each face in `Resources/Faces.json`. A new face needs a line there. Masks, robots, helmets, eyepatches and sunglasses stay as they are
- A radio in every rover, with three stations so far: Signals From the Core, run by the HFOS, Ad Nostra Radio and Archamus Teachings. A station goes on sending while nobody listens. To add another, put its recordings into `Resources/Radio` and a line into `Radio.Stations` (`Scripts/Crafting/Radio.cs`); Q then goes through all of them
- The camp: a crafting table, a teleporter, James's warning, a shelter, five minutes of super blizzard, and the bed in which Am-Grek speaks
- The end of Chapter I: James offers his rover for the drive to the Ross Sea ferry, about a minute away, and shows who he is on the pier. When he has said his piece there are ten seconds to push him into the water; after that he shoots, and the scene begins again. Croxian Mascar steps off the ferry and the wanderer runs for the second berth. He cannot be beaten, only dodged, parried and outrun; falling starts the chase again. On the way Croxian calls Silas Brennan, who comes from the east with a sword; he cannot be beaten either. The scythe finds them on the deck anyway, goes back to his hand, and leaves them bleeding
- The voyage: the ferry captain on the first night and on the day the coast comes up, the road out of Ad-Nostra at Cape Town, Orion, and the narrator of Chapter II. Every scene can be skipped
- Chapter II, "The Lion of Harbin": the wanderer wakes at Orion Mascar's house and he joins the party. After a short walk his phone rings: a woman in labour, with lions at her door. The two of you run past the dry riverbed to a farmhouse east of town and drive off three lions, which creep up, crouch and leap (roll when they crouch; Orion and whoever else came along fight beside you). Then there is no time for a doctor. Fetch clean sheets and a kettle, tell Nico when to push, and rub the newborn's back until he breathes; he is healthy, but he never cries. The delivery is the one scene that cannot be skipped. Saves that had already reached Africa move over to South Africa and go on from the same spot there
- Ad-Nostra, the harbour town at Cape Town: the town of the browser game, street for street, with its fifteen named townspeople and their lines, its own waypoint on the map and its own teleporter
- The hunt for Nico's husband: three people in Ad-Nostra have seen Daniel Brown, then the harbour clerk sends you to The Salt Lantern. He is there with another woman, who works for somebody in New London. Orion goes for him, and you fight it out as Orion, with MC Irie shouting from the bar (keys below). Losing starts the round again. Then the Federation arrests you both and takes you to New London: report at the Houses of Parliament, meet Thomas Hawthorne, who has one face for humans and another for everybody else, and wait until you are called for your trial. There the story stops at "To be continued"
- MC Irie, Devon “Big D” Clarke: he shouts from the bar during the fight, and stands outside The Salt Lantern once it is over. From Chapter III he can be asked along as a companion (`CompanionFile.IrieFrom`). Until that chapter is here, **Tools > Nostravector > Try MC Irie as a companion** brings him along in Play mode without touching the save
- The nightmare: the first time you are back at the Ross Sea with Orion, by teleporter or by ferry, James Brown and Croxian Mascar come back to you, and you choose what to say to Orion about it. Whoever never goes there has it in New London
- The ferry goes back and forth between Ad-Nostra and the Ross Sea from the day you wake at Orion's: walk to her gangway and press E
- The map shows your wanderers, residents, homes and teleporters, on the whole Earth or nearby, with a list of who is where. Each layer can be switched off
- Places: New London, New Paris, New Kingston, New Beijing, Harbin, New York, New Los Angeles, New Tokyo and Ad-Nostra; the seven wonders (the Colosseum, the Taj Mahal, Petra, Christ the Redeemer, Machu Picchu, Chichén Itzá and the Great Wall) and the Pyramids of Giza; and camps under Everest, in the Rocky Mountains, in the Sahara and in the Gobi. Each has a teleporter. The Himalayas, the Rockies, the Sahara, the Gobi and the other great landscapes are named on the map and as you enter them
- Animals: 60 kinds in herds, packs and flocks, each where it belongs, from penguins and polar bears to camels, llamas and pigeons. Wild ones keep their distance, tame ones can be stroked, and a dog that has been stroked comes along for a while
- Other people: townsfolk in every city and at every wonder, and travellers on the road between them, four in ten of them Human, two Chompy, two Grek, one Erisian and one Taredesiban (`Stranger.Peoples`). They have names and trades, know their own town, and tell you where to go next. They are not residents and are in no save Of every people a man and a woman take turns, so a town never has only the women or only the men of one.
- Residents build houses around the lantern with their name and whereabouts on a sign, make friends, and travel to 32 places on Earth, often together. Go there and you meet them
- Help your fellow residents with their houses: stand at somebody's house and press E. Put up the next piece with material from your bag, or as many as it lasts for; once a house stands there is an odd job every twenty minutes. It brings experience, a little heroism and a thankful text. "Where do you live?" in a conversation leads to "Can I help with your house?", which tells you the way
- Your residents help with your own house too: ask one "Where do you live?" and then "Can you help me with my house?", text them "Help me with my house!", or choose **Call residents to help** at the end of the list of pieces (C, then Build). Up to three beam over to wherever you are, stand beside you in a flash of light and put up what the building lacks: walls, windows, a door and the roof. Where nothing stands near you they begin a small house. They bring wood and stone, and use your own material for anything finer. A terrace beside a house and whatever is behind a railing stay open. When it is finished, or after twelve pieces each, they beam home and rest for ten minutes. Some want your help with their own house first
- Roommates: ask a resident "Where do you live?" and then "Do you want to be my roommate?". It takes a closed room in a building of yours and a bed besides your own, for up to six of them. Some want your help with their own house first. They spend much of their time at your place, put something in your chest every half hour, write to you, and move out when their bed is gone or you ask them to
- Roommates are the player's own residents. They live with the player for good, pay no rent, and put something in the chest when they like
- Tenants are people from the cities: talk to somebody there "About a room…" and ask "Do you want to rent a room from me?", for a low, fair or high rent. They move to the player's house, which needs a bed for them. Rent comes together every half hour, but nobody pays until you ask: there, by text ("rent"), or on the page **Home and rent** (H, the pause menu, or the end of the orders). The dearer the room, the more often they are short, and then you can give them time, take half, or threaten to put them out. It goes into the chest of the house, in goods
- Landlords are people from the cities too: about every second one has a room when asked "Do you have a room to rent?". The first rent is due at once and the next ones every half hour that you play. The landlord is always found at the same corner, "Your room" is on the map, and the player can sleep there. Pay in a conversation, by text or on the same page, or work it off; the price can be talked down once. Three rents may stay open. After that you are put out
- A home: a tenant stays for good if you say "I want you to stay for good", unless you have threatened them and not made up for it. Being good to them (a low rent or none, a rent on you, more time) gets there by itself, at six kindnesses. From then on they never leave, are never short, wait for a new bed when theirs is gone (roommates do too), and bring a present every two hours or so. Only you can still put them out, and that is an evil deed
- Guilds: press U, choose **Guild** in the pause menu or at the end of the orders, or ask anybody you talk to. Up to twelve members: your residents always say yes, people you meet in towns and on the road mostly do. **Follow me** makes them beam over and walk along (six beside you, three on a phone or on Low); while you drive, swim or fly they wait and then catch up. When you like a place, **Make this our base** moves the whole guild there: they bring their houses along, put them up around a lantern within a few minutes, and live there from then on. Move again as often as you like, or back to Antarctica
- The Nostraphone (P, d-pad down, or PHONE on a touch screen), in the open world. **Messages**: write whatever you like to your companions, your residents and the friends you have made. Everybody answers in their own way, tells you where they really are, and sometimes writes first. Companions take orders by text. To make a friend, ask "Can I have your number?" in a conversation. **NostraTube**: short videos that play in the phone, from penguins, pranksters, people with theories and your own residents, with likes, subscriptions and comments by fans, trolls, haters and bots
- Your own NostraTube channel: choose one of fifteen kinds of video, who is in it, and whether the title is honest or clickbait, and hit the mark in three takes. Better takes, company, new places and new ideas bring more views, which go on coming in while you play or are away. Answer trolls and haters kindly, clap back or hide them. 100, 1,000, 10,000 and 100,000 subscribers win a penguin and a parcel of materials
- The leaders of the galaxy have channels of their own at the top of NostraTube: Hak, Vishara, President Ancin, Thomas Hawthorne, Am-Grek, the traveller and Timpur IV, with five videos each. They cook, fish, speak to citizens (Hawthorne only to Humans) and inspect kitchens, where there are rats and no mercy. They appear as themselves, in the bodies they have in the game, with subtitles and no voices
- The journal, on the Nostraphone: pages with a title, your own words and as many pictures as you like. The place and the day are written down for you. Its camera shows what you see, or turns round for a selfie, and everything you take is kept in an album
- The star map, on the Nostraphone: the Milky Way with the same 502 star systems as the browser game, and their 2,162 planets, moons and stations. Drag and zoom it, press a star or search for a star, a world or a realm, and read what is known about it: its star, who holds it, how far it is from Sol, and the type, weather and temperature of every world. Nobody can fly there yet
- Enemies are only met in the story so far; everybody else is there to spar with

## Where things are

| Folder in `Assets/Nostravector` | Contents |
| --- | --- |
| `Scripts` | Menu, character creation, saves, audio |
| `Shaders` | Sky, planet, cloud sea, rock, vector field, characters |
| `Art`, `Audio`, `Fonts` | Models, textures, music and sounds, Lexend (OFL) |
| `Data/Species.json` | Species, builds, colour choices, and who speaks to them in their dream (`leaders`) |
| `Data/Nostrapedia.json` | Nostrapedia files, the chapter that opens each one, and which model it shows |
| `Art/Cape` | The Erisian cape, with one mesh per body, named after the body it fits |
| `Art/Human` | The human wardrobe: headless armour, and `Heads.fbx` with every face and every hair style fitted to each face |
| `Art/Cast` | Story characters, converted from Nostra Tactics 2 |
| `Scripts/Prologue`, `Art/Prologue`, `Audio/Prologue` | The prologue: its timeline is `PrologueDirector.cs` |
| `Scripts/Residents`, `Resources/ResidentLines.json` | Residents: who they are, what they do and everything they say. `Guild.cs` is the player’s guild, `Colony.cs` the houses around its base, `Lodging.cs` who lives with whom (`Scripts/Frontier/Rents.cs` is the rent), and `Scripts/Frontier/Guildhall.cs` the page, the talking and the following |
| `Scripts/Station`, `Art/Station`, `Audio/Station`, `UI/Station.uxml` | The research station and the dream |
| `Scripts/Frontier`, `UI/Frontier.uxml` | The open world: camera, residents, James and the officer, compass and map |
| `Scripts/Companions`, `Resources/CompanionLines.json`, `Resources/Companions` | Companions: `Companion.cs` carries out orders, `Party.cs` gives them and does the talking, `Hut.cs` is the house they build, `Morals.cs` and `AlignmentView.cs` are the alignment chart. The lines and recordings are the browser game's |
| `Scripts/Crafting`, `Resources/Crafting`, `UI/Craft.uss` | `Items.cs` has every item, recipe, material and set of armour; `Pieces.cs` what can be built; `Builder.cs` the rules of building; `OreField.cs` which ore lies where; `Settlement.cs` what stands in the world; `Arms.cs` the weapons and who carries which; `Pen.cs` draws all of it, so there are no model files |
| `Scripts/Frontier/Camp.cs`, `CampStory.cs`, `Resources/Camp` | What the player does with it, and the story from the camp to the dream, with its voices |
| `Scripts/Ferry`, `Resources/Ferry` | The end of Chapter I: `Escape.cs` the way there, `Pier.cs` James, the chase and the scythe, `Voyage.cs` the ship, the collapse and the narrator, `Croxian.cs` how he hunts, `Ship.cs` the ferry, `Farm.cs` and `Lions.cs` the call and the lions of Chapter II, `Birth.cs` the back room, `Town.cs` the hunt for Daniel Brown and the ferry's trips, `Cantina.cs` the scene in The Salt Lantern and MC Irie, `Brawl.cs` the rules of the fight, `London.cs` the arrest's end, Hawthorne and the summons, `Vision.cs` the nightmare, `Blood.cs` drops and stains. The voices are the browser game's |
| `Scripts/World` | Cities, wonders and camps: `Sights.cs` lists them, `Mason.cs` builds them, `SightShow.cs` brings them into view, `AdNostra.cs` is the town of Chapter II. No model files |
| `Scripts/Wildlife` | Animals: `Fauna.cs` says what lives where, `Bodies.cs` shapes them, `Gait.cs` moves them, `Wildlife.cs` decides which are about |
| `Scripts/Folk`, `Resources/FolkLines.json` | Townsfolk and travellers: who they are, and their names, trades and lines |
| `Scripts/Phone`, `Scripts/Frontier/Calls.cs`, `Resources/PhoneLines.json`, `Resources/TubeLines.json`, `Resources/TubeLeaders.json`, `Resources/Stars`, `UI/Phone.uss` | The Nostraphone: `PhoneView.cs` is the phone and its messages, `PhoneTube.cs` the pages of NostraTube, `Texting.cs` finds out what a message is about, `Tube.cs` has videos, views and comments, `FilmReel.cs` and `FilmScenes.cs` draw the cartoons, `FilmStage.cs`, `FilmSets.cs` and `FilmActing.cs` are the studio where people act in their own bodies, `PhoneJournal.cs`, `Album.cs` and `Viewfinder.cs` are the journal, its pictures and its camera, `Handset.cs` is what the save keeps, and `Calls.cs` ties it to the world |
| `Scripts/Galaxy`, `Resources/Galaxy`, `Scripts/Phone/PhoneStars.cs` | The Milky Way: `Galaxy.cs` has every star system and world, `StarMap.cs` draws them, `PhoneStars.cs` is the page on the phone |
| `Tools/galaxy.js` | Takes the star systems out of the browser game |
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
| Give orders | G, E beside a companion, or 1 to 5 | D-pad left |
| Guild | U | Start, then Guild |
| Home and rent | H | Start, then Home and rent |
| Change what you hold | Q or the wheel | Left shoulder |
| In a rover: next radio station, or off | Q | Left shoulder |
| In a rover: next episode or song on that station | R | X |
| Strike, or hold back for a heavy blow | Click or F | X or right trigger |
| Guard | Hold the right mouse button | Hold the left trigger |
| Dodge | V, or Space in a bout | B |
| Look away from an opponent, and back | Middle mouse button | Press the right stick |
| Place | Click or F | X or right trigger |
| Other piece | Wheel, or 1 and 2 | D-pad up and down |
| Other material, turn, take down | T, R, X | D-pad right, left shoulder, left trigger |
| Use, talk, get into or out of the rover | E | Y |
| Alignment chart | L | Start, then Alignment |
| Share supplies with a companion, or intimidate them | 6, 7 | D-pad left, then the list |
| Pause | Esc | Start |
| Nostraphone, and put it away | P | D-pad down, B |
| Map | M, then 1 to 4 for its layers and N for nearby | Select |

### In The Salt Lantern, as Orion

| | Keyboard and mouse | Gamepad | Touch |
| --- | --- | --- | --- |
| Move | WASD | Left stick | Left thumb |
| Punch: jab, cross, hook | J or left click | X | PUNCH |
| Uppercut | K or right click | Y | UPPER |
| Grab and slam | E or L | B | GRAB |
| Block | Hold Shift or Space | Hold the left trigger | Hold BLOCK |
| Rage, when the bar is full | F or Q | Right trigger | RAGE |

## Phones and tablets

- Android and iOS, landscape only. Switch platform under **File > Build Profiles** and build as usual. Set your own **Player > Identification > bundle identifier** before publishing; it is still the one from Unity's template.
- The left thumb walks: a stick appears wherever it lands, a light push strolls and pushing past the ring sprints. The right thumb looks around. JUMP (hold to fly) and ATTACK can be dragged on from to look around at the same time. In a bout, against the lions and on the run from Croxian JUMP becomes DODGE and a GUARD button appears. While building ATTACK reads PLACE, and buttons that would do nothing at the moment are hidden. What E does on a keyboard is a button that appears when there is something to do. A tap moves a line on.
- In the bag, the orders and the trades, and where characters are imported, the first tap on a line shows what it is and the second does it. The sheets also have a Choose button.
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
- The recordings for the dreams of the Hamadalians, the Minotaurus, the Grob and the Conqrix are in `Resources/Dreams`, as `Hamadalian_1` to `Hamadalian_5` and the same for `Minotaurus`, `Grob` and `Conqrix`. They are found by these names. The lines are in `StationDirector.cs`. In the Hamadalian dream Flandra has the odd lines and Flacario the even ones.
- To watch it again, make a new character or open `Scenes/Prologue.unity` and press Play.
- It plays while `chapter` in the save is below 1, sets it to 1 at the end, then loads `Station`.
- `Scenes/Station.unity` is built the first time the project opens without it. Commit it, `Settings/Station` and `ProjectSettings/EditorBuildSettings.asset` afterwards. **Tools > Nostravector > Rebuild research station** makes it again. The story is in `Scripts/Station/StationDirector.cs`; how far each wanderer got is `station` in the save.
- The words and voices come from the browser game, NOSTRAVECTOR Remastered.

## Residents

- `Scenes/Antarctica.unity` is built the first time the project opens without it. Commit it, and `ProjectSettings/EditorBuildSettings.asset`, afterwards. **Tools > Nostravector > Rebuild Antarctica** makes it again.
- Residents gain a level every 30 minutes of real time until they reach the level of the wanderer being played, and rise with them from there. Whoever was sent into the world at a higher level keeps it. Where they are, whom they like and what they have built follows from the clock and who they are, so it goes on while the game is closed and nothing of it is saved except how often the player helped (`helped`, `jobs` and `jobAt` of a resident) and who lives with them (`roommates` in the works). The rules are in `Scripts/Residents/ResidentLives.cs`: journeys of 40 minutes, about half of their time; a house of up to 80 residents, a piece every 40 seconds, larger after 12 and 29½ hours (sooner for those sent above level 1; the player's level does not matter). `Neighbourhood.cs` puts the houses up, `Lodging.cs` has the roommates, and `Scripts/Frontier/Homes.cs` is everything the player does about either. Residents who help with the player's house are in `Scripts/Frontier/Crew.cs`, and what they decide to put up is in `Scripts/Crafting/Finish.cs`.
- Planned for a later chapter: residents help with your house on every world in the Milky Way, not only on Earth. `Crew.cs` and `Finish.cs` go by where the player stands and by the pieces of a building, so they know nothing of Earth. What does is a building's place: `Site` in `Scripts/Crafting/Works.cs` has a latitude and a longitude but no world, and `Terra.cs` is the only planet. A `world` that is empty for Earth, and otherwise a `StarWorld.id` such as `malana`, keeps old saves as they are.

## The Milky Way

- `Resources/Galaxy/MilkyWay.json` is not written by hand. After a change to the galaxy in the browser game, run `node Tools/galaxy.js <folder of the browser game>`. It runs that game's own code for the systems, the weather and the temperatures, and writes down what comes out, so the two always match. It stops with a message if it no longer finds that code.
- Every world comes with all it is drawn from over there: seed, size, orbit, colours of the ground, sea, sky and clouds, rings and bands. Whoever builds the landing on other planets can start from `StarWorld`.
- The flags and some descriptions change in Chapter IV and Chapter V, as in the browser game: `Flag(chapter)` and `About(chapter)`.
- Only the Milky Way is here. The browser game's other galaxies (Xonexi, Andromeda, the Magellanic Clouds, Triangulum, Chimaera and Cyrannus) are left out on purpose; the filter is `!S.galaxy` in `galaxy.js`. Up to six are shown at once, or three on the lowest quality.
- Personalities are read from the player's own words by `Personality.cs`. To teach it a trait, add its words there and lines for it in `ResidentLines.json`.
- The lines come from the browser game. Swearing, and lines about empires, guilds, bases and space flight, are left out because those are not in this version.
- Steca, in the dream of the Conqrix, is `Resources/Dreams/Steca.fbx` with its light painted into the textures beside it. `Scripts/Station/Steca.cs` puts it up, chains Obsidnia to it and flies the camera there.
- Every playable body has the same 15 bones (the Oilkoumene and the Minotaurus also have a tail, and the Minotaurus have wings), so a movement written once in `Locomotion.cs` works for everybody. So do the companions from the story. The rest of the cast keep the older, stiffer rig.

## Companions

- `Resources/CompanionLines.json` holds every companion of the browser game with their answers to the six orders and their combat lines, five for heroes and five for villains, word for word. Only those with `"here": true` can come along so far: James, Orion Mascar from Chapter II on, Thomas, Javek and Sevirrus. Javek and Sevirrus have all sixteen of their recordings.
- **Ready to join:** Nico, Khazglar, Charon, Kizna, Nyrexia, Croxian, Malia and Tyrotaronus have a body with working arms and legs, a level, and a weapon they bring along and trade. When the story reaches the point where one of them comes along, call `party.Join(id, at, heading)` and set `"here": true`; the save remembers them (`company` in `StationProgress`). Their recordings are in the browser game, in `data/cmd…Voices.js` and `data/cmb…Voices.js`: put them into `Resources/Companions` and fill in `voice`.
- **Reminder, four companions are still to be added:**
  - [ ] **Josiah** Williams II (`josiah2`): lines are here, model in `data/cpJosiah2.js` of the browser game
  - [ ] The **Sister** of Hawthorne (`sister`): lines are here. The browser game makes her out of the Pontifex's armour, slimmer and without the great horns
  - [ ] The **Spawn** of the Catharsis: no entry and no lines yet, model in `data/cathSpawnGlb.js`
  - [ ] The **Pontifex** Maximus (`pontifex`): lines are here, and his model is `Prefabs/Cast/JamesPontifex.prefab`
- After them come the Project BC characters (Josiah Richards, Peter Chambers, Gareth Williams and Kevin Murderhorn), whose lines are in the file already. Everybody needs a body in `CompanionFile.Look`, an `arms`, a `level` and `"here": true`. Somebody from the story wears their Nostrapedia body: add its name to `Story` in `Editor/ProjectBuilder.cs`, rebuild the Nostrapedia and use `Known` in `Look`. What such a model holds in its hands hangs on a bone named `Held_L` or `Held_R` and disappears for a companion.
- `"arms"` in the same file is the weapon somebody brings along, as an item. Those that nobody can make are in `Arms.Named`; an entry there is all a new one takes. Trades are kept with the wanderer, as `lent` in `Belongings.cs`. How companions fight the lions is `Covering` in `Scripts/Ferry/Farm.cs`.
- `Scripts/Core/Levels.cs` has every number of the levels: what each takes and brings, and what everything is worth. `Scripts/Frontier/Growing.cs` hands it out. The story counts by itself: a new step needs a line in `Levels.Story`. Experience is kept with the wanderer as `growth` in the save, together with the level they had when each companion came along.
- Recordings go in `Resources/Companions` as `Voice_Order_1` to `6`, `Voice_Hero_1` to `5` and `Voice_Villain_1` to `5`. A missing one leaves the line as a subtitle. Thomas's ten combat lines have not been recorded yet, in the browser game either.
- Combat lines come in this order: a fight begins, they win it, they are hurt, you are in trouble, you have won.
- `Morals.cs` has the alignment chart and what each deed does to everybody who sees it, with the numbers of the browser game. `Scripts/Frontier/Conscience.cs` has the deeds. Each wanderer has their own alignment, and their companions' with it, as `standing` in the save. Companions see a deed from within 45 metres. From +34 or −34 somebody is a hero or a villain, and a companion at −34 uses their villain lines. A companion with `"unread": true` never moves.

## Nostraphone

- What people text is in `Resources/PhoneLines.json`. `text.<subject>.<trait>` is for residents and friends, `mate.<subject>` for any companion, and `<id>.<subject>` for one of them. The subjects, and the words that give them away, are at the top of `Texting.cs`; the first that fits counts. `{where}`, `{title}` and `{met}` are filled in.
- Videos, titles and comments are in `Resources/TubeLines.json`. Each video plays one of the scenes in `FilmScenes.cs`, which are drawn line by line, so there are no video files.
- Kinds with the scene `fishing`, `inspection` or `site` are not drawn but acted, by the player or a resident in their own body, on a set in `FilmSets.cs`. The leaders' films work the same way and are in `Resources/TubeLeaders.json`: a caption that begins with a guest's name is theirs. Each film has a picture in `Resources/Stars` under its id, 640 by 360, and each leader a face and a `FilmStar` file with their body and how far their arms reach.
- The journal is kept as `journal` in the phone of a save. The pictures are files in the folder `journal` beside the saves. One that is deleted in the game disappears from the disk when a world is entered, at least a day later, and only if no save names it.
- Views follow from the clock, so a video goes on being watched while the game is closed. The save keeps the video, its three takes and what the player answered, not the numbers.
- Everybody a player writes to is made up. Nothing is sent anywhere.
- The phone stays away during a bout, the story's scenes and the chase. There is none in the research station.

## Human wardrobe

- `maleWardrobe` and `femaleWardrobe` in `Data/Species.json` list the armour, faces and hair, in menu order. The first of each is the default. Run **Tools > Nostravector > Rebuild species** after a change.
- A new hair style needs one mesh per face in `Art/Human/Heads.fbx`, named `Hair_Style_Face`, or a single one named `Hair_Style` that fits them all, as the helmets do. `Art/Human/HeadsFine.fbx` has the more detailed heads and hair of Talina, Inés and Nico and the helmets, and wins where both files have a mesh. A new face needs `Face_Name`, plus every hair style fitted to it. A bearded face also needs `Shaven_Name` and a `shaven` material in `Species.json`; that turns the Beard option on for it.
- Every head faces straight ahead around the same point, so an outfit's `neck` only sets position and size.
- Heads and hair have their own textures in `Art/Human` (`Head_Name`, `Hair_Name`). Darius's and Malia's armour and Malia's hair still use the story characters' textures in `Art/Cast`, so keep those files.
- `uniform` marks what only soldiers wear. It goes at the end of the lists: strangers and people in films are dressed from the others. `paint` names another outfit's material, `cape` whose cape fits, and `scale` makes the same armour for somebody smaller. `SpeciesCatalog.Soldier` dresses a soldier by name.
- `Art/Human/Rifles.fbx` has the soldiers' rifles, cut from their hands, with the grip in the middle and the barrel ahead.

## Difficulty

`Scripts/Core/Difficulty.cs` holds the browser game's multipliers. `Exposure` sets how fast the super blizzard takes the suit's heat. Croxian Mascar and the lions at the farmhouse are the only ones who deal damage outside the sparring; when something else does, pass the raw number through `Difficulties.DamageTaken`, `DamageDealt`, `Exposure`, `AirUsed` or `Experience`.

## Nostrapedia

- The files are redacted by chapter. Tick **Declassify All** on `Data/Nostrapedia.asset` to open every one of them, in builds too.
- A file opens when `chapter` in the save reaches the file's own `chapter`. To open them, set `save.chapter` and call `SaveSystem.Write(save)` when a chapter begins.
- To add or change a file, edit `Data/Nostrapedia.json`, then run **Tools > Nostravector > Rebuild Nostrapedia**. A new character needs `Name.fbx`, `Name_BaseColor.jpg` and `Name_Surface.png` in `Art/Cast`, with bones named Chest, Head, Arm_L and Arm_R.
- Chapter II keeps the browser game's words and recordings from waking up (`Wake_1` to `4`) through the call (`Call_1` to `7`) to the farmhouse door (`Door_1`, `Door_2`), and again from the moment the boy is asked for a name (`Farm_4` to `Farm_10`). The delivery in between is new. Its recordings are `Birth_1.mp3` to `Birth_20.mp3`: Nico speaks 1, 3, 6, 9, 11, 13, 16, 19 and 20, Orion the rest. The words are at the top of `Scripts/Ferry/Birth.cs`, in this order.
- The farmhouse and the riverbed are in `Scripts/World/Farmhouse.cs`, what moves in it is in `Nursery.cs`. Nico's model comes from Nostra Tactics 2, with the joints of the rest of the cast.
- The ferry captain's lines are new. Their recordings are `Ship_1.mp3` to `Ship_8.mp3` (the first night, the suit speaks 1 and 4) and `Coast_1.mp3` to `Coast_5.mp3` (the last day, the suit speaks 3) in `Resources/Ferry`. The lines are at the top of `Scripts/Ferry/Voyage.cs`. Croxian's call for Silas Brennan in the chase is `Silas.mp3`.
- Silas Brennan has no model of his own. `"helmet": true` in his file puts Croxian's armour from `Art/Human` in his colours under a closed helmet. The colours and the helmet are in `Scripts/Frontier/JamesMeeting.cs`, so he looks the same on the ice.
- Vishara, Alexia, Am-Grek and Timpur IV have only the five bones they breathe and look around with. Nyrexia, Khazglar, Charon, Kizna and Sevirrus have all fifteen, because they can be companions; Khazglar's hammer and Nyrexia's staff have one of their own. The three sisters share one model and differ only in `_BaseColor.jpg`. Kizna is Charon's model, slimmer (0.84 wide, 0.9 deep), with her own paint from Nostra Tactics 2.
- The other story characters have a full skeleton for animation. Turn on **Hide faces between limbs** (`_Posed`) on their material before moving their arms: their hands are modelled joined to their thighs.
