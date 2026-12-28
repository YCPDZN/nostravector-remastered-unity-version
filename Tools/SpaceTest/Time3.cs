using System;using System.Linq;using System.Reflection;using System.Diagnostics;using Unity.Mathematics;using UnityEngine;using UnityEngine.InputSystem;using System.Collections.Generic;
namespace Nostravector{
public static partial class Run3{
 /// <summary>How long it takes until somebody flies: time [system]</summary>
 static void Time_(string[] a){
  if(a[1]=="save"){Saved_(a);return;}
  var sw=Stopwatch.StartNew();void Lap(string what){Console.WriteLine($"{sw.ElapsedMilliseconds,6} ms  {what}");sw.Restart();}
  var y=Galaxy.Get(a.Length>1?a[1]:"sol");Lap("galaxy");
  foreach(var m in typeof(Sounds).GetMethods(BindingFlags.Static|BindingFlags.Public).Where(m=>m.GetParameters().Length==0&&m.ReturnType==typeof(AudioClip))){sw.Restart();m.Invoke(null,null);if(sw.ElapsedMilliseconds>3)Console.WriteLine($"{sw.ElapsedMilliseconds,6} ms  sound {m.Name}");}
  sw.Restart();HomeWorld.Wake();Lap("wake");HomeWorld.Height(Vector3.up,1000);Lap("the Earth is read");
  var h=Heavens.Begin(new GameObject("r").transform,y);Lap("heavens "+h.bodies.Count+" bodies");
  var e=h.bodies.FirstOrDefault(b=>b.world.id=="earth");
  var cpu=Process.GetCurrentProcess().TotalProcessorTime;
  if(e!=null){e.relief.Paint(2048);Lap("the picture of the Earth, processor "+(Process.GetCurrentProcess().TotalProcessorTime-cpu).TotalSeconds.ToString("0.0")+" s");}
  cpu=Process.GetCurrentProcess().TotalProcessorTime;var o=h.bodies.First(b=>!b.relief.gas&&b.world.id!="earth");o.relief.Paint(2048);Lap("the picture of "+o.world.name+", processor "+(Process.GetCurrentProcess().TotalProcessorTime-cpu).TotalSeconds.ToString("0.0")+" s");
  World.all.Clear();sw.Restart();In(y.id);Lap("all of it, once more");Frame();Lap("first picture");Frame();Lap("second picture");Secs(1f);Lap("sixty more");
 }
 /// <summary>Somebody's own save, flown for a while: time save (file) [seconds] [world to fly to]</summary>
 static void Saved_(string[] a){
  var s=JsonUtility.FromJson<ExpeditionSave>(System.IO.File.ReadAllText(a[2]));float secs=a.Length>3?float.Parse(a[3]):200;Begin(s);Console.WriteLine("begun, "+Doing);
  var k=Keyboard.current;var goal=a.Length>4?W(a[4]):null;long was=GC.GetTotalAllocatedBytes();var sw=Stopwatch.StartNew();
  for(int i=0;i<secs*60;i++){if(goal!=null&&Doing=="Flies"){Aim((Vector3)(float3)(goal.at-Here));k.leftShiftKey.isPressed=true;k.wKey.isPressed=true;}Frame();
   if(i%600==599){long now=GC.GetTotalAllocatedBytes();Console.WriteLine($"[{(i+1)/60}] {Doing} objects {World.all.Count(g=>!g.dead)} meshes ? {(now-was)/600/1024} KB a frame, {sw.ElapsedMilliseconds/600.0:0.0} ms a frame, worst {worst}, live {GC.GetTotalMemory(false)>>20} MB, foes {Get<System.Collections.IList>("foes").Count}");worst=0;was=now;sw.Restart();}}
 }

