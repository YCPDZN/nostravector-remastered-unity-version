using System;using System.Linq;using System.Collections;using System.Collections.Generic;using UnityEngine;using UnityEngine.InputSystem;using Unity.Mathematics;
// sim3.dll loss: Sol is free; five jumps, what comes aboard, the pod, and where it comes down (SpaceNostra.cs).
namespace Nostravector{
public static partial class Run3{
static float Most_()=>Convert.ToSingle((typeof(SpaceDirector).GetProperty("MostVigour",B)?.GetValue(d))??typeof(SpaceDirector).GetField("MostVigour",B)?.GetValue(null)??100f);
static void Loss_(string[] a){SpaceView.Loud=true;var k=Keyboard.current;Application.Streams=true;UnityEngine.SceneManagement.SceneManager.loaded=null;NightmareFile.Written=true;
 var s=Freed_();var t=s.station;t.warCalled=t.fractured=t.noxImperia=t.noxAllied=t.robotsAlong=t.alexiaBeaten=t.erisFree=t.hawthorneDown=t.hawthorneBeaten=t.solFree=true;foreach(var w in new[]{"eris.free","nox.rises","war"})s.growth.told.Add(w);s.space.ships.Add(new OwnedShip{number=9});s.space.cells=40;s.space.system="sol";s.space.ground=new Grounded();
 Begin(s);Secs(3);Must(Goal_.StartsWith("Explore the galaxy: jump to other stars"),"goal: "+Goal_);int crew=s.party.Count;
 var home=Galaxy.Get("sol");var near=Galaxy.Systems.Where(x=>x!=home).OrderBy(x=>Galaxy.Distance(home,x)).Take(6).ToList();
 for(int i=0;i<5;i++){d.StartCoroutine((IEnumerator)Call("Jump",near[i]));Secs(12,null,()=>Doing=="Flies"&&s.space.system==near[i].id);Secs(i<4?2:.5f);Must(t.warps==i+1,$"   jump {i+1} to {near[i].name}: {t.warps}, {Goal_}");}
 Ui.noticed.Clear();Secs(40,null,()=>Get<Decks>("decks")!=null&&Doing=="Walks");Must(Get<Decks>("decks")!=null&&Get<bool>("sealed_"),"aboard: "+Goal_);Secs(8,null,()=>Get<PrologueActor>("intruder")!=null);var it=Get<PrologueActor>("intruder");Must(it!=null,"something is there, told: "+string.Join(" | ",Ui.noticed));
 Must(Get<IList>("hands_").Cast<object>().All(h=>Of__<int>(h,"deck")!=1),$"{Get<IList>("hands_").Count} of the crew, all below");
 // run about, strike, and be struck
 var r=new System.Random(4);float t0=Time.time,least=1,near_=99,wall=0;int hits=0;var dk=Get<Decks>("decks");Secs(100,()=>{if(Get<PrologueActor>("intruder")==null)return;float v=Get<float>("vigour")/Most_();least=Math.Min(least,v);var g=it.ground;near_=Math.Min(near_,(g-Ft).magnitude);wall=Math.Max(wall,(dk.Inside(1,g,.45f)-g).magnitude);Free();var way=Ft-g;Set("orbit",Ang(-way));if(r.NextDouble()<.06){Mouse.current.leftButton.wasPressedThisFrame=true;hits++;}if((int)(Time.time*.6f)%3==0)k.wKey.isPressed=true;},()=>Get<bool>("given"));Free();
 Must(Get<bool>("given"),$"it has them after {Time.time-t0:0} s, down to {least:0.00}, {hits} blows, as near as {near_:0.0} m");Must(least>0&&wall<.05f,$"it never kills, and walks through no wall ({wall:0.00})");Must(Ui.prompt==null,"nothing to press meanwhile: "+Ui.prompt);
 Secs(60,null,()=>t.nostraLost);Must(t.nostraLost&&s.chapter==4&&s.party.Count==0&&t.parted.Count==crew,$"chapter {s.chapter}, {t.parted.Count} of {crew} are gone");Must(s.space.ships.Any(x=>x.number==Decks.Pod)&&s.space.ships.All(x=>x.number!=0)&&s.space.ships.Any(x=>x.number==9),"ships: "+string.Join(", ",s.space.ships.Select(x=>ShipDesign.Of(x.number).name)));
 Secs(20,null,()=>UnityEngine.SceneManagement.SceneManager.loaded!=null);Film_("Betrayal",1);
 t.betrayed=true;Begin(s);Ui.noticed.Clear();Secs(12);Must(Goal_=="Survive: find somewhere to land","goal: "+Goal_+" | "+string.Join(" | ",Ui.noticed));Must(s.space.ships.All(x=>x.number!=0),"and she does not come back");
 // to the station: nobody opens
 Here=Get<Heavens>("heavens").stationAt+new double3(0,0,900);Set("speed",0f);Secs(1);Must(Ui.prompt==null||!Ui.prompt.Contains("Dock")&&!Ui.prompt.Contains("Walk"),"at the station: "+Ui.prompt);
 Heavens.Body b=null;foreach(var sys in near){s.space.system=sys.id;s.space.ground=new Grounded();Begin(s);Secs(1);b=Get<Heavens>("heavens").bodies.FirstOrDefault(x=>!x.relief.gas&&!x.pictured&&!x.relief.wet);if(b!=null)break;}
 Must(b!=null,"somewhere to land: "+b?.world.name);for(int i=0;i<40&&Ui.prompt?.StartsWith("Land on")!=true;i++){Over(b,new Vector3(MathF.Cos(i),MathF.Sin(i*1.7f),MathF.Sin(i*.6f)).normalized,120,Vector3.up);Secs(.6f,()=>Set("speed",2f));}Must(Ui.prompt?.StartsWith("Land on")==true,"   "+Ui.prompt);Press(k.eKey);Frame();
 UnityEngine.SceneManagement.SceneManager.loaded=null;Secs(40,null,()=>UnityEngine.SceneManagement.SceneManager.loaded!=null);Film_("Landfall",1);
 t.landfall=true;UnityEngine.SceneManagement.SceneManager.loaded=null;Begin(s);Secs(40,null,()=>UnityEngine.SceneManagement.SceneManager.loaded!=null);Film_("Slept",1);Must(!t.timeSkip,"and not before it has been seen");
 t.timeSkip=true;UnityEngine.SceneManagement.SceneManager.loaded=null;Begin(s);Secs(8);Must(Doing=="Walks"&&t.timeSkip&&s.space.system=="malana"&&Get<object>("waking")!=null,$"and then they wake on Archiostal: {Doing}");Must(!Get<bool>("sealed_")&&Ui.prompt?.Contains("aboard")!=true,"prompt: "+Ui.prompt);
 if(typeof(SpaceDirector).GetMethod("Rehearses",B)!=null)foreach(var at in new[]{"jump","aboard","pod","adrift"}){Begin(Rich());Secs(1);Call("Rehearses","loss"+at);Secs(at=="aboard"?16:at=="pod"?20:4);Must(at switch{"aboard"=>Get<PrologueActor>("intruder")!=null,_=>Doing=="Flies"},$"preview {at}: {Doing}, {Goal_}");}
}
}}
