using System;using System.Linq;using System.Collections;using System.Collections.Generic;using System.Reflection;using UnityEngine;using UnityEngine.InputSystem;using Unity.Mathematics;
// sim3.dll diplomacy [rules|sheet|space|ground]: the realms, wars on them in space and on their worlds, colonies, and companions who serve somebody else.
namespace Nostravector{
public static partial class Run3{
static Diplomacy Dp=>Get<Diplomacy>("diplomacy");static Faction Fc(string id)=>Faction.Get(id);
static ExpeditionSave Envoys_(){var s=Rich();s.chapter=3;s.station.nightmare=s.station.joined=true;s.station.company.Add("khazglar");s.space.credits=500000;return s;}
static CraftRow Row_(string label)=>Fk.Sheet.page?.rows.FirstOrDefault(r=>!r.heading&&r.label.StartsWith(label));
static bool Takes_(string label){var r=Row_(label);Must(r?.chosen!=null,"   > "+label+(r==null?" (there: "+string.Join(" | ",Fk.Sheet.page?.rows.Select(q=>q.label)??new string[0])+")":""));r?.chosen?.Invoke();Frame();return r!=null;}
static void Rules_(){
 var s=Envoys_();var told=new List<string>();var d=new Diplomacy(s){Tell=(a,b,c)=>told.Add(b),Say=(a,g)=>told.Add(a)};
 foreach(var f in d.Realms)Console.WriteLine($"   {f.name}: {d.Holds(f).Count} worlds, led by {d.Head(f)}");
 Must(d.Realms.Count()==8&&Faction.All.All(f=>f.capital==""||Diplomacy.At(f.capital).world!=null),"eight realms, and their capitals exist");Must(d.Holds(Fc("chompy")).Count==284&&d.Holds(Fc("timpur")).Count==139&&d.Holds(Fc("grek")).Count==124&&d.Holds(Fc("imperia")).Count==2,"with their worlds");
 Must(Faction.All.All(f=>f.capital==""||f.id==Faction.Nox||Faction.Of(Diplomacy.At(f.capital).world.Native(3),3)==f),"and the capitals are theirs");
 d.Declare(Fc("imperia"),WarAim.Tribute);Must(d.War(Fc("imperia"))==null,"nobody declares war on Hawthorne");
 // Annihilation, and the Emperor's puppets with him
 var ch=Fc("chompy");var a=Galaxy.Get("steca");var ar=a.worlds.First(w=>w.id=="aridaxx");d.Declare(ch,WarAim.Annihilation);Must(d.Fights(Fc("timpur"))&&d.Fights(Fc("erisian"))&&!d.Fights(Fc("grek")),"his puppets come: "+told.Last());
 d.Occupy(a,ar);Must(d.War(ch).score==25&&ar.Flag(3)=="The Chompy Empire · occupied by The Wanderer’s Dominion","the capital counts 25: "+ar.Flag(3));Must(d.Enemy(a,ar)==null&&d.Enemy(a,a.worlds.First(w=>w.id=="steca"))==ch,"once");
 Must(d.Peace(ch)&&s.space.state.wars.Count==0&&ar.Flag(3)==ar.Native(3),"peace gives it back, and all lay down arms");
 d.Declare(ch,WarAim.Annihilation);int xp=0;d.Teach=x=>xp+=(int)x;for(int i=0;i<17;i++)d.Score(ch,6,"a ship");Must(d.Of(ch)==Terms.Destroyed&&s.space.state.worlds.Count==284&&d.Holds(ch).Count==0&&xp==400,$"17 ships win it: {s.space.state.worlds.Count} colonies");Must(s.space.state.wars.Count==0,"nobody fights on");
 d.Rename("The · Free Reach");Must(ar.Flag(3)=="The Free Reach · colony, no governor yet"&&Galaxy.Banner(ar.Flag(3)).HasValue&&Galaxy.Realm(a.Flag(3))=="The Free Reach",$"{ar.Flag(3)}; the system: {a.Flag(3)}");Must(Populace.Realm(ar)=="The Chompy Empire","the people are who they were");
 d.Appoint(s.space.state.worlds[0],"comp:orion");Must(Diplomacy.At(s.space.state.worlds[0].at).world.Flag(3).EndsWith("governor "+CompanionFile.Get("orion").name),Diplomacy.At(s.space.state.worlds[0].at).world.Flag(3));
 Must(d.Restore(ch)&&s.space.state.worlds.Count==0&&d.NameOf(ch)=="The Chompy Restoration"&&s.space.credits==400000&&ar.Flag(3)=="The Chompy Restoration"&&Galaxy.Banner(ar.Flag(3)).HasValue,"they rise again: "+ar.Flag(3));
 // Subjugation, the resistance, and its end
 var gr=Fc("grek");d.Lend("orion",gr);Must(!d.Recall("khazglar")&&d.Serving("orion")!=null,"Orion serves the Grek");d.Declare(gr,WarAim.Subjugation);Must(!d.Recall("orion"),"nobody calls him out of a war");for(int i=0;i<7;i++)d.Score(gr,15,"a world");Must(d.Of(gr)==Terms.Subjugated&&d.Serving("orion")==null&&d.NameOf(gr)=="The Grek Resistance","subjugated, and he is back");
 var sg=Galaxy.Get("sgra");Must(d.Hunting(sg).Count==0,"quiet");d.Declare(gr,WarAim.Crush);Must(d.Hunting(sg).Contains(gr)&&d.Enemy(sg,sg.worlds.First(w=>w.id=="carax"))==null,"their fighters are about, but there is nothing to take");for(int i=0;i<17;i++)d.Score(gr,6,"");Must(d.Of(gr)==Terms.Crushed&&d.War(gr)==null,"crushed");
 // A puppet with a companion on the throne
 var so=Fc("sol");d.Declare(so,WarAim.Vassalisation);for(int i=0;i<17;i++)d.Score(so,6,"");Must(d.War(so).won&&d.Hunting(Galaxy.Sol).Count==0,"they surrender");d.Settle(so,"khazglar","New Sol");var ma=Galaxy.Sol.worlds.First(w=>w.id=="mars");Must(ma.Flag(3)=="New Sol · puppet of The Free Reach"&&d.Serving("khazglar").rules&&d.Leader(so).Contains("companion"),ma.Flag(3)+", led by "+d.Leader(so));Must(!d.Recall("khazglar"),"not off a throne");d.Release(so);Must(d.Serving("khazglar")==null&&ma.Flag(3)==ma.Native(3),"released");
 // Tribute
 var ti=Fc("timpur");d.Declare(ti,WarAim.Tribute);foreach(var w in s.space.state.wars.ToList())for(int i=0;i<17&&w.with=="timpur";i++)d.Score(ti,6,"");int had=s.space.credits;Must(!d.Pay(299)&&d.Pay(2)&&s.space.credits-had==d.Tribute(ti)&&d.Treaty(ti).paid>0,$"tribute: {d.Tribute(ti)}");
 // Hawthorne's own war
 d.Invaded();var im=Fc("imperia");Must(d.War(im).theirs&&!d.Peace(im),"no peace with Hawthorne");var me=Galaxy.Sol.worlds.First(w=>w.id=="mercury");d.Occupy(Galaxy.Sol,me);Must(d.Mine(Galaxy.Sol,me)!=null&&me.Flag(3).StartsWith("The Free Reach"),"Mercury is taken for good: "+me.Flag(3));for(int i=0;i<30;i++)d.Score(im,6,"");Must(d.War(im).score==99&&!d.War(im).won,"and the war waits for him");
 s.station.Usurped();Diplomacy.Fly(s);Must(Galaxy.Sol.worlds.First(w=>w.id=="eris").Flag(3).EndsWith("puppet of Terra Imperia")&&d.Head(Fc("erisian")).StartsWith("Alexia"),"Eris after the coup: "+Galaxy.Sol.worlds.First(w=>w.id=="eris").Flag(3));
 // Worlds of nobody
 var free=Galaxy.Systems.SelectMany(y=>y.worlds.Select(w=>(y,w))).First(l=>d.Free(l.y,l.w));had=s.space.credits;Must(d.Found(free.y,free.w)&&!d.Found(free.y,free.w)&&had-s.space.credits==5000,"colonised: "+free.w.Flag(3));
 var fresh=new ExpeditionSave{chapter=2};Diplomacy.Fly(fresh);Must(ma.Flag(3)==ma.Native(3)&&me.Flag(3)==me.Native(3),"another game has its own flags");Diplomacy.Fly(null);
 s.chapter=5;d=new Diplomacy(s);Must(d.Realms.Count()==5&&d.War(im)==null,"in Chapter V: "+string.Join(", ",d.Realms.Select(f=>f.name)));Diplomacy.Fly(null);}
static void Sheets_(){SpaceView.Loud=FrontierView.Loud=false;Fair=true;var k=Keyboard.current;var s=Envoys_();s.space.system=Galaxy.Systems.First(y=>y.id!="sol"&&y.worlds.Any(w=>w.kind is "rock" or "desert"&&w.Native(3).StartsWith("Unclaimed"))).id;Begin(s);Secs(2);Calm_();
 Hit(k.oKey);Must(Fk.Sheet.Open&&Fk.Sheet.page.title=="DIPLOMACY","O opens it in flight: "+string.Join(" | ",Fk.Sheet.page.rows.Select(r=>r.label+" "+r.note)));Hit(k.oKey);Must(!Fk.Sheet.Open,"and closes it");
 Hit(k.oKey);Takes_("Name");Must(Fk.Sheet.Writing,"asks for a name");Fk.Sheet.Finish("Reach");Frame();Must(Row_("Name").note=="Reach","it is called Reach");Takes_("Colour");Must(Row_("Colour").note=="Ember","in ember");
 Takes_("The Chompy Empire");Must(Row_("Who they are").about.Contains("Republic of Timpur"),Row_("Who they are").about.Replace("\n"," "));Takes_("Tribute");Must(Row_("Not now").about.Contains("break quests"),"a warning");Takes_("Not now");Takes_("Tribute");Takes_("Declare Tribute anyway");Must(Dp.Fights(Fc("chompy")),"war");Takes_("Make peace");Must(!Dp.Fights(Fc("chompy")),"peace");Takes_("Back");
 Takes_("Terra Imperia");Must(Row_("War").dim,"locked: "+Row_("War").about);Takes_("Back");
 Fk.Sheet.page.turn(3);Takes_("Orion");Takes_("The Grek Empire");Must(!((IEnumerable<CompanionFile>)typeof(SpaceDirector).GetProperty("Mates",B).GetValue(d)).Any(m=>m.id=="orion"),"Orion is away");Must(Row_("Orion").note=="serves The Grek Empire",Row_("Orion").note);Takes_("Orion");Must(Row_("Orion").note=="with you","and back");
 Dp.Declare(Fc("sol"),WarAim.Vassalisation);for(int i=0;i<17;i++)Dp.Score(Fc("sol"),6,"");Fk.Sheet.page.turn(1);Takes_("Human Federation");Takes_(CompanionFile.Get("khazglar").name);Fk.Sheet.Finish("New Sol");Frame();Must(Row_("New Sol")?.note=="your puppet","a puppet: "+Row_("New Sol")?.about.Replace("\n"," "));
 Dp.Declare(Fc("grek"),WarAim.Annihilation);for(int i=0;i<17;i++)Dp.Score(Fc("grek"),6,"");Fk.Sheet.page.turn(2);Takes_("124 worlds");Must(Fk.Sheet.page.rows.Count==125,"a page of their own");Fk.Sheet.page.rows[3].chosen();Takes_("Governor");Takes_("Name somebody");Fk.Sheet.Finish("Aunt Vera");Frame();Takes_("Back");Must(Fk.Sheet.page.rows[3].note=="Aunt Vera",Fk.Sheet.page.rows[3].about);Hit(k.oKey);
 // On the ground: a colony, and Orion leaves at once
 var b=H.bodies.First(q=>q.world.kind is "rock" or "desert"&&Dp.Free(H.system,q.world));if(!Land(H.system.id,b,5)){Must(false,"landing");return;}Secs(1);Calm_();var pt=Get<Party>("party");Must(pt.Mate("orion")!=null&&pt.Mate("khazglar")==null,"Orion is here, Khazglar rules");Hit(k.oKey);Fk.Sheet.page.turn(2);Takes_("Colonise "+b.world.name);Must(Dp.Mine(H.system,b.world)!=null&&b.world.Flag(3)=="Reach · colony, no governor yet",b.world.Flag(3));
 Fk.Sheet.page.turn(3);Takes_("Orion");Takes_("The Catharsis");Must(pt.Mate("orion")==null,"he is gone at once");Secs(2);Takes_("Orion");Must(pt.Mate("orion")!=null,"and stands there again");Hit(k.oKey);Secs(3);
 var opt=new System.Text.Json.JsonSerializerOptions{IncludeFields=true};var json=System.Text.Json.JsonSerializer.Serialize(s.space.state,opt);s.space.state=System.Text.Json.JsonSerializer.Deserialize<Statecraft>(json,opt);Must(json.Contains("Aunt Vera"),$"in the save: {json.Length/1024} kB");Begin(s);Secs(1);Must(Dp.Realm=="Reach"&&Dp.State.worlds.Count==125,"and still there afterwards");}
static void Fleets_(){SpaceView.Loud=false;FrontierView.Loud=false;Fair=true;var s=Envoys_();s.space.system="steca";s.space.docked=false;Begin(s);Secs(1);
 var chompy=Fc("chompy");Dp.Lend("orion",chompy);Dp.Declare(chompy,WarAim.Vassalisation);Set("raidIn",45f);Set("whole",1e6f);int downs=0;bool colours=true,friend=false;float t0=Time.time;var there=H.stationAt+math.normalize(H.stationAt)*9000.0;Here=there;
 for(int go=0;go<4;go++){Secs(150,()=>{Here=there;Set("whole",1e6f);},()=>Get<IList>("foes").Count>0);var l=Get<IList>("foes").Cast<object>().ToList();if(l.Count==0){Must(false,"nobody comes");break;}
  foreach(var f in l){colours&=Of__<Faction>(f,"side")==chompy;if(Of__<string>(f,"pilot")=="orion")friend=true;typeof(SpaceDirector).GetMethod("Wound",B).Invoke(d,new object[]{f,9999f,Of__<double3>(f,"at"),Vector3.up});typeof(SpaceDirector).GetMethod("Wound",B).Invoke(d,new object[]{f,9999f,Of__<double3>(f,"at"),Vector3.up});downs++;}
  if(go==0){Must(Dp.Serving("orion")==null&&friend,"Orion flew one of them, and is back");}}
 Must(colours,"all of them fly for the Emperor");Must(Dp.War(chompy).score==6*downs,$"{downs} ships in {(Time.time-t0)/60:0.0} min, score {Dp.War(chompy).score}");
 // Behind the counter
 s.space.docked=true;s.space.port="";Begin(s);Secs(3);typeof(SpaceDirector).GetMethod("Desk",B).Invoke(d,new object[]{1});Must(!Ui.SheetOpen,"their market is closed: "+Fk.gains.LastOrDefault());Dp.Peace(chompy);typeof(SpaceDirector).GetMethod("Desk",B).Invoke(d,new object[]{1});Must(Ui.SheetOpen,"and open in peace");
 // Elsewhere nobody hunts them
 s.space.docked=false;s.space.system="sgra";Begin(s);Dp.Declare(chompy,WarAim.Vassalisation);Must(Dp.Hunting(H.system).Count==0,"no Chompy ships among the Grek");}
static void Grounds_(){SpaceView.Loud=false;FrontierView.Loud=false;Fair=true;Dolls.Seen=false;
 foreach(var (sys,id,mine) in new[]{("g471","g471-2",false),("sol","venus",true)}){var s=Envoys_();s.growth.level_(12);s.space.system=sys;s.station.imperarch=mine;if(mine)s.station.khazglar=true;s.space.ground=new Grounded();s.space.docked=false;Begin(s);Secs(1);if(mine){Secs(16);Must(Dp.State.declared&&Dp.War(Fc("imperia"))?.theirs==true&&Ui.noticed.Any(n=>n.Contains("WAR OF VASSALISATION")),"Hawthorne declares his war");}else Dp.Declare(Fc("timpur"),WarAim.Tribute);
  var b=W(id);if(!Land(sys,b,5)){Must(false,"landing on "+b.world.name);continue;}Set("metAt",-99f);var bt=Get<Bout>("bout");Secs(40,null,()=>bt.On);Must(bt.On&&Get<Ambush>("ambush").Holds!=null,$"the garrison comes on {b.world.name}: {string.Join(" / ",Ui.noticed.TakeLast(2))}; {Fk.notes.LastOrDefault()}");
  var pack=Get<Ambush>("ambush").pack.Around.Select(a=>$"{a.who.look.callsign} ({a.who.look.species})");Secs(8);Console.WriteLine("      "+string.Join(", ",pack));
  int many=bt.Many;Secs(200,()=>{foreach(var r in (IEnumerable)typeof(Bout).GetField("rivals",B).GetValue(bt))new Health_(r).Set(.5f);var me=typeof(Bout).GetField("me",B).GetValue(bt);me.GetType().GetField("health").SetValue(me,9999f);BotBout();},()=>!bt.On);Free();Secs(3);
  Must(Dp.Enemy(H.system,b.world)==null&&Dp.War(Fc(mine?"imperia":"timpur")).score==15,$"{many} beaten, and {b.world.name} is taken: {b.world.Flag(3)}, score {Dp.War(Fc(mine?"imperia":"timpur")).score}");Must((Dp.Mine(H.system,b.world)!=null)==mine,mine?"it is a colony":"until there is peace");
  Secs(100);Must(!bt.On||Get<Ambush>("ambush").Holds==null,"nobody comes for it again");}}
class Health_{readonly object of;public Health_(object o)=>of=o;public void Set(float h){var f=of.GetType().GetField("health");f.SetValue(of,Mathf.Min((float)f.GetValue(of),h));}}
static void level_(this Growth g,int l){g.experience=0;while(g.Level<l)g.experience+=50;}
static void BotBout(){var k=Keyboard.current;var m=Mouse.current;var bt=Get<Bout>("bout");var to=bt.Target-Ft;to.y=0;Set("orbit",Ang(to));k.wKey.isPressed=to.magnitude>1.6f;if(to.magnitude<2.4f&&fr%20==0)m.leftButton.wasPressedThisFrame=true;}
static void Diplo_(string[] a){string w=a.Length>1?a[1]:"";if(w is ""or"rules")Rules_();if(w is ""or"sheet")Sheets_();if(w is ""or"space")Fleets_();if(w is ""or"ground")Grounds_();}
}}
// sim3.dll capitals: who rules from where, and what the map says, from Chapter III to the real Darius Ancin's return
namespace Nostravector{
public static partial class Run3{
 static void Capitals_(){Resources.loader=Load;
  ExpeditionSave S(int ch,Action<StationProgress> f){var s=new ExpeditionSave();s.chapter=ch;s.space??=new SpaceSave();s.space.system="sol";s.station=new StationProgress();f(s.station);return s;}
  void Say(string when,ExpeditionSave s,params (string id,string seat,bool there)[] want){var d=new Diplomacy(s);Console.WriteLine("-- "+when);foreach(var (id,seat,there) in want){var f=Faction.Get(id);bool lives=d.Realms.Contains(f);Must(lives==there&&(!there||d.Seat(f).Contains(seat)),$"{f.name}: {(lives?d.Seat(f):"not there")}, {d.Head(f)}, {d.Holds(f).Count} worlds");}}
  string Red(){var g=Galaxy.Systems.Where(y=>y.Flag(Galaxy.Now).StartsWith("The Catharsis")).ToList();return $"{g.Count} systems, colour {Galaxy.Banner(g[0].Flag(Galaxy.Now))}, Grek {Galaxy.Systems.Count(y=>y.Flag(Galaxy.Now).StartsWith("The Grek"))}";}
  string W_(string w)=>Galaxy.Sol.worlds.First(x=>x.id==w).Flag(Galaxy.Now);
  Say("Chapter III",S(3,t=>{}),("sol","Earth",true),("grek","Carax",true),("order","Archiostal",true),("catharsis","Ulmira I",true),("timpur","Timpur Prime",true),("erisian","Eris",true),("imperia","Mercury",true),("nox","",false),("chompy","Aridaxx",true));Console.WriteLine(Red());
  Say("the Earth has fallen",S(3,t=>t.imperarch=true),("sol","Mars",true),("imperia","Mercury",true));Must(W_("earth").StartsWith("Terra Imperia")&&W_("mars").Contains("exile"),W_("earth")+" / "+W_("mars"));
  Say("the War of Restoration",S(3,t=>t.imperarch=t.warCalled=t.erisFallen=t.noxImperia=true),("sol","landless",true),("erisian","for Terra Imperia",true),("nox","Venus",true));Must(Galaxy.Sol.Flag(3).StartsWith("Terra Imperia"),Galaxy.Sol.Flag(3));
  Say("Hawthorne is dead",S(3,t=>t.imperarch=t.warCalled=t.erisFallen=t.erisFree=t.noxImperia=t.hawthorneBeaten=t.solFree=true),("sol","Earth",true),("erisian","Eris",true),("nox","Mercury",true),("imperia","",false));Must(W_("mercury").StartsWith("Nox")&&W_("earth").StartsWith("Human"),W_("mercury")+" / "+W_("earth"));
  Say("Orion reigns",S(3,t=>{t.imperarch=t.warCalled=t.hawthorneBeaten=t.solFree=t.orionGone=true;t.chosenBadly.Add(Fate.Croxian);}),("imperia","Orion Mascar",true));
  Say("Chapter IV, before the two years",S(4,t=>t.hawthorneBeaten=t.noxImperia=true),("grek","Carax",true),("order","Archiostal",true));Console.WriteLine(Red());
  Say("Chapter IV",S(4,t=>t.hawthorneBeaten=t.noxImperia=t.timeSkip=true),("grek","Archiostal",true),("order","",false),("catharsis","Ulmira I",true),("sol","Earth",true),("nox","Mercury",true));Must(Red().StartsWith("48 systems")&&Galaxy.Get("sgra").Flag(Galaxy.Now).StartsWith("The Catharsis"),Red());Must(W_("earth").Contains("puppet of the Catharsis"),W_("earth"));
  Say("Ulmira I has fallen",S(4,t=>t.hawthorneBeaten=t.noxImperia=t.timeSkip=t.hakWar=t.ulmiraFallen=true),("catharsis","Carax",true),("grek","Archiostal",true));Must(Galaxy.Get("sgra").worlds[0].Flag(Galaxy.Now).Contains("their capital")&&Galaxy.Get("sgra").About(Galaxy.Now).Contains("rule from here")&&Red().StartsWith("48 systems"),Galaxy.Get("sgra").About(Galaxy.Now));
  var last=S(4,t=>t.hawthorneBeaten=t.noxImperia=t.timeSkip=t.ancinFreed=true);var e=new Diplomacy(last);e.Pledge();Must(W_("earth").Contains("puppet of "+e.Realm)&&W_("mercury").Contains("puppet of "+e.Realm),W_("earth")+" / "+W_("mercury"));}
}}