 /// <summary>Archiostal: in from every side, out again, shot at, and at war.</summary>
 static void Flower_(){
  var k=Keyboard.current;In("malana");var p=H.ports[0];Must(p.station.Flower&&p.station.name=="Archiostal","it is Archiostal, "+p.station.Flies);
  Vector3 Local()=>Quaternion.Inverse(p.turn)*(Vector3)(float3)(Here-p.at);
  void To(Vector3 q){Here=p.at+(double3)(float3)(p.turn*q);Heading=Quaternion.LookRotation(p.turn*-q);Still();}
  foreach(var from in new[]{new Vector3(300,200,2300),new Vector3(0,0,2300),new Vector3(-1500,400,-1200),new Vector3(200,900,-1900),new Vector3(0,-1300,-1000),new Vector3(1700,-200,100),new Vector3(100,150,900)}){
   To(from);Secs(.4f);Set("spot",null);float near=9e9f;int hits=0;Vector3 worst_=default;
   k.eKey.wasPressedThisFrame=true;Frame();Must(Doing=="Docks","docking from "+from+": "+Doing);
   for(int i=0;i<60*30&&Doing=="Docks"&&Get<Transform>("inside")==null;i++){var q=Local();var r=q;if((q-(p.station.Gate+new Vector3(0,-4,SpaceStation.Mouth))).magnitude>330&&Archiostal.Pushes(ref r,8)){hits++;worst_=q;}Frame();}
   Must(hits==0,$"nothing in the way from {from}"+(hits>0?$": {hits} frames, at {worst_}":""));
   Secs(12);Must(Doing=="Walks","in the hall: "+Doing);
   d.StartCoroutine((System.Collections.IEnumerator)typeof(SpaceDirector).GetMethod("TakeOff",B).Invoke(d,null));Secs(8);Must(Doing=="Flies","out again: "+Doing+" at "+Local());var o=Local();Must(!Archiostal.Pushes(ref o,10),"in the clear");Secs(3);
  }
  To(new Vector3(100,200,2200));Secs(.5f);Must(Archiostal.Fold==0,"open");
  Mouse.current.leftButton.isPressed=true;Secs(3);Mouse.current.leftButton.isPressed=false;Must(Archiostal.Alarmed,"it has noticed");Secs(9);Must(Archiostal.Fold==1,"shut: "+Archiostal.Fold);
  To(new Vector3(100,200,2200));k.eKey.wasPressedThisFrame=true;Frame();Must(Doing=="Flies","nobody docks: "+Doing);Secs(80);Must(Archiostal.Fold==0,"and open again: "+Archiostal.Fold);
  save.chapter=3;var dip=Get<Diplomacy>("diplomacy");dip.Declare(Faction.Get("order"),(WarAim)0);To(new Vector3(100,200,2200));Secs(9);Must(Archiostal.Fold==1,"shut in a war");
 }

