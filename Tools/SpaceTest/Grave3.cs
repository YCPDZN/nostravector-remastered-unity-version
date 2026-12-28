// Josiah Williams II at his father's grave: the real scene (Ferry/Graveside.cs) and the real churchyard, on a flat field, with stand-ins for the rest of Escape
using System;using System.Collections;using System.Collections.Generic;using System.IO;using System.Linq;using Unity.Mathematics;using UnityEngine;using UnityEngine.InputSystem;
namespace Nostravector{
public class Pal{public bool Absent;public string joined="";public Vector3 at;public void Join(string id,Vector3 a,float y){joined+=id;at=a;}}
public class Site_{public bool Building;public void ToggleBuilding()=>Building=false;}
public class Walker_{public Vector3 at;public float heading;public PrologueActor actor;public void Put(Vector3 a,float h){at=actor.ground=a;heading=actor.yaw=h;}}
public partial class Escape:MonoBehaviour{
 public ExpeditionSave save;public FrontierView ui=new FrontierView(null,0);public Pal party=new();Site_ camp=new();public Walker_ player=new();public SpeciesCatalog catalog;StationProgress Told=>save.station;public Coroutine playing;public bool Quiet,Mine,skipped,speaking,letter;string speaker;
 public Action Changed;public Action<string,string> Tell;public (Vector3 eye,Vector3 focus,float angle)? Shot;readonly Dictionary<string,PrologueActor> cast=new();bool Avenging=>false;const double Abroad=40000;public double off=0;public float Quick=1;
 public List<string> lines=new();public List<(Vector3 eye,Vector3 focus,float angle,string text)> shots=new();
 PrologueActor Extra(string w)=>cast.TryGetValue(w,out var b)?b:null;double Off(SightView v)=>off;bool Standing(SightView v)=>v.root!=null;Vector3 On(Vector3 p){p.y=0;return p;}
 static Vector2 Flat(Vector3 p)=>new Vector2(p.x,p.z);static float Smooth(float u)=>Mathf.SmoothStep(0,1,u);static float Look(Vector3 a,Vector3 b)=>Mathf.Atan2(b.x-a.x,b.z-a.z)*Mathf.Rad2Deg;
 bool Near(Vector3 p,float w)=>(Flat(p)-Flat(player.at)).sqrMagnitude<w*w;void Leaves(string w){Destroy(cast[w].gameObject);cast.Remove(w);}
 static void Arms_(PrologueActor who,float raise,float side,float bend,float much=1f){who.leftArm=(new Vector3(-raise,0,-side),new Vector3(-bend,0,0),much);who.rightArm=(new Vector3(-raise,0,side),new Vector3(-bend,0,0),much);}
 static void Fresh(PrologueActor who){who.Wield(null);who.Calm();}void Sheathe(){}void Film(bool on){letter=on;if(!on)Shot=null;}
 void Pose(Vector3 a,float h){player.at=player.actor.ground=a;player.heading=player.actor.yaw=h;}
 void Film(Vector3 eye,Vector3 focus,float angle){eye.y=Mathf.Max(eye.y,.25f);Shot=(eye,focus,angle);}void Mind(){}
 void Over(PrologueActor speaker,PrologueActor listener,float side,float angle=32f,float near=1.15f){Vector3 s=speaker.Head.position+new Vector3(0,.03f,0),l=listener.Head.position;var line=s-l;line.y*=.4f;line.Normalize();var right=Vector3.Cross(Vector3.up,line)*side;float size=1;Shot=(l-line*near*size+right*.6f*size+new Vector3(0,.1f,0),s-right*.1f,angle);}
 IEnumerator Say(string who,string text,string file){lines.Add(text);if(!File.Exists("../../Assets/Nostravector/Resources"+file+".mp3"))throw new Exception("no recording "+file);speaking=true;speaker=who;yield return null;for(float t=0;t<text.Length*.058f*Quick&&!skipped;t+=Time.deltaTime)yield return null;speaking=false;yield return null;}
 IEnumerator Line(string who,string text,string file,Action<float> each){var line=StartCoroutine(Say(who,text,file));for(float t=0;t==0||speaking;t+=Time.deltaTime){each(t);if(Shot is (Vector3 e,Vector3 f,float a)&&t>1.2f&&(shots.Count==0||shots[^1].text!=text))shots.Add((e,f,a,text));yield return null;}yield return line;}
 void Ends(Vector3 at,float h){Mine=false;player.Put(at,h);party.Absent=Quiet=false;Film(false);playing=null;}
 public void Begin_(){graves=new SightView{root=transform,at=new Vector3(0,0,0)};player.actor=PrologueActor.Cast("Wanderer",new WandererLook{species=Species.Human},catalog,transform);player.actor.pace=0;player.Put(new Vector3(-4,0,-26),0);}
 public void Update(){GraveTick();player.actor.pace=0;player.actor.Pose(Time.deltaTime);}
 public string goal=>GraveGoal;public string offer=>GraveOffer;public (Vector3 at,string name)? mark=>GraveMark;public void Use(){if(GraveOffer!=null)playing=StartCoroutine(AtHisSide());}public PrologueActor him=>Mourner;}
public static partial class Run3{
 static Escape Grave__(){World.all.Clear();d=null;cam=new GameObject("Cam").AddComponent<Camera>();Camera.main=cam;key=new GameObject("Key").AddComponent<Light>();key.type=LightType.Directional;key.color=new Color(1f,.95f,.86f);key.intensity=1.5f;key.transform.rotation=Quaternion.Euler(36,25,0);
  var s=new ExpeditionSave();s.chapter=4;s.station.timeSkip=s.station.woken=s.station.archMet=s.station.archShown=true;save=s;var e=new GameObject("Way").AddComponent<Escape>();e.save=s;e.catalog=Dolls.Catalog();e.Begin_();return e;}
 static void Runs(float s,Func<bool> until=null){for(float t=0;t<s;t+=Dt){Time.frameCount++;Time.time+=Dt;Time.unscaledTime+=Dt;Time.deltaTime=Dt;foreach(var g in World.all.ToArray()){if(g.dead||!g.activeInHierarchy)continue;foreach(var c in g.comps.ToArray())if(c is MonoBehaviour m&&!m.dead){m.Call("Update");m.Pump();}}if(until!=null&&until())return;}}
 static Mason Yard__(bool taken){Churchyard.Taken=taken;return Mason.For(Sights.Get("churchyard"),false,new float[Mason.Side*Mason.Side]);}
 static void Grave_(){
  Mason was=Yard__(false),now=Yard__(true);Must(now.solids.All.Count>was.solids.All.Count,$"the stone is only there after the two years: {was.solids.All.Count} and {now.solids.All.Count} solid things");
  bool Holds(float x,float z)=>now.solids.Holds(new Vector3(x,.7f,z),.35f);
  // Whether one can walk from the road through the gate to him, and nothing stands where they stand
  Must(!Holds(Churchyard.Son.x,Churchyard.Son.y)&&!Holds(Churchyard.Son.x-1.35f,Churchyard.Son.y-.35f),"room for both of them");Must(!Holds(-9.5f,-21),"room for the teleporter");
  var seen=new HashSet<(int,int)>();var todo=new Queue<(int,int)>();todo.Enqueue((-16,-120));while(todo.Count>0){var (a,b)=todo.Dequeue();if(Math.Abs(a)>200||Math.Abs(b)>200||!seen.Add((a,b))||Holds(a*.25f,b*.25f))continue;foreach(var (x,z) in new[]{(1,0),(-1,0),(0,1),(0,-1)})todo.Enqueue((a+x,b+z));}
  Must(seen.Contains((48,1)),"a way in from the road to his side");Must(Holds(0,-17)&&!Holds(-4,-17),"the wall is shut and the gate is open");
  var e=Grave__();var st=e.save.station;Runs(1);Must(e.goal==null&&e.him==null&&e.offer==null,"nobody there before Archamus has given them his ship");
  st.jewelGiven=true;e.off=90000;Runs(.5f);Must(e.goal.Contains("outside New London")&&e.mark==null&&e.him!=null==false||e.him==null,"far away: "+e.goal);
  e.off=20;Runs(.5f);Must(e.him!=null&&e.goal.Contains("Find Josiah")&&e.mark?.name=="JOSIAH WILLIAMS II","there: "+e.goal);Must(e.offer==null,"too far to talk");Must(e.him.headPitch>25,"his head is down");
  e.player.Put(new Vector3(12,0,-1),0);Runs(2);Must(e.offer!=null&&e.him.headPitch<24,"he hears them come: "+e.offer);
  e.Use();Runs(200,()=>e.ui.options.Length>0);Must(e.lines.Count==9&&st.josiahMet,$"nine lines, {e.shots.Count} pictures");Must(e.party.Absent&&e.Mine&&e.letter==true,"it is theirs alone");
  e.ui.options[0].chosen();Runs(60,()=>e.playing==null);Must(e.lines.Count==12&&!st.josiahLight&&e.party.joined=="","he sends whoever has questions away");Must(!e.party.Absent&&!e.Mine&&!e.letter,"and they can walk on");Runs(2);Must(e.goal.StartsWith("Bring")&&e.him.headPitch>18&&e.offer!=null,"still to do: "+e.goal);
  e.Use();Runs(60,()=>e.ui.options.Length>0);Must(e.lines.Count==13,"the second time he says one thing");e.ui.options[1].chosen();Runs(200,()=>e.playing==null);Must(e.lines.Count==26&&st.josiahLight&&e.party.joined=="josiah2","thirteen lines, and he comes along");Runs(1);Must(e.him==null&&e.goal==null&&e.mark==null,"nobody at the grave any more");Must((e.party.at-new Vector3(Churchyard.Son.x,0,Churchyard.Son.y)).magnitude<.1f,"he sets off from where he stood");
  // skipped
  e=Grave__();e.save.station.jewelGiven=true;e.player.Put(new Vector3(12,0,-1),0);Runs(.5f);e.Use();Runs(1);e.skipped=true;Runs(5,()=>e.ui.options.Length>0);Must(e.ui.options.Length==2&&e.save.station.josiahMet,"skipping ends at the choice");e.ui.options[1].chosen();Runs(1);e.skipped=true;Runs(5,()=>e.playing==null);Must(e.save.station.josiahLight&&e.party.joined=="josiah2","and he comes along all the same");
  Must(Levels.Lived(new Growth(),e.save.station)>=450,"it teaches them something");
  // the way there
  SpaceView.Loud=false;var s=Hunted_(1);s.station.orionGone=false;SpaceDirector.FromEarth=true;Begin(s);Secs(2);Must(Goal_.StartsWith("Find Josiah")&&Goal_.Contains("New London"),"goal: "+Goal_);
  var way=(Vector3)typeof(SpaceDirector).GetProperty("BeforeTheYard",B).GetValue(null);var (la,lo)=HomeWorld.Place(way);Must(Math.Abs(la-51.52)<.02&&Math.Abs(lo+.48)<.02,$"the road is at {la:0.000} {lo:0.000}");Over(W("earth"),way,300,Vector3.up);Set("push",0f);Secs(1);Must(Ui.prompt?.Contains("Josiah")==true,"offer: "+Ui.prompt);
  UnityEngine.SceneManagement.SceneManager.loaded=null;Press(Keyboard.current.eKey);Secs(20,null,()=>UnityEngine.SceneManagement.SceneManager.loaded!=null);Must(UnityEngine.SceneManagement.SceneManager.loaded=="Antarctica"&&Math.Abs(s.place.latitude-la)<.001,"down on the road past it");
  s=Hunted_(1);s.space.system=Galaxy.Near(Galaxy.Sol,1).First().id;Begin(s);Secs(2);Must(Goal_.StartsWith("Jump to Sol")&&Goal_.Contains("Orion Mascar"),"elsewhere, with the side quest below it: "+Goal_.Replace("\n"," | "));
  s=Hunted_(1);s.station.orionGone=false;s.station.josiahMet=s.station.josiahLight=true;SpaceDirector.FromEarth=true;Begin(s);Secs(2);Must(Goal_.Contains("first world of the Catharsis"),"afterwards: "+Goal_);Over(W("earth"),way,300,Vector3.up);Set("push",0f);Secs(1);Must(Ui.prompt=="Land in New London","the city is on offer again: "+Ui.prompt);
 }
 static void Yard_(string which){Dolls.Seen=true;var e=Grave__();var m=Yard__(true);Shown.Under(new GameObject("Yard").transform,m.pen,"Yard",false);var g=new Pen();g.Paint(new Color(.27f,.36f,.17f)).Box(0,-.05f,0,400,.1f,400);Shown.Under(new GameObject("Grass").transform,g,"Grass",false);
  var dome=new Pen();dome.Shine(new Color(.50f,.60f,.72f));for(int i=0;i<24;i++){float a=i*Mathf.PI/12,b=(i+1)*Mathf.PI/12;Vector3 P(float w,float y)=>new Vector3(Mathf.Cos(w)*190,y,Mathf.Sin(w)*190);dome.Quad(P(a,-2),P(b,-2),P(b,160),P(a,160));dome.Quad(P(a,160),P(b,160),P(b,-2),P(a,-2));}Shown.Under(new GameObject("Air").transform,dome,"Air",false);cam.nearClipPlane=.05f;cam.farClipPlane=900;e.save.station.jewelGiven=true;void See(Vector3 a,Vector3 b,float f){cam.transform.SetPositionAndRotation(a,Quaternion.LookRotation(b-a));cam.fieldOfView=f;}
  if(which=="road"){Runs(1);See(new Vector3(-9,3.2f,-36),new Vector3(1,2.5f,0),50);return;}if(which=="above"){Runs(1);See(new Vector3(26,17,-32),new Vector3(0,0,0),48);return;}
  if(which=="walk"){e.player.Put(new Vector3(9.5f,0,-3.5f),40);Runs(1);See(new Vector3(8.2f,2.1f,-6.4f),new Vector3(12.8f,1,2),50);return;}if(which=="stone"){Runs(1);See(new Vector3(13.2f,.85f,1.75f),new Vector3(13,.68f,3.2f),36);return;}
  int n=int.Parse(which);e.player.Put(new Vector3(12,0,-1),0);Runs(1);e.Use();for(int i=0;i<400&&e.shots.Count<=n;i++){Runs(.5f,()=>e.shots.Count>n);if(e.ui.options.Length>0&&e.shots.Count<=n){var o=e.ui.options;e.ui.options=Array.Empty<(string,Action)>();o[1].chosen();}}var s=e.shots[n];See(s.eye,s.focus,s.angle);Console.WriteLine(s.text);}
}}
