// MC Irie's call, his table in The Salt Lantern and Daniel Brown's farmhouse: the real scenes (Ferry/Affairs.cs) in the real rooms, with stand-ins for the rest of Escape
using System;using System.Collections;using System.Collections.Generic;using System.IO;using System.Linq;using Unity.Mathematics;using UnityEngine;using UnityEngine.InputSystem;
namespace Nostravector{
// The door of Parliament, as World/Cities.cs has it
public static class Cities{public static readonly Vector2 Parliament=new Vector2(-70.75f,-47.8f);public const float ParliamentFaces=4f;}
public partial class Escape{
 const string Mascar="ORION MASCAR",Mother="NICO",Daniel="DANIEL BROWN",Irie="MC IRIE";const float There=130;
 public class Town_{public List<(Solids s,Vector3 at)> all=new();public Vector3 Clear(Vector3 from,Vector3 to){foreach(var (s,at) in all){var clear=from;bool no=false;for(int i=1;i<=18&&!no;i++){var p=Vector3.Lerp(from,to,i/18f);if(s.Holds(p-at,.14f))no=true;else clear=p;}to=clear;}return to;}}
 public Town_ town=new();SightView farm,harbour;public Action<float> Face;AudioClip bell,thud;public List<string> told=new();public float black;Coroutine gathering;bool gathered;public bool lamps;
 void sound(AudioClip c,float f){}
 class Regular{public string name;public Vector2 at;public int armour,trim,skin;public bool she;}
 static readonly Regular[] Regulars=Enumerable.Range(0,8).Select(i=>new Regular{name=i==0?Irie:"REGULAR "+i,at=new Vector2(-89+i,9+i),armour=0x8F3A2A,trim=0xD9C4A0}).ToArray();
 WandererLook Regular_(int i)=>new WandererLook{species=Species.Human};WandererLook Farmer()=>new WandererLook{species=Species.Human,skin=4};void Lamps()=>lamps=true;
 PrologueActor EnterKnown(string who,string person)=>null;PrologueActor Enter(string who,WandererLook look,Color? a=null,Color? t=null,bool cape=false){if(Extra(who) is PrologueActor k&&k!=null)return k;var b=PrologueActor.Cast(who,look,catalog,transform);b.pace=0;b.gameObject.SetActive(false);return cast[who]=b;}
 void Company(bool on,float dt,float noise){foreach(var r in Regulars){if(r.name==Irie)continue;if(Extra(r.name) is PrologueActor w){w.gameObject.SetActive(on);w.ground=Town(r.at.x,r.at.y);w.Pose(dt);}}}
 void Scatter(){gathered=false;gathering=null;lamps=false;foreach(var k in cast.Keys.ToList())Leaves(k);}
 Vector3 Farm(float x,float y,float z)=>farm.Scene(new Vector3(x,y,z));Vector3 Town(float x,float z,float y=AdNostra.RoomFloor)=>AdNostra.Scene(harbour,x,y,z);
 static void Nod(PrologueActor who,bool talks){float t=Time.time;who.headPitch=talks?Mathf.Sin(t*6.2f)*2.6f+1:1.5f;who.headYaw=Mathf.Sin(t*.6f)*(talks?3:5);who.hunch=1.5f+Mathf.Sin(t*.8f);}
 void Close(PrologueActor who,float away,float side,float up=.02f,float angle=30f){var head=who.Head.position+new Vector3(0,.05f,0);var ahead=Quaternion.Euler(0,who.yaw,0)*new Vector3(side,up,1).normalized;Shot=(head+ahead*away,head-new Vector3(0,.04f,0),angle);}
 IEnumerator Darken(float to,float s){while(!Mathf.Approximately(black,to)){black=Mathf.MoveTowards(black,to,Time.deltaTime/Mathf.Max(s,.01f));yield return null;}}void Dark(float n)=>black=n;IEnumerator For(float s,Action<float> each=null){for(float t=0;t<s&&!skipped;t+=Time.deltaTime){each?.Invoke(t);yield return null;}}
 void Release(){Mine=false;}
 // New London, as far as the door of Parliament
 public SightView london;public bool real=true;Vector3 Westminster(float x,float z,float y=.1f)=>london.Scene(new Vector3(x,y,z));float Outwards=>london.turn+Cities.ParliamentFaces;static float Part(float t,float from,float to)=>Mathf.Clamp01((t-from)/(to-from));
 Vector3 Steps(float side,float out_,float up=.1f){float a=Cities.ParliamentFaces*Mathf.Deg2Rad;Vector2 p=Cities.Parliament+new Vector2(MathF.Cos(a),-MathF.Sin(a))*side+new Vector2(MathF.Sin(a),MathF.Cos(a))*out_;return Westminster(p.x,p.y,up);}
 public Vector3 Door_(float side,float out_)=>Steps(side,out_);
 public Mason inn,house;
 /// <summary>Two sites on a plain, half a kilometre apart, with their real walls.</summary>
 public void Sites(){Farmhouse.Mended=true;inn=Mason.For(Sights.Get(AdNostra.Id),false,new float[Mason.Side*Mason.Side]);house=Mason.For(Sights.Get("farm"),false,new float[Mason.Side*Mason.Side]);
  harbour=new SightView{sight=Sights.Get(AdNostra.Id),root=transform,at=Vector3.zero};farm=new SightView{sight=Sights.Get("farm"),root=transform,at=new Vector3(520,0,0)};town.all.Add((inn.solids,harbour.at));town.all.Add((house.solids,farm.at));Tell=(a,b)=>told.Add(a+" / "+b);off=90000;
  floor=p=>{var q=p-farm.at;return q.x>Farmhouse.West&&q.x<Farmhouse.East&&Mathf.Abs(q.z)<Farmhouse.Side?Farmhouse.Floor:q.x>-.0f+Farmhouse.West-1.45f&&q.x<=Farmhouse.West&&Mathf.Abs(q.z)<2.8f?.07f:0;};
  player.Put(Town(-60,0,0),0);}
 public string goal2=>AffairGoal;public string offer2=>AffairOffer;public (Vector3 at,string name)? mark2=>AffairMark;public void Use2(){if(AffairOffer!=null)AffairUse();}public bool AtDoor=>AtHouse;
 public void At(string where){player.Put(where=="door"?Town(-92,9.6f):where=="table"?Town(TheirChair.x+.9f,TheirChair.y-1.2f):where=="yard"?Farm(-24,0,0):where=="porch"?Farm(.4f,0,.2f):where=="in"?Farm(3.4f,Farmhouse.Floor,.4f):On(Farm(-60,0,0)),90);}
 public IEnumerable<string> people=>cast.Where(c=>c.Value!=null&&c.Value.gameObject.activeSelf).Select(c=>c.Key).OrderBy(x=>x);public PrologueActor Of(string w)=>Extra(w);
}
public static partial class Run3{
 static Escape Plot__(bool spared,Action<StationProgress> more=null){var e=Grave__();var s=e.save.station;s.jewelGiven=s.josiahMet=s.josiahLight=s.joined=s.fled=s.summoned=s.landed=true;s.company.AddRange(new[]{"nico","malia"});if(spared)s.company.Add("croxian");else{s.chosenBadly.Add(Fate.Croxian);s.orionGone=true;}more?.Invoke(s);
  foreach(var c in s.company)if(!s.Ahead(c))e.party.with.Add(c);if(!s.orionGone&&!s.Ahead("orion"))e.party.with.Add("orion");e.party.with.Add("josiah2");e.Sites();return e;}
 /// <summary>plan-room, plan-0.. for his table, house-room, house-boy, house-out and house-0.. for the farmhouse, ring-0.. for the call.</summary>
 static void Pictures_(string what,string which){Dolls.Seen=true;FrontierView.Loud=false;var e=Plot__(true,s=>{if(what!="ring")s.irieCalled=true;if(what=="house")s.irieMet=true;});Shown.Under(new GameObject("Inn").transform,e.inn.pen,"Inn",false);var h=new GameObject("House").transform;h.position=new Vector3(520,0,0);Shown.Under(h,e.house.pen,"House",false);
  void See(Vector3 a,Vector3 b,float f){cam.transform.SetPositionAndRotation(a,Quaternion.LookRotation(b-a));cam.fieldOfView=f;}
  var g=new Pen();g.Paint(new Color(.55f,.44f,.27f)).Box(0,-.05f,0,420,.1f,420);{var o=new GameObject("Plain").transform;o.position=new Vector3(what=="house"?520:30,0,0);Shown.Under(o,g,"Plain",false);var dome=new Pen();dome.Shine(new Color(.50f,.60f,.72f));for(int i=0;i<24;i++){float a=i*Mathf.PI/12,b=(i+1)*Mathf.PI/12;Vector3 P(float w,float y)=>new Vector3(Mathf.Cos(w)*190,y,Mathf.Sin(w)*190);dome.Quad(P(a,-2),P(b,-2),P(b,160),P(a,160));dome.Quad(P(a,160),P(b,160),P(b,-2),P(a,-2));}Shown.Under(o,dome,"Air",false);cam.nearClipPlane=.05f;cam.farClipPlane=900;}
  void Lamp(Vector3 at,float far,float strong){var l=new GameObject("Lamp").AddComponent<Light>();l.type=LightType.Point;l.transform.position=at;l.range=far;l.intensity=strong;l.color=new Color(1,.76f,.48f);}
  if(what=="plan")foreach(var a in AdNostra.Hung)Lamp(AdNostra.Spot(a.x,a.y-.25f,a.z),9,2.6f);else{Lamp(new Vector3(520,0,0)+Farmhouse.Hung-new Vector3(0,.25f,0),8,3.2f);Lamp(new Vector3(523.9f,2.3f,-2.4f),5,1.5f);Lamp(new Vector3(533.2f,1.17f,-1.25f),8,3.4f);
   void Put(Action<Pen> draw,Vector3 at,Vector3 size){var o=new GameObject("Thing").transform;o.position=new Vector3(520,0,0)+at;o.localScale=size;var p=new Pen();draw(p);Shown.Under(o,p,"Thing",false);}
   float m=Farmhouse.Floor+.47f;Put(Nursery.Door,new Vector3(Farmhouse.Between,Farmhouse.Floor,Farmhouse.DoorTo-.03f),Vector3.one);Put(Nursery.Child,new Vector3(12.98f,m+.11f,-2.75f),Vector3.one*1.9f);Put(Nursery.Blanket,new Vector3(12.05f,m,-2.75f),new Vector3(.96f,.72f,.95f));}
  if(what=="plan"){e.At("door");Runs(1);if(which=="room"){Runs(1);See(AdNostra.Spot(-92,1.7f,9),AdNostra.Spot(-95.2f,1,13.9f),56);return;}e.At("table");Runs(.6f);}
  else if(what=="house"){e.At("yard");Runs(1);if(which=="out"){See(new Vector3(506,2.2f,-5),new Vector3(521,1.2f,.5f),50);return;}if(which=="room"){e.At("porch");Runs(.5f);See(new Vector3(522.45f,2.15f,-3.2f),new Vector3(524.7f,1.2f,.9f),58);return;}if(which=="boy"){See(new Vector3(531.95f,1.62f,-1.75f),new Vector3(533.25f,.68f,-2.75f),34);return;}e.At("porch");Runs(.6f);}
  int n=int.Parse(which);if(what!="ring")e.Use2();for(int i=0;i<900&&e.shots.Count<=n;i++)Runs(.5f,()=>e.shots.Count>n);var s=e.shots[n];See(s.eye,s.focus,s.angle);Console.WriteLine(s.text);}
 static void Affairs_(){FrontierView.Loud=false;
  foreach(bool spared in new[]{true,false}){Console.WriteLine(spared?" Croxian was spared":" Croxian is dead");var e=Plot__(spared);var s=e.save.station;Must(e.goal2==null&&e.offer2==null&&e.mark2==null,"nothing yet");
   Runs(12);Must(e.playing==null&&!s.irieCalled,"not at once");Runs(6,()=>e.lines.Count>0);Must(e.lines.Count==1&&e.player.actor.onCall,"the phone: "+e.lines.LastOrDefault());Runs(90,()=>e.playing==null);
   Must(s.irieCalled&&e.lines.Count==5&&e.lines[4].Contains("Mascar")==spared,"five lines: "+e.lines[4]);Must(!e.player.actor.onCall&&!e.Mine&&!e.party.Absent&&!e.Quiet,"and they can go on");
   Must(e.party.stepped.OrderBy(x=>x).SequenceEqual(spared?new[]{"croxian","nico","orion"}:new[]{"nico"})&&e.party.with.Contains("josiah2")&&e.party.with.Contains("malia"),"gone ahead: "+string.Join(",",e.party.stepped));
   Must(e.goal2.Contains("Meet MC Irie")&&e.mark2?.name=="MC IRIE",e.goal2);Runs(1.5f);Must(e.people.Contains("MC IRIE")&&e.IrieInside,"he is at his table");Must(e.offer2==null,"from the street");
   e.At("table");Runs(1.5f);Must(e.offer2=="Sit down with MC Irie",""+e.offer2);e.lines.Clear();e.Use2();Runs(200,()=>e.playing==null);Runs(1.5f);Must(e.lines.Count==8&&s.irieMet&&e.lines[6].Contains("Croxian")==spared,"eight lines: "+e.lines[6]);Must(e.player.actor.seated==0&&!e.Mine&&e.black<.01f&&!e.party.Absent,"up again");
   Must(!e.inn.solids.Holds(e.player.at-Vector3.zero+new Vector3(0,.7f,0),.3f),"not in the furniture");Must(e.goal2.Contains("Daniel Brown")&&e.mark2?.name=="DANIEL BROWN",e.goal2);
   Runs(1);e.At("table");Runs(.5f);Must(e.offer2=="Speak to MC Irie","too early: "+e.offer2);e.lines.Clear();e.Use2();Runs(60,()=>e.playing==null);Must(e.lines.Count==1&&e.lines[0].StartsWith("Tek care")&&!s.irieBack,"he says it once more");
   e.At("far");Runs(1.5f);Must(!e.people.Contains("MC IRIE")&&!e.lamps,"nobody in an empty cantina");Must(e.people.SequenceEqual(spared?new[]{"CROXIAN MASCAR","DANIEL BROWN","NICO","ORION MASCAR"}:new[]{"DANIEL BROWN","NICO"}),"at the farmhouse: "+string.Join(", ",e.people));
   Must(e.offer2==null,"not from the road");e.At("porch");Runs(1.5f);Must(e.offer2=="Go in to Daniel Brown",""+e.offer2);e.lines.Clear();e.shots.Clear();e.Use2();Runs(900,()=>e.playing==null);Runs(2);
   Must(e.lines.Count==(spared?48:8)&&s.danielDone,$"{e.lines.Count} lines, {e.shots.Count} pictures");Must(e.party.with.Contains("nico")&&e.party.with.Contains("croxian")==spared&&e.party.with.Contains("orion")==spared&&!s.Ahead("nico"),"they are back: "+string.Join(",",e.party.with));Must(!e.Mine&&!e.party.Absent&&e.black<.01f,$"out on the porch {e.Mine} {e.party.Absent} {e.black}");
   Must(!e.house.solids.Holds(e.player.at-new Vector3(520,-.7f,0),.3f),"with room to stand");Must(e.goal2.StartsWith("Go back to MC Irie"),e.goal2);Runs(1.5f);Must(e.people.SequenceEqual(new[]{"DANIEL BROWN"}),"Daniel stays: "+string.Join(", ",e.people));
   e.At("in");Runs(.5f);Must(e.offer2=="Speak to Daniel Brown","a visit: "+e.offer2);e.lines.Clear();e.Use2();Runs(120,()=>e.playing==null);Must(e.lines.Count==(spared?6:3),$"{e.lines.Count} lines: {e.lines[0]}");
   e.At("table");Runs(2);Must(e.offer2=="Sit down with MC Irie","back: "+e.offer2);e.lines.Clear();e.Use2();Runs(60,()=>e.playing==null);Must(e.lines.Count==8&&s.irieBack&&e.goal2.Contains("in any order")&&e.goal2.Contains("0 of 5")&&e.mark2==null&&!e.IrieInside,"eight lines, and his plan: "+e.goal2.Replace("\n"," | "));Must(e.lines[4].StartsWith("One. Tigris. She"),e.lines[4]);Runs(1.5f);Must(!e.people.Contains("MC IRIE"),"he is outside again");
   Must(e.told.Count==4,string.Join(" | ",e.told));}
  // how a line that needs somebody goes on without them
  foreach(var kind in new[]{"reveal","stays","after","nico","alone"})foreach(bool late in new[]{false,true})foreach(bool dad in new[]{false,true})foreach(bool son in new[]{false,true})foreach(var w in Escape.AtDaniels(kind,late,dad,son)){if(!File.Exists($"../../Assets/Nostravector/Resources/Daniel/House_{w.file}.mp3"))Must(false,"no recording "+w.file);if(w.who=="ORION MASCAR"&&!dad||w.to=="ORION MASCAR"&&!dad)Must(false,$"{kind}: Orion is not there: {w.text}");}
  Must(true,"every line has its recording, and nobody speaks to somebody who is not there");
  // skipped
  {var e=Plot__(true,s=>s.irieCalled=true);e.At("table");Runs(1);e.Use2();Runs(1);e.skipped=true;Runs(5,()=>e.playing==null);Runs(1.5f);Must(e.save.station.irieMet&&e.black<.01f,$"his table, skipped {e.save.station.irieMet} {e.black} {e.playing==null}");e.At("porch");Runs(1);e.Use2();Runs(3);e.skipped=true;Runs(9,()=>e.playing==null);Runs(1.5f);Must(e.save.station.danielDone&&e.black<.01f&&e.party.with.Contains("croxian"),"the farmhouse, skipped");}
  // MC Irie beside them cannot ring them
  {var e=Plot__(true);e.party.with.Add("irie");Runs(20);Must(!e.party.with.Contains("irie"),"he goes back first");Runs(20,()=>e.lines.Count>0);Must(e.lines.Count==1,"and then he rings");}
  // Chapter III, and nothing of this has happened
  {var e=Plot__(true,s=>{s.timeSkip=s.josiahLight=s.jewelGiven=false;});e.save.chapter=3;e.At("in");Runs(1.5f);Must(e.offer2=="Speak to Daniel Brown"&&e.people.SequenceEqual(new[]{"DANIEL BROWN"}),"Chapter III: "+string.Join(", ",e.people));e.Use2();Runs(200,()=>e.playing==null);Must(e.lines.Count==7&&!e.save.station.danielDone,$"{e.lines.Count} lines, and she keeps it to herself: {e.lines[0]}");}
  // somebody who only looks at the fight with Orion Mascar goes on with it in space, and not with the game that is saved
  {SpaceView.Loud=false;var own=Hunted_(1);own.chapter=3;own.station.timeSkip=own.station.nostraLost=own.station.orionGone=false;own.station.siegeWon=true;own.station.warCalled=false;var seen=Hunted_(3);SpaceDirector.Visiting=seen;SpaceDirector.FromEarth=true;Begin(own);Secs(3);
   Must(save==own&&ReferenceEquals(typeof(SpaceDirector).GetField("save",B).GetValue(d),seen)&&!Get<bool>("real"),"a preview keeps its own story");Must(Goal_.Contains("Orion Mascar")&&!Goal_.Contains("Something is coming"),Goal_.Replace("\n"," | "));Must(SpaceDirector.Visiting==null,"and the next one is theirs again");}
  // from space
  SpaceView.Loud=false;foreach(bool spared in new[]{true,false}){var s=Hunted_(1);s.station.orionGone=!spared;s.station.josiahMet=s.station.josiahLight=s.station.joined=s.station.fled=true;s.station.company.Clear();s.station.company.AddRange(new[]{"nico","malia"});if(spared){s.station.chosenBadly.Clear();s.station.company.Add("croxian");}
   s.space.system="malana";Begin(s);Secs(2);Must(Goal_.StartsWith("Somebody"),"in space: "+Goal_);Secs(60,null,()=>s.station.irieCalled);Must(s.station.irieCalled&&s.station.Ahead("nico")&&s.station.Ahead("orion")==spared&&!s.station.Ahead("malia"),"he gets through");Must(Goal_.StartsWith("Jump to Sol: MC Irie"),Goal_);
   var mates=((IEnumerable<CompanionFile>)typeof(SpaceDirector).GetProperty("Mates",B).GetValue(d)).Select(f=>f.id).ToList();Must(!mates.Contains("nico")&&!mates.Contains("croxian")&&!mates.Contains("orion")&&mates.Contains("malia"),"aboard: "+string.Join(",",mates));
   foreach(bool daniel in new[]{false,true}){s.station.irieMet=daniel;s.space.system="sol";SpaceDirector.FromEarth=true;Begin(s);Secs(2);Must(Goal_.Contains(daniel?"by the farmhouse":"The Salt Lantern"),Goal_);var way=(Vector3)typeof(SpaceDirector).GetProperty("BeforeThem",B).GetValue(d);Over(W("earth"),way,300,Vector3.up);Secs(.5f);Must(Ui.prompt==(daniel?"Land by the farmhouse  ·  Daniel Brown":"Land by Ad-Nostra  ·  MC Irie"),Ui.prompt);}
   s.station.danielDone=true;SpaceDirector.FromEarth=true;Begin(s);Secs(2);Must(Goal_.StartsWith("Go back to MC Irie"),Goal_);s.station.irieBack=true;Secs(1);Must(Goal_.Contains("in any order")&&Goal_.Contains("0 of 5"),Goal_.Replace("\n"," | "));}
 }
}}