 /// <summary>Venus: out of the ship, into the rover, to the base and in at the gate.</summary>
 static void Venus_(float far){
  var s=JsonUtility.FromJson<ExpeditionSave>(System.IO.File.ReadAllText("/tmp/theirs.json"));var bs=Bastion.Venus;var w=bs.At(far);s.space.ground=new Grounded{world="venus",x=w.x,y=w.y,z=w.z,yaw=bs.turn};s.space.landed=true;Begin(s);var k=Keyboard.current;
  Secs(16,null,()=>Doing=="Ashore");Secs(2);Fair=true;var fort=Get<Transform>("fort");Must(fort!=null,$"the base stands {(fort.position-Get<Vector3>("feet")).magnitude:0} m away");
  var r=Tn.Rovers.Find(q=>q.Record.id=="lent.nox");Must(r!=null,"a rover is there");Set("feet",r.Beside(1));Secs(.4f);Must(Ui.prompt!=null,"E: "+Ui.prompt);Press(k.eKey);Frame();bool Drives()=>(bool)typeof(SpaceDirector).GetProperty("Driving",B).GetValue(d);Must(Drives(),"they drive");
  float black=0;int stuck=0;Vector3 last=default;for(int i=0;i<60*400;i++){fort=Get<Transform>("fort");var to=fort.TransformPoint(new Vector3(0,0,Siege.Ring+9))-r.at;to.y=0;if(to.magnitude<5)break;k.wKey.isPressed=true;k.leftShiftKey.isPressed=to.magnitude>40;r.heading=Mathf.MoveTowardsAngle(r.heading,Mathf.Atan2(to.x,to.z)*Mathf.Rad2Deg+(stuck>0?55:0),90*Dt);if(i%60==0){stuck=stuck>0?stuck-1:(i>300&&Mathf.Abs(r.speed)<1f)?2:0;}Frame();black=Mathf.Max(black,Get<float>("black"));if(!Drives()){Must(false,"thrown out: "+Doing);break;}}
  k.wKey.isPressed=k.leftShiftKey.isPressed=false;Must((fort.TransformPoint(new Vector3(0,0,Siege.Ring+9))-r.at).magnitude<8,$"at the gate after {Time.time:0} s");Must(black<=0,"nothing went dark on the way");
  // And not through the wall
  for(int i=0;i<300;i++){k.wKey.isPressed=true;var to=fort.position-r.at;r.heading=Mathf.Atan2(to.x,to.z)*Mathf.Rad2Deg;Frame();}k.wKey.isPressed=false;Must(fort.InverseTransformPoint(r.at) is var l&&new Vector2(l.x,l.z).magnitude>Siege.Ring,"the wall holds");
  Secs(1);Press(k.eKey);Frame();Secs(.3f);Must(!Drives(),"out again");Set("feet",fort.TransformPoint(new Vector3(0,0,Siege.Ring+3)));Secs(.5f);Must(Ui.prompt=="Enter the base of Nox Imperia","E: "+Ui.prompt);
  Press(k.eKey);black=0;for(int i=0;i<120;i++){Frame();black=Mathf.Max(black,Get<float>("black"));}Must(Get<Cavern>("cave")?.bastion==bs&&Doing=="Walks","inside: "+Doing);Must(black<=0,"without a dark screen: "+black);
 }

 /// <summary>The numbered places of Archiostal: on foot to each of them, what E does there, who is about, and the party.</summary>
 static void Wards_(){
  FrontierView.Loud=SpaceView.Loud=false;In("malana",true);save.station.fled=true;save.space.credits=9000;Secs(1.5f);var k=Keyboard.current;Must(Doing=="Walks","in the hall");
  foreach(var s in Precincts.All){
   if(s.level==1){Set("feet",new Vector3(0,2.4f,-70));}else Set("feet",Precincts.Find("up").at+new Vector3(0,0,-3));Set("placed",false);Frame();
   // Is there a way there? From where they come in, over whatever is free
   var from=Get<Vector3>("feet");bool Free(Vector3 p){var q=Sanctum.Within(new Vector3(p.x,0,p.z),.45f);return new Vector2(q.x-p.x,q.z-p.z).magnitude<.05f;}
   var goal=s.at;if(!Free(goal)){Must(s.number==1,$"{s.level}.{s.number} {s.name} can be stood on");}
   var open=new Queue<(int,int)>();var seen=new HashSet<(int,int)>();(int,int) C(Vector3 p)=>((int)Math.Round(p.x),(int)Math.Round(p.z));open.Enqueue(C(from));seen.Add(C(from));bool there=false;
   while(open.Count>0&&!there){var c=open.Dequeue();foreach(var (dx,dz) in new[]{(1,0),(-1,0),(0,1),(0,-1)}){var n=(c.Item1+dx,c.Item2+dz);if(seen.Contains(n)||!Free(new Vector3(n.Item1,0,n.Item2)))continue;seen.Add(n);open.Enqueue(n);if((new Vector2(n.Item1-goal.x,n.Item2-goal.z)).magnitude<2.2f)there=true;}}
   Must(there||s.number==1&&s.level==1,$"{s.level}.{s.number} {s.name}: a way there, {seen.Count} m2 looked at");
   Set("feet",goal);Secs(.6f);var said=Ui.prompt;Must(s.use==""||said!=null&&(said.StartsWith(s.number+"  ")||s.use=="port"&&said.Contains("hangar")),$"   E: {said}");
   if(s.use!=""&&s.use!="up"&&s.use!="down"){Press(k.eKey);Frame();Secs(.1f);var page=Ui.page;Console.WriteLine("      "+(page!=null&&Ui.SheetOpen?page.title+": "+string.Join(" | ",page.rows.Select(r=>r.label+(r.side!=""?" ("+r.side+")":""))):Ui.noticed.LastOrDefault()));if(Ui.SheetOpen)Ui.CloseSheet();}
   Secs(1.4f);Console.WriteLine("      about: "+string.Join(", ",Get<ResidentCrowd>("crowd").Around.Select(a=>a.who.look.callsign.ToLower()+(a.actor.dance>.5f?"*":""))));
  }
  Set("feet",Precincts.Find("down").at);Secs(.3f);Press(k.eKey);Frame();Secs(.5f);Must(Precincts.Level(Get<Vector3>("feet"))==2,"down");Set("feet",Precincts.Find("up").at);Secs(.3f);Press(k.eKey);Frame();Secs(.5f);Must(Precincts.Level(Get<Vector3>("feet"))==1,"and up again");
  foreach(var g in Precincts.Nine){Set("feet",g.at);Secs(.4f);Must(Ui.prompt?.Contains(g.name)==true,$"E: {Ui.prompt}");}
  Set("feet",Precincts.Find("home").at);Secs(.5f);save.space.guests.Add("nico");d.Call("Guests");typeof(SpaceDirector).GetMethod("Parties",B).Invoke(d,new object[]{true});Secs(4);var cr=Get<ResidentCrowd>("crowd").Around;Must(cr.Count(a=>a.actor.dance>.5f)>=6,$"{cr.Count(a=>a.actor.dance>.5f)} dance at the party");
  // And out again without anything left behind
  Set("feet",new Vector3(0,0,-6));Secs(.4f);d.StartCoroutine((System.Collections.IEnumerator)typeof(SpaceDirector).GetMethod("TakeOff",B).Invoke(d,null));Secs(9);Must(Doing=="Flies","out: "+Doing);
 }

