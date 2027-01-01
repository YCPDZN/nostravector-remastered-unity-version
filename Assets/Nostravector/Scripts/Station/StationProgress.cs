using System;
using System.Collections.Generic;

namespace Nostravector
{
    /// <summary>How far one wanderer has come in the story. Kept in the save.</summary>
    [Serializable]
    public class StationProgress
    {
        /// <summary>They came round in the bunk; they heard James out; they slept and dreamt; they went out through the hatch.</summary>
        public bool woke, talked, slept, left;
        /// <summary>Out on the ice: they watched James meet the officer; they spoke to him and he came along.</summary>
        public bool sawMeeting, found;
        /// <summary>The camp: a crafting table stands, a teleporter stands, James spoke of the storm, a shelter stands, the storm has blown over.</summary>
        public bool table, linked, warned, sheltered, weathered;
        /// <summary>James made a bed; they lie in it; they heard Am-Grek out.</summary>
        public bool bedded, dreaming, dreamt;
        /// <summary>The way out: James gave them his rover; they reached the ferry; he went over the side; they got aboard; they came round in Africa.</summary>
        public bool rover, terminal, pushed, escaped, landed;
        /// <summary>Chapter II: Orion Mascar came along; Nico called him; they reached the farmhouse; the lions are gone; they went in to her; her son is born.</summary>
        public bool joined, called, farm, lions, inside, nico;
        /// <summary>Nico is in labour, and Orion does not leave her.</summary>
        public bool Bedside => inside && !nico;
        /// <summary>
        /// The hunt for Nico's husband: they came through the gate of Ad-Nostra; the harbour clerk sent them to the cantina; Daniel Brown went down;
        /// the Federation took them to New London; they reported at Parliament; Thomas Hawthorne spoke to them; they were called for their trial.
        /// </summary>
        public bool town, clue, daniel, arrested, reported, hawthorne, summoned;
        /// <summary>Whom they have asked about Daniel Brown, by name.</summary>
        public List<string> asked = new List<string>();
        /// <summary>It all came back to them where it happened, or in New London; and they swore to find Croxian Mascar.</summary>
        public bool vision, vengeance;
        /// <summary>
        /// The House of Commons sat over them; Croxian Mascar and Malia de Toro are beaten off; the Nostra carried them away from New London,
        /// and that is where Chapter III begins.
        /// </summary>
        public bool tried, repelled, fled;
        /// <summary>Chapter III: they had the nightmare of their people. NightmareDirector.cs sets it.</summary>
        public bool nightmare;
        /// <summary>Chapter III: they have found the empty hut on Olympus Mons; Khazglar came down from his mountain with them.</summary>
        public bool mountain, khazglar;
        /// <summary>How many of the eight floors inside it they have cleared.</summary>
        public int climbed;
        /// <summary>Chapter III: Thomas Hawthorne has come down on Mars, and says that Sol is his. NightmareDirector.cs sets it.</summary>
        public bool imperarch;
        /// <summary>Chapter III: they have set foot on Charon; Charon and Kizna have told them that they will come later; Nyrexia Erisconos came along.</summary>
        public bool charon, charonMet, nyrexia;
        /// <summary>
        /// Chapter III: Hawthorne has had James Brown taken out of the sea, which NightmareDirector.cs sets; they heard him through the door of the
        /// research station; he went down below it, and they spared him or did not; Charon and Kizna have heard of it; Hak Chompjak called;
        /// and they met him in Karribassa.
        /// </summary>
        public bool jamesRisen, jamesHeard, jamesBeaten, jamesSpared, charonBack, hakCalled, hakMet;
        /// <summary>
        /// Chapter III: Alexia Erisconos has overthrown Vishara, and Eris is Terra Imperia's puppet; Nyrexia died there, because nobody had taken
        /// her along; and it has been told to them. NightmareDirector.cs sets the first two.
        /// </summary>
        public bool erisFallen, erisMourned, erisTold;
        public void Usurped() { erisFallen = true; erisMourned = !nyrexia; }
        /// <summary>
        /// Chapter III, aboard the Cygnus Terra Imperius: the double on the bridge has said his piece; he is beaten and the Grand Imperarch has
        /// spoken; Tigris is beaten, and the ship is theirs.
        /// </summary>
        public bool cygnusHeard, cygnusFake, cygnusTaken;
        /// <summary>
        /// Chapter III, Janira Prime: Hak Chompjak has told them that Sol has fallen; they have seen Karribassa burn, which NightmareDirector.cs
        /// sets; he has lost his temper, and prayed; Orion Mascar has gone back to the ship; young Thomas Hawthorne has asked if they are alright;
        /// Terra Imperia has landed; its first wave at the city is beaten; Croxian Mascar and Malia de Toro have been dealt with; and the
        /// blockade is broken.
        /// </summary>
        public bool hakBack, karrVision, hakPrayed, orionStepped, thomasAsked, siegeOn, siegeWave, siegeDecided, siegeWon;
        /// <summary>Chapter III: they killed his son, and Orion Mascar has gone to Thomas Hawthorne. NightmareDirector.cs sets it.</summary>
        public bool orionGone;
        /// <summary>Terra Imperia holds Janira Prime.</summary>
        public bool Blockaded => siegeOn && !siegeWon;
        /// <summary>He does not walk beside them: he is waiting on board until the blockade is over, or he has left for good.</summary>
        public bool OrionAway => orionGone || orionStepped && !siegeWon;
        /// <summary>How many of her five decks they have cleared.</summary>
        public int cygnusDecks;
        /// <summary>Everybody whom they have anointed: a Pontifex Maximus, a Sister of Hawthorne or a Spawn, as many as they like (Companions/Reborn.cs).</summary>
        public List<Risen> risen = new List<Risen>();
        /// <summary>How many that were in all, so no two of them have the same id.</summary>
        public int anointed;
        /// <summary>From older saves, which knew one of each. Reborn.Tidy turns them into the list above.</summary>
        public int pontifexHunts, sisterHunts, spawnHunts;
        public List<Given> named = new List<Given>();
        /// <summary>What one of those is called. Empty for nobody.</summary>
        public string Called(string id) => risen?.Find(r => r.id == id)?.name ?? named?.Find(n => n.id == id)?.name ?? "";
        [Serializable] public class Given { public string id = "", name = ""; }
        /// <summary>The choices that will be remembered, by the names in Core/Fate.cs.</summary>
        public List<string> chosenWell = new List<string>(), chosenBadly = new List<string>();
        /// <summary>
        /// Whom of the Catharsis they have stood face to face with, which opens their file in the Nostrapedia: "taravesh", "tajiri", "hawthorne", "draven" and "zark".
        /// Nothing in the story does that yet. Taravesh in white, in Chapter III, does not count, and neither does Thomas Hawthorne while he was a man.
        /// </summary>
        public List<string> met = new List<string>();
        public void Meets(string who) { if (!met.Contains(who)) met.Add(who); }
        /// <summary>Chapter III: Thomas Hawthorne is dead, and the ridge is behind the main menu again. NightmareDirector.cs sets it.</summary>
        public bool hawthorneBeaten;
        /// <summary>
        /// Chapter III, the War of Restoration: Hak Chompjak has called it; Hawthorne has raged, and Silas Brennan has left him; Nox Imperia
        /// stands with them; Charon and Kizna have come along; Alexia Erisconos is beaten, and her sister has Eris again; Thomas Hawthorne
        /// is on his knees; and Sol is free. NightmareDirector.cs sets those that end with a film.
        /// </summary>
        public bool warCalled, fractured, noxAllied, robotsAlong, alexiaBeaten, erisFree, hawthorneDown, solFree;
        /// <summary>What has come of it that they killed his son (Core/Vengeance.cs).</summary>
        public Vengeance mascar = new Vengeance();
        /// <summary>
        /// Orion Mascar wants them dead, and it is time: from the War of Restoration in Chapter III, as in the browser game, through Chapter IV and
        /// into Chapter V, until he is beaten. Only while the Nostra is lost and they lie as dead does nobody hear of him.
        /// </summary>
        public bool Avenged => orionGone && !mascar.dead && (nostraLost ? woken : fractured || woken);
        /// <summary>They killed his son and he lives; and Thomas Hawthorne is dead, which makes him the Grand Imperarch (Core/Era.cs).</summary>
        public bool OrionEmbittered => orionGone && chosenBadly.Contains(Fate.Croxian) && !mascar.dead && !chosenWell.Contains(Fate.Orion);
        public bool OrionReigns => OrionEmbittered && hawthorneBeaten;
        /// <summary>Silas Brennan was the last to leave him: Thomas Hawthorne is on his own, until he dies.</summary>
        public bool HawthorneAlone => (fractured || noxImperia) && !hawthorneBeaten;
        /// <summary>
        /// Who stands beside Thomas Hawthorne at his height, by their names in Core/Fate.cs. Whoever is beaten, leaves or dies is gone: Croxian Mascar and Malia de
        /// Toro at the siege of Janira Prime, James Brown between his resurrection and his defeat, Tigris until the Cygnus is taken, Silas Brennan until he rebels;
        /// and Orion Mascar from the day his son is dead.
        /// </summary>
        public bool Guards(string who) => !HawthorneAlone && !hawthorneBeaten && who switch
        {
            Fate.Croxian or Fate.Malia => !siegeDecided && !Left(who) && !chosenBadly.Contains(who),
            Fate.James => jamesRisen && !jamesBeaten,
            Fate.Tigris => !cygnusTaken && !Left(who) && !chosenBadly.Contains(who),
            Fate.Orion => OrionEmbittered,
            _ => true
        };
        /// <summary>He is waiting at his house outside Ad-Nostra; he is out there among the stars.</summary>
        public bool OrionWaits => Avenged && mascar.phase < 3;
        public bool OrionRampages => Avenged && mascar.InSpace;
        /// <summary>From the call to the end of it.</summary>
        public bool AtWar => warCalled && !solFree;
        /// <summary>
        /// Chapter III, once Sol is free: the jumps they have made with the Nostra since then. On the fifth something comes aboard, and she
        /// is lost: that is where Chapter IV begins, adrift in the escape pod. Darius Ancin has told whose work it was, and then they have
        /// come down somewhere, died, and been found by Archamus. NightmareDirector.cs sets the last two.
        /// </summary>
        public int warps;
        public bool nostraLost, betrayed, landfall;
        /// <summary>In the pod, and nowhere yet.</summary>
        public bool Adrift => nostraLost && !landfall;
        /// <summary>Who was with them on the Nostra. They got away without the wanderer, and wait for the day the story brings them back.</summary>
        public List<Comrade> parted = new List<Comrade>();
        /// <summary>Chapter IV: after they were found they lay as dead for two years, and those are over. NightmareDirector.cs sets it at the end of Slept.json.</summary>
        public bool timeSkip;
        /// <summary>
        /// They have woken on Archiostal and heard Am-Grek; they have met Archamus there, he has shown them the galaxy, and he has given them his ship.
        /// Nameless is how far the voice without a name has come: 0 before the red, and one more with each line.
        /// </summary>
        public bool woken, archMet, archShown, jewelGiven;
        public int nameless;
        /// <summary>Chapter IV: Josiah Williams II has told them who lies in that grave; and he has left it with them (Ferry/Graveside.cs).</summary>
        public bool josiahMet, josiahLight;
        /// <summary>Archamus has sent them, and Josiah Williams II still stands at his father's grave on Earth.</summary>
        public bool JosiahWaits => timeSkip && jewelGiven && !josiahLight;
        /// <summary>
        /// Chapter IV, once Josiah Williams II has come along: MC Irie has rung them; he has sent them to Daniel Brown first; that is settled; and they have
        /// come back to his table (Ferry/Affairs.cs).
        /// </summary>
        public bool irieCalled, irieMet, danielDone, irieBack;
        /// <summary>Malia de Toro knows whose son Orion Brown is, and has had it out with Nico aboard the ship (Space/SpaceMalia.cs).</summary>
        public bool maliaKnows;
        /// <summary>
        /// MC Irie's plan against Darius Ancin, from the moment he has told them about it: Tigris (or whoever has taken over from her) and Silas
        /// Brennan have to be spoken to, and he wants people whom Ancin has never seen. In any order (Space/SpacePlan.cs).
        /// </summary>
        public bool tigrisTold, silasTold;
        /// <summary>Residents who were made since then.</summary>
        public int faces;
        public const int NewFaces = 5;
        public bool Plans => timeSkip && irieBack;
        public bool PlanReady => Plans && tigrisTold && silasTold && faces >= NewFaces;
        /// <summary>He has been fought in the House of Commons and has gone down on one knee (Space/SpaceCommons.cs). What becomes of him comes right after it.</summary>
        public bool ancinBeaten;
        /// <summary>Everybody has heard that the player’s realm has called a war of vassalisation on the Federation, for what goes on in there.</summary>
        public bool houseWar;
        /// <summary>
        /// The one they have beaten was a fake. A voice without a name has told them so and has put an end to him: the true Darius Ancin is held captive in
        /// Ulmira I. From here on Lord Zark holds the main menu (Core/Era.cs). A save from before this was told has ancinBeaten alone, and hears it in the House.
        /// </summary>
        public bool ancinFake;
        /// <summary>
        /// The hold under Ulmira (Space/SpaceHold.cs): they have spoken to the true Darius Ancin, they have the rifle that goes through a shell, all who kept it
        /// are dead, and he is free. Then the ship, which the Catharsis went aboard meanwhile (Space/SpaceBrood.cs): how many decks are clear, and that she is theirs again.
        /// </summary>
        public bool holdMet, shellBreaker, holdCleared, ancinFreed, jewelRetaken;
        /// <summary>Lord Zark has spoken to them in a nightmare, the first time that they were at rest aboard after that. NightmareDirector.cs sets it.</summary>
        public bool zarkDream;
        /// <summary>They have been to Hak Chompjak in Alphinos after that, and he has asked them for five new peoples (Space/SpacePalace.cs).</summary>
        public bool hakPalace;
        /// <summary>How many of their species have been uplifted (Kin/Uplifts.cs keeps it).</summary>
        public int uplifted;
        /// <summary>What Hak Chompjak is still waiting for.</summary>
        public string UpliftsLeft => uplifted < Uplifts.Goal ? $"Uplift five species  \u00b7  {uplifted} of {Uplifts.Goal}  \u00b7  {(Mobile.On ? "the menu" : "Esc")}, Species Creator" : TamezLeft;
        /// <summary>Tyrotaronus has called from the rim, once five peoples stood; they have heard him out in his house on Tamez Prime; and somebody has carried them out of it in the night (Space/SpaceTamez.cs).</summary>
        public bool taroCall, taroMet, taken;
        /// <summary>
        /// Xonexi Station (Space/SpaceXonexi.cs): Javek has said who he is; the outpost has been found; how many of its floors are clear; Taravesh and Tajiri
        /// Juko are beaten; what becomes of it, 1 for destroyed and 2 for kept; Javek has said how to get home; they are home; and Tyrotaronus walks with them.
        /// </summary>
        public bool javekMet, xoFound, xoBeaten, javekHome, xoHome, taroBack;
        public int xoFloors, outpost;
        /// <summary>
        /// After that, Hak Chompjak before his palace with the other leaders (Space/SpacePalace.cs): it has been settled there that Ulmira I comes next; and he
        /// has told them to stop Orion Mascar first, and they have said that they would.
        /// </summary>
        public bool hakWar, hakWarned;
        /// <summary>
        /// The siege of Ulmira I (Space/SpaceUlmira.cs): they have jumped there, and there is no way back until Carax is over; the film has been seen; what is left of Croxian
        /// Mascar is beaten, if they killed him once; so is Draven; Malia de Toro and Nico have had it out, if there was anything to have out; and they have gone on to Carax.
        /// </summary>
        public bool noReturn, ulmiraSeen, croxianLaid, dravenBeaten, duelDone, ulmiraFallen;
        /// <summary>They have gone back to the ship after it and have jumped to Carax, which is the only way that is open to them then.</summary>
        public bool caraxReached;
        /// <summary>
        /// The siege of Carax (Space/SpaceCarax.cs): the film has been seen, and there is no way back from then on; how much of it is behind them, 1 for the avenue and 2 to 6 for the
        /// five floors of the Bastion; and Lord Zark is down.
        /// </summary>
        public bool caraxSeen, zarkDown;
        public int towerFloor;
        /// <summary>How Chapter IV ended: "good" or "neutral", and empty before that. After the bad ending there is no save to say so. And the wanderer has yet to walk out of the Bastion.</summary>
        public string ending = "";
        public bool walkOut;
        /// <summary>The good ending as a villain lives it: 1 when the leaders are dead and the last of them waits, 2 once that one has got up again. And when it is done they hold everything.</summary>
        public int crown;
        public bool usurper;
        /// <summary>The leaders of the galaxy who are dead, by their id with the companions.</summary>
        public List<string> slain = new List<string>();
        public void Ends(string how) { ending = how; zarkDown = walkOut = true; towerFloor = 6; }
        /// <summary>Malia de Toro killed Nico on Ulmira I, and could not live with it: she was gone when they landed on Carax, and has knelt to Lord Zark. She lives through it, and is not with them any more.</summary>
        public bool maliaTurned;
        /// <summary>From the jump to Ulmira I until Lord Zark is down. Nobody jumps on them meanwhile. A save that was on Carax before there was a siege of it is free until it goes back there.</summary>
        public bool Campaign => noReturn && !zarkDown && (caraxSeen || !caraxReached);
        /// <summary>Which of the two did not live through that: "nico" or "malia".</summary>
        public string duelDead = "";
        /// <summary>Who died in the Bastion of Carax, on the road to the bad ending (Space/SpaceFallen.cs), in that order.</summary>
        public List<string> fallen = new List<string>();
        /// <summary>They are on their way to do that, and the council waits for it.</summary>
        public bool Hunts => taroBack && !hakWar && hakWarned && OrionEmbittered;
        public bool LeadersWait => taroBack && !hakWar && !Hunts;
        public const string NextUp = "The siege of Ulmira I  \u00b7  set a course for Ulmira Hollow. There is no way back", ToCarax = "Ulmira I has fallen. Warp to Carax", OnCarax = "The siege of Carax  \u00b7  climb the Bastion. Lord Zark is at the top", Onward = "Chapter V  \u00b7  explore the galaxy", HuntFirst = "Stop Orion Mascar. Then Hak Chompjak is waiting in Alphinos";
        /// <summary>They are a galaxy away from everybody, and only Javek is with them.</summary>
        public bool Kidnapped => taken && !xoHome;
        public bool TamezCalls => hakPalace && uplifted >= Uplifts.Goal && !taroCall;
        /// <summary>What is left of that, for whoever is not out there.</summary>
        public string TamezLeft => taken ? !xoHome ? "Somebody carried you away in the night. Go back to space" : taroBack ? ulmiraFallen ? zarkDown ? Onward : caraxSeen ? OnCarax : ToCarax : hakWar ? NextUp : Hunts ? HuntFirst : "Go back to Hak Chompjak in Alphinos  \u00b7  the leaders are with him" : "Tyrotaronus is wondering where you went  \u00b7  his house on Tamez Prime" : taroMet ? "Go back to Tyrotaronus\u2019s house on Tamez Prime, and sleep" : taroCall ? "Meet Tyrotaronus on Tamez Prime  \u00b7  in Tamez, out on the rim" : "Go back to space. Somebody is calling your ship from the rim";
        /// <summary>Orion Mascar has shown them how he fights with a rifle (Space/SpaceLesson.cs).</summary>
        public bool orionTaught;
        public int broodDecks;
        public bool ToAncin => PlanReady && !ancinFake;
        public int PlanDone => (tigrisTold ? 1 : 0) + (silasTold ? 1 : 0) + (faces >= NewFaces ? 1 : 0);
        /// <summary>A resident was made. True if it is one of those for the plan.</summary>
        public bool FaceMade() { if (!Plans || faces >= NewFaces) return false; faces++; return true; }
        /// <summary>What is left of it, a line for each.</summary>
        public string PlanLeft(string tigris, string silas, string made) => ancinFake ? jewelRetaken ? zarkDream ? hakPalace ? UpliftsLeft : "Meet Hak Chompjak in Alphinos  \u00b7  on Aridaxx, in Steca Prime" : "Catch your breath aboard your ship" : ancinFreed ? "Get back aboard your ship. The Catharsis are inside" : "Find the weapon, and free the real Darius Ancin  \u00b7  Ulmira I, in Ulmira Hollow" : PlanReady ? "Face Darius Ancin  \u00b7  the House of Commons in New London, on Earth"
            : "MC Irie\u2019s plan, in any order:" + (tigrisTold ? "" : "\n\u00b7  " + tigris) + (silasTold ? "" : "\n\u00b7  " + silas) + (faces >= NewFaces ? "" : $"\n\u00b7  {made}  \u00b7  {faces} of {NewFaces}");
        public bool IrieRings => timeSkip && josiahLight && !irieCalled;
        /// <summary>He sits in The Salt Lantern, and there is a second chair at his table.</summary>
        public bool IrieWaits => irieCalled && !irieMet || danielDone && !irieBack;
        public bool DanielWaits => irieMet && !danielDone;
        /// <summary>Croxian Mascar was spared at the siege of Janira Prime, and lives.</summary>
        public bool CroxianSpared => company.Contains("croxian") && !chosenBadly.Contains(Fate.Croxian) && !orionGone;
        /// <summary>This one has gone ahead to Daniel Brown’s farmhouse, and is not with the wanderer until things are settled there.</summary>
        public bool Ahead(string who) => fallen.Contains(who) || risen != null && risen.Exists(r => r.rests && r.id == who) || duelDead == who && who.Length > 0 || maliaTurned && who == "malia" || Kidnapped && who != "javek" || irieCalled && !danielDone && (who == "nico" ? company.Contains("nico") : (who == "croxian" || who == "orion" && joined) && CroxianSpared);
        /// <summary>They know of the churchyard in New London.</summary>
        public bool KnowsChurchyard => timeSkip && jewelGiven || seen.Contains(FrontierDirector.Been + Churchyard.Id);
        /// <summary>The siege of Sol: Silas Brennan has broken with Hawthorne, and Venus is Nox Imperia's. NightmareDirector.cs sets it.</summary>
        public bool noxImperia;
        /// <summary>
        /// They were Terra Imperia's and have left it: James Brown below the research station, Tigris on the Cygnus Terra Imperius, Malia de Toro and
        /// Croxian Mascar at the siege of Janira Prime, each of them if they were spared; and Silas Brennan with Nox Imperia. By their names in Core/Fate.cs.
        /// </summary>
        public bool Left(string who) => who == "silas" && noxImperia || who == Fate.James && jamesSpared || chosenWell.Contains(who) || company.Exists(c => c == who || c.StartsWith(who + ":", StringComparison.Ordinal));
        /// <summary>They were out in the world before there was a ferry to take, so nothing is closed behind them again.</summary>
        public bool roamer;
        /// <summary>The chapter in Antarctica is over, and the teleporters reach the rest of the world.</summary>
        public bool WorldOpen => landed || roamer && dreamt;
        /// <summary>Seconds of the super blizzard that are over.</summary>
        public float stormed;
        /// <summary>Continents they have set foot on.</summary>
        public List<string> continents = new List<string>();
        /// <summary>Companions from the story who came along after Orion Mascar, by their id in CompanionLines.json.</summary>
        public List<string> company = new List<string>();
        /// <summary>What they have looked at.</summary>
        public List<string> seen = new List<string>();
    }
}
