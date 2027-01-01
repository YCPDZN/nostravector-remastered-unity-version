using System;using System.Linq;using UnityEngine;
// sim3.dll income: the universal basic income on the phone (Phone/Income.cs)
namespace Nostravector{public static partial class Run3{
static void Income_(){string letter;int Play(ExpeditionSave s,float secs,out string last){int got=0;last=null;for(float t=0;t<secs;t+=.5f){got+=Income.Tick(s,.5f,out var l);if(l!=null)last=l;}return got;}
 foreach(int ch in new[]{1,2,3,4,5}){var s=new ExpeditionSave{chapter=ch};s.phone??=new Handset();s.space=null;Income.Of(s);int had=new SpaceSave().credits;Must(!Income.Known(s)&&Play(s,2000,out letter)==0,"nothing without an application");var back=Income.Apply(s,Income.Jobs[ch-1],Income.Owned[ch-1]);Console.WriteLine("      "+back);Must(Income.Apply(s,"","")==null&&Income.Known(s),"only once");
  int got=Play(s,95,out letter);Console.WriteLine("      "+letter);Must(got==1000&&letter.Contains("APPROVED"),$"Chapter {ch}: approved, and {got} at once");Must(Play(s,1800,out letter)==3000&&letter==null&&s.space.credits==had+4000&&s.phone.income.total==4000,"and 1,000 every ten minutes");
  var b=JsonUtility.FromJson<ExpeditionSave>(JsonUtility.ToJson(s));Must(b.phone.income.total==4000&&b.phone.income.stage==Claim.Stage.Paid,"kept");Must(Income.Payer(s)=="Human Federation of Sol",Income.Payer(s));Console.WriteLine("      "+Income.Reply(s,"HELP")+" / "+Income.Reply(s,"Who is this?"));
  Console.WriteLine("      "+Income.Reply(s,"stop"));Must(Play(s,2000,out letter)==0,"stopped");Income.Apply(s,"Wanderer","Nothing");Must(Play(s,300,out letter)==0&&letter.Contains("usual time"),"no second first payment");}
 // war with whoever pays, the Terran Empire, and the player
 var w=Five_();w.phone??=new Handset();var d=Court__(w);Income.Apply(w,"Saving the galaxy","A starship");Play(w,100,out letter);d.Declare(Fc("sol"),WarAim.Tribute);Must(Play(w,1300,out letter)==0&&Income.Barred(w)&&letter.Contains("at war"),letter);w.space.state.wars.Clear();Must(Play(w,650,out letter)==1000&&letter.Contains("go on"),letter);
 Wins_(d,Diplomacy.Left,"sol",WarAim.Vassalisation);Must(Income.Payer(w)=="The Terran Empire"&&Play(w,600,out letter)==1000,Income.Reply(w,"who are you"));
 var u=Five_(true);u.phone??=new Handset();Court__(u);Income.Apply(u,"It is complicated","A planet");Play(u,100,out letter);Must(Income.Own(u)&&letter.Contains("yourself"),letter);
 // and in the game
 SpaceView.Loud=FrontierView.Loud=false;var g=Five_();g.space.docked=false;Begin(g);Secs(2);int c0=g.space.credits;Get<PhoneView>("mobile").Claimed(Income.Apply(g,"Scientist","One spacesuit"));Secs(100);Must(g.space.credits==c0+1000&&g.phone.With(Income.Id).texts.Count==2,$"{g.space.credits-c0} {g.phone.income.stage} {g.phone.income.left} {g.phone.With(Income.Id).texts.Count} {Doing} "+string.Join(" / ",Fk.notes.TakeLast(3)));
 Get<PhoneView>("mobile").Send(Income.Office(g),"STOP");Must(g.phone.income.stage==Claim.Stage.None,"STOP in a message stops it");}
}}