 static ExpeditionSave Slept_(){var s=new ExpeditionSave();s.chapter=4;var q=s.station;q.joined=q.fled=q.nightmare=q.khazglar=q.imperarch=q.charon=q.charonMet=q.jamesRisen=q.solFree=q.nostraLost=q.betrayed=q.landfall=q.timeSkip=true;s.space=new SpaceSave{credits=60000,cells=2,taught=true,system="eris9",docked=false};s.space.ships.Add(new OwnedShip{number=Decks.Pod});return s;}
 /// <summary>Chapter IV after the two years: waking, the red and the voice, Archamus three times, and his ship. With "skip" everything is skipped with Esc.</summary>
 static void Wakes_(bool skip){
  FrontierView.Loud=false;SpaceView.Loud=true;var s=Slept_();Begin(s);d.GetType();typeof(SpaceDirector).GetField("real",B).SetValue(d,true);Secs(.3f);
  Must(save.space.system=="malana"&&save.space.docked,"they are on Archiostal: "+save.space.system);
  float t0=Time.time;int line=-9;bool said=false;Secs(140,()=>{var w=Get<object>("waking");int n=w==null?-1:Of__<int>(w,"line");if(n!=line){line=n;Console.WriteLine($"  {Time.time-t0:0.0} s: line {n}, dark {Get<float>("black"):0.0}, eye {cam.transform.position-Sanctum.Bier}");}if(skip&&!said&&Time.time-t0>3){said=true;}Keyboard.current.escapeKey.wasPressedThisFrame=skip&&Time.time-t0>3&&Time.time-t0<3.3f;},()=>save.station.woken);
  Must(save.station.woken,$"awake after {Time.time-t0:0.0} s");Secs(3);Must(Get<float>("black")<.05f&&Doing=="Walks"&&!Get<bool>("attends"),$"on their feet at {Get<Vector3>("feet")-Sanctum.Bier}, dark {Get<float>("black"):0.00}");
  Console.WriteLine("  to do: "+typeof(SpaceDirector).GetProperty("Awake_",B).GetValue(d));t0=Time.time;Secs(150,null,()=>save.station.nameless>10);Must(save.station.nameless==11,$"the voice is through after {Time.time-t0:0} s: {save.station.nameless}");
  // Whoever they are, he names the world they come from
  var before=save.look.species;foreach(Species kind in Enum.GetValues(typeof(Species))){save.look.species=kind;var says=((IEnumerable<(string,string)>)typeof(SpaceDirector).GetMethod("Shows_",B).Invoke(d,null)).ToArray();var home=says[2];Must(says.Length==20&&home.Item1.Contains("where you were born")&&home.Item1.Contains("Archiostal, where you slept"),$"{kind}, {(home.Item2!=null&&System.IO.File.Exists(G+home.Item2+".mp3")?"recorded":"only written")}: {home.Item1}");foreach(var at in new[]{typeof(SpaceDirector).GetField("Homes_",B).GetValue(null)}){var h=((Dictionary<Species,(string system,string says)>)at)[kind].system;var g=new GameObject("Hall").transform;var holo=Hologram.Begin(g,h);for(int i=0;i<90;i++)holo.At(Vector3.zero,"home",1/30f);holo.Ends();}}save.look.species=before;
  Set("feet",Sanctum.Bench+new Vector3(-3,0,-2));Secs(.6f);Must((Ui.prompt??"").Contains("Archamus"),"at the lake: "+Ui.prompt);Press(Keyboard.current.eKey);t0=Time.time;var st=save.station;string now="";
  Secs(500,()=>{Keyboard.current.escapeKey.wasPressedThisFrame=skip&&((int)(Time.time*2))%6==0;string q=$"met {st.archMet} shown {st.archShown} ship {st.jewelGiven}";if(q!=now){now=q;Console.WriteLine($"  {Time.time-t0:0.0} s: {q}");}},()=>st.jewelGiven);
  Must(st.jewelGiven&&save.space.ships.Any(x=>x.number==Decks.Jewel)&&!save.space.ships.Any(x=>x.number==Decks.Pod),"the Jewel is theirs: "+string.Join(",",save.space.ships.Select(x=>ShipDesign.Of(x.number).name))+$", cells {save.space.cells}, flies {Get<ShipModel>("ship").design.name}");
  Secs(8);Must(!Get<bool>("attends"),"free to go");Console.WriteLine("  to do: "+typeof(SpaceDirector).GetProperty("Awake_",B).GetValue(d));
  // And once more from the save
  var kept=save;Begin(kept);Secs(3);Must(Doing=="Walks"&&Get<System.Collections.IList>("hosts").Count>=7,"a day later: "+string.Join(",",Get<System.Collections.IList>("hosts").Cast<object>().Select(h=>Of__<string>(h,"id"))));
  d.StartCoroutine((System.Collections.IEnumerator)typeof(SpaceDirector).GetMethod("TakeOff",B).Invoke(d,null));Secs(9);Must(Doing=="Flies","off in the "+Get<ShipModel>("ship").design.name);Console.WriteLine($"  slowest frame {worst} ms");
 }

