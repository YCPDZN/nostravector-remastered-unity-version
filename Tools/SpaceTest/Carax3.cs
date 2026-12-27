using System;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEngine.InputSystem;using Unity.Mathematics;
// sim3.dll carax: Carax ore lies on Carax and nowhere else, and a lunar pickaxe breaks it.
namespace Nostravector{
public static partial class Run3{
static void Carax_(){var s=Rich();s.station.joined=true;s.space.system="sgra";s.belongings.Add("pick.diamond",1);Begin(s);var b=W("carax");Console.WriteLine($"  {b.world.name}: {b.radius:0} m, {b.relief.sort}, air {b.relief.air}, wet {b.relief.wet}, high {b.relief.high}, pictured {b.pictured}, gas {b.relief.gas}");
 var found=new Dictionary<string,int>();WorldLand.Deposit best=null;double bestw=-9;
 for(int seed=1;seed<3;seed++){Begin(s);b=W("carax");if(!Land("sgra",b,seed,.6f)){Console.WriteLine("no landing");continue;}{var t0=System.Diagnostics.Stopwatch.StartNew();while(t0.ElapsedMilliseconds<9000){Calm_();Frame();System.Threading.Thread.Sleep(8);}}Console.WriteLine($"tiles {b.land.Tiles}");var l=new List<WorldLand.Deposit>();b.land.Lying((Vector3)(float3)Fw.DirectionAt(Ft),400,l);foreach(var d in l){found[d.id]=found.GetValueOrDefault(d.id)+1;if(d.id!="carax")continue;var n=b.relief.Normal(d.way,6);double flat=Vector3.Dot(n,d.way),sun=Vector3.Dot((Vector3)(float3)math.normalize(-b.at),d.way);bool lv=(bool)typeof(SpaceDirector).GetMethod("Level",B).Invoke(null,new object[]{b,d.way});Console.WriteLine($"   carax at {d.way.x:0.000000}f, {d.way.y:0.000000}f, {d.way.z:0.000000}f many {d.many} flat {flat:0.000} sun {sun:0.00} level {lv} high {b.relief.Height(d.way):0.0}");}}
 Must(found.GetValueOrDefault("carax")>0,"ore on Carax: "+string.Join(", ",found.OrderByDescending(p=>p.Value).Select(p=>p.Key+" "+p.Value)));

 // The scene of it, as the editor plays it
 {s=Rich();s.station.joined=true;Begin(s);Call("Cast");Call("Arrive",false);int n=0;bool rolls=false,done=false;var log=new List<string>();float t1=Time.time;Vector3 was=default;float low=9;
  for(int i=0;i<9000&&!done;i++){Frame();System.Threading.Thread.Sleep(rolls?0:6);rolls|=cam.fieldOfView==42;done=rolls&&!Get<bool>("films");if(rolls){n++;var e=cam.transform.position;low=Math.Min(low,e.y-Fw.Height(e.x,e.z));if(n%30==1)Console.WriteLine($"   {n/60f:0.0}s eye {e} fov {cam.fieldOfView:0} feet {Ft} hand {Cp.InHand}");}}
  Must(done&&save.belongings.Count("carax")>=2,$"played in {n/60f:0} s: {save.belongings.Count("carax")} Carax ore in the bag, the camera at least {low:0.0} m up");}
}}}
