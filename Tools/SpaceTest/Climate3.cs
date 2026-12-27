using System;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEngine.InputSystem;using Unity.Mathematics;
// sim3.dll climate: heat and cold wear the suit down, shelter and thermal cells help.
namespace Nostravector{
public static partial class Run3{
static void NoStorm(){if(St!=null&&St.phase==Storm.Phase.Calm)St.left=99;Calm_();}
static void Climate_(){SpaceView.Loud=FrontierView.Loud=false;var k=Keyboard.current;var sv=Rich();sv.station.joined=true;foreach(var w in sv.belongings.worn.ToList())Console.WriteLine("  wears "+w);
 Must(Exposed.Drain(20)==0&&Exposed.Drain(-20)==0&&Exposed.Drain(42)==0&&Exposed.Drain(-21)>0&&Math.Abs(Exposed.Drain(400)-4.2f)<.001f,"nothing between -20 and 42 degrees, at most 4.2");
 foreach(var (sys,id,hard) in new[]{("sol","mercury",true),("sol","mars",false),("sol","titan",true),("sol","pluto",true),("malana","malana",false),("sol","moon",true)}){sv.space.system=sys;sv.space.docked=false;sv.space.ground=new Grounded();sv.belongings.heat=100;Begin(sv);if(!Land(sys,W(id),6)){Must(false,"no landing on "+id);continue;}Secs(1.5f,NoStorm);sv.belongings.heat=70;Secs(1,NoStorm);bool up=sv.belongings.heat>75;
  Out_(45);Secs(1,NoStorm);sv.belongings.heat=90;Secs(4,NoStorm);float lost=(90-sv.belongings.heat)/4;Must(up&&(hard?lost>.02f:lost<=0),$"{W(id).world.name}: {Fk.where}, {(lost>0?$"loses {lost:0.00} a second, {90/lost:0} s in all":"no harm")}, {Fk.suitSays??"-"}");}
 // The Moon: a cell, the rover's cabin and a town
 {sv.belongings.heat=30;int had=sv.belongings.Count("thermal");sv.belongings.Add("crystal",3);sv.belongings.Pay(Items.Recipes.First(r=>r.makes=="thermal").needs);sv.belongings.Add("thermal",1);Hit(k.cKey);Fk.Sheet.page.rows.First(r=>r.item=="thermal").chosen();Hit(k.cKey);Secs(.3f);Must(sv.belongings.heat>78&&sv.belongings.Count("thermal")==had,$"a thermal cell brings it back to {sv.belongings.heat:0}");
  sv.belongings.heat=100;Hit(k.cKey);sv.belongings.Add("thermal",1);Hit(k.cKey);Hit(k.cKey);sv.belongings.heat=100;Fk.Sheet.page.rows.First(r=>r.item=="thermal").chosen();Must(sv.belongings.Count("thermal")==had+1,"and none is wasted on a full suit");Hit(k.cKey);Secs(.3f);
  sv.belongings.heat=0;Set("burnt",.97f);float t=0;SpaceView.Loud=true;for(;t<30&&Doing=="Ashore";t+=1/60f){sv.belongings.heat=0;NoStorm();Frame();}Secs(20,null,()=>Doing=="Ashore"&&Get<float>("black")<.1f);SpaceView.Loud=false;Must(Doing=="Ashore"&&(Ft-ShipSpot()).magnitude<14&&sv.belongings.heat>=55,"with an empty suit they black out and wake up by the ship");}
 {var sys="sgra";sv.space.system=sys;sv.space.ground=new Grounded();sv.belongings.heat=100;Begin(sv);Land(sys,W("carax"),5);Secs(1,NoStorm);var tn=(System.Collections.IList)typeof(SpaceDirector).GetField("towns",B).GetValue(d);Must(!Get<bool>("inTown"),"not in a town beside the ship");}
}
}}
