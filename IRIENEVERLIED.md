# IRIENEVERLIED: the longer Chapter IV

Written on 27 December 2026 for the next day. Everything up to here is on `main`.

## What the user has said

- Chapter IV is going to be a **significantly longer chapter**. They will give the outline themselves. Nothing more of it is known yet: do not fill it in, ask for it if they have not sent it.
- Thomas Hawthorne's Catharsis form does not appear yet, neither beside Lord Zark nor in the Nostrapedia, and comes back much later. They will say when. The switch is `Era.HawthorneBack`.
- In Chapter IV Darius Ancin is with the Catharsis (Lawful Evil), on the main menu and in the Nostrapedia. In every other chapter he is with the leaders.

## Where the story stands

1. Sol is free, five jumps in the Nostra, something is aboard, the escape pod, the Nostra is lost (`SpaceNostra.cs`).
2. Darius Ancin's betrayal, "CHAPTER IV" (`Betrayal.json`). `save.chapter` is 4 from here, and the party waits in `station.parted`.
3. Adrift in the pod, the first landing, the wanderer dies, Archamus comes, "TO BE CONTINUED" (`Landfall.json`). `station.landfall` is set. Then the main menu.
4. **Nothing yet after that.** `station.timeSkip` is never set, so Zark's menu, the blood-red interface and the Catharsis section only show with Tools > Nostravector > Preview Zark's menu.

In the browser game (`YCPDZN/nostravector-remastered`, `index.html`) this comes next, and may change with the new outline: the narrated two years over a map of the galaxy (`SKIP_NARR`, voices CH4NARRATOR1-10 in `data/skipNarrVoices.js`), waking on Archiostal (`amgWake`), and the Jewel of Archamus. Orion's hunt, if Croxian died, is also still to be made.

## Still open

- The last version of `Landfall.json` (Archamus no longer bows, so his staff stays whole) has not been watched in Unity.
- Not recorded yet: Silas_1-13, Alexia_11-15, Vishara_1 and Hawthorne_1-10 for `Resources/War/`, Young_1-6 and Bye_1-3 for `Resources/Siege/`. The words are in `War.cs` and the siege's files. Without a recording a line is only written.

## How it was made and tested

- Films are JSON in `Resources/Nightmare/`, written by `Tools/Films/war.py` and `loss.py`. Places are drawn in `NightmareSets` (`NightmareLoss.cs` and its neighbours).
- `cd Tools/SpaceTest && dotnet build sim3.csproj -v q -o /tmp/sim`, then `dotnet /tmp/sim/sim3.dll loss`, `war chain`, `war previews`. `all.sh` is the full round. The full round was not run again after the loss of the Nostra; `loss` and `war` pass.
- Look at it in Unity: Tools > Nostravector > The loss of the Nostra. Never stop or change anything while the user is playing. They like live previews, not recordings, and they like it quick.
- Their project on the PC is not a git clone: changed files are copied there, and what Unity makes is copied back.