 /// <summary>Whether the game hands itself over to be saved, in every chapter of space and wherever they are.</summary>
 static void Saves_(){FrontierView.Loud=SpaceView.Loud=false;var shot=typeof(SpaceDirector).GetMethod("Snapshot",B);
  foreach(int ch in new[]{3,4,5})foreach(string where in new[]{"docked","flying","ashore"}){var s=Slept_();s.chapter=ch;var q=s.station;q.woken=q.archMet=q.archShown=q.jewelGiven=ch>3;q.nameless=11;if(ch==3)q.nostraLost=q.betrayed=q.landfall=q.timeSkip=false;s.space.ships.Clear();s.space.ships.Add(new OwnedShip{number=ch>3?Decks.Jewel:0});s.space.system="malana";s.space.docked=where=="docked";
   if(where=="ashore"){s.space.system="steca";var m=Metropolis.On("aridaxx");var w=m.At(m.Pad);s.space.ground=new Grounded{world="aridaxx",x=w.x,y=w.y,z=w.z};}
   SaveSystem.save=s;Begin(s);typeof(SpaceDirector).GetField("real",B).SetValue(d,true);Secs(where=="ashore"?14:3);int had=SaveSystem.writes;var kept=(ExpeditionSave)shot.Invoke(d,null);Must(kept!=null&&SaveSystem.writes==had+1&&kept.chapter==ch,$"chapter {ch}, {where}: {Doing}, saved as {kept?.location}, {kept?.place.scene}");}
 }

