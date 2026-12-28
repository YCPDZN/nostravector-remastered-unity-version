using System;using System.Linq;using System.Reflection;using System.Diagnostics;using Unity.Mathematics;using UnityEngine;
namespace Nostravector{
public static partial class Run3{
 /// <summary>How long it takes until somebody flies: time [system]</summary>
 static void Time_(string[] a){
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
}}
