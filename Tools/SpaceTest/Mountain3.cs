using System;using System.IO;using System.Linq;using System.Collections;using System.Collections.Generic;using System.Reflection;using UnityEngine;using UnityEngine.InputSystem;using Unity.Mathematics;
// sim3.dll mountain [floors|way|climb|throne|guild|talk|sol]; GUILD=6 takes that many residents along on climb and throne: Khazglar on Olympus Mons, from the nightmare to the crew.
namespace Nostravector{
public static partial class Run3{
static Cavern Cave=>Get<Cavern>("cave");static MarsBeasts Bs=>Get<MarsBeasts>("beasts");static float Vig{get=>Get<float>("vigour");set=>Set("vigour",value);}
static ExpeditionSave Told(){var s=Rich();s.station.joined=s.station.fled=s.station.nightmare=true;s.station.khazglar=false;s.station.company.Add("nico");s.space.visited.Add("sol");s.growth.experience=5457;s.belongings.Add("weapon.sword.metal",1);s.belongings.HoldNext(1);Take_(s,int.Parse(Environment.GetEnvironmentVariable("GUILD")??"0"));return s;}
/// <summary>So many residents are in the guild and follow.</summary>
static void Take_(ExpeditionSave s,int n){if(n==0)return;s.residents=Settlers(n);s.guild.name="Test";foreach(var q in s.residents){s.guild.Join(q.id);s.guild.Of(q.id).follows=true;}}
static ResidentCrowd Band_=>Get<ResidentCrowd>("band");
static string Goal_=>(string)typeof(SpaceDirector).GetProperty("Goal",B).GetValue(d);
static void Floors_(){
 for(int f=1;f<=8;f++){var c=new Cavern(f);var again=new Cavern(f);
  if(f==8){Must(c.throne&&c.Free(new Vector3(0,0,20),.4f)&&c.Free(Cavern.Centre,.4f)&&!c.Free(new Vector3(12,0,10),.4f),"8: the hall and the chamber");
   c.shut=true;var o=c.Inside(new Vector3(0,0,31),.4f);var n=c.Inside(new Vector3(0,0,27),.4f);Must(o.z>35&&n.z<28.2f,$"   the fire holds: {n.z:0.0} | {o.z:0.0}");c.shut=false;
   var p=c.down+c.downWay*2.4f;int k=0;for(;k<2000&&(p-Cavern.Seat).magnitude>5;k++){var t=c.Toward(p,Cavern.Seat-new Vector3(0,0,4));p=c.Inside(p+(t-p).normalized*.1f,.4f);}Must(k<2000,$"   one walks to the throne in {k*.1f:0} m");continue;}
  Must(c.path.Count==Math.Min(10,5+(f+1)/2)&&(c.up-again.up).magnitude<.001f&&c.things.Count==again.things.Count,$"{f} {c.look.name}: {c.path.Count} rooms on the way, {c.rooms.Count} in all, {c.things.Count} things, {c.torches.Count} torches, {c.glows.Count} lights");
  float worst=0;foreach(var r in c.rooms){var p=c.Inside(c.down+c.downWay*2.4f,.4f);var to=c.Inside(r==c.path[c.path.Count-1]?c.up+c.upWay*1.6f:r.Middle+new Vector3(2.8f,0,2.8f),.4f);int k=0;for(;k<4000&&(p-to).magnitude>.6f;k++){var t=c.Toward(p,to);p=c.Inside(p+(t-p).normalized*.1f,.4f);if(!c.Open(p))Must(false,"in the rock");}if(k>=4000)Must(false,$"   cannot walk to room {r.x},{r.z} stuck at {p} for {to} next {c.Toward(p,to)}");worst=Math.Max(worst,k*.1f);}
  Must(c.Open(c.up+c.upWay)&&c.Open(c.down+c.downWay)&&(c.up-c.down).magnitude>15,$"   every room can be reached, the furthest after {worst:0} m");
  var w=System.Diagnostics.Stopwatch.StartNew();World.all.Clear();var v=new CavernView(c,new GameObject("x").transform);long ms=w.ElapsedMilliseconds;int verts=World.all.SelectMany(g=>g.comps.OfType<MeshFilter>()).Where(m=>m.sharedMesh!=null).Sum(m=>m.sharedMesh.vertices.Length);Console.WriteLine($"   drawn in {ms} ms, {verts} corners");
 }}
static void Way_(){SpaceView.Loud=FrontierView.Loud=Environment.GetEnvironmentVariable("LOUD")!=null;var k=Keyboard.current;
 var r=new WorldRelief(Galaxy.Get("sol").worlds.First(w=>w.id=="mars"),3900);float lo=9e9f,hi=-9e9f;for(int i=0;i<200;i++){float a=i*.7f,q=(i%46);var h=r.Height(Olympus.At(MathF.Cos(a)*q,MathF.Sin(a)*q));lo=Math.Min(lo,h);hi=Math.Max(hi,h);}Must(hi-lo<.05f,$"the shelf is level at {lo:0.00} m");
 Console.Write("   from the crater outwards:");for(int m=0;m<=760;m+=40){var p=(Quaternion.AngleAxis(m/3900f*57.2958f,Vector3.Cross(Olympus.Way,Vector3.up))*Olympus.Way).normalized;Console.Write($" {r.Height(p):0}");}Console.WriteLine();
 Must(Math.Abs(r.Height(Olympus.At(Olympus.Pad))-Olympus.Level)<.05f&&r.Height(Olympus.At(-72))>Olympus.Level+4,$"the slope rises {r.Height(Olympus.At(-72))-Olympus.Level:0.0} m behind the door");
 var s=Told();s.space.system="alphacentauri";if(Galaxy.Get("alphacentauri")==null)s.space.system=Galaxy.Near(Galaxy.Sol,1).First().id;Begin(s);Secs(1);Console.WriteLine("   elsewhere: "+Goal_);Must(Goal_.Contains("Sol"),"in another system it sends them home");
 s=Told();Begin(s);Secs(6);Must(Goal_=="Find Khazglar on Olympus Mons, Mars","goal: "+Goal_);var mars=W("mars");
 Must(Hamlet.Near("sol",mars.world,mars.relief,Olympus.Shelf,520).Count==0,"no town on the mountain");
 // Land somewhere else first
 if(Land("sol",mars,5)){Fair=true;Secs(2);Console.WriteLine($"   landed at {Ui.prompt}, goal {Goal_}");Must(Ui.prompt=="Board your ship","at the ship, elsewhere on Mars: "+Ui.prompt);Press(k.eKey);Frame();Must(Ui.page!=null&&Ui.page.rows.Count==2,"where to? "+string.Join(" | ",Ui.page?.rows.Select(q=>q.label)??new string[0]));Ui.page.rows[0].chosen();Secs(16,null,()=>Doing=="Ashore");Secs(2);Must(Doing=="Ashore"&&Get<Transform>("hermit")!=null,"on the shelf");}
 else Must(false,"no landing elsewhere");
 var hut=Get<Transform>("hermit");Console.WriteLine($"   hut at {hut.position}, ship {ShipSpot()}, feet {Ft}, goal {Goal_}");Must(s.station.mountain,"they found the empty hut");
 // From the air
 s=Told();Begin(s);mars=W("mars");Over(mars,Olympus.At(300),260,-Olympus.At(300));Set("push",.1f);Secs(2,()=>{Set("speed",20f);});Must(Ui.prompt?.Contains("hermitage")==true,"over the mountain: "+Ui.prompt);Press(k.eKey);Frame();Secs(14,null,()=>Doing=="Ashore");Secs(3);Fair=true;hut=Get<Transform>("hermit");
 float off=(ShipSpot()-hut.TransformPoint(new Vector3(0,0,25))).magnitude;Must(Doing=="Ashore"&&off<5,$"she stands on the pad ({off:0.0} m off)");
 Walk_(()=>hut.TransformPoint(new Vector3(9,0,-14)),20);Walk_(()=>hut.TransformPoint(new Vector3(0,0,Olympus.Door+2)),40);Secs(.2f);Must(Ui.prompt=="Enter Olympus Mons",$"at the door: {Ui.prompt} ({(hut.TransformPoint(new Vector3(0,0,Olympus.Door+2.2f))-Ft).magnitude:0.0} m), {Goal_}");
 var stands=s.space.ground;Press(k.eKey);Frame();Secs(6,null,()=>Doing=="Walks");Must(Doing=="Walks"&&Cave?.floor==1,"inside: "+Cave?.look.name);Secs(1);Must(H.system.id=="sol"&&!Get<ShipModel>("ship").gameObject.activeInHierarchy,"Mars is gone for now");Console.WriteLine($"   {Fk.where} | {Goal_} | {Ui.prompt}");Must(!s.space.docked&&s.space.ground.Any,"a save in there stands at the ship");
 Must(Get<IList>("allies").Count==2,"Orion and Nico are along");
 // Out again
 Walk_(()=>Cave.down+Cave.downWay,10);Secs(.2f);Must(Ui.prompt=="Back out to the hut","the way out: "+Ui.prompt);Press(k.eKey);Frame();Secs(16,null,()=>Doing=="Ashore");Secs(1.5f);hut=Get<Transform>("hermit");Must(Doing=="Ashore"&&(hut.TransformPoint(new Vector3(0,0,Olympus.Door+3))-Ft).magnitude<4&&Get<ShipModel>("ship").gameObject.activeInHierarchy,$"back at the door, {(ShipSpot()-Ft).magnitude:0} m from the ship");
 Must(Ui.prompt=="Enter Olympus Mons","and in again: "+Ui.prompt);
 // The ship still flies
 Walk_(()=>ShipSpot()+Get<Transform>("hermit").rotation*new Vector3(-9,0,3),60);Secs(.2f);d.StartCoroutine((IEnumerator)Call("Rise"));Secs(8,null,()=>Doing=="Flies");Must(Doing=="Flies","and she takes off");Secs(2);
 }
/// <summary>Walks there with the keys, round whatever is in the way.</summary>
static bool Walk_(Func<Vector3> to,float most){var k=Keyboard.current;k.wKey.isPressed=true;bool there=false;Secs(most,()=>{var g=to();var t=Cave!=null?Cave.Toward(Ft,g):g;Set("orbit",Ang(t-Ft));},()=>there=Flat3(to()-Ft)<1.1f);k.wKey.isPressed=false;return there;}
static float Ang(Vector3 v)=>MathF.Atan2(v.x,v.z)*57.29578f;static float Flat3(Vector3 v)=>MathF.Sqrt(v.x*v.x+v.z*v.z);

static float lastHit;static int falls;
/// <summary>Somebody who plays it: goes on, strikes what is near, rolls when something gathers itself.</summary>
static void Bot(Vector3 on,float skill,System.Random r){var k=Keyboard.current;var m=Mouse.current;var near=Bs?.Nearest(Ft,9);var khz=Get<object>("khaz");Vector3 aim=on;float reach=1.7f;bool foe=false;
 k.wKey.isPressed=k.sKey.isPressed=k.leftShiftKey.isPressed=false;m.leftButton.isPressed=false;
 if(khz!=null&&(bool)khz.GetType().GetField("fights").GetValue(khz)){aim=(Vector3)khz.GetType().GetField("at").GetValue(khz);foe=true;reach=1.9f;var does=khz.GetType().GetField("does").GetValue(khz).ToString();var time=(float)khz.GetType().GetField("time").GetValue(khz);var to=(Vector3)khz.GetType().GetField("to").GetValue(khz);
  if(r.NextDouble()<skill*.25){if(does=="Slams"&&time>.45f&&Flat3(to-Ft)<3.6f||does=="Leaps"&&time>1.1f&&Flat3(to-Ft)<4.6f){Set("orbit",Ang(Ft-to));k.wKey.isPressed=true;Press(k.vKey);return;}
   if(does=="High"&&time>1.15f&&!Get<bool>("airborne")&&Flat3(aim-Ft)<11){Press(k.spaceKey);return;}}
  if(near!=null&&Flat3(near.body.at-Ft)<3){aim=near.body.at;}}
 else if(near!=null){aim=near.body.at;foe=true;reach=1.5f+near.sort.thick*near.scale;if(near.does==MarsBeasts.Does.Gathers&&near.time>near.sort.gathers*.6f&&Flat3(aim-Ft)<near.sort.reach+1&&r.NextDouble()<skill*.3){Set("orbit",Ang(aim-Ft)+90);k.wKey.isPressed=true;Press(k.vKey);return;}}
 var t=Cave.Toward(Ft,aim);Set("orbit",Ang(t-Ft));float far=Flat3(aim-Ft);if(!foe||far>reach)k.wKey.isPressed=true;if(foe&&far<reach+.6f){if(Time.time-lastHit>.12f){m.leftButton.wasPressedThisFrame=true;m.leftButton.isPressed=true;lastHit=Time.time;}}}
static void Free(){var k=Keyboard.current;k.wKey.isPressed=k.leftShiftKey.isPressed=false;Mouse.current.leftButton.isPressed=false;}
static void In_(int floor,ExpeditionSave s){s.space.ground=new Grounded{world="mars",x=Olympus.At(25).x,y=Olympus.At(25).y,z=Olympus.At(25).z,yaw=180};Begin(s);Secs(14,null,()=>Doing=="Ashore");Fair=true;d.StartCoroutine((IEnumerator)Call("Mounts",floor,false));Secs(5,null,()=>Doing=="Walks");}

static void Climb_(float skill,int seed){SpaceView.Loud=false;FrontierView.Loud=false;var r=new System.Random(seed);var s=Told();In_(1,s);var k=Keyboard.current;float all=0;int deaths=0;
 for(int f=1;f<8;f++){Must(Cave?.floor==f,$"floor {f}: {Cave?.look.name}, {Bs.all.Count} creatures, warden {Bs.Warden?.Name(Cave)} with {Bs.Warden?.most:0}");float t0=Time.time,low=1,stuck=0;int died=0,left=Bs.all.Count;bool down=false;var been=Ft;float moved=Time.time;
  Secs(900,()=>{bool scr=Get<bool>("scripted");if(scr&&!down){died++;}down=scr;if(Vig>0)low=Math.Min(low,Vig/(float)typeof(SpaceDirector).GetProperty("MostVigour",B).GetValue(d));
   if(Ui.prompt?.StartsWith("Drink")==true&&Vig<60)Press(k.eKey);if(Flat3(Ft-been)>1){been=Ft;moved=Time.time;}stuck=Math.Max(stuck,Time.time-moved);Bot(Cave.up+Cave.upWay*1.3f,skill,r);},()=>Doing=="Walks"&&s.station.climbed>=f&&Bs.Nearest(Ft,9)==null&&Ui.prompt?.StartsWith("Climb on")==true);
  Free();all+=Time.time-t0;deaths+=died;Must(s.station.climbed>=f&&Ui.prompt?.StartsWith("Climb on")==true,$"   up the stairs after {(Time.time-t0)/60:0.0} min, {died} falls, lowest health {low:0%}, longest stand {stuck:0} s, level {s.growth.Level}, prompt {Ui.prompt}");if(s.station.climbed<f){Console.WriteLine($"      at {Ft} up {Cave.up} warden {Bs.Warden?.body.at} {Bs.Warden?.does} {Bs.Warden?.health}");return;}
  var mates=((IEnumerable)Get<object>("allies")).Cast<object>().Select(a=>{var c=(Companion)a.GetType().GetField("who").GetValue(a);return $"{c.file.First} {Flat3(c.who.at-Ft):0} m";});Console.WriteLine("      "+string.Join(", ",mates));
  Press(k.eKey);Frame();Secs(6,null,()=>Doing=="Walks"&&Cave.floor==f+1);}
 Console.WriteLine($"   seven floors in {all/60:0} minutes with {deaths} falls");}

static void Throne_(float skill,int seed,bool talk){SpaceView.Loud=talk;FrontierView.Loud=false;var r=new System.Random(seed);var k=Keyboard.current;var s=Told();s.station.climbed=7;In_(8,s);Must(Cave?.throne==true&&Get<object>("khaz")!=null,"the last floor, and he sits there");
 if(talk){// Without them the fire does not part
  var al=(IList)Get<object>("allies");var nico=al[1];al.RemoveAt(1);Walk_(()=>new Vector3(0,0,27.4f),12);Secs(1);Must(Cave.shut&&Ft.z<28.3f,$"without Nico the fire stays: {Ft.z:0.0}");al.Add(nico);}
 Secs(3);Walk_(()=>new Vector3(0,0,25),12);Secs(1);Must(!Cave.shut,"with both of them it parts");Walk_(()=>new Vector3(0,0,42),14);Must(Doing=="Delves","he comes down and speaks");float t0=Time.time;
 if(!talk){Secs(3);Press(k.escapeKey);}Secs(200,()=>{if(!talk&&fr%20==0)Press(k.escapeKey);},()=>Doing=="Walks");Must(Doing=="Walks"&&(bool)Get<object>("khaz").GetType().GetField("fights").GetValue(Get<object>("khaz")),$"then it is a fight, after {Time.time-t0:0} s");Must(Cave.shut,"the fire is closed behind them");
 t0=Time.time;int died=0;bool down=false;float low=1;var phases=new HashSet<string>();var moves=new Dictionary<string,int>();string was="";float t1=Time.time,lastV=Vig;var hurt=new Dictionary<string,float>();
 Secs(900,()=>{var q=Get<object>("khaz");bool scr=Get<bool>("scripted");if(scr&&!down&&Vig<=0){died++;Console.WriteLine($"      down after {Time.time-t1:0} s with {q.GetType().GetField("health").GetValue(q):0} of him left; {string.Join(", ",hurt.Select(p=>p.Key+" "+p.Value.ToString("0")))}");hurt.Clear();}if(!scr&&down)t1=Time.time;if(!scr&&Vig<lastV-.5f)hurt[q.GetType().GetField("does").GetValue(q)+"/"+q.GetType().GetField("phase").GetValue(q)]=hurt.GetValueOrDefault(q.GetType().GetField("does").GetValue(q)+"/"+q.GetType().GetField("phase").GetValue(q))+lastV-Vig;lastV=Vig;down=scr;if(Doing=="Delves"&&died>0&&fr%30==0)Press(k.escapeKey);if(q!=null){phases.Add(q.GetType().GetField("phase").GetValue(q).ToString());var dd=q.GetType().GetField("does").GetValue(q).ToString();if(dd!=was){was=dd;moves[dd]=moves.GetValueOrDefault(dd)+1;}}if(Vig>0)low=Math.Min(low,Vig/120);if(Doing=="Walks"){var o=Cave.shut?Cavern.Centre:new Vector3(0,0,44);if(Get<object>("khaz")!=null&&!(bool)q.GetType().GetField("fights").GetValue(q)&&Ft.z<30)o=new Vector3(0,0,Cave.shut?26:44);Bot(o,skill,r);}},()=>Get<object>("khaz")is object q&&q.GetType().GetField("does").GetValue(q).ToString()=="Kneels"||s.station.khazglar);Free();
 Must(phases.Count==3,$"he kneels after {(Time.time-t0)/60:0.0} min and {died} falls; phases {string.Join(",",phases)}; {string.Join(", ",moves.Select(p=>p.Key+" "+p.Value))}");
 SpaceView.Loud=talk;Secs(80,()=>{if(!talk&&fr%20==0)Press(k.escapeKey);},()=>Doing=="Walks");Must(s.station.khazglar&&s.station.company.Contains("khazglar")&&Get<Party>("party").Mate("khazglar")!=null,"he is in the crew, with "+Get<Party>("party").Imported.Count()+" along");Secs(4);
 Must(Goal_=="Go back down to Mars","goal: "+Goal_);Walk_(()=>Cave.up+Cave.upWay*1.4f,30);Secs(.3f);Must(Ui.prompt=="Walk down the mountain","at the foot of the throne: "+Ui.prompt);Press(k.eKey);Frame();Secs(18,null,()=>Doing=="Ashore");Secs(2);Must(Doing=="Ashore"&&Get<Party>("party").Mate("khazglar")!=null,"down on Mars, and he came along; goal "+(Goal_??"none"));}

/// <summary>Only the residents fight: the player stands there, and Orion and Nico are not there or do nothing.</summary>
static void Guild_Fights(){SpaceView.Loud=false;FrontierView.Loud=false;
 foreach(int n in new[]{1,3}){var s=Told();s.station.company.Clear();s.station.joined=false;Take_(s,n);In_(1,s);Secs(4);Must(((IList)Get<object>("allies")).Count==0&&Band_.Around.Count==n,$"{Band_.Around.Count} of {n} residents are inside, and nobody else");
  int blows=0,down=0,rock=0;var hit=new HashSet<string>();int before=Bs.all.Count;float health=Bs.all.Sum(o=>o.health);
  // From one creature to the next, until each of them has had a go
  for(int go=0;go<5&&(go<2||hit.Count<n)&&Bs.all.Exists(o=>!o.warden);go++){var one=Bs.all.First(o=>!o.warden);Set("feet",Cave.Inside(one.body.at+new Vector3(3,0,3),.4f));
   Secs(25,()=>{Set("vigour",100f);foreach(var a in Band_.Around){if(a.actor.Struck){blows++;hit.Add(a.who.id);}if(!Cave.Free(a.actor.ground,.2f))rock++;}foreach(var g in(IList)Get<object>("guests"))if((float)g.GetType().GetField("down").GetValue(g)>0)down++;},()=>!Bs.all.Contains(one));}
  Must(hit.Count==n&&Bs.all.Sum(o=>o.health)<health&&Bs.all.Count<before,$"   {hit.Count} of {n} struck, {blows} blows, {before-Bs.all.Count} creatures fell, {health-Bs.all.Sum(o=>o.health):0} harm done");Must(rock==0,"   nobody stood in the rock");
  // And they follow round the corners
  float far=0;int lost=0;Bs.all.Clear();Walk_(()=>Cave.up+Cave.upWay*1.3f,60);Secs(3);foreach(var a in Band_.Around){float w=Cave.Walked(a.actor.ground,Ft);far=Math.Max(far,w);if(w>12)lost++;}Must(Band_.Around.Count==n&&lost==0,$"   all at the stairs up, the furthest {far:0} m away");}
 {var s=Told();Take_(s,3);s.station.climbed=7;In_(8,s);Secs(4);Walk_(()=>new Vector3(0,0,25),12);Secs(1);Walk_(()=>new Vector3(0,0,42),14);Secs(200,()=>{if(fr%20==0)Press(Keyboard.current.escapeKey);},()=>Doing=="Walks");
  foreach(var a in(IList)Get<object>("allies"))((Companion)a.GetType().GetField("who").GetValue(a)).led=null;
  float Left(){var q=Get<object>("khaz");return(float)q.GetType().GetField("health").GetValue(q);}float h=Left();var hit=new HashSet<string>();int downs=0,was=0;Secs(30,()=>{Set("vigour",100f);foreach(var a in Band_.Around)if(a.actor.Struck)hit.Add(a.who.id);int now=((IList)Get<object>("guests")).Cast<object>().Count(g=>(float)g.GetType().GetField("down").GetValue(g)>0);if(now>was)downs+=now-was;was=now;});
  Must(Band_.Around.All(a=>a.actor.ground.z>28)&&Band_.Around.Count==3,"all three are inside the ring of fire with the player");Must(hit.Count==3&&Left()<h,$"   {hit.Count} of 3 struck at Khazglar and took {h-Left():0} of {h:0} in 30 s; he knocked them down {downs} times");}
}
/// <summary>What those who came along say while they fight for real: who, which moment, and when.</summary>
sealed class Heard{public readonly List<(string who,Moment what,float when)> all=new();object was;public int stray;
 public void Listen(){var p=Get<Party>("party");if(p==null){was=null;return;}var who=(Companion)typeof(Party).GetField("speaker",B).GetValue(p);if(who!=null&&was!=who){var said=(string)typeof(Party).GetField("words",B).GetValue(p);bool known=false;
   foreach(Moment m in Enum.GetValues(typeof(Moment))){var(text,file)=who.file.Says(m,who.Nature);if(text!=said)continue;known=true;all.Add((who.file.id,m,Time.time));if(!File.Exists(G+file+".mp3")){stray++;Console.WriteLine("      no recording "+file);}}
   if(!known)stray++;}was=who;}}
static void Talk_(int seed){SpaceView.Loud=FrontierView.Loud=false;var r=new System.Random(seed);var s=Told();In_(1,s);var h=new Heard();
 // Nobody near, nobody talks
 var feet=Ft;Secs(12,()=>{h.Listen();Set("feet",feet);Bs.Calm();});Must(h.all.Count==0,"in peace nobody says anything");
 float from=Time.time,fought=0;Secs(420,()=>{h.Listen();if(Bs?.Nearest(Ft,16)!=null)fought+=Dt;Set("vigour",Math.Max(Vig,60f));if(Doing=="Walks"&&Ui.prompt?.StartsWith("Climb on")==true)Press(Keyboard.current.eKey);if(Cave!=null)Bot(Cave.up+Cave.upWay*1.3f,.6f,r);},()=>Cave!=null&&Cave.floor>4);Free();
 Console.WriteLine("      "+string.Join(", ",h.all.Select(q=>$"{q.when-from:0} s {q.who} {q.what}")));
 Must(h.stray==0&&h.all.Count>4,$"{h.all.Count} lines in {Time.time-from:0} s of climbing, {fought:0} s of it fighting, all with a recording");
 Must(h.all.Select(q=>q.who).Distinct().Count()==2,"both of them talk");foreach(var m in new[]{Moment.Begins,Moment.Fells,Moment.Won})Must(h.all.Any(q=>q.what==m),"   somebody says something when: "+m);
 float gap=9e9f,same=9e9f;for(int i=1;i<h.all.Count;i++){if(h.all[i].what is Moment.Begins or Moment.Fells or Moment.Hurt)gap=Math.Min(gap,h.all[i].when-h.all[i-1].when);for(int k=0;k<i;k++)if(h.all[k].who==h.all[i].who&&h.all[k].what==h.all[i].what)same=Math.Min(same,h.all[i].when-h.all[k].when);}
 Must(gap>=5.9f&&same>=39f,$"   never closer than {gap:0.0} s, and nobody repeats themselves within {same:0} s");
 // Nearly dead
 h=new Heard();s=Told();s.station.climbed=1;In_(2,s);var one=Bs.all.First(o=>!o.warden);Set("feet",Cave.Inside(one.body.at+new Vector3(3,0,3),.4f));Secs(20,()=>{h.Listen();Set("vigour",20f);});Must(h.all.Any(q=>q.what==Moment.Trouble),"with little health left somebody calls out: "+string.Join(", ",h.all.Select(q=>q.what)));
 // They go down
 h=new Heard();one=Bs.all.First(o=>!o.warden);Set("feet",Cave.Inside(one.body.at+new Vector3(3,0,3),.4f));Secs(7,()=>{Set("vigour",90f);h.Listen();},()=>Bs.all.Count==0);Set("clawed",0f);Call("Wounds",9999f,Ft+Vector3.right,"");bool down=false;Secs(30,()=>{h.Listen();if(Get<bool>("scripted")){if(!down)h.all.Clear();down=true;}},()=>down&&!Get<bool>("scripted"));Secs(3,()=>h.Listen());Must(down&&!h.all.Any(q=>q.what==Moment.Won),"nobody cheers when the player has gone down");}
/// <summary>The first steps on Mars with Khazglar: Hawthorne comes down, once.</summary>
static void Sol_(){SpaceView.Loud=FrontierView.Loud=false;string scene()=>UnityEngine.SceneManagement.SceneManager.loaded;
 ExpeditionSave On_(bool khaz,bool seen){var s=Told();s.station.khazglar=khaz;s.station.imperarch=seen;if(khaz)s.station.company.Add("khazglar");var p=Olympus.At(25);s.space.ground=new Grounded{world="mars",x=p.x,y=p.y,z=p.z,yaw=180};UnityEngine.SceneManagement.SceneManager.loaded=null;NightmareDirector.Showing=null;Begin(s);Secs(14,null,()=>Doing=="Ashore");Secs(9);return s;}
 Application.Streams=NightmareFile.Written=true;var s=On_(false,false);Must(scene()==null&&Doing=="Ashore","without Khazglar nothing happens");
 s=On_(true,false);Must(scene()==NightmareDirector.Here&&NightmareDirector.Showing==NightmareDirector.Sol,$"with him the ground shakes and the film begins: {scene()}, {NightmareDirector.Showing}");Must(s.space.ground.Any&&s.space.ground.world=="mars","   they will be where they were");
 s=On_(true,true);Must(scene()==null&&Doing=="Ashore","afterwards never again");
 NightmareFile.Written=false;s=On_(true,false);Must(scene()==null&&Doing=="Ashore","without the film nothing happens");Application.Streams=false;
 // The film itself: every shot and act has what it needs
 var film=System.Text.Json.JsonDocument.Parse(File.ReadAllText(G+"Nightmare/Sol.json")).RootElement;var cast=film.GetProperty("cast").EnumerateArray().Select(c=>c.GetProperty("id").GetString()).ToHashSet();int lines=0;bool fits=true;
 foreach(var shot in film.GetProperty("shots").EnumerateArray()){foreach(var p in shot.GetProperty("place").EnumerateArray())fits&=cast.Contains(p.GetProperty("id").GetString());if(!shot.TryGetProperty("lines",out var said))continue;foreach(var l in said.EnumerateArray()){fits&=cast.Contains(l.GetProperty("who").GetString());int pages=l.GetProperty("text").GetString().Split('|').Length;if(!l.TryGetProperty("clip",out var clip))continue;lines++;fits&=File.Exists(G+"Nightmare/"+clip.GetString()+".mp3")&&l.GetProperty("turns").GetArrayLength()==pages-1;float at=0;foreach(var t in l.GetProperty("turns").EnumerateArray()){fits&=t.GetSingle()>at;at=t.GetSingle();}}}
 Must(fits&&lines==10,$"the film has {lines} recordings and everybody it names");}
static void Mountain(string[] a){string w=a.Length>1?a[1]:"";float skill=a.Length>2?float.Parse(a[2]):.6f;int seed=a.Length>3?int.Parse(a[3]):5;
 if(w==""||w=="floors")Floors_();if(w==""||w=="way")Way_();if(w==""||w=="guild")Guild_Fights();if(w==""||w=="talk")Talk_(seed);if(w==""||w=="sol")Sol_();if(w==""||w=="climb")Climb_(skill,seed);if(w==""||w=="throne")Throne_(skill,seed,w==""||a.Length<3);}
}}