 /// <summary>The Raceathon: how fast each skill gets round, and a whole race from the marshal to the prizes, with nobody but the machine at the controls.</summary>
 static void Races_(string kind){
  Raceathon.Lay();Console.WriteLine($"the circuit is {Raceathon.Length:0} m");
  var field=new[]{.74f,.8f,.85f,.9f,.97f,1f}.Select(k=>new Raceathon.Rider{id=k.ToString(),name=k.ToString(),skill=k}).ToList();Raceathon.Line(field);var luck=new System.Random(3);int walls=0;
  for(float t=0;t<400&&field.Any(r=>!r.over);t+=.0125f){foreach(var r in field){if(Raceathon.Step(r,Raceathon.Thinks(r,.0125f,(float)luck.NextDouble()),.0125f,out int met)){if(r.lap>=2&&(r.bestLap==0||t-r.lapAt<r.bestLap))r.bestLap=t-r.lapAt;r.lapAt=t;if(r.lap>3&&!r.over){r.over=true;r.took=t;}}if(met==1)walls++;}}
  foreach(var r in field)Console.WriteLine($"  skill {r.name}: race {Raceathon.Clock(r.took)}, lap {Raceathon.Clock(r.bestLap)}, average {3*Raceathon.Length/r.took*3.6f:0} km/h");Must(field.All(r=>r.over),"all of them come home, "+walls+" walls");
  var s=new ExpeditionSave();In("malana",true);Set("feet",Raceathon.Marshal+new Vector3(-2.6f,0,0));Secs(1.2f);Must((Ui.prompt??"").Contains("marshal"),"the marshal: "+Ui.prompt);
  int had=save.space.credits;var g=typeof(SpaceDirector).GetMethod("Grid",B);g.Invoke(d,new object[]{kind});var race=Get<object>("race");Must(race!=null,"on the grid");
  var all=((System.Collections.IEnumerable)Of__<object>(race,"all")).Cast<object>().ToList();Console.WriteLine("  "+string.Join(", ",all.Select(o=>Of__<Raceathon.Rider>(o,"how").name)));
  var me=Of__<Raceathon.Rider>(Of__<object>(race,"me"),"how");var k=Keyboard.current;float t0=Time.time;string big="",said="";
  void Steers(){float look=12+me.v*.42f,b=0;for(int j=0;j<7;j++)b+=Raceathon.Bend(me.s+look*.5f+j*6)/7;float line=Mathf.Clamp(-b*420,-7,7),to=Mathf.Clamp(Mathf.Atan2(line-me.d,look),-.5f,.5f),need=(to-me.psi)/.28f-Raceathon.Bend(me.s)*me.v;k.dKey.isPressed=need>.25f;k.aKey.isPressed=need<-.25f;float sharp=0;for(int x=6;x<90;x+=6)sharp=Mathf.Max(sharp,Mathf.Abs(Raceathon.Bend(me.s+x)));k.wKey.isPressed=me.v<1.15f/Mathf.Max(sharp,.001f)+14;k.sKey.isPressed=false;k.leftShiftKey.isPressed=sharp<.006f;
   var now=(Of__<UnityEngine.UIElements.Label>(race,"big").text+" "+Of__<UnityEngine.UIElements.Label>(race,"small").text).Trim();if(now!=big&&now!=""){Console.WriteLine($"  {Of__<float>(race,"clock"):0.0} s: {now}");}big=now;var sa=Of__<UnityEngine.UIElements.Label>(race,"says").text;if(sa!=said&&sa!="")Console.WriteLine("     "+sa);said=sa;}
  Secs(240,Steers,()=>Ui.SheetOpen);foreach(var key in new[]{k.wKey,k.aKey,k.dKey,k.leftShiftKey})key.isPressed=false;
  Must(Ui.SheetOpen,"the board: "+me.place);Console.WriteLine($"  place {me.place}, {Raceathon.Clock(me.took)}, best lap {Raceathon.Clock(me.bestLap)}, credits {save.space.credits-had}, races {save.space.race.races}, wins {save.space.race.wins}, beaten {string.Join(",",save.space.race.beaten)}");
  Must(save.space.race.races==1,"it is kept");typeof(SpaceDirector).GetMethod("Unrace",B).Invoke(d,new object[]{true});d.Call("Lay");Secs(1);Must(Get<object>("race")==null&&Doing=="Walks","back in the gardens at "+Get<Vector3>("feet"));Console.WriteLine($"  slowest frame {worst} ms");
 }

