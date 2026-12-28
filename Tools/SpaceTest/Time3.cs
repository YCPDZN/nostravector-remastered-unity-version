using System;using System.Linq;using System.Reflection;using System.Diagnostics;using Unity.Mathematics;using UnityEngine;using UnityEngine.InputSystem;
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
}}
