// A game that is loaded goes on exactly where it was saved (Space/SpaceReturns.cs)
using System;using System.Linq;using Unity.Mathematics;using UnityEngine;using UnityEngine.InputSystem;
namespace Nostravector{public static partial class Run3{
 static ExpeditionSave Told_4(string system="sol"){var s=Slept_();s.chapter=4;var q=s.station;q.woken=q.archMet=q.archShown=q.jewelGiven=true;q.nameless=11;q.josiahLight=q.josiahMet=true;s.space.ships.Clear();s.space.ships.Add(new OwnedShip{number=Decks.Jewel});s.space.system=system;s.space.docked=false;return s;}
 /// <summary>Saved, written out, read in and begun again, as from the main menu.</summary>
 static ExpeditionSave Again_(ExpeditionSave s,float wait,Func<bool> until=null){typeof(SpaceDirector).GetMethod("Snapshot",B).Invoke(d,null);var r=JsonUtility.FromJson<ExpeditionSave>(JsonUtility.ToJson(s));Begin(r);Secs(wait,null,until);return r;}
 static void Starts_(ExpeditionSave s){s.place=new Place{scene="Space"};Begin(s);Must(Get<bool>("real"),"a real game");Set("raidIn",9999f);}
 static bool Near_(Vector3 a,Vector3 b,float m)=>(a-b).magnitude<m;static float Turned(float a,float b)=>Mathf.Abs(Mathf.DeltaAngle(a,b));
 static Vector3 World_(){var a=new object[]{Ft};var o=(ValueTuple<Vector3,Vector3,float>)typeof(SpaceDirector).GetMethod("Onto",B).Invoke(d,a);return o.Item2;}
 static float North_(){var up=World_();var w=Quaternion.Inverse(d.transform.rotation)*(Quaternion.Euler(0,Get<float>("facing"),0)*Vector3.forward);return (float)typeof(SpaceDirector).GetMethod("Yaw",B).Invoke(null,new object[]{up,Quaternion.LookRotation(w,up)});}
 static void Returns_(){FrontierView.Loud=SpaceView.Loud=false;
  // in flight, near a world and far from everything
  foreach(var far in new[]{1.4f,9f}){var s=Told_4();Starts_(s);Secs(1);var m=W("mars");Before(m,far,.6f);Heading=Quaternion.Euler(17,133,-21);Set("push",.8f);Set("speed",60f);Secs(1.5f);var rel=Here-m.at;var h=Heading;s.works.clock+=70000;Again_(s,.05f);m=W("mars");
   double off=math.length((Here-m.at)-rel);float a=Quaternion.Angle(h,Heading);Must(Doing=="Flies"&&off<60&&a<4,$"in flight, {far} radii from Mars: {off:0} m and {a:0.0} degrees off");Secs(3);off=math.length((Here-m.at)-rel);Must(off<80,$"and she stays there: {off:0} m");}
  // over the Earth, which has gone on round the sun meanwhile
  {var s=Told_4();s.works.clock=5000;Starts_(s);Secs(1);var e=W("earth");Before(e,1.3f,.4f);var was=e.at;var rel=Here-e.at;Secs(.5f);s.works.clock+=900;Again_(s,.05f);e=W("earth");Must(math.length(e.at-was)>1000&&math.length((Here-e.at)-rel)<60,$"over the Earth, which has moved {math.length(e.at-was):0} m: {math.length((Here-e.at)-rel):0} m off");}
  // another system, and a jump that is not finished
  {var s=Told_4("malana");Starts_(s);Secs(1);var p=H.ports[0];Here=p.at+new double3(2500,900,-4100);Heading=Quaternion.Euler(3,40,0);Still();Secs(.5f);var at=Here;s=Again_(s,.05f);Must(math.length(Here-at)<60,"by Archiostal from outside");s.space.system="sol";var r=JsonUtility.FromJson<ExpeditionSave>(JsonUtility.ToJson(s));Begin(r);Secs(.1f);Must(math.length(Here-H.stationAt)<4500,"in another system than was noted she begins by the station");}
  // in a hall: the gardens, the desks and below
  foreach(var (sys,to) in new[]{("malana",new Vector3(20,2.4f,-120)),("malana",new Vector3(-12,2.4f,-49)),("sol",new Vector3(14,0,20)),("malana",Precincts.Below+new Vector3(4,2.4f,-20))}){var s=Told_4(sys);s.space.docked=true;Starts_(s);Secs(1);Set("feet",to);Secs(.6f);Set("facing",77f);Set("orbit",40f);Secs(.4f);var at=Ft;float f=Get<float>("facing"),o=Get<float>("orbit");Again_(s,.3f);Must(Doing=="Walks"&&Near_(at,Ft,.4f)&&Turned(f,Get<float>("facing"))<3&&Turned(o,Get<float>("orbit"))<3,$"in the hall of {sys} at {at}: {(at-Ft).magnitude:0.00} m off");}
  // on a world, far from the ship
  {var s=Told_4("steca");var m=Metropolis.On("aridaxx");var w=m.At(m.Pad);s.space.ground=new Grounded{world="aridaxx",x=w.x,y=w.y,z=w.z};Starts_(s);Secs(20,null,()=>Doing=="Ashore");Secs(1);Set("feet",Ft+new Vector3(140,0,-90));Secs(1);Set("facing",200f);Set("orbit",150f);Secs(.4f);var way=World_();float n=North_(),o=Turned(Get<float>("facing"),Get<float>("orbit"));float ship=(float)math.length(Get<double3>("shipAt")-Here);
   s=Again_(s,20,()=>Doing=="Ashore");Secs(.3f);float gone=Vector3.Angle(way,World_())*Mathf.Deg2Rad*W("aridaxx").radius;Must(Doing=="Ashore"&&gone<1.5f&&Turned(n,North_())<3&&Mathf.Abs(Turned(Get<float>("facing"),Get<float>("orbit"))-o)<3,$"on Aridaxx, 166 m from the ship: {gone:0.00} m and {Turned(n,North_()):0.0} degrees off");
   float now=((Vector3)(float3)(Get<double3>("shipAt")-Here)-Quaternion.Inverse(d.transform.rotation)*Ft).magnitude;Must(now>120&&now<200,$"and the ship stands where she stood, {now:0} m away");
   // saved again without a step, and again
   for(int i=0;i<3;i++){s=Again_(s,20,()=>Doing=="Ashore");Secs(.5f);}gone=Vector3.Angle(way,World_())*Mathf.Deg2Rad*W("aridaxx").radius;Must(gone<2,$"after three more times {gone:0.00} m off");}
  // aboard, in space and in a station
  foreach(bool docked in new[]{false,true}){var s=Told_4();s.space.docked=docked;Starts_(s);Secs(1);if(!docked){Before(W("mars"),3,.5f);Secs(.3f);}var out_=Here;d.StartCoroutine((System.Collections.IEnumerator)Call("Boards",2,"lift"));Secs(6,null,()=>Doing=="Walks"&&Dk!=null);Secs(.5f);var pl=Dk[2].places.OrderByDescending(q=>(q.at-Dk.landing).magnitude).First();Set("feet",Dk.Inside(2,new Vector3(pl.at.x,0,pl.at.y),.4f));Set("facing",31f);Secs(.5f);var at=Ft;float f=Get<float>("facing");
   s=Again_(s,12,()=>Doing=="Walks"&&Dk!=null);Secs(.3f);Must(Dk!=null&&On_==2&&Near_(at,Ft,.5f)&&Turned(f,Get<float>("facing"))<3,$"aboard, {(docked?"in a station":"in space")}, by the {pl.name}: {(at-Ft).magnitude:0.00} m off");if(!docked)Must(math.length(Here-out_)<60,"and the ship is where she was");}
  // in the mountain, on the third floor, and on the Cygnus
  {var s=Told();s.station.climbed=2;s.station.khazglar=false;var g=Olympus.At(Olympus.Pad);s.space.system="sol";s.space.docked=false;s.space.ground=new Grounded{world="mars",x=g.x,y=g.y,z=g.z,yaw=180};Starts_(s);Secs(20,null,()=>Doing=="Ashore");Secs(1);d.StartCoroutine((System.Collections.IEnumerator)Call("Mounts",3,false));Secs(8,null,()=>Doing=="Walks"&&Get<Cavern>("cave")!=null);Secs(.3f);var c=Get<Cavern>("cave");var at=c.Inside(Vector3.Lerp(c.down,c.up,.4f),.5f);Set("feet",at);Secs(.4f);at=Ft;
   s=Again_(s,30,()=>Doing=="Walks"&&Get<Cavern>("cave")!=null);Secs(.3f);c=Get<Cavern>("cave");Must(c!=null&&c.floor==3&&Near_(at,Ft,1.5f),$"on floor {c?.floor} of Olympus Mons: {(at-Ft).magnitude:0.00} m off");}
  // whoever comes from the Earth, or out of a film, does not go back there
  {var s=Told_4();Starts_(s);Secs(1);Before(W("mars"),2,.5f);Secs(.5f);typeof(SpaceDirector).GetMethod("Snapshot",B).Invoke(d,null);var r=JsonUtility.FromJson<ExpeditionSave>(JsonUtility.ToJson(s));SpaceDirector.FromEarth=true;Begin(r);Secs(.1f);Must(math.length(Here-W("earth").at)<W("earth").radius*1.5,"off the Earth she begins over the Earth");d.StartCoroutine((System.Collections.IEnumerator)Call("To","Nightmare",false));Secs(3);Must(r.space.course.at==""&&r.space.stood.at=="","another scene forgets it");}
  // an older save knows nothing of it
  {var s=Told_4();s.space.stood=null;s.space.course=null;Starts_(s);Secs(.2f);Must(Doing=="Flies"&&math.length(Here-H.stationAt)<4500,"an older save begins as before");}
 }
}}
