using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Nostravector.EditorTools
{
    /// <summary>Khazglar's part of Chapter III, live, from wherever one likes (Scripts/Space/SpaceMountain.cs). Orion and Nico are along. No save is touched.</summary>
    static class MountainPreview
    {
        const string Entry = "Tools/Nostravector/Olympus Mons/", Space = "Assets/Nostravector/Scenes/" + SpaceDirector.Here + ".unity", Watching = "Nostravector.Mountain.Watching";
        const BindingFlags All = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        [UnityEditor.MenuItem(Entry + "The hut", false, 0)] static void Hut() => Watch("hut");
        [UnityEditor.MenuItem(Entry + "1 The Lava Tubes", false, 20)] static void One() => Watch("1");
        [UnityEditor.MenuItem(Entry + "2 The Ash Galleries", false, 21)] static void Two() => Watch("2");
        [UnityEditor.MenuItem(Entry + "3 The Obsidian Halls", false, 22)] static void Three() => Watch("3");
        [UnityEditor.MenuItem(Entry + "4 The Ember Vaults", false, 23)] static void Four() => Watch("4");
        [UnityEditor.MenuItem(Entry + "5 The Glass Gardens", false, 24)] static void Five() => Watch("5");
        [UnityEditor.MenuItem(Entry + "6 The Magma Gallery", false, 25)] static void Six() => Watch("6");
        [UnityEditor.MenuItem(Entry + "7 The Hermit\u2019s Stair", false, 26)] static void Seven() => Watch("7");
        [UnityEditor.MenuItem(Entry + "8 The Caldera Throne", false, 27)] static void Eight() => Watch("throne");
        // What comes after him, at the edge of Sol (Scripts/Space/SpaceErrands.cs)
        [UnityEditor.MenuItem("Tools/Nostravector/The edge of Sol/Charon", false, 0)] static void Moon() => Watch("charon");
        [UnityEditor.MenuItem("Tools/Nostravector/The edge of Sol/Back on Charon", false, 20)] static void Again() => Watch("return");
        [UnityEditor.MenuItem("Tools/Nostravector/The edge of Sol/Hak Chompjak in Karribassa", false, 21)] static void Emperor() => Watch("hak");
        [UnityEditor.MenuItem("Tools/Nostravector/The edge of Sol/The fall of Eris", false, 22)] static void Coup() => SpacePreview.Roll(NightmareDirector.Coup);
        // James Brown: the station with the hole in its floor, and what is below it
        [UnityEditor.MenuItem("Tools/Nostravector/James Brown/1 Out of the sea", false, 0)] static void Rises() => SpacePreview.Roll(NightmareDirector.Rise);
        /// <summary>Chapters I and II: Croxian Mascar steps off the ferry, and Daniel Brown in his corner. BoutPreview.cs tidies up after them.</summary>
        [UnityEditor.MenuItem("Tools/Nostravector/Croxian at the pier")] static void Reaper() => Tries(FrontierDirector.Reaper);
        [UnityEditor.MenuItem("Tools/Nostravector/The Salt Lantern")] static void Lantern() => Tries(FrontierDirector.Lantern);
        // Orion Mascar, who wants revenge (Scripts/Ferry/Vengeful.cs, Scripts/Space/SpaceMascar.cs)
        const string Mascar_ = "Tools/Nostravector/The vengeful Mascar/";
        [UnityEditor.MenuItem(Mascar_ + "1 At his house", false, 0)] static void MascarHouse() => Tries(FrontierDirector.Vengeful);
        [UnityEditor.MenuItem(Mascar_ + "2 The Mascar Frame", false, 1)] static void MascarFrame_() => Tries(FrontierDirector.Armoured);
        [UnityEditor.MenuItem(Mascar_ + "3 The orbital rampage", false, 2)] static void MascarOrbit() => Watch("mascar");
        [UnityEditor.MenuItem(Mascar_ + "At his house, in Chapter III", false, 20)] static void MascarEarly() => Tries(FrontierDirector.Early);
        // A finished home with everything that can be built, in the evening (Scripts/Crafting/ShowHome.cs)
        [UnityEditor.MenuItem("Tools/Nostravector/Preview a cozy home")] static void Home() => Tries(FrontierDirector.Homely);
        // Josiah Williams II at his father's grave (Scripts/Ferry/Graveside.cs)
        [UnityEditor.MenuItem("Tools/Nostravector/Josiah at the grave")] static void Mourner() => Tries(FrontierDirector.Graveside);
        // MC Irie and Daniel Brown (Scripts/Ferry/Affairs.cs)
        const string Affairs_ = "Tools/Nostravector/MC Irie and Daniel Brown/";
        [UnityEditor.MenuItem(Affairs_ + "MC Irie rings", false, 1)] static void Rings() => Tries(FrontierDirector.Ringing_);
        [UnityEditor.MenuItem(Affairs_ + "The farmhouse, with Croxian and Orion", false, 2)] static void House() => Tries(FrontierDirector.Browns);
        [UnityEditor.MenuItem(Affairs_ + "The farmhouse, with Nico alone", false, 3)] static void House_() => Tries(FrontierDirector.Brown);
        // Malia finds out (Scripts/Space/SpaceMalia.cs), and MC Irie's plan (Scripts/Space/SpacePlan.cs)
        const string Plan_ = "Tools/Nostravector/MC Irie\u2019s plan/";
        [UnityEditor.MenuItem(Plan_ + "Malia finds out, with Croxian", false, 0)] static void PlanMalia() => Watch("planmalia");
        [UnityEditor.MenuItem(Plan_ + "Malia finds out, the photo", false, 1)] static void PlanPhoto() => Watch("planphoto");
        [UnityEditor.MenuItem(Plan_ + "Tigris in the Underward", false, 20)] static void PlanTigris() => Watch("plantigris");
        [UnityEditor.MenuItem(Plan_ + "Echo, if Tigris is dead", false, 21)] static void PlanEcho() => Watch("planecho");
        [UnityEditor.MenuItem(Plan_ + "Silas in the old bunker", false, 22)] static void PlanSilas() => Watch("plansilas");
        [UnityEditor.MenuItem(Plan_ + "Darius Ancin in the House of Commons", false, 40)] static void PlanAncin() => Watch("planancin");
        [UnityEditor.MenuItem(Plan_ + "The Catharsis aboard your ship", false, 41)] static void PlanShip() => Watch("planship");
        [UnityEditor.MenuItem(Plan_ + "Lord Zark\u2019s nightmare", false, 42)] static void PlanZark() => Watch("planzark");
        [UnityEditor.MenuItem(Plan_ + "Lord Zark\u2019s nightmare, with Orion dead", false, 42)] static void PlanZarkOrion() => Watch("planzarkorion");
        [UnityEditor.MenuItem(Plan_ + "Orion and the rifle", false, 43)] static void PlanLesson() => Watch("planlesson");
        [UnityEditor.MenuItem(Plan_ + "Hak Chompjak in Alphinos", false, 44)] static void PlanHak() => Watch("planhak");
        [UnityEditor.MenuItem(Plan_ + "Tyrotaronus calls", false, 45)] static void PlanCall() => SpacePreview.Roll(NightmareDirector.TaroCall);
        [UnityEditor.MenuItem(Plan_ + "Tyrotaronus\u2019s house on Tamez Prime", false, 45)] static void PlanTamez() => Watch("plantamez");
        [UnityEditor.MenuItem(Plan_ + "The night on Tamez Prime", false, 45)] static void PlanNight() => SpacePreview.Roll(NightmareDirector.Taken_);
        [UnityEditor.MenuItem(Plan_ + "Xonexi Station, waking up", false, 60)] static void PlanXonexi() => Watch("planxonexi");
        [UnityEditor.MenuItem(Plan_ + "Xonexi, the seventh floor of the outpost", false, 61)] static void PlanXoFloor() => Watch("planxofloor");
        [UnityEditor.MenuItem(Plan_ + "Xonexi, Taravesh and the Exalted One", false, 62)] static void PlanXoHeart() => Watch("planxoheart");
        [UnityEditor.MenuItem(Plan_ + "Xonexi, destroy it or keep it", false, 63)] static void PlanXoDecide() => Watch("planxodecide");
        [UnityEditor.MenuItem(Plan_ + "Taravesh in Chapter III, before he turned", false, 80)] static void PlanSpire() => Watch("planspire");
        [UnityEditor.MenuItem(Plan_ + "Home through the Gateway", false, 64)] static void PlanXoHome() => Watch("planxohome");
        /// <summary>From Hak Chompjak's council on: the siege of Ulmira I, and Carax right after it.</summary>
        const string Path_ = "Tools/Nostravector/Path of No Return/";
        [UnityEditor.MenuItem(Path_ + "Hak and the leaders, before Ulmira", false, 1)] static void PlanCouncil() => Watch("plancouncil");
        [UnityEditor.MenuItem(Path_ + "Hak and the leaders, with Orion at large", false, 2)] static void PlanCouncilOrion() => Watch("plancouncilorion");
        [UnityEditor.MenuItem(Path_ + "The cutscene before Ulmira", false, 20)] static void PathFilm() => SpacePreview.Roll(NightmareDirector.Ulmira);
        [UnityEditor.MenuItem(Path_ + "The siege of Ulmira, from the door", false, 40)] static void PathSiege() => Watch("plansiege");
        [UnityEditor.MenuItem(Path_ + "The siege, with what is left of Croxian", false, 41)] static void PathCroxian() => Watch("plansiegecroxian");
        [UnityEditor.MenuItem(Path_ + "The siege, before Draven", false, 42)] static void PathDraven() => Watch("plansiegedraven");
        [UnityEditor.MenuItem(Path_ + "Nico against Malia, to the death", false, 43)] static void PathDuel() => Watch("plansiegeduel");
        [UnityEditor.MenuItem(Path_ + "After the siege, back to the ship and on to Carax", false, 44)] static void Siege_home() => Watch("plansiegehome");
        [UnityEditor.MenuItem(Path_ + "The Spawn under Ulmira, to anoint one", false, 60)] static void PathSpawn() => Watch("plansiegespawn");
        [UnityEditor.MenuItem(Path_ + "The Spawn that you made comes for you", false, 61)] static void PathSpawnHunt() => Watch("plansiegespawnhunt");
        [UnityEditor.MenuItem(Path_ + "A Sister that you made lands where you are", false, 62)] static void PathRisen() => Watch("plansiegerisen");
        [UnityEditor.MenuItem(Path_ + "A Pontifex who is a resident, and his guard", false, 63)] static void PathLord() => Watch("plansiegelord");
        // Chapter IV, part 14: Carax (Scripts/Space/SpaceCarax.cs)
        static void Road(string road) { UnityEditor.SessionState.SetString(NightmareDirector.PreviewRoad, road); SpacePreview.Roll(NightmareDirector.ToCarax); }
        [UnityEditor.MenuItem(Path_ + "The cutscene before Carax, good road", false, 80)] static void CaraxGood() => Road("good");
        [UnityEditor.MenuItem(Path_ + "The cutscene before Carax, neutral road", false, 81)] static void CaraxNeutral() => Road("neutral");
        [UnityEditor.MenuItem(Path_ + "The cutscene before Carax, bad road", false, 82)] static void CaraxBad() => Road("bad");
        [UnityEditor.MenuItem(Path_ + "The cutscene before Carax, with Orion beside Zark and Thomas", false, 83)] static void CaraxBeside() { UnityEditor.SessionState.SetBool(NightmareDirector.PreviewFallen, true); Road("neutral"); }
        [UnityEditor.MenuItem(Path_ + "Carax, the avenue", false, 100)] static void CaraxAvenue() => Watch("plansiegecarax0");
        [UnityEditor.MenuItem(Path_ + "Carax, floor 1, your residents", false, 101)] static void CaraxOne() => Watch("plansiegecarax1");
        [UnityEditor.MenuItem(Path_ + "Carax, floor 2, Taravesh", false, 102)] static void CaraxTwo() => Watch("plansiegecarax2");
        [UnityEditor.MenuItem(Path_ + "Carax, floor 2, Taravesh and Malia", false, 102)] static void CaraxMalia() => Watch("plansiegecarax2malia");
        [UnityEditor.MenuItem(Path_ + "Carax, floor 3, Tajiri Juko", false, 103)] static void CaraxThree() => Watch("plansiegecarax3");
        [UnityEditor.MenuItem(Path_ + "Carax, floor 4, Hawthorne alone (Orion lives)", false, 104)] static void CaraxFour() => Watch("plansiegecarax4");
        [UnityEditor.MenuItem(Path_ + "Carax, floor 4, Hawthorne and Orion together", false, 105)] static void CaraxOrion() => Watch("plansiegecarax4orion");
        [UnityEditor.MenuItem(Path_ + "Carax, floor 5, Lord Zark", false, 106)] static void CaraxFive() => Watch("plansiegecarax5");
        [UnityEditor.MenuItem(Path_ + "Carax, when it is over", false, 107)] static void CaraxOver() => Watch("plansiegecarax6");
        [UnityEditor.MenuItem(Path_ + "The bad road/floor 1, Timpur IV and Nico", false, 140)] static void Dark0() => Watch("plansiegecarax1dark");
        [UnityEditor.MenuItem(Path_ + "The bad road/floor 2, all of it", false, 141)] static void Dark1() => Watch("plansiegecarax2dark");
        [UnityEditor.MenuItem(Path_ + "The bad road/floor 3, all of it", false, 142)] static void Dark2() => Watch("plansiegecarax3dark");
        [UnityEditor.MenuItem(Path_ + "The bad road/floor 4, all of it", false, 143)] static void Dark3() => Watch("plansiegecarax4dark");
        [UnityEditor.MenuItem(Path_ + "The bad road/floor 5, all of it", false, 144)] static void Dark4() => Watch("plansiegecarax5dark");
        [UnityEditor.MenuItem(Path_ + "The bad road/Charon, and Kizna sees it", false, 145)] static void Dark5() => Watch("plansiegecarax2darkcharon");
        [UnityEditor.MenuItem(Path_ + "The bad road/Vishara and Alexia", false, 146)] static void Dark6() => Watch("plansiegecarax2darkvishara");
        [UnityEditor.MenuItem(Path_ + "The bad road/Hak Chompjak", false, 147)] static void Dark7() => Watch("plansiegecarax3darkhak");
        [UnityEditor.MenuItem(Path_ + "The bad road/Gareth and Josiah Williams II", false, 148)] static void Dark8() => Watch("plansiegecarax3darkjosiah2");
        [UnityEditor.MenuItem(Path_ + "The bad road/Thomas against Thomas", false, 149)] static void Dark9() => Watch("plansiegecarax4darkorion-thomas");
        [UnityEditor.MenuItem(Path_ + "The bad road/Arixal and his sons", false, 150)] static void Dark10() => Watch("plansiegecarax5darkarixal");
        [UnityEditor.MenuItem(Path_ + "The bad road/Archamus", false, 151)] static void Dark11() => Watch("plansiegecarax5darkarchamus");
        const string EndMenu_ = Path_ + "Main menu in Chapter V/";
        static void Menu_(string how) { bool on = UnityEditor.SessionState.GetString(EndingMenu.Preview, "") != how; UnityEditor.SessionState.SetString(EndingMenu.Preview, on ? how : ""); }
        static bool Checked_(string item, string how) { UnityEditor.Menu.SetChecked(EndMenu_ + item, UnityEditor.SessionState.GetString(EndingMenu.Preview, "") == how); return true; }
        [UnityEditor.MenuItem(EndMenu_ + "The ridge, with every companion", false, 130)] static void Menuridge() => Menu_("ridge");
        [UnityEditor.MenuItem(EndMenu_ + "The ridge, with every companion", true)] static bool Checkridge() => Checked_("The ridge, with every companion", "ridge");
        [UnityEditor.MenuItem(EndMenu_ + "A villain, the Earth on fire", false, 131)] static void Menuvillain() => Menu_("villain");
        [UnityEditor.MenuItem(EndMenu_ + "A villain, the Earth on fire", true)] static bool Checkvillain() => Checked_("A villain, the Earth on fire", "villain");
        [UnityEditor.MenuItem(EndMenu_ + "Redemption, the Earth and regret", false, 132)] static void Menuregret() => Menu_("regret");
        [UnityEditor.MenuItem(EndMenu_ + "Redemption, the Earth and regret", true)] static bool Checkregret() => Checked_("Redemption, the Earth and regret", "regret");
        [UnityEditor.MenuItem(EndMenu_ + "The bad ending, Orion", false, 133)] static void Menubad() => Menu_("bad");
        [UnityEditor.MenuItem(EndMenu_ + "The bad ending, Orion", true)] static bool Checkbad() => Checked_("The bad ending, Orion", "bad");
        static void Ending(string film, bool evil = false) { UnityEditor.SessionState.SetBool(NightmareDirector.PreviewEvil, evil); SpacePreview.Roll(film); }
        [UnityEditor.MenuItem(Path_ + "The good ending", false, 120)] static void EndsGood() => Ending(NightmareDirector.EndingGood);
        // The good ending for a villain: the last one standing is the one of their own people (Space/SpaceCrown.cs)
        static void Crown_(string key, string film) { UnityEditor.SessionState.SetString(NightmareDirector.PreviewCrown, key); SpacePreview.Roll(film); }
        [UnityEditor.MenuItem(Path_ + "The villain\u2019s good ending/Hak (Chompy)/1 In the dark", false, 124)] static void CrownHak0() => Crown_("hak", NightmareDirector.EndingDark);
        [UnityEditor.MenuItem(Path_ + "The villain\u2019s good ending/Hak (Chompy)/2 The last one standing", false, 124)] static void CrownHak1() => Watch("plansiegecarax5crown1hak");
        [UnityEditor.MenuItem(Path_ + "The villain\u2019s good ending/Hak (Chompy)/3 They get back up", false, 124)] static void CrownHak2() => Crown_("hak", NightmareDirector.EndingRises);
        [UnityEditor.MenuItem(Path_ + "The villain\u2019s good ending/Hak (Chompy)/4 The last fight", false, 124)] static void CrownHak3() => Watch("plansiegecarax5crown2hak");
        [UnityEditor.MenuItem(Path_ + "The villain\u2019s good ending/Darius Ancin (Human)/1 In the dark", false, 124)] static void CrownDar0() => Crown_("dar", NightmareDirector.EndingDark);
        [UnityEditor.MenuItem(Path_ + "The villain\u2019s good ending/Darius Ancin (Human)/2 The last one standing", false, 124)] static void CrownDar1() => Watch("plansiegecarax5crown1dar");
        [UnityEditor.MenuItem(Path_ + "The villain\u2019s good ending/Darius Ancin (Human)/3 They get back up", false, 124)] static void CrownDar2() => Crown_("dar", NightmareDirector.EndingRises);
        [UnityEditor.MenuItem(Path_ + "The villain\u2019s good ending/Darius Ancin (Human)/4 The last fight", false, 124)] static void CrownDar3() => Watch("plansiegecarax5crown2dar");
        [UnityEditor.MenuItem(Path_ + "The villain\u2019s good ending/Archamus (Oilkoumene)/1 In the dark", false, 124)] static void CrownArch0() => Crown_("arch", NightmareDirector.EndingDark);
        [UnityEditor.MenuItem(Path_ + "The villain\u2019s good ending/Archamus (Oilkoumene)/2 The last one standing", false, 124)] static void CrownArch1() => Watch("plansiegecarax5crown1arch");
        [UnityEditor.MenuItem(Path_ + "The villain\u2019s good ending/Archamus (Oilkoumene)/3 They get back up", false, 124)] static void CrownArch2() => Crown_("arch", NightmareDirector.EndingRises);
        [UnityEditor.MenuItem(Path_ + "The villain\u2019s good ending/Archamus (Oilkoumene)/4 The last fight", false, 124)] static void CrownArch3() => Watch("plansiegecarax5crown2arch");
        [UnityEditor.MenuItem(Path_ + "The villain\u2019s good ending/Timpur IV (Taredesiban)/1 In the dark", false, 124)] static void CrownTim0() => Crown_("tim", NightmareDirector.EndingDark);
        [UnityEditor.MenuItem(Path_ + "The villain\u2019s good ending/Timpur IV (Taredesiban)/2 The last one standing", false, 124)] static void CrownTim1() => Watch("plansiegecarax5crown1tim");
        [UnityEditor.MenuItem(Path_ + "The villain\u2019s good ending/Timpur IV (Taredesiban)/3 They get back up", false, 124)] static void CrownTim2() => Crown_("tim", NightmareDirector.EndingRises);
        [UnityEditor.MenuItem(Path_ + "The villain\u2019s good ending/Timpur IV (Taredesiban)/4 The last fight", false, 124)] static void CrownTim3() => Watch("plansiegecarax5crown2tim");
        [UnityEditor.MenuItem(Path_ + "The villain\u2019s good ending/Vishara (Erisian)/1 In the dark", false, 124)] static void CrownVis0() => Crown_("vis", NightmareDirector.EndingDark);
        [UnityEditor.MenuItem(Path_ + "The villain\u2019s good ending/Vishara (Erisian)/2 The last one standing", false, 124)] static void CrownVis1() => Watch("plansiegecarax5crown1vis");
        [UnityEditor.MenuItem(Path_ + "The villain\u2019s good ending/Vishara (Erisian)/3 They get back up", false, 124)] static void CrownVis2() => Crown_("vis", NightmareDirector.EndingRises);
        [UnityEditor.MenuItem(Path_ + "The villain\u2019s good ending/Vishara (Erisian)/4 The last fight", false, 124)] static void CrownVis3() => Watch("plansiegecarax5crown2vis");
        [UnityEditor.MenuItem(Path_ + "The villain\u2019s good ending/Am-Grek (Grek)/1 In the dark", false, 124)] static void CrownAmg0() => Crown_("amg", NightmareDirector.EndingDark);
        [UnityEditor.MenuItem(Path_ + "The villain\u2019s good ending/Am-Grek (Grek)/2 The last one standing", false, 124)] static void CrownAmg1() => Watch("plansiegecarax5crown1amg");
        [UnityEditor.MenuItem(Path_ + "The villain\u2019s good ending/Am-Grek (Grek)/3 They get back up", false, 124)] static void CrownAmg2() => Crown_("amg", NightmareDirector.EndingRises);
        [UnityEditor.MenuItem(Path_ + "The villain\u2019s good ending/Am-Grek (Grek)/4 The last fight", false, 124)] static void CrownAmg3() => Watch("plansiegecarax5crown2amg");
        [UnityEditor.MenuItem(Path_ + "The neutral ending", false, 121)] static void EndsNeutral() => Ending(NightmareDirector.EndingNeutral);
        [UnityEditor.MenuItem(Path_ + "The neutral ending, for a villain", false, 122)] static void EndsNeutralEvil() => Ending(NightmareDirector.EndingNeutral, true);
        [UnityEditor.MenuItem(Path_ + "The bad ending (erases nothing)", false, 123)] static void EndsBad() => Ending(NightmareDirector.EndingBad);
        [UnityEditor.MenuItem(Path_ + "Carax, the Bastion in the city, open", false, 108)] static void CaraxCity() => Watch("plansiegecarax7");
        static void Tries(int trial)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            SessionState.SetInt(FrontierDirector.Trial, trial);
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Nostravector/Scenes/Antarctica.unity");
            EditorApplication.EnterPlaymode();
        }
        /// <summary>On the ice in front of it. That is another scene, and BoutPreview.cs tidies up after it.</summary>
        [UnityEditor.MenuItem("Tools/Nostravector/James Brown/2 At his door", false, 1)]
        static void Door_()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            SessionState.SetInt(FrontierDirector.Trial, FrontierDirector.Doorway);
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Nostravector/Scenes/Antarctica.unity");
            EditorApplication.EnterPlaymode();
        }
        [UnityEditor.MenuItem("Tools/Nostravector/James Brown/3 Inside the station", false, 2)]
        static void Station_()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            SessionState.SetBool(StationDirector.StormPreview, true);
            SessionState.SetBool(Watching, true);
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Nostravector/Scenes/Station.unity");
            EditorApplication.EnterPlaymode();
        }
        [UnityEditor.MenuItem("Tools/Nostravector/James Brown/4 The fight", false, 3)] static void Pontifex() => Watch("james");
        [UnityEditor.MenuItem("Tools/Nostravector/James Brown/He has nearly had enough", false, 20)]
        static void Nearly() { var him = Of("pont"); if (him != null) him.GetType().GetField("health", All).SetValue(him, 60f); }
        [UnityEditor.MenuItem("Tools/Nostravector/The edge of Sol/The Citadel el Erisconos", false, 1)] static void Citadel_() => Watch("citadel");
        [UnityEditor.MenuItem("Tools/Nostravector/The Cygnus/1 Over Mercury", false, 1)] static void Cygnus_() => Watch("cygnus");
        [UnityEditor.MenuItem("Tools/Nostravector/The Cygnus/2 The hangar deck", false, 2)] static void CygnusHangar() => Watch("cygnus1");
        [UnityEditor.MenuItem("Tools/Nostravector/The Cygnus/3 The fifth deck", false, 3)] static void CygnusFifth() => Watch("cygnus5");
        [UnityEditor.MenuItem("Tools/Nostravector/The Cygnus/4 The bridge and the address", false, 4)] static void CygnusBridge() => Watch("cygnusbridge");
        [UnityEditor.MenuItem("Tools/Nostravector/The Cygnus/5 Tigris", false, 5)] static void CygnusTigris() => Watch("cygnustigris");
        [UnityEditor.MenuItem("Tools/Nostravector/The Cygnus/6 At her helm", false, 6)] static void CygnusHelm() => Watch("cygnushelm");
        [UnityEditor.MenuItem("Tools/Nostravector/The Cygnus/Whoever is on the bridge has nearly had enough", false, 20)] static void CygnusNearly() => Nearly();
        // Through Sagittarius A* (Scripts/Space/SpaceHorizon.cs)
        const string Realms_ = "Tools/Nostravector/Empires/";
        [UnityEditor.MenuItem(Realms_ + "Terra Imperia wins Earth, in a minute", false, 0)] static void Realms0_() => Watch("empires");
        [UnityEditor.MenuItem(Realms_ + "The Emperor, in the House of Commons", false, 1)] static void Realms1_() => Watch("empiresthrone");
        [UnityEditor.MenuItem(Realms_ + "A colony of yours under attack", false, 2)] static void Realms2_() => Watch("empiresraid");

        const string Far_ = "Tools/Nostravector/Other galaxies/";
        [UnityEditor.MenuItem(Far_ + "Sagittarius A*, before the event horizon", false, 0)] static void Galaxy0_() => Watch("horizon");
        [UnityEditor.MenuItem(Far_ + "Andromeda", false, 1)] static void Galaxy1_() => Watch("horizonm31");
        [UnityEditor.MenuItem(Far_ + "The Large Magellanic Cloud", false, 2)] static void Galaxy2_() => Watch("horizonlmc");
        [UnityEditor.MenuItem(Far_ + "The Small Magellanic Cloud", false, 3)] static void Galaxy3_() => Watch("horizonsmc");
        [UnityEditor.MenuItem(Far_ + "Triangulum", false, 4)] static void Galaxy4_() => Watch("horizontri");
        [UnityEditor.MenuItem(Far_ + "Chimaera", false, 5)] static void Galaxy7_() => Watch("horizonchi");
        [UnityEditor.MenuItem(Far_ + "Cyrannus", false, 5)] static void Galaxy5_() => Watch("horizoncyr");
        [UnityEditor.MenuItem(Far_ + "Obra-Spira, in Cyrannus", false, 6)] static void Galaxy6_() => Watch("horizonobraspira");
        // The siege of Janira Prime, once the Cygnus is taken (Scripts/Space/SpaceSiege.cs and SpaceCamp.cs)
        const string Siege_ = "Tools/Nostravector/The siege of Janira Prime/";
        [UnityEditor.MenuItem(Siege_ + "1 Back to Hak Chompjak", false, 0)] static void SiegeBack() => Watch("siege");
        [UnityEditor.MenuItem(Siege_ + "2 The vision", false, 1)] static void SiegeVision() => SpacePreview.Roll(NightmareDirector.Vision);
        [UnityEditor.MenuItem(Siege_ + "3 His rage and his prayer", false, 2)] static void SiegeRage() => Watch("siegerage");
        [UnityEditor.MenuItem(Siege_ + "4 They land", false, 3)] static void SiegeLand() => Watch("siegeland");
        [UnityEditor.MenuItem(Siege_ + "5 The base", false, 4)] static void SiegeBase() => Watch("siegebase");
        [UnityEditor.MenuItem(Siege_ + "6 Croxian and Malia", false, 5)] static void SiegeGenerals() => Watch("siegegenerals");
        [UnityEditor.MenuItem(Siege_ + "7 Orion, if his son is dead", false, 6)] static void SiegeGrief() => SpacePreview.Roll(NightmareDirector.Grief);
        [UnityEditor.MenuItem(Siege_ + "Both of them have nearly had enough", false, 20)]
        static void SiegeNearly() { foreach (string who in new[] { "pont", "consort" }) { var one = Of(who); if (one != null) one.GetType().GetField("health", All).SetValue(one, 40f); } }
        // The War of Restoration (Scripts/Space/SpaceWar.cs and SpaceSol.cs)
        const string Sol_ = "Tools/Nostravector/The siege of Sol/";
        [UnityEditor.MenuItem(Sol_ + "1 The call", false, 0)] static void WarCall() => Watch("warcall");
        [UnityEditor.MenuItem(Sol_ + "2 The fracture", false, 1)] static void WarFracture() => SpacePreview.Roll(NightmareDirector.Fracture);
        [UnityEditor.MenuItem(Sol_ + "3 Venus", false, 2)] static void WarVenus() => Watch("warvenus");
        [UnityEditor.MenuItem(Sol_ + "4 Silas Brennan", false, 3)] static void WarSilas() => Watch("warsilas");
        [UnityEditor.MenuItem(Sol_ + "5 Charon and Kizna", false, 4)] static void WarCharon() => Watch("warcharon");
        [UnityEditor.MenuItem(Sol_ + "6 The siege of Eris", false, 5)] static void WarEris() => Watch("wareris");
        [UnityEditor.MenuItem(Sol_ + "7 Alexia Erisconos", false, 6)] static void WarAlexia() => Watch("waralexia");
        [UnityEditor.MenuItem(Sol_ + "8 No sister of mine", false, 7)] static void WarSister() => SpacePreview.Roll(NightmareDirector.Sister);
        [UnityEditor.MenuItem(Sol_ + "9 The siege of Mercury", false, 8)] static void WarMercury() => Watch("warmercury");
        [UnityEditor.MenuItem(Sol_ + "10 Thomas Hawthorne", false, 9)] static void WarHawthorne() => Watch("warhawthorne");
        [UnityEditor.MenuItem(Sol_ + "11 The end of the Grand Imperarch", false, 10)] static void WarEnd() => SpacePreview.Roll(NightmareDirector.End);
        [UnityEditor.MenuItem(Sol_ + "12 Sol is free", false, 11)] static void WarPeace() => Watch("warpeace");
        [UnityEditor.MenuItem(Sol_ + "Whoever it is has nearly had enough", false, 30)] static void WarNearly() => Nearly();
        // The end of Chapter III and the beginning of Chapter IV (Scripts/Space/SpaceNostra.cs)
        const string Loss_ = "Tools/Nostravector/The loss of the Nostra/";
        [UnityEditor.MenuItem(Loss_ + "1 One jump from the end", false, 0)] static void LossJump() => Watch("lossjump");
        [UnityEditor.MenuItem(Loss_ + "2 Something is aboard", false, 1)] static void LossAboard() => Watch("lossaboard");
        [UnityEditor.MenuItem(Loss_ + "3 The pod gets away", false, 2)] static void LossPod() => Watch("losspod");
        [UnityEditor.MenuItem(Loss_ + "4 Darius Ancin", false, 3)] static void LossBetrayal() => SpacePreview.Roll(NightmareDirector.Betrayal);
        [UnityEditor.MenuItem(Loss_ + "5 Adrift", false, 4)] static void LossAdrift() => Watch("lossadrift");
        [UnityEditor.MenuItem(Loss_ + "6 Another light falls", false, 5)] static void LossLandfall() => SpacePreview.Roll(NightmareDirector.Landfall);
        [UnityEditor.MenuItem(Loss_ + "7 While you slept", false, 6)] static void LossSlept() => SpacePreview.Roll(NightmareDirector.Slept);
        // The great cities (Scripts/Space/Metropolis.cs). In a preview the teleporters lead around one world only
        const string City_ = "Tools/Nostravector/The great cities/";
        [UnityEditor.MenuItem(City_ + "Alphinos", false, 0)] static void City0() => Watch("cityalphinos");
        [UnityEditor.MenuItem(City_ + "Carax", false, 1)] static void City1() => Watch("citycarax");
        [UnityEditor.MenuItem(City_ + "Timpur", false, 2)] static void City2() => Watch("citytimpur");
        [UnityEditor.MenuItem(City_ + "Ulmira", false, 3)] static void City3() => Watch("cityulmira");
        [UnityEditor.MenuItem(City_ + "Karribassa", false, 4)] static void City4() => Watch("citykarribassa");
        [UnityEditor.MenuItem(City_ + "Citadel el Erisconos", false, 5)] static void City5() => Watch("citycitadel");
        [UnityEditor.MenuItem(Loss_ + "8 Waking on Archiostal", false, 7)] static void LossWakes() => Watch("losswakes");
        [UnityEditor.MenuItem(Loss_ + "9 Archamus and his ship", false, 8)] static void LossArchamus() => Watch("lossarchamus");
        // Down to the real Earth, anywhere (Scripts/Space/HomeWorld.cs)
        const string Earth_ = "Tools/Nostravector/Land on the Earth/";
        [UnityEditor.MenuItem(Earth_ + "The Serengeti", false, 0)] static void EarthAfrica() => Watch("earth");
        [UnityEditor.MenuItem(Earth_ + "The Alps", false, 1)] static void EarthAlps() => Watch("earthalps");
        [UnityEditor.MenuItem(Earth_ + "The Rocky Mountains", false, 2)] static void EarthRockies() => Watch("earthrockies");
        [UnityEditor.MenuItem(Earth_ + "England", false, 3)] static void EarthLondon() => Watch("earthlondon");
        [UnityEditor.MenuItem(Earth_ + "Antarctica", false, 4)] static void EarthIce() => Watch("earthice");
        /// <summary>While it plays: through the curtain, and later on one blow from the end.</summary>
        [UnityEditor.MenuItem(Entry + "Go to him", false, 40)] static void Meets() => Do("feet", new Vector3(0f, 0f, 41f));
        [UnityEditor.MenuItem(Entry + "He has nearly had enough", false, 41)]
        static void Ends()
        {
            var him = Of("khaz");
            if (him != null) him.GetType().GetField("health", All).SetValue(him, 60f);
        }

        static SpaceDirector Director => EditorApplication.isPlaying ? Object.FindAnyObjectByType<SpaceDirector>() : null;
        static object Of(string field) => Director is SpaceDirector d ? typeof(SpaceDirector).GetField(field, All)?.GetValue(d) : null;
        static void Do(string field, object to)
        {
            if (!(Director is SpaceDirector d) || Of("khaz") == null) return;
            if (Of("cave") is Cavern cave) cave.shut = false;
            typeof(SpaceDirector).GetField(field, All).SetValue(d, to);
        }

        static void Watch(string where)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            SessionState.SetString(SpaceDirector.MountainAt, where);
            SessionState.SetBool(Watching, true);
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(Space);
            EditorApplication.EnterPlaymode();
        }

        /// <summary>Afterwards the Play button starts the game as usual.</summary>
        [InitializeOnLoadMethod]
        static void Listen() => EditorApplication.playModeStateChanged += change =>
        {
            if (change != PlayModeStateChange.EnteredEditMode || !SessionState.GetBool(Watching, false)) return;
            SessionState.EraseBool(Watching);
            if (SessionState.GetInt(FrontierDirector.Trial, 0) == FrontierDirector.Moored) SessionState.EraseInt(FrontierDirector.Trial);
            EditorSceneManager.playModeStartScene = null;
        };
    }
}
