using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEngine.InputSystem;using Unity.Mathematics;
// sim3.dll turnt [moves|who|party|ride|storm [carax]|poses <file>]: those who are turnt up (Characters/Dances.cs, Residents/Revels.cs): how they move. moves.py draws the poses.
namespace Nostravector{
public static partial class Run3{
 static void Turnt_(string[] a){string w=a.Length>1?a[1]:"";if(w=="poses"){TurntPoses_(a[2]);return;}SpaceView.Loud=FrontierView.Loud=Environment.GetEnvironmentVariable("LOUD")!=null;
  if(w is ""or"moves")TurntMoves_();if(w is ""or"who")TurntWho_();if(w is ""or"party")TurntParty_();if(w is ""or"ride")TurntRide_();if(w is ""or"storm"){if(a.Length<3)TurntStorm_("sol","venus");if(w==""||a.Length>2)TurntStorm_("sgra","carax");}}
 static Resident Ms_(string bio,string id,Gender g=Gender.Female,Species sp=Species.Human){var r=Soul(bio,sp,id:id);r.look.gender=g;r.look.callsign=id.ToUpperInvariant();return r;}
 static void TurntWho_(){Console.WriteLine("--- who is");
  foreach(var (bio,g,want) in new[]{("turnt up",Gender.Female,true),("Turnt.",Gender.Female,true),("turnt-up miner from Leeds",Gender.Female,true),("a party animal",Gender.Female,true),("loves partying",Gender.Female,true),("lives for the party",Gender.Female,true),("turnt up",Gender.Male,false),("party animal",Gender.Male,false),("turnt up",Gender.NonBinary,false),
    ("not turnt up",Gender.Female,false),("turned up late",Gender.Female,false),("hates partying",Gender.Female,false),("member of the party",Gender.Female,false),("turnt up teenager",Gender.Female,false),("turnt up, 16 years old",Gender.Female,false),("turnt up, 24 years old",Gender.Female,true)})
   {var r=Ms_(bio,"x",g);Must(new Personality(r).Is("turnt")==want&&Nature.Has(r,"turnt")==want,$"{g} '{bio}': {(want?"is":"is not")}");}
  Console.WriteLine("   "+new Personality(Ms_("turnt up","v")).Summary);
  var got=Alone_(150,Ms_("turnt up","vix"),Soul("police officer",Species.Grek));Must(got.scenes.Contains("party"),"wants everybody to dance: "+string.Join(" ",got.scenes.Distinct())+"; "+string.Join(" / ",got.said.Take(6)));}
 static readonly string[] Tricks_={"flip","handstand","spin"};static readonly float[] Long_={1.05f,3.4f,2.8f};
 static void TurntPoses_(string to){Begin(Rich());Secs(1);var a=Body3_();a.pace=0;a.ground=Vector3.zero;a.yaw=0;a.ownClock=0;Time.deltaTime=1/480f;var rows=new List<string>();
  void Row(string name,float[] at){var f=new List<string>();float t=0;foreach(float u in at){while(t<u-1e-4f){a.ownClock+=1/480f;a.Pose(1/480f);t+=1/480f;}f.Add($"{{\"u\":{u:0.00},\"b\":{Bones3_(a)}}}");}rows.Add($"{{\"m\":\"{name}\",\"f\":[{string.Join(",",f)}]}}");}
  a.twerk=1;Row("twerk",Enumerable.Range(0,10).Select(i=>.5f+i*.0605f*(i<6?1:12)).ToArray());a.twerk=0;
  for(int k=0;k<3;k++){for(int i=0;i<600;i++)a.Pose(1/480f);Must(a.Trick(k),Tricks_[k]);Row(Tricks_[k],Enumerable.Range(0,12).Select(i=>Long_[k]*(.04f+i*.083f)).ToArray());}
  File.WriteAllText(to,"["+string.Join(",\n",rows)+"]");}
 static void TurntMoves_(){Console.WriteLine("--- the moves");Begin(Rich());Secs(1);
  foreach(Species sp in Enum.GetValues(typeof(Species))){var a=PrologueActor.Cast("T"+sp,new WandererLook{species=sp},Get<SpeciesCatalog>("catalog"),null);a.Wield(null);a.pace=0;a.ground=Vector3.zero;a.yaw=0;a.ownClock=0;float dt=1/120f;Time.deltaTime=dt;void P(){a.ownClock+=dt;a.Pose(dt);}
   float Low()=>Bones_.Min(b=>a.Bone(b).position.y);for(int i=0;i<200;i++)P();string s="";bool ok=true;float stands=a.Bone("Hips").position.y;
   for(int k=0;k<3;k++){if(!a.Trick(k)){ok=false;s+=Tricks_[k]+" refused ";continue;}float low=9,high=0,far=0,t=0,jump=0;var was=a.Bone("Head").position;for(;t<6&&a.Tricks;t+=dt){P();low=Mathf.Min(low,Low());high=Mathf.Max(high,Bones_.Max(b=>a.Bone(b).position.y));var h=a.Bone("Hips").position;far=Mathf.Max(far,new Vector2(h.x,h.z).magnitude);var n=a.Bone("Head").position;jump=Mathf.Max(jump,(n-was).magnitude/dt);was=n;}
    ok&=low>-.04f&&high<2.95f&&far<.5f&&Mathf.Abs(t-Long_[k])<.05f&&jump<18;s+=$"{Tricks_[k]} {t:0.0} s, {low:0.00} to {high:0.0} m, {far:0.00} m off, {jump:0} m/s  ";for(int i=0;i<200;i++)P();ok&=Mathf.Abs(a.Bone("Hips").position.y-stands)<.06f;}
   Must(ok,$"{sp}: {s}");
   {float lo=9,hl=9,hh=0;a.twerk=1;for(int i=0;i<1200;i++){P();if(i<120)continue;lo=Mathf.Min(lo,Mathf.Min(a.Bone("Foot_L").position.y,a.Bone("Foot_R").position.y));float h=a.Bone("Hips").position.y;hl=Mathf.Min(hl,h);hh=Mathf.Max(hh,h);}a.twerk=0;Must(lo>0&&hh<stands-.05f&&hl>stands*.45f,$"   low in the knees: hips {hl:0.00} to {hh:0.00} of {stands:0.00} m, feet at {lo:0.00}");}
  }}

