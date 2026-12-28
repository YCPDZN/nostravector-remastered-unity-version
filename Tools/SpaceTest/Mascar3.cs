using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEngine.InputSystem;using Unity.Mathematics;
// sim3.dll mascar [fight <skill> <seed>|taunts|conquest|space]: Orion Mascar at his house, in the Mascar Frame and in space.
namespace Nostravector{
public static partial class Run3{
/// <summary>A wanderer of level 36 with a good sword against him, on a slope with a house on it. The bot walks, rolls and strikes like a player of that skill.</summary>
static (float mins,int falls) Duel_Mascar(float skill,int seed,bool loud){
 World.all.Clear();UnityEngine.Random.InitState(seed);var r=new System.Random(seed);Camera.main=cam=new GameObject("Cam").AddComponent<Camera>();Time.time+=5;
 float Ground(float x,float z)=>2f+MathF.Max(0,MathF.Abs(z)-9)*.12f+.25f*MathF.Sin(x*.11f);bool House(Vector3 p,float room)=>MathF.Abs(p.x-2)<4+room&&MathF.Abs(p.z+24)<4+room;
 var under=new GameObject("Under").transform;var look=CompanionFile.Get("orion").Look(Cat_);var man=PrologueActor.Cast("Orion",look,Cat_,under);var rifle=new GameObject("Rifle").transform;rifle.SetParent(under,false);
 var moves=new Dictionary<string,int>();var said=new List<int>();var notes=new List<string>();var events=new List<string>();float full=Levels.Health(36),health=full,stung=0,graze=0;int falls=0;var me=new Vector3(0,0,26);float yaw=180;float roll=0,rolled=9,strike=0;Vector3 rollWay=Vector3.zero;int combo=0;float dealt=0,took=0;bool stuck=false;
 Vector3 On(Vector3 p){p.y=MathF.Max(Ground(p.x,p.z),House(p,0)&&p.y>4?7:-99);return p;}
 var f=new MascarFight(under,man,rifle){On=On,Over=p=>On(new Vector3(p.x,p.y+60,p.z)),Room=(p,room)=>{if(House(p,room)&&p.y<6){float dx=p.x-2,dz=p.z+24;if(MathF.Abs(dx)>MathF.Abs(dz))p.x=2+MathF.Sign(dx)*(4+room);else p.z=-24+MathF.Sign(dz)*(4+room);}return p;},Sees=(a,b)=>true,Sound=(c,l)=>{},Says=(l,m)=>said.Add(l)};
 f.Hits=(raw,from,quick)=>{if((quick?graze:stung)>0)return;if(roll>0)return;if(quick)graze=.12f;else stung=.8f;float t=Difficulties.DamageTaken(raw*(1-.45f*.45f));health-=t;took+=t;};
 f.Pulls=by=>{if(roll<=0)me+=by;};int beaten=0;f.Beaten=w=>{beaten=w;health=MathF.Max(health,full*.7f);events.Add("beaten "+w+" at "+(Time.time).ToString("0"));};f.Boards=()=>events.Add("boards");f.Strips=()=>events.Add("strips");f.Leaves=()=>events.Add("leaves");
 f.Awaits(new Vector3(0,0,0),1);float t0=Time.time;float each=1/60f;string was="";bool alert=false;var seen=f.does;float ph1=0,ph2=0,open=0;int hops=0;float highest=0;Dt=each;
 for(float t=0;t<1500&&f.does!=MascarFight.Does.Gone;t+=each){Time.deltaTime=each;Time.time+=each;Time.unscaledTime+=each;Time.frameCount++;stung-=each;graze-=each;roll-=each;rolled+=each;strike-=each;
  if(f.does==MascarFight.Does.Waits){f.post=f.at=On(f.post);me=On(Vector3.MoveTowards(me,f.at,9*each));if((me-f.at).magnitude<MascarFight.Near)f.Begins();}
  // what the bot does
  var to=f.at-me;to.y=0;float d=to.magnitude;var way=d>.1f?to/d:Vector3.forward;yaw=MathF.Atan2(way.x,way.z)*57.3f;health=MathF.Min(full,health+1.6f*each);
  if(f.Held<=0&&f.Fights){
   if(f.does!=seen){seen=f.does;alert=r.NextDouble()<skill;}bool danger=alert&&Danger_(f,me);
   if(roll>0)me+=rollWay*7.5f*each;
   else if(danger&&rolled>.9f&&r.NextDouble()<.07){roll=.42f;rolled=0;var side=Vector3.Cross(Vector3.up,way)*(r.Next(2)==0?1:-1);rollWay=side;hops++;}
   else if(danger)me+=(Vector3.Cross(Vector3.up,way)*(MathF.Sin(t*.3f)>0?1:-1)-way*.4f).normalized*9f*each;
   else if(d>(f.phase==1?2f:3.6f))me+=way*(d>6?9f:4.7f)*each;
   else if(strike<=0){strike=combo==2?.62f:.46f;combo=(combo+1)%3;float much=Difficulties.DamageDealt(8+46*(combo==2?1.35f:1)*Levels.Might(35));if(f.Struck(me,yaw,.7f,much) is Vector3)dealt+=much;}
  }
  me=On(me);if(House(me,.3f)&&me.y<5)me.z=-19.6f;
  if(health<=0){falls++;events.Add($"fell in {f.phase} with {f.Left*100:0}% left");health=full;f.Awaits(f.post,f.phase);me=On(new Vector3(-38,0,12));}
  f.Tick(each,me,roll>0,true);man.Pose(each);
  if(f.phase==1&&f.Fights)ph1+=each;else if(f.Fights)ph2+=each;if(f.Open)open+=each;
  var does=f.does.ToString();if(does!=was){moves[does]=moves.GetValueOrDefault(does)+1;was=does;}
  if(!float.IsFinite(f.at.x+f.at.y+f.at.z+me.x+me.z))throw new Exception("lost in "+does);
  if(!stuck&&(f.phase==1&&f.Fights&&House(f.at,0)&&f.at.y<5||f.at.y<Ground(f.at.x,f.at.z)-.05f)){stuck=true;Console.WriteLine($"  stuck in {does} at {f.time:0.00}: {f.at} ground {Ground(f.at.x,f.at.z):0.00}");}if(f.Fights)highest=MathF.Max(highest,f.Above);
  float jolt=f.TakeJolt();if(f.Fights&&(f.at-me).magnitude>90)throw new Exception($"he flew off in {does}: {f.at} {me}");
 }
 float mins=(Time.time-t0)/60;if(loud){Console.WriteLine($"  phase 1 {ph1:0} s, phase 2 {ph2:0} s, open {open:0} s, {falls} falls, took {took:0}, dealt {dealt:0}, {hops} rolls, highest {highest:0} m");Console.WriteLine("  "+string.Join(", ",moves.Select(p=>p.Key+" "+p.Value)));Console.WriteLine("  "+string.Join("; ",events));}
 Console.WriteLine($"  {string.Join("; ",events.Where(e=>e.StartsWith("fell")))} took {took:0}");Must(f.does==MascarFight.Does.Gone&&events.Contains("boards")&&events.Contains("strips")&&events.Contains("leaves"),$"skill {skill} seed {seed}: he leaves for orbit after {mins:0.0} min and {falls} falls");Must(!stuck,"never in the house or in the ground");
 Must(!float.IsNaN(health),"health");f.Ends();return(mins,falls);}
static bool Danger_(MascarFight f,Vector3 me){var spots=(System.Collections.IList)typeof(MascarFight).GetField("spots",B).GetValue(f);foreach(var s in spots){var t=s.GetType();if((bool)t.GetField("on").GetValue(s)){var at=(Vector3)t.GetField("at").GetValue(s);at.y=me.y;if((at-me).magnitude<(float)t.GetField("reach").GetValue(s)+.4f&&(float)t.GetField("age").GetValue(s)>.3f)return true;}}
 float ring=(float)typeof(MascarFight).GetField("ringAt",B).GetValue(f);if(ring>=0){var mid=(Vector3)typeof(MascarFight).GetField("ringMid",B).GetValue(f);mid.y=me.y;float reach=(f.time-ring)*(f.phase==1?11:13);if(MathF.Abs((mid-me).magnitude-reach-2)<1.6f)return true;}
 return f.does==MascarFight.Does.Holds&&f.time>1.1f&&f.time<1.6f&&(me-f.at).magnitude<11.5f;}
static SpeciesCatalog cat_;static SpeciesCatalog Cat_=>cat_??=Dolls.Catalog();
static void Taunts_(){int n=Taunts.Lines.Sum(l=>l.Length);Must(n==55,$"{n} lines");foreach(int p in new[]{1,2,3})for(int i=0;i<Taunts.Lines[p].Length;i++)if(!File.Exists(G+"Mascar/"+new[]{"","First_","Second_","Third_"}[p]+(i+1)+".mp3"))Must(false,$"no voice {p} {i}");
 foreach(var s in new[]{"Mascar/Last","Mascar/HaveIHeardThisBefore","Nightmare/VengefulMascar"})Must(File.Exists(G+s+".mp3"),s);
 var said=new List<string>();var q=new Taunts{Says=(t,c,l)=>said.Add(t)};Must(q.Cue(1,0,true),"he opens");Must(!q.Cue(1,7),"not while he is talking");for(int i=0;i<60*60*4;i++){Time.time+=1/60f;q.Tick(1);}
 Must(said.Take(10).Distinct().Count()==10&&said.Count>10,$"all ten before any comes again: {said.Count} in 4 min");}
static ExpeditionSave Hunted_(int phase){var s=Warned_();s.chapter=4;s.station.nostraLost=s.station.betrayed=s.station.landfall=s.station.timeSkip=s.station.woken=s.station.archMet=s.station.archShown=s.station.jewelGiven=s.station.orionGone=true;s.station.nameless=99;if(!s.station.chosenBadly.Contains("croxian"))s.station.chosenBadly.Add("croxian");s.space.ships.Clear();s.space.ships.Add(new OwnedShip{number=Decks.Jewel});s.space.flown=0;s.space.docked=false;s.space.ground=new Grounded();s.space.system="sol";s.space.taught=true;s.space.rockets=4;if(phase==3)s.station.mascar.Lifts();else s.station.mascar.phase=phase;return s;}
static void Conquest_(){var v=new Vengeance();Must(!v.InSpace&&v.Conquers(999,"x")==null,"nothing before he is in space");v.Lifts();Must(v.Conquers(9999,"sol")==null&&v.next==Vengeance.Each,"Sol holds while they stay in it");
 StarSystem last=null;int steps=0;float t=0;while(v.system.Length>0&&steps<2000){for(;;){t+=1;if(v.Conquers(1,"")is StarSystem y){last=y;break;}}steps++;}Must(v.fallen.Count==Galaxy.Systems.Length&&steps==Galaxy.Systems.Length,$"all {steps} fall in {t/60:0} min, the last is {last.name}");Must(v.Conquers(99,"")==null,"and then there is nothing left");
 v.Lifts();v.Conquers(76,"");Must(v.fallen.Single()=="sol"&&v.system==Galaxy.Near(Galaxy.Sol,1).First().id,"after Sol the nearest: "+Galaxy.Get(v.system).name);}
static void Orbit_(){SpaceView.Loud=true;var s=Hunted_(1);SpaceDirector.FromEarth=true;Begin(s);Secs(2);Must(Goal_.Contains("house outside Ad-Nostra"),"goal: "+Goal_);Must(s.station.mascar.told,"told once");
 var e=W("earth");var way=(Vector3)typeof(SpaceDirector).GetProperty("BeforeHisHouse",B).GetValue(null);var(la,lo)=HomeWorld.Place(way);Must(Math.Abs(la+33.92)<.02&&Math.Abs(lo-18.317)<.1,$"his house is at {la:0.000} {lo:0.000}");Over(e,way,300,Vector3.up);Set("push",0f);Secs(1);Must(Ui.prompt?.Contains("Orion Mascar")==true,"offer: "+Ui.prompt);
 Must(Get<MascarFrame>("orion")==null,"nobody up here yet");Press(Keyboard.current.eKey);UnityEngine.SceneManagement.SceneManager.loaded=null;Secs(20,null,()=>UnityEngine.SceneManagement.SceneManager.loaded!=null);Must(UnityEngine.SceneManagement.SceneManager.loaded=="Antarctica"&&s.space.berth.set&&Math.Abs(s.space.berth.latitude+33.92)<.02,"and down there: "+UnityEngine.SceneManagement.SceneManager.loaded);
 // phase three
 s=Hunted_(3);s.space.guns=1;SpaceDirector.FromEarth=true;Begin(s);Secs(1);Must(Get<MascarFrame>("orion")!=null,"he is over the Earth");Must(Goal_.StartsWith("Shoot down Orion Mascar"),"goal: "+Goal_);float cash=s.space.credits;
 var him=typeof(SpaceDirector).GetField("orionAt",B);double3 At()=>(double3)him.GetValue(d);double least=9e9,most=0;Must(math.length(At()-Here)<20000,$"{math.length(At()-Here):0} m away");
 Set("raidIn",9999f);var m=Mouse.current;float t0=Time.time;bool rock=false;Set("push",1f);Secs(400,()=>{if(Doing!="Flies"||Get<MascarFrame>("orion")==null)return;var to=(Vector3)(float3)(At()-Here);var q=typeof(SpaceDirector).GetProperty("OrionMoves",B).GetValue(d);var lead=to+(Vector3)q*(to.magnitude/1450f);var up=(Vector3)(float3)math.normalize(Here-W("earth").at);if(Room(W("earth"))<900)lead=lead.normalized+up*.8f;Aim(lead);float a=Vector3.Angle(lead,Heading*Vector3.forward);m.leftButton.isPressed=a<4&&to.magnitude<2100;least=Math.Min(least,to.magnitude);most=Math.Max(most,to.magnitude);if(to.magnitude>3500)Keyboard.current.leftShiftKey.isPressed=true;else Keyboard.current.leftShiftKey.isPressed=false;if(s.station.mascar.hull>0&&s.station.mascar.hull<1500&&fr%200==0)Press(Keyboard.current.rKey);foreach(var b in H.bodies)if(math.length(At()-b.at)<b.radius)rock=true;},()=>s.station.mascar.dead);m.leftButton.isPressed=false;Keyboard.current.leftShiftKey.isPressed=false;
 Must(s.station.mascar.dead,$"shot down after {Time.time-t0:0} s, {least:0} to {most:0} m, hull {s.station.mascar.hull:0}");Must(!rock,"never inside a world");Must(s.space.credits-cash>=2500,"and paid for");Must(s.station.chosenWell.Contains("orion"),"it is remembered");Secs(9);Must(s.growth.told.Contains("mascar"),"it taught them something");Secs(16);Must(Goal_.Contains("Josiah"),"then the story goes on: "+Goal_);
 // the preview
 s=new ExpeditionSave();Begin(s);Secs(1);typeof(SpaceDirector).GetMethod("Rehearses",B)?.Invoke(d,new object[]{"mascar"});typeof(SpaceDirector).GetMethod("Rehearses_revenge",B).Invoke(d,null);Secs(2);Must(Get<MascarFrame>("orion")!=null&&Goal_.StartsWith("Shoot down"),"the preview of it: "+Goal_);
 // elsewhere: he takes them, and comes to where they are if it is next
 s=Hunted_(3);s.space.system=Galaxy.Near(Galaxy.Sol,3).Last().id;Begin(s);Secs(1);Must(Goal_.StartsWith("Stop Orion Mascar"),"goal: "+Goal_);SpaceView.Loud=false;Set("raidIn",9999f);s.station.mascar.next=2;Secs(4);SpaceView.Loud=true;Must(s.station.mascar.fallen.SequenceEqual(new[]{"sol"}),"Sol falls: "+Goal_);
 d.GetType().GetMethod("OpenMap",B).Invoke(d,null);Secs(.5f);Must(Ui.conquered==1&&Ui.him==s.station.mascar.system,"the map shows it");d.GetType().GetMethod("CloseMap",B).Invoke(d,null);s.station.mascar.system=s.space.system;s.station.mascar.next=75;Secs(2);Must(Get<MascarFrame>("orion")!=null,"he comes to where they are");Secs(80);Must(s.station.mascar.next>=75,"and cannot take it");
}
/// <summary>How the ground lies round his beacon, from the real relief with the town's own two levels laid over it.</summary>
static void Slopes_(){var terra=Terra.Of(Resources.Load<TextAsset>("Planet/Planet_Map").bytes);double metre=180/(Math.PI*Terra.Radius),la=-33.92,lo=18.317;float H(float x,float z){float h=terra.At(Terra.Direction(la+z*metre,lo+x*metre/Math.Cos(la*Math.PI/180)),1).height;void Lay(float off,float reach,float fall){float held=1-Mathf.SmoothStep(0,1,(off-reach)/fall);h=Mathf.Lerp(h,2.2f,held);}Lay(MathF.Sqrt(x*x+z*z),126,74);float t=Mathf.Clamp(x,90,176);Lay(MathF.Sqrt((x-t)*(x-t)+z*z),24,34);t=Mathf.Clamp(x,112,172);Lay(MathF.Sqrt((x-t)*(x-t)+(z-18)*(z-18)),28,34);return h;}
 float worst=0;for(float z=48;z>=-48;z-=8){var line="";for(float x=100;x<=210;x+=10){float h=H(x,z);line+=$"{h,6:0.0}";float far=MathF.Sqrt((x-145)*(x-145)+(z-15)*(z-15));if(far<30)worst=MathF.Max(worst,MathF.Max(MathF.Abs(H(x+1,z)-h),MathF.Abs(H(x,z+1)-h)));}Console.WriteLine($"  z {z,4:0}: {line}");}Must(worst<.35f,$"never steeper than {MathF.Atan(worst)*57.3f:0} degrees within 30 m of him");}
static void Mascar_(string[] a){string what=a.Length>1?a[1]:"all";
 if(what is "taunts" or "all")Taunts_();if(what is "conquest" or "all")Conquest_();if(what is "ground" or "all")Slopes_();if(what is "space" or "all")Orbit_();
 if(what=="fight")Duel_Mascar(float.Parse(a[2]),int.Parse(a[3]),true);
 if(what is "fights" or "all"){foreach(float skill in a.Length>2?new[]{float.Parse(a[2])}:new[]{.35f,.65f,.95f}){float mins=0;int falls=0;for(int i=0;i<4;i++){var(x,y)=Duel_Mascar(skill,i,false);mins+=x;falls+=y;}Console.WriteLine($"  skill {skill}: {mins/4:0.0} min, {falls/4f:0.0} falls");}}}
}}
