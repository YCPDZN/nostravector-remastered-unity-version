using System;using System.Linq;using System.Collections;using System.Collections.Generic;using UnityEngine;using UnityEngine.InputSystem;using Unity.Mathematics;
// sim3.dll storms [dig]: every kind of storm, what it does to the suit, where one is safe from it, and Carax.
namespace Nostravector{
public static partial class Run3{
static Storm St=>Get<Storm>("storm");
static void Out_(float far){var o=Ft;for(int i=0;i<8;i++){float a=i*.785f;var p=(Vector3)(ShipSpot()+new Vector3(MathF.Cos(a)*far,0,MathF.Sin(a)*far));var q=((Vector3 at,Vector3 way,float high))Call("Onto",p);Set("feet",q.at);Secs(.4f);if(!Get<bool>("swims")&&!Get<bool>("safe"))return;}}
static Vector3 ShipSpot()=>Get<ShipModel>("ship").transform.position;
static void Blow(float left=60){var s=St;s.phase=Storm.Phase.Warns;s.left=.01f;Secs(.1f);s.left=left;}
/// Companions in a storm on Carax: they dig, and do nothing else on their own
static void StormDig_(){SpaceView.Loud=FrontierView.Loud=Environment.GetEnvironmentVariable("LOUD")!=null;
 var s=Rich();s.belongings=new Belongings();s.station.joined=true;s.station.company.Add("nico");s.space.system="sgra";s.space.ground=new Grounded();Begin(s);Must(Land("sgra",W("carax"),5),"on Carax with companions");Calm_();Out_(40);var two=Pt.Imported.ToList();
 Pt.Give(two[0],Order.Mine);Pt.Give(two[1],Order.Explore);Secs(2);Blow(200);Secs(8,()=>s.belongings.heat=100);Must(Pt.Storm,"it blows");Must(two[0].Now==Order.Mine,two[0].file.name+" goes on digging");Must(two[1].Now==Order.Follow,two[1].file.name+", who explored, comes back");
 Pt.Give(two[1],Order.Explore);Must(two[1].Now==Order.Follow,"nobody explores: "+Fk.gains.Last());Pt.Give(null,Order.Mine);Must(two.All(c=>c.Now==Order.Mine),"everybody can be sent to dig");int had=s.belongings.bag.Sum(x=>x.count),from=Fk.gains.Count;
 Secs(75,()=>{s.belongings.heat=100;St.left=60;});int got=s.belongings.bag.Sum(x=>x.count)-had;Must(got>0&&Pt.Storm&&two.All(c=>c.Now==Order.Mine),$"and brings {got} things in 75 s of it: "+string.Join(" / ",Fk.gains.Skip(from).Distinct().Take(5)));Must(two.All(c=>(c.who.at-Ft).magnitude<80&&c.Shown),"both are still there");
 string no=Pt.Texted(two[0],Order.Wander),yes=Pt.Texted(two[0],Order.Mine);Must(no.StartsWith("Not in this storm")&&two[0].Now==Order.Mine,$"by text: {no} / {yes}");}
static void Storms_(){SpaceView.Loud=FrontierView.Loud=Environment.GetEnvironmentVariable("LOUD")!=null;var k=Keyboard.current;
 var kinds=new Dictionary<string,int>();int unknown=0;foreach(var y in Galaxy.Systems)foreach(var w in y.worlds){if(string.IsNullOrEmpty(w.storm))continue;if(Storm.Of(w)==null)unknown++;kinds[w.storm]=kinds.GetValueOrDefault(w.storm)+1;}
 Must(unknown==0&&kinds.Count==9,$"{kinds.Values.Sum()} worlds have storms: "+string.Join(", ",kinds.OrderByDescending(p=>p.Value).Select(p=>p.Key+" "+p.Value)));
 Must(Galaxy.Systems.SelectMany(y=>y.worlds).All(w=>!w.paradise||w.faux||Storm.Of(w)==null),"none on a true paradise");
 // By the clock alone
 {var w=Galaxy.Systems.SelectMany(y=>y.worlds).First(q=>q.id=="carax");for(int n=0;n<40;n++){var s=Storm.Of(w);float t=0,warned=-1,blew=-1;while(blew<0){s.Tick(.1f);t+=.1f;if(warned<0&&s.phase==Storm.Phase.Warns)warned=t;if(s.phase==Storm.Phase.Blows)blew=t;}if(blew<269||blew>421||Math.Abs(blew-warned-18)>.3){Must(false,$"Carax: warned {warned:0}, blew {blew:0}");break;}float len=0;while(s.phase==Storm.Phase.Blows){s.Tick(.1f);len+=.1f;}if(len<69||len>101){Must(false,$"blew {len:0} s");break;}float rest=0;while(s.phase!=Storm.Phase.Blows){s.Tick(.1f);rest+=.1f;}if(rest<479||rest>781){Must(false,$"calm for {rest:0} s");break;}if(n==39)Must(true,"on Carax it comes 4.5 to 7 minutes after landing, warns 18 s before, blows 70 to 100 s and stays away for 8 to 13 minutes");}}
 var sv=Rich();sv.station.joined=true;
 foreach(var (sys,id) in new[]{("sol","mars"),("sol","venus"),("sol","titan"),("sol","io")}){sv.space.system=sys;sv.space.docked=false;sv.space.ground=new Grounded();sv.belongings.heat=100;Begin(sv);var b=W(id);if(!Land(sys,b,6)){Must(false,"no landing on "+id);continue;}Calm_();Must(St!=null&&St.phase==Storm.Phase.Calm,$"{b.world.name}: {St?.kind.name}, power {St?.power}");
  Blow();Calm_();Secs(9,()=>{Calm_();});string warm=Fk.where;sv.belongings.heat=80;Call("Shelters",9f);bool hull=Get<bool>("safe");Secs(1);Must(hull&&sv.belongings.heat>80,$"  under the ship the suit recovers: {sv.belongings.heat:0}");
  Out_(45);Calm_();sv.belongings.heat=80;float h=sv.belongings.heat;Secs(3,Calm_);Must(sv.belongings.heat<h||Get<bool>("swims"),$"  in the open it loses {(h-sv.belongings.heat)/3:0.00} a second, air {Fk.where}, {Fk.suitSays}, {Fk.suitSays}");
  if(id=="mars"){sv.belongings.heat=.2f;SpaceView.Loud=true;Secs(3,Calm_);Secs(20,null,()=>Doing=="Ashore"&&Get<float>("black")<.1f);SpaceView.Loud=false;Must(Doing=="Ashore"&&sv.belongings.heat>=55&&(Ft-ShipSpot()).magnitude<14,$"  with nothing left it brings them back to the ship: {sv.belongings.heat:0}, {(Ft-ShipSpot()).magnitude:0} m from it");}
  St.phase=Storm.Phase.Blows;St.left=.01f;Secs(14,Calm_);Must(St.Strength==0&&St.phase==Storm.Phase.Calm,"  and it passes");}
 // Carax
 {sv.space.system="sgra";sv.space.ground=new Grounded();sv.belongings.heat=100;Begin(sv);var b=W("carax");Must(Land("sgra",b,5),"on Carax");Calm_();string cool=Fk.where;Blow(90);Secs(9,Calm_);Out_(40);Calm_();int most=0,flew=0;float low=999,start=sv.belongings.heat;bool was=false;var rocks=typeof(SpaceDirector).GetField("falling",B);Vector3 a=Ft;
  Secs(22,()=>{Calm_();sv.belongings.heat=Math.Max(sv.belongings.heat,12);low=Math.Min(low,sv.belongings.heat);most=Math.Max(most,((ICollection)rocks.GetValue(d)).Count);bool now=Get<bool>("airborne");if(now&&!was)flew++;was=now;});
  Must(most>0&&flew>0&&low<start,$"rocks fall ({most} at once), they are thrown {flew} times, the suit falls to {low:0}; {cool} becomes {Fk.where}");
  float un=0;for(int i=0;i<3;i++){Set("feet",(((Vector3 at,Vector3 way,float high))Call("Onto",ShipSpot()+new Vector3(4,0,2))).at);Call("Lands");Secs(2,Calm_);un=Math.Max(un,Get<bool>("airborne")?1:0);}Must(un==0&&Get<bool>("underHull"),"under the ship nothing reaches them");
  sv.belongings.heat=0;Out_(40);sv.belongings.heat=0;Set("burnt",.98f);SpaceView.Loud=true;for(int i=0;i<600&&Doing=="Ashore";i++){sv.belongings.heat=0;Calm_();Frame();}Secs(20,null,()=>Doing=="Ashore"&&Get<float>("black")<.1f);SpaceView.Loud=false;Must(Doing=="Ashore"&&(Ft-ShipSpot()).magnitude<14&&St!=null&&St.phase==Storm.Phase.Blows,"burnt through, they come to by the ship, and it still blows");
  // Building a roof over one's head
  }
 // A conversation, the bag and the pause hold it
 {sv.space.system="sol";sv.space.ground=new Grounded();Begin(sv);Land("sol",W("mars"),6);Calm_();St.left=30;Hit(k.cKey);float l=St.left;Secs(2);Must(Math.Abs(St.left-l)<.05f,"it waits while the bag is open");Hit(k.cKey);Secs(1,Calm_);Must(St.left<l-.5f,"and goes on");}
 {sv.space.ground=new Grounded();Begin(sv);Must(Land("sol",W("mercury"),6)&&St==null&&!(Fk.suitSays??"").Contains("incoming"),"no weather without air on Mercury");}
}
}}
