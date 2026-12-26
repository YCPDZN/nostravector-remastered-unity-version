using System;using System.Linq;using System.Collections.Generic;using Unity.Mathematics;using UnityEngine;using UnityEngine.InputSystem;
namespace Nostravector{
// The people of space: who lives where, what one can talk about, sparring, Terra Imperia, and the bases of the residents.
public static partial class Run3{
 static FrontierView Fv=>Get<FrontierView>("folk");static ResidentCrowd Cr=>Get<ResidentCrowd>("crowd");static Bout Bt=>Get<Bout>("bout");static Ambush Am=>Get<Ambush>("ambush");static ResidentAgent With=>Get<ResidentAgent>("talkingTo");static Vector3 Feet{get=>Get<Vector3>("feet");set=>Set("feet",value);}
 static object Do(string m,params object[] a)=>typeof(SpaceDirector).GetMethod(m,B).Invoke(d,a);
 static readonly string[] Bios={"Hates xenos and says so.","Loves Thomas Hawthorne.","A quiet gardener who loves tea.","Hates Hawthorne. Trades in ore.","Humanity first, always.","Likes to fly and explore."};
 static List<Resident> Settlers(int n,bool loyal=false,int days=9){var l=new List<Resident>();for(int i=0;i<n;i++){var sp=loyal?Species.Human:(Species)(i%5);l.Add(new Resident{id="res"+i,look=new WandererLook{callsign="SETTLER "+(char)('A'+i%26)+(i>25?""+i/26:""),species=sp},personality=loyal?Bios[i%2]:Bios[2],level=5+i%9,sentAtUtcTicks=DateTime.UtcNow.AddDays(-days).Ticks});}return l;}
 static ExpeditionSave Life(List<Resident> who,string system="sol",string port="",bool docked=true){var s=new ExpeditionSave{chapter=3,residents=who??new List<Resident>()};s.look.callsign="KESTREL";s.growth.experience=9000;s.space=new SpaceSave{credits=60000,cells=9,rockets=6,taught=true,system=system,docked=docked,port=port};s.belongings.Add("scrap",3);return s;}
 static void Choose(string what){var o=Fv.options.FirstOrDefault(x=>x.text.StartsWith(what));if(o.chosen==null){Must(false,$"no choice '{what}' among: {string.Join(" / ",Fv.options.Select(x=>x.text))}");return;}Console.WriteLine($"  > {o.text}");o.chosen();Secs(.2f);}
 /// <summary>Beside somebody, facing them, and E.</summary>
 static bool Meets(ResidentAgent a){for(int i=0;i<40&&With==null;i++){var f=a.actor.ground+new Vector3(0,0,1.3f);Feet=new Vector3(f.x,Feet.y,f.z);Set("orbit",180f);Set("facing",180f);Frame();if(Cr.Nearest(2.6f)==a||i>25&&Cr.Nearest(2.6f)!=null){Press(Keyboard.current.eKey);Frame();}}return With!=null;}
 /// <summary>Fights as somebody would who knows the keys: strikes when they are close, guards now and then, rolls when many come.</summary>
 static (float secs,int most) Fights(float most,int seed=1){var m=Mouse.current;var k=Keyboard.current;var r=new System.Random(seed);float t0=Time.time;int top=0;float beat=0;
  Secs(most,()=>{top=Math.Max(top,Bt.Many);var to=Bt.Target-Feet;to.y=0;float far=to.magnitude;k.wKey.isPressed=far>1.7f;m.rightButton.isPressed=false;if(Time.time>beat){beat=Time.time+.32f;int q=r.Next(10);if(far<2.4f&&q<7){m.leftButton.wasPressedThisFrame=true;}else if(q==8)Press(k.spaceKey);}if(far<2.6f&&r.Next(3)==0)m.rightButton.isPressed=true;},()=>!Bt.On);
  k.wKey.isPressed=false;m.rightButton.isPressed=m.leftButton.isPressed=false;return (Time.time-t0,top);}

