using System;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEngine.InputSystem;
// sim3.dll new: residents who are made in the middle of the game, and who comes along when an older save is loaded.
namespace Nostravector{
public static partial class Run3{
static void New(){
 Resident R(string id,string name="X")=>new Resident{id=id,look=new WandererLook{callsign=name}};Person P(string id)=>new Person{id=id};
 var then=new List<Resident>{R("melkor")};Must(Residents.Follow(new[]{P("me")},new[]{R("melkor"),R("minos"),R("grob")},new[]{P("me")},then)==2&&then.Count==3,"an older save of the same game: the two newer ones come along");
 then=new List<Resident>{R("a")};Must(Residents.Follow(new[]{P("me")},new[]{R("b")},new[]{P("you")},then)==0&&then.Count==1,"another game: nobody");
 then=new List<Resident>();Must(Residents.Follow(new[]{P("me")},new[]{R("twin")},new[]{P("me"),P("twin")},then)==0,"whoever can still be played there stays playable");
 then=Enumerable.Range(0,Residents.Most).Select(i=>R("r"+i)).ToList();Residents.Follow(new[]{P("r1")},new[]{R("z")},new[]{P("me")},then);Must(then.Count==Residents.Most,"never more than there is room for");
 var kb=Keyboard.current;var s=Life(Homely(3));s.space.docked=true;s.space.port="sol";s.space.ground=new Grounded();Begin(s);Secs(4);Calm_();
 var pm=Get<PauseMenu>("pause");Hit(kb.jKey);Must(pm.makes==1,"J opens the page");
 void Make(string name,Species sp,string where){int n=s.residents.Count;var r=Residents.Made(Person.NewId(),new WandererLook{callsign=name,species=sp},Alignment.Neutral,"Gardens.",DateTime.UtcNow);pm.made(r);Must(s.residents.Count==n+1&&pm.desk.where(r)=="Following you",$"{where}: {name} lives in this world: {pm.desk.where(r)}");
  Secs(6);var band=Get<ResidentCrowd>("band");Must(band.Around.Any(a=>a.who==r),$"{where}: beams over: "+string.Join(", ",band.Around.Select(a=>a.who.look.callsign)));
  Secs(20);Must(band.Around.Any(a=>a.who==r)&&!Cw.Around.Any(a=>a.who==r),"   and is there once");
  Secs(175);Must(!band.Around.Any(a=>a.who==r)&&s.residents.Contains(r),"   goes home after three minutes, and still lives here");}
 Make("MINOS",Species.Minotaurus,"in a station");
 }
}}
