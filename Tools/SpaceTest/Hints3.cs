using System;using System.Linq;using UnityEngine;using UnityEngine.InputSystem;using Unity.Mathematics;
// sim3.dll hints: the screen of Earth in space: the corner, the compass, the keys and the map, and how warm it is on every world.
namespace Nostravector{
public static partial class Run3{
static string Corner()=>$"{Fk.place} / {Fk.hour} / {Fk.where} / {Fk.goal} / {Fk.purse}";
static void Hints_(){SpaceView.Loud=FrontierView.Loud=false;Fair=true;var k=Keyboard.current;var s=Rich();s.station.joined=true;s.space.system="sol";s.space.docked=true;s.space.port="sol";Begin(s);Secs(3);Calm_();
 Must(!Fk.covered&&!Fk.flies&&Fk.place.Length>0&&Fk.purse.Contains("credits")&&Ui.keys==null,"in a station: "+Corner());
 s.space.docked=false;s.space.ground=new Grounded();Begin(s);Secs(3);Must(Doing=="Flies"&&Fk.flies&&!Fk.covered&&Ui.keys!=null&&Ui.keys.Any(q=>q.what=="Pulse drive"),$"in flight: "+Corner());
 Hit(k.mKey);Frame();Must(Ui.MapOpen&&Fk.covered&&Ui.keys==null,"the galaxy covers it");Hit(k.mKey);Frame();
 foreach(var id in new[]{"mercury","venus","moon","mars","titan","europa","pluto","phobos"}){var b=H.bodies.FirstOrDefault(q=>q.world.id==id);if(b==null)continue;s.space.ground=new Grounded();Begin(s);b=W(id);if(!Land("sol",b,5)){Console.WriteLine("  no landing on "+id);continue;}Secs(1.2f);Calm_();Must(Fk.where.Contains("°C")&&Fk.where.Contains(" m ")&&Fk.goal.Contains("ship"),Corner());}
 {s.space.ground=new Grounded();Begin(s);Land("sol",W("mars"),5);Secs(1.5f);Calm_();Must(Fk.toShip==null,"no mark for a ship one stands beside");Out_(60);Secs(1);Must(Fk.toShip!=null,"and one from further away");
  // Round the world the sun stands elsewhere
  double h1=double.Parse(Fk.hour);Must(h1>=0&&h1<24,"it is "+Fk.hour+" o'clock");
  Hit(k.mKey);Secs(.5f);Must(Fk.MapOpen&&!Ui.MapOpen&&Fk.spots.Any(q=>q.style=="you")&&Fk.spots.Any(q=>q.name.Length>0&&q.style==""),$"M opens the map of Mars with {Fk.spots.Count} spots: "+string.Join(", ",Fk.spots.Take(8).Select(q=>q.name+"["+q.style+"]"))+" -- "+Fk.mapNote);
  var f=Ft;k.wKey.isPressed=true;Secs(1);k.wKey.isPressed=false;Must((Ft-f).magnitude<.6f,"nobody walks behind it");Fk.Toggle(6);Secs(1.5f);Must(Fk.mapNote.Contains("km across"),"nearby: "+Fk.mapNote+" "+string.Join(", ",Fk.spots.Where(q=>q.style=="city").Select(q=>q.name)));
  Hit(k.mKey);Frame();Must(!Fk.MapOpen&&Ui.MapOpen,"M again is the galaxy");Hit(k.mKey);Frame();Must(!Ui.MapOpen,"and closes it");Secs(.3f);Hit(k.mKey);Secs(.2f);Fk.Toggle(6);Hit(k.escapeKey);Frame();Must(!Fk.MapOpen&&!Get<PauseMenu>("pause").Open,"Esc closes it, and nothing else");Secs(.4f);
  int x=Fk.grown;Call("Teach",50f);Frame();Must(Fk.grown>0,$"+{Fk.grown} XP in the corner");
  Hit(k.spaceKey);k.spaceKey.isPressed=true;Secs(1);k.spaceKey.isPressed=false;Must(Fk.fuel<1,"the tank shows "+Fk.fuel.ToString("0.00"));Secs(4);}
 int n=0;bool ok=true;foreach(var y in Galaxy.Systems)foreach(var w in y.worlds){if(!w.measured)continue;n++;foreach(bool air in new[]{false,true}){float was=-999;for(float u=-1;u<=1;u+=.1f){float t=w.WarmthAt(u,air);if(t<was-.001f||t<w.night-.01f||t>w.day+.01f)ok=false;was=t;}if(Math.Abs(w.WarmthAt(1,air)-w.day)>.1||Math.Abs(w.WarmthAt(-1,air)-w.night)>.1)ok=false;}}
 Must(ok&&n>1800,$"{n} worlds and moons have a temperature");
}}}