 /// A house on Mars with two rooms' worth of floor, a doorway, and a rover in front of it
 static (ExpeditionSave s,SiteView v,Rover r) Crib_(params Resident[] who)=>CribOn_("sol","mars",who);
 static (ExpeditionSave s,SiteView v,Rover r) CribOn_(string sys,string world,params Resident[] who){
  ExpeditionSave s=null;Heavens.Body b=null;SiteView v=null;
  for(int seed=40;seed<60&&v==null;seed++){s=Rich();s.residents=who.ToList();s.station.joined=true;s.space.system=sys;s.space.ground=new Grounded();Begin(s);b=W(world);if(!Land(sys,b,seed))continue;Calm_();Out_(45);
   var o=Ft;float High(float x,float z)=>Fw.Height(x,z);Vector3 c=o;float hi=-99;bool flat=false;
   for(int i=0;i<900&&!flat;i++){float w=i*2.4f,q=i*.09f;c=new Vector3(o.x+Mathf.Cos(w)*q,0,o.z+Mathf.Sin(w)*q);float lo=99;hi=-99;for(float x=-1.5f;x<=4.5f;x+=1)for(float z=-6;z<=4.5f;z+=1){float h=High(c.x+x,c.z+z);lo=Mathf.Min(lo,h);hi=Mathf.Max(hi,h);}flat=hi-lo<.45f&&(c-new Vector3(ShipSpot().x,0,ShipSpot().z)).magnitude>22;}
   if(!flat)continue;Set("feet",new Vector3(c.x,High(c.x,c.z-7),c.z-7));
   v=Tn.Found(c,hi,0f);
   void P(string k,float x,float y,float z,float t=0)=>v.site.pieces.Add(new Placed{kind=k,x=x,y=y,z=z,turn=t,matter="wood"});
   foreach(float x in new[]{0f,3f})foreach(float z in new[]{0f,3f}){P("floor",x,0,z);P("roof",x,3,z);}
   foreach(float q in new[]{0f,3f}){P("wall",q,0,4.5f);P("wall",-1.5f,0,q,90);P("wall",4.5f,0,q,90);}P("wall",3,0,-1.5f);P("doorway",0,0,-1.5f);
   Tn.Redraw(v);Secs(.6f);}
  Must(v?.AnyShelter()!=null,$"a house on {world}{(v==null?", nowhere":"")}");var f=v.Scene(new Vector3(0,0,-9));var r=Tn.Park(new Vector3(f.x,Fw.Height(f.x,f.z),f.z),90);Secs(.2f);return (s,v,r);}
 static Revels Rv=>Get<Revels>("revels");
 static void TurntParty_(){Console.WriteLine("--- the party");
  {var (s0,v0,_)=Crib_(Soul("miner",id:"m0"),Ms_("turnt up","tom",Gender.Male));Secs(20);Must(!Rv.On&&!Cw.Around.Any(a=>a.who.id is "m0" or "tom"),"without her there is no party, and a man does not count");}
  var (s,v,r)=Crib_(Ms_("turnt up","vix"),Ms_("turnt up","roxy",sp:Species.Chompy),Soul("miner",id:"m1"),Soul("loves dancing",Species.Grek,id:"m2"),Soul("police officer",id:"cop"),Soul("teenager",id:"kid"));var L=Get<ResidentLives>("lives");
  Secs(3);Must(Rv.On&&Rv.Has(s.residents[0])&&Rv.Has(s.residents[1]),$"a party: {string.Join(" ",Rv.Guests.Select(x=>x.id))}; hosts {Rv.Hosts}");Must(!Rv.Guests.Any(x=>x.id is "cop" or "kid"),"no police, and no children");
  Must(L.Words(s.residents[0],DateTime.UtcNow)=="Partying at your place on Mars","where they are: "+L.Words(s.residents[0],DateTime.UtcNow));
  var did=new Dictionary<string,int>();void Did(string k)=>did[k]=did.TryGetValue(k,out var n)?n+1:1;var said=new List<string>();Cw.Said+=(a,t)=>said.Add(a.who.id+": "+t);var last=new Dictionary<string,ResidentAgent.Task>();float roof=0,off=0,inside=0,all=0;int top=0,both=0;bool others=false;double ms=0;int fr_=0;float leastUp=9,stuck=0;
  var clock=System.Diagnostics.Stopwatch.StartNew();
  Secs(120,()=>{fr_++;int on=0;foreach(var a in Cw.Around.Where(x=>Rv.Has(x.who))){last.TryGetValue(a.who.id,out var w);if(a.task!=w&&a.task!=null){Did(a.task.kind??a.task.doing.ToString());if(a.task.doing is ResidentAgent.Doing.Roof or ResidentAgent.Doing.Trick&&!a.mind.Is("turnt"))others=true;}last[a.who.id]=a.task;all+=1;if(a.task!=null&&a.task.waited==0&&a.task.with==null&&!(a.task.doing is ResidentAgent.Doing.Visit or ResidentAgent.Doing.Follow))stuck=Mathf.Max(stuck,a.task.time);if((a.actor.ground-Rv.Floor).magnitude<6)inside+=1;
    if(a.up>=1){on++;top++;roof=Mathf.Max(roof,(a.actor.ground-r.Roof).magnitude);if(a.actor.twerk>=1)both++;leastUp=Mathf.Min(leastUp,a.actor.ground.y-Fw.Height(a.actor.ground.x,a.actor.ground.z));}else if(a.up<=0&&!a.actor.Tricks)off=Mathf.Max(off,Mathf.Abs(a.actor.ground.y-Mathf.Max(Fw.Height(a.actor.ground.x,a.actor.ground.z),Tn.Top(a.actor.ground.x,a.actor.ground.z,a.actor.ground.y+.6f))));}if(on>1)others=true;});ms=clock.Elapsed.TotalMilliseconds/fr_;
  Console.WriteLine("   "+string.Join("  ",did.OrderByDescending(x=>x.Value).Select(x=>x.Value+" "+x.Key)));Console.WriteLine("   "+string.Join("\n   ",said.Distinct().Take(14)));
  Must(top>60&&roof<.02f&&both>top*.6f&&leastUp>1.6f,$"on top of the rover for {top*Dt:0} s, {leastUp:0.0} m up, and dancing for {both*Dt:0} s of it");Must(!others,"one at a time, and only those who are turnt up");Must(did.ContainsKey("Trick")&&did.ContainsKey("Dance")&&did.ContainsKey("party")&&did.ContainsKey("host"),"dancing, tricks, each other and the player");Must(inside>all*.55f,$"{inside/all:0%} of it in the house");Must(off<.5f,$"feet on the floor ({off:0.00} m)");Must(stuck<12,$"nobody is on the way for longer than {stuck:0.0} s");Must(ms<12,$"{ms:0.0} ms a frame");
  Must(Rv.Loud||Get<Radio>("radio").On,$"music (on: {Rv.On}, {(Ft-Rv.Floor).magnitude:0} m, {Doing})");Must(Tn.Party!=null,"and lamps");
 }
 static void TurntStorm_(string sys,string world){Console.WriteLine("--- a storm on "+world);
  var (s,v,r)=CribOn_(sys,world,Ms_("turnt up","vix"),Ms_("turnt up","roxy",sp:Species.Chompy),Soul("miner",id:"m1"),Soul("loves dancing",Species.Grek,id:"m2"));St.phase=Storm.Phase.Calm;St.left=500;Secs(4);Must(Rv.On,"a party");
  var said=new List<string>();Cw.Said+=(a,t)=>{if(a.mind.Is("turnt"))said.Add($"{a.who.id}: {t}");};bool Out(ResidentAgent a)=>!Tn.Indoor(a.actor.ground);
  // the player stays in the room
  var q=Rv.Floor;void In(){Set("feet",q+new Vector3(.9f,0,.9f));s.belongings.heat=100;}Secs(25,In);
  Blow(70);float first=-1,t=0,up=0,girls=0,out_=0,low=0;int others=0,n=0;Secs(64,()=>{In();t+=Dt;foreach(var a in Cw.Around.Where(x=>Rv.Has(x.who))){bool o=Out(a);if(a.mind.Is("turnt")){if(t>15){girls++;if(o)out_++;if(o&&a.actor.twerk>.9f)low++;}if(o&&t>4&&first<0)first=t;if(a.up>=1)up+=Dt;}else if(t>15){n++;if(o)others++;}}});
  Must(first>0&&first<14&&out_>girls*.8f,$"out after {first:0} s, and out there for {out_/girls:0%} of it; on top of the rover for {up:0} s, low in the knees for {low/girls:0%}");Must(up>15,"on the rover");Must(n>0&&others==0,$"nobody else goes out ({others} of {n})");Must(Rv.On&&Cw.Around.Count(a=>a.mind.Is("turnt"))==2,"both still there, and nothing has happened to them");
  Console.WriteLine("   "+string.Join("\n   ",said.Distinct()));
  St.phase=Storm.Phase.Blows;St.left=.01f;Secs(55,In);int back=0;Secs(20,()=>{In();foreach(var a in Cw.Around)if(a.mind.Is("turnt")&&!Out(a))back++;});Must(Rv.On&&back>0,"and back in when it is over");
 }
 static void TurntRide_(){Console.WriteLine("--- the player and the party");
  var (s,v,r)=Crib_(Ms_("turnt up","vix"),Ms_("turnt up","roxy",sp:Species.Chompy),Soul("miner",id:"m1"),Soul("loves dancing",Species.Grek,id:"m2"),Soul("police officer",id:"cop"),Soul("teenager",id:"kid"));Secs(6);
  // the player drives off with one of them on the roof
  {var a=Cw.Around.First(x=>x.who.id=="vix");bool up=false;for(int i=0;i<12&&!up;i++){Cw.Shows(a);Secs(14,null,()=>a.up>=1);up=a.up>=1;}Must(up,"asked to show it: up on the rover");typeof(Camp).GetMethod("Enter",B).Invoke(Cp,new object[]{r});var k=Keyboard.current;float slip=0,t=0,way=0,fast=0;string worst_="";Secs(29,()=>{t+=Dt;k.wKey.isPressed=t<18||t>22;k.leftShiftKey.isPressed=t>22;k.aKey.isPressed=t>2&&t<18&&Mathf.Abs(r.speed)<4;way+=Mathf.Abs(r.speed)*Dt;if(a.up>=1)fast=Mathf.Max(fast,r.speed);if(t<22&&a.up>=1){float q=(a.actor.ground-r.Roof).magnitude;if(q>slip){slip=q;worst_=$"{t:0.00}";}}if(t>21&&t<22&&a.up<1)slip=99;});Must(slip<.02f&&way>60&&fast>8&&(a.up<=0||fast<12),$"goes along on the roof for {way:0} m, at up to {fast:0} m/s, and gets off when it is too fast ({slip:0.00} at {worst_})");k.wKey.isPressed=k.leftShiftKey.isPressed=false;Secs(3);Cp.Leave();var q=v.Scene(new Vector3(0,0,-7));Set("feet",new Vector3(q.x,Fw.Height(q.x,q.z),q.z));}
  // talking
  {Secs(8);var a=Cw.Around.First(x=>x.who.id=="vix");Call("StartTalking",a);Secs(1);Must(a.up<=0,"comes down to talk");string Opts()=>string.Join(" / ",Fk.options.Select(o=>o.text));Must(Fk.options.Any(o=>o.text.StartsWith("Show me your moves"))&&Fk.options.Any(o=>o.text.StartsWith("Party\u2019s over")),Opts());Pick_("Party\u2019s over");Console.WriteLine("   "+Fk.line);Must(!Rv.On&&Fk.options.Any(o=>o.text.StartsWith("Party at my place")),"over");Bye();Secs(50);Must(!Rv.On&&Cw.Around.Count(x=>x.who.id is "vix" or "roxy")==0&&!Rv.Loud&&Tn.Party==null,"quiet, and everybody is gone: "+string.Join(" ",Cw.Around.Select(x=>x.who.id)));
   Rv.Begin(Tn,Ft);Secs(3);Must(Rv.On&&Cw.Around.Any(x=>x.who.id=="vix"),"and back when asked");a=Cw.Around.First(x=>x.who.id=="vix");Call("StartTalking",a);Secs(.5f);Pick_("Show me your moves");bool moved=false;Secs(12,()=>moved|=a.actor.Tricks||a.up>0);Must(moved,"shows what they can do");}
  // the house is gone
  v.site.pieces.RemoveAll(p=>p.kind=="roof");Tn.Redraw(v);Secs(2);Must(!Rv.On,"no roof, no party");
 }
}}