 /// <summary>Where the sun stands over each of the great cities, for longitudes all round.</summary>
 static void Suns_(){foreach(var m in Metropolis.All.Where(x=>x.own)){In(m.system);var b=W(m.world);var sun=-(Vector3)(float3)math.normalize(b.at);Console.WriteLine($"{m.name}: now {Mathf.Asin(Vector3.Dot(m.way,sun))*Mathf.Rad2Deg:0} degrees, radius {b.radius} for {m.radius}; "+string.Join(" ",Enumerable.Range(0,18).Select(i=>{var q=Terra.Direction(m.latitude,i*20-180);return $"{i*20-180}:{Mathf.Asin(Vector3.Dot(((Vector3)(float3)q).normalized,sun))*Mathf.Rad2Deg:0}";})));}}

 /// <summary>All six: arriving by teleporter, who is there, what stands in the way, the stalls, the gate that is kept, and the way there by ship.</summary>
 static void Cities_(string only){
  foreach(var m in Metropolis.All.Where(x=>only==""||x.id==only)){
   Console.WriteLine("== "+m.name);var watch=System.Diagnostics.Stopwatch.StartNew();ComesTo(m,m.gate.x,m.gate.y,0);var b=W(m.world);
   Must(Doing=="Ashore","on foot: "+Doing);Must(RootOf_(m)!=null,"it stands there");Must(Mathf.Abs(b.radius-m.radius)<1,"radius "+b.radius);
   var town=Get<object>("haunt");
   var pads=(IEnumerable<object>)((System.Collections.IEnumerable)Of__<object>(Of__<object>(town,"town"),"Sites")).Cast<object>();var pad=pads.FirstOrDefault(v=>Of__<Site>(v,"site").id=="city:"+m.id);Must(pad!=null,"its teleporter");
   if(pad!=null){float far=Vector3.Distance(Of__<Vector3>(pad,"at"),Get<Vector3>("feet"));Must(far<4,$"they stand {far:0.0} m from it");}
   Must(save.space.gates.Any(g=>g.name==m.name),"it is kept: "+string.Join(", ",save.space.gates.Select(g=>g.name)));
   Secs(4);var here=Get<ResidentCrowd>("crowd").Around;Must(here.Count>=5,$"{here.Count} people about: "+string.Join(", ",here.Select(a=>a.who.look.species+(a.who is Stranger s&&s.trade!=null?" "+s.trade:"")).Take(12)));
   if(!m.own)continue;
   var root=RootOf_(m);int inside=0,tried=0;var luck=new System.Random(4);
   for(int i=0;i<400;i++){float a=(float)luck.NextDouble()*6.283f,r=m.plaza+(m.reach-m.plaza)*(float)luck.NextDouble();var q=new Vector3(Mathf.Cos(a)*r,0,Mathf.Sin(a)*r);var w=q;tried++;if(m.Around(ref w,.3f)){inside++;var z=w;for(int k=0;k<5&&m.Around(ref z,.3f);k++);if(m.Around(ref z,.3f))Console.WriteLine($"  caught at {q}");}}
   Console.WriteLine($"  {inside} of {tried} spots are in a house");
   int free=0,all=0;for(float z=m.plaza-6;z<m.Pad;z+=1){var q=new Vector3(6.2f,0,z);all++;if(!m.Around(ref q,.3f))free++;}Must(free>all*.8f,$"the avenue is free on {free} of {all} metres");
   int stall=0;foreach(var p in m.Stalls()){Set("feet",Ground0(root.TransformPoint(new Vector3(p.x-Mathf.Sign(p.x)*2.6f,0,p.y))));Secs(.3f);if((Ui.prompt??"").Contains("stall"))stall++;else Console.WriteLine($"  at {p}: {Ui.prompt}");}Must(stall==6,$"{stall} of 6 stalls sell");
   // And by ship
   In(m.system);var near=W(m.world);var up=m.At(m.reach+400);Here=near.at+(double3)(float3)up*(double)(near.radius+300);Heading=Quaternion.LookRotation((Vector3)(float3)math.normalize(near.at+(double3)(float3)m.way*(double)(near.radius+60)-Here),up);Still();Secs(1);System.Threading.Thread.Sleep(900);Secs(.5f);Must((Ui.prompt??"").Contains(m.name),"from the air: "+Ui.prompt);
   Here=near.at+(double3)(float3)m.way*(double)(near.radius+m.level+50);Still();Secs(.3f);var off=(Vector3)(float3)(Here-(near.at+(double3)(float3)m.way*(double)(near.radius+m.level)));Must(Vector3.ProjectOnPlane(off,m.way).magnitude>8,"nobody flies through what stands in the middle: "+Vector3.ProjectOnPlane(off,m.way).magnitude);
   Here=near.at+(double3)(float3)up*(double)(near.radius+260);Still();Secs(.5f);Press(Keyboard.current.eKey);Secs(14,null,()=>Doing=="Ashore");Must(Doing=="Ashore","landed: "+Doing);if(Doing=="Ashore"){Secs(3);Must(((Vector3)(float3)math.normalize(Get<double3>("shipAt")-near.at)-m.At(m.Pad)).magnitude*near.radius<2,"at the spaceport");Must(Get<ResidentCrowd>("crowd").Around.Count>2,"and somebody is there");}
   Console.WriteLine($"  {watch.Elapsed.TotalSeconds:0} s, slowest frame {worst} ms");
  }
 }
 static Vector3 Ground0(Vector3 p){p.y=0;return p;} static Transform RootOf_(Metropolis m)=>(Transform)typeof(SpaceDirector).GetMethod("RootOf",B).Invoke(d,new object[]{m});