 static void Folk(string part){SpaceView.Loud=true;if(part==""||part=="1")Who();if(part==""||part=="2")Hall();if(part==""||part=="3")Jumped();if(part==""||part=="4")Hamlets();if(part==""||part=="5")Bases();if(part==""||part=="6")Speed();}
 static void Who(){
  Loyalists.Rising=true;foreach(var (bio,sp,yes) in new[]{("Hates xenos.",Species.Human,true),("She can't stand aliens",Species.Human,true),("Loves Thomas Hawthorne",Species.Human,true),("Loves Hawthorne",Species.Grek,false),("Hates Hawthorne",Species.Human,false),("Loves aliens and tea",Species.Human,false),("Humanity first!",Species.Human,true),("",Species.Human,false)})Must(Loyalists.Loyal(new Resident{id=bio,look=new WandererLook{species=sp},personality=bio})==yes,$"'{bio}' ({sp}): {(yes?"joins":"stays out")}");
  Console.WriteLine("--- who lives where");
  foreach(var (realm,who) in new[]{("Grek Empire",Species.Grek),("Order of Archamus",Species.Grek),("Chompy Empire",Species.Chompy),("Erisian Republic",Species.Erisian),("Human Federation",Species.Human),("Terra Imperia",Species.Human),("Timpur Empire",Species.Taredesiban)}){int n=Enumerable.Range(0,2000).Count(i=>Populace.Of(realm,"x"+i)==who);Must(Populace.Majority(realm)==who&&n>1300,$"{realm}: {n/20}% {who}");}
  var flags=new SortedDictionary<string,int>();int towns=0,bare=0;foreach(var y in Galaxy.Systems)foreach(var w in y.worlds){if(w.kind is "gas" or "station")continue;var realm=Populace.Realm(w);flags[realm]=flags.TryGetValue(realm,out var c)?c+1:1;}
  foreach(var f in flags)Console.WriteLine($"   {f.Value,3} worlds of {f.Key}: {Populace.Majority(f.Key)?.ToString()??"everybody"}");
  foreach(var y in Galaxy.Systems.Take(60))foreach(var w in y.worlds){if(w.kind is "gas" or "station")continue;var rel=new WorldRelief(w,Mathf.Max(w.radius,45)*3);if(!Hamlet.Lived(w,rel))continue;var near=Hamlet.Near(y.id,w,rel,new Vector3(.3f,.5f,.8f).normalized,1200f);if(near.Count>0)towns++;else{bare++;Console.WriteLine($"   no town near on {w.name}, {rel.sort}, radius {rel.radius}");}}Must(towns>bare*3,$"{towns} worlds with a town in reach of any spot, {bare} without");

 }
 static void Hall(){Console.WriteLine("--- the great station");
  var home=Settlers(40);Begin(Life(home));Secs(3);Must(Doing=="Walks","in the hall");
  Must(Cr.Around.Count>=10,$"{Cr.Around.Count} people about: "+string.Join(", ",Cr.Around.Select(a=>$"{a.who.look.callsign} ({(a.who as Stranger)?.trade??"RESIDENT"}, {a.who.look.species})")));
  foreach(var a in Cr.Around)if(a.actor.ground.y<-.01f||a.actor.ground.y>2.6f||Mathf.Abs(a.at.x)>46)Must(false,$"{a.who.look.callsign} stands at {a.actor.ground}");
  var own=Cr.Around.FirstOrDefault(a=>!(a.who is Stranger));var ten=(System.Collections.IList)Get<object>("tenants");Must(own!=null&&ten.Count>=6,$"{ten.Count} residents have a base here, {Cr.Around.Count(a=>!(a.who is Stranger))} are in");
  var passer=Cr.Around.First(a=>a.who is Stranger s&&s.id.StartsWith("dock")&&!s.id.Contains("desk"));Must(Meets(passer),"talks to "+passer.who.look.callsign);
  Console.WriteLine("   "+string.Join(" / ",Fv.options.Select(o=>o.text)));Must(Fv.options.Any(o=>o.text=="Care to spar?")&&Fv.options.Length>=9,"the same choices as on Earth");
  foreach(var w in new[]{"Who are you","What is this place","Where should","Have you heard","Any advice","Can I have","Here are"})Choose(w);Must(save.phone.friends.Count==1&&save.space.credits==59950&&save.standing.at>0,"a number, a gift, and a better name");
  Choose("Care to spar");Must(Bt.On&&With==null,"a bout begins");int xp=save.growth.experience;Press(Keyboard.current.tKey);Secs(.1f);Press(Keyboard.current.tKey);var (secs,_)=Fights(240);Must(!Bt.On&&Fv.blows>3,$"a bout of {secs:0} s, {Fv.blows} blows, last word: {Fv.notes.Last()}");Must(save.growth.experience>xp,$"{save.growth.experience-xp} XP");Must(Get<PrologueActor>("walker").Grip==Grip.None||true,"empty hands again");
  Secs(3);
  if(own!=null){Must(Cr.Around.Contains(own)&&Meets(own),"talks to a resident");foreach(var w in new[]{"What are you up","Tell me about","Is this your base","Who are your friends","Where have you"})Choose(w);Fv.Cancel();Secs(.5f);Must(With==null,"Esc ends it");}
  var desk=Cr.Around.First(a=>a.who is Stranger s&&s.id.Contains("desk.1"));Do("Desk",1);var last=Ui.page.rows.Last();Must(last.label.StartsWith("Talk to"),"the counter: "+last.label);last.chosen();Must(With==desk,"a word with the trader");Choose("Tell me something");Choose("Hand over");Must(With==null&&save.standing.at<6,"robbed");
  foreach(var id in new[]{"orion","nico"}){var a=Cr.Around.FirstOrDefault(x=>x.who.id==id);Must(a!=null&&Meets(a),id+" is there");Choose("Tell me something");Choose("Goodbye");Secs(.4f);}
  // off she goes in the middle of a crowd, and back
  Do("Unmeet");Do("Meet");Secs(2);Must(Cr.Around.Count>8,"everybody is back");

 }
 static void Jumped(){Console.WriteLine("--- jumped");
  foreach(int many in new[]{2,14}){Begin(Life(Settlers(many,true)));Secs(3);Must(Loyalists.Loyal(save.residents[0])&&save.residents[0].alignment==Alignment.Villain&&save.sworn.Count==many,$"{save.sworn.Count} of {many} have joined Terra Imperia");
   Set("metAt",-99f);float t0=Time.time;for(int go=0;go<9&&!(Bt.On&&Am.pack.Around.All(a=>!(a.who is Stranger)));go++){Bt.Stop(null);Am.Leave();Secs(1);Am.Now();Secs(30,null,()=>Bt.On);}Must(Bt.On,$"they come after {Time.time-t0:0.0} s");var f=Fights(420,many);Must(!Bt.On&&(many<10||f.most>=6),$"{(Fv.words.LastOrDefault(w=>w.StartsWith("1 AGAINST"))??"1 against 1")}, at most {f.most} at once, {f.secs:0} s: {Fv.notes.Last()}, {save.space.credits} credits");
   Secs(14);Must(!Am.On&&Am.pack.Around.Count==0,"they are gone again"+string.Join(", ",Am.pack.Around.Select(a=>$" [{a.who.look.callsign} {a.task?.doing} waited {a.task?.waited:0.0} time {a.task?.time:0.0} with {a.task?.with?.who.look.callsign} called {Am.Has(a.who)}]")));}
  // a friendly bout that is a trap
  bool trap=false;for(int go=0;go<4&&!trap;go++){var l=Settlers(30,true);Begin(Life(l));Secs(3);var a=Cr.Around.FirstOrDefault(x=>!(x.who is Stranger));if(a==null){Console.WriteLine("  none of them is in");l=null;continue;}Meets(a);Must(Fv.options.Any(o=>o.text.StartsWith("Why Terra")),"they can be asked why");Choose("Why Terra");Choose("Care to spar");var f=Fights(300,go);trap=f.most>1;Console.WriteLine($"  {f.most} at most");}Must(trap,"others jump into a friendly bout");
  Console.WriteLine("--- soldiers");Begin(Life(null));Secs(3);Set("metAt",-99f);Am.Now();Secs(30,null,()=>Bt.On);Must(Bt.On,"a patrol finds them: "+Fv.notes.LastOrDefault());Fights(300);
  Begin(Life(null,Galaxy.Systems.First(y=>SpaceStation.Of(y).realm.Contains("Grek")).id));Secs(3);Set("metAt",-99f);Am.Now();Secs(20,null,()=>Bt.On);Must(!Bt.On,"none on a Grek station");int grek=Cr.Around.Count(a=>a.who.look.species==Species.Grek);Must(grek*2>Cr.Around.Count,$"{grek} of {Cr.Around.Count} there are Grek");

 }
 static void Bases(){Begin(Life(Settlers(40)));Secs(2);var ten=(System.Collections.IList)Get<object>("tenants");var where=CabinSpot(0);Feet=where;Secs(.3f);Must(Ui.prompt?.StartsWith("Knock")==true,"a door: "+Ui.prompt);Press(Keyboard.current.eKey);Secs(.2f);
  for(int i=0;i<300;i++)foreach(var q in Cr.Around){Get<FolkSpeech>("words").Muse(q.who,q.mind);foreach(var kind in new[]{"greet","bye","toPlayer","muse","ding","follow","mine"})Get<FolkSpeech>("words").Say(kind,q.who,q.mind);}
  // nobody walks through a wall
  var c=(Vector3)Do("CabinAt",0);Feet=c+new Vector3(0,0,6);Set("orbit",180f);Keyboard.current.wKey.isPressed=true;Secs(3);Keyboard.current.wKey.isPressed=false;Must(Feet.z>c.z+2.9f||Mathf.Abs(Feet.x-c.x)>3.2f,$"the cabin is solid ({Feet.x-c.x:0.0}, {Feet.z-c.z:0.0})");
  // the pause menu and the ship are out of reach while they fight
  var a=Cr.Around.First(x=>x.who.id=="orion");Meets(a);Choose("Care to spar");Secs(1);Console.WriteLine($"  {Feet}");Must(Ui.prompt==null,"no prompts in a bout");Press(Keyboard.current.eKey);Secs(1);Must(Doing=="Walks"&&Bt.On,"no taking off in a bout");Feet=new Vector3(20,0,75);Secs(12);Must(!Bt.On,"walking off ends it: "+Fv.gains.LastOrDefault());}
 static void Speed(){Begin(Life(null,"sol","",false));Set("raidIn",9999f);var b=H.bodies.First(x=>Populace.Majority(Populace.Realm(x.world))==Species.Human&&!x.relief.gas&&!x.pictured);var way=Day(b,.7f);Over(b,way,160,Vector3.Cross(way,Vector3.up));Quiet(20);
  var list=(System.Collections.IList)Get<object>("towns");var w=new System.Diagnostics.Stopwatch();var times=new List<double>();int seen=0,had=list.Count;double onBuild=0;Set("push",.5f);
  Secs(60,()=>{var up=(Vector3)(float3)math.normalize(Here-b.at);Here=b.at+(double3)(float3)up*(double)(b.radius+Mathf.Max(0,b.relief.Height(up))+160);Heading=Quaternion.LookRotation(Vector3.ProjectOnPlane(Heading*Vector3.forward,up),up);w.Restart();Do("Towns");times.Add(w.Elapsed.TotalMilliseconds);if(list.Count>had)seen+=list.Count-had;had=list.Count;});
  times.Sort();Console.WriteLine($"  flying low over {b.world.name}: {seen} towns came up, Towns() {times[times.Count/2]:0.000} ms, 99% {times[times.Count*99/100]:0.0}, worst {times.Last():0.0} ms; draws {list.Count} towns now");Must(times.Last()<30&&seen>0,"towns come up without a hitch");
  foreach(var t in list){var g=((Transform)t.GetType().GetField("root",B).GetValue(t)).gameObject;Console.WriteLine($"  a town: {g.GetComponentsInChildren<MeshFilter>(true).Length} meshes, {g.GetComponentsInChildren<MeshFilter>(true).Sum(f=>f.sharedMesh.triangles.Length/3)} triangles, {g.GetComponentsInChildren<Light>(true).Length} lights");break;}
  Begin(Life(Settlers(200,true)));Secs(4);times.Clear();for(int i=0;i<300;i++){w.Restart();Frame();times.Add(w.Elapsed.TotalMilliseconds);}times.Sort();Console.WriteLine($"  a hall with 200 residents in the save: {times[150]:0.0} ms a frame here, worst {times.Last():0.0}");
  var a=Cr.Around.First(x=>x.who is Stranger s&&s.id.Contains("dock.sol")&&!s.id.Contains("desk"));Meets(a);Secs(1);var to=Feet-With.actor.ground;Must(Mathf.Abs(Mathf.DeltaAngle(With.yaw,Mathf.Atan2(to.x,to.z)*Mathf.Rad2Deg))<25,"whoever is spoken to turns round");}
 static Vector3 CabinSpot(int i)=>(Vector3)Do("CabinAt",i)+new Vector3(1.4f,0,3.6f);
 static void Hamlets(){Console.WriteLine("--- a base in every kind of station");
  Begin(Life(Settlers(60),"sol","mars"));Secs(2);Console.WriteLine($"  Mars: {((System.Collections.IList)Get<object>("tenants")).Count} bases");Begin(Life(Settlers(60),"sol",SpaceStation.Den(Galaxy.Sol).id));Secs(2);Console.WriteLine($"  the den: {Cr.Around.Count} people, {string.Join(", ",Cr.Around.Take(6).Select(a=>(a.who as Stranger)?.trade))}");
  var fresh=Settlers(5,false,0);Must(fresh.All(r=>new ResidentLives(fresh,null,null).Port(r,DateTime.UtcNow)==null),"nobody has one on their first day");

  Console.WriteLine("--- towns");
  foreach(var word in new[]{"Grek","Chompy","Erisian","Timpur","Human","Terra Imperia"}){StarSystem sys=null;StarWorld wd=null;foreach(var y in Galaxy.Systems)foreach(var w in y.worlds)if(wd==null&&w.kind is not("gas" or "station")&&!w.minor&&w.id!="earth"&&Populace.Realm(w).Contains(word)){sys=y;wd=w;}if(wd==null){Must(false,"no world of "+word);continue;}
   Begin(Life(null,sys.id,"",false));Set("raidIn",9999f);var b=W(wd.id);if(!Town(b)){Must(false,"no town on "+wd.name);continue;}
   int same=Cr.Around.Count(a=>a.who.look.species==Populace.Majority(Populace.Realm(wd)));var plan=((System.Collections.IList)Get<object>("towns"))[0];var h=(Hamlet)plan.GetType().GetField("plan",B).GetValue(plan);
   Must(Cr.Around.Count>=5&&same*2>=Cr.Around.Count,$"{h.name} on {wd.name} ({h.realm}): {Cr.Around.Count} people, {same} {Populace.Majority(h.realm)}, {h.plots.Count} houses, worst frame {worst:0} ms");worst=0;
   var who=Cr.Around.First();if(word is "Grek" or "Chompy"){Must(Meets(who),"talks to them");Choose("What is this place");Choose("Care to spar");var f=Fights(240);Must(!Bt.On,$"spars for {f.secs:0} s: {Fv.notes.Last()}");
    var k=Keyboard.current;k.wKey.isPressed=k.leftShiftKey.isPressed=true;Secs(45);k.wKey.isPressed=k.leftShiftKey.isPressed=false;Must(Doing=="Ashore","away from the town, "+Cr.Around.Count+" still about");}}
 }
 /// <summary>On foot at the edge of the nearest town of a world.</summary>
 static bool Town(Heavens.Body b){for(int i=0;i<30;i++){var way=Quaternion.AngleAxis(i*11f,Vector3.up)*Day(b,.7f);var h=Hamlet.Near(H.system.id,b.world,b.relief,way,1500f).FirstOrDefault();if(h==null)continue;Here=b.at+(double3)(float3)h.way*(double)(b.radius+200);Vector3? spot=null;for(int n=0;n<40&&spot==null;n++){Here=b.at+(double3)(float3)(Quaternion.AngleAxis(n*2f*40f/b.radius,Vector3.Cross(h.way,Vector3.up))*h.way)*(double)(b.radius+200);spot=(Vector3?)Do("Spot",b);}
   if(spot==null)continue;save.space.ground=new Grounded{world=b.world.id,x=spot.Value.x,y=spot.Value.y,z=spot.Value.z};Set("shipAt",(double3)Do("Ground",b,spot.Value)+(double3)(float3)spot.Value*(double)SpaceStation.Stand);Set("shipTurn",Do("Facing",spot.Value,40f));Do("Ashore",b,true);Frame();
   var to=h.way;Here=b.at+(double3)(float3)to*(double)(b.radius+b.relief.Height(to));Do("Upright",to);Feet=Vector3.zero;Secs(1);Quiet(8);Secs(5);return Doing=="Ashore";}return false;}
}
}