 /// <summary>Who of the story is in the gardens in each chapter, and what they say.</summary>
 static void Hosts_(){
  foreach(int ch in new[]{3,4,5}){In("malana",true);save.chapter=ch;if(ch>3)save.station.timeSkip=true;World.all.Clear();var s=save;Begin(s);save.chapter=ch;d.Call("Hosts");Secs(1.5f);SpaceView.Loud=true;FrontierView.Loud=false;Console.WriteLine("chapter "+ch+": "+string.Join(", ",Get<System.Collections.IList>("hosts").Cast<object>().Select(h=>Of__<string>(h,"id"))));
   foreach(var h in Get<System.Collections.IList>("hosts").Cast<object>().ToList())for(int again=0;again<2;again++){Set("feet",Of__<Vector3>(h,"at")+new Vector3(2.5f,0,1));Set("placed",false);Secs(.5f);var said=Ui.prompt;Press(Keyboard.current.eKey);Frame();var lines=new List<string>();string last="";for(int i=0;i<60*120;i++){Frame();var f=Get<FrontierView>("folk");var t=f.said;if(t!=null&&t!=last&&t.Length>last.Length){last=t;}else if(t!=last&&t!=null){lines.Add(last);last=t;}if(!Get<bool>("attends")&&i>20)break;}lines.Add(last);Must(!Get<bool>("attends")&&said!=null,$"E: {said}");foreach(var l in lines)Console.WriteLine("      "+l);}}
 }
}}
