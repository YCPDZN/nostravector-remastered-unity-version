using System;using System.Linq;using System.Collections;using System.Collections.Generic;using UnityEngine;using UnityEngine.InputSystem;using Unity.Mathematics;
// sim3.dll decks: the insides of every ship, going aboard from a pad, from the ground and in flight, who is where, and who stays there.
namespace Nostravector{
public static partial class Run3{
static Decks Dk=>Get<Decks>("decks");static int On_=>Get<int>("deck");
static IList Hands_=>(IList)Get<object>("hands_");static object Of_(object h,string f)=>h.GetType().GetField(f).GetValue(h);
static string Crewed()=>string.Join(", ",Hands_.Cast<object>().Select(h=>$"{Of_(h,"name")} {Of_(h,"does")} {Of_(h,"deck")}.{((Decks.Place)Of_(h,"place"))?.name}"));
static object Hand_(string id)=>Hands_.Cast<object>().First(h=>(string)Of_(h,"id")==id);
static void Lay_(object h,int deck,string use){var p=Dk[deck].places.First(q=>q.use==use||q.name==use);var t=h.GetType();t.GetField("place").SetValue(h,p);t.GetField("next").SetValue(h,null);t.GetField("spot").SetValue(h,0);t.GetField("deck").SetValue(h,deck);t.GetField("at").SetValue(h,p.spots[0].at);t.GetField("left").SetValue(h,900f);t.GetField("does").SetValue(h,Enum.Parse(t.GetNestedType("Does"),"Stays"));Call("Embodies",h);}
/// Along the way to a spot of this deck, with the keys.
static bool Go_(Vector2 to,float most=40,float near=.7f){var k=Keyboard.current;k.wKey.isPressed=true;bool there=false;var goal=new Vector3(to.x,0,to.y);Secs(most,()=>Set("orbit",Ang(Dk.Toward(On_,Ft,goal)-Ft)),()=>there=Flat3(goal-Ft)<near);k.wKey.isPressed=false;Secs(.4f);return there;}
static bool At_(string use){var p=Dk[On_].places.First(q=>q.use==use);return Go_(p.at);}
static int places,bad;static void Plans(int number){var ship=new Decks(ShipDesign.Of(number));var name=ship.ship.name;void No(string w){bad++;if(bad<40)Must(false,$"{name}: {w}");}
 foreach(var use in new[]{"helm","ramp","rest","chart","eat","core"})if(ship.Find(use)==null)No("nothing for "+use);
 foreach(var dk in ship.decks){int n=1;var land=new Vector3(ship.landing.x,0,ship.landing.y);if(Flat3(ship.Inside(dk.number,land,.38f)-land)>.05f)No($"deck {dk.number}: the lift is blocked");
  if(!dk.places.Exists(p=>p.use=="lift"))No($"deck {dk.number}: no lift");
  foreach(var p in dk.places){places++;if(p.number!=n++)No($"deck {dk.number}: numbers");
   foreach(var (at,what) in p.spots.Select(q=>(q.at,p.name+" spot")).Append((p.at,p.name))){var v=new Vector3(at.x,0,at.y);if(dk.RoomAt(at)==null){No($"deck {dk.number}, {what} at {at.x:0.0},{at.y:0.0}: outside");continue;}if(Flat3(ship.Inside(dk.number,v,.34f)-v)>.12f)No($"deck {dk.number}, {what} at {at.x:0.0},{at.y:0.0}: {Flat3(ship.Inside(dk.number,v,.34f)-v):0.00} m inside something");float w=ship.Walked(dk.number,land,v);if(!(w<90))No($"deck {dk.number}, {what} at {at.x:0.0},{at.y:0.0}: no way there ({w})");}}
  for(int i=0;i<dk.rooms.Count;i++)for(int j=i+1;j<dk.rooms.Count;j++){var a=dk.rooms[i].box;var b=dk.rooms[j].box;if(Mathf.Min(a.x1,b.x1)-Mathf.Max(a.x0,b.x0)>.05f&&Mathf.Min(a.z1,b.z1)-Mathf.Max(a.z0,b.z0)>.05f)No($"deck {dk.number}: {dk.rooms[i].name} in {dk.rooms[j].name}");}}}
static void Decks_(string part){SpaceView.Loud=FrontierView.Loud=Environment.GetEnvironmentVariable("LOUD")!=null;Fair=true;var k=Keyboard.current;
 if(part=="1"){// ---- the plans
 places=bad=0;int ships=0;foreach(int n in new[]{0,Decks.Jewel}.Concat(Enumerable.Range(1,240))){Plans(n);ships++;}Must(bad==0,$"{ships} ships, {places} places: all of them can be reached ({bad} not)");
 foreach(int n in new[]{0,Decks.Jewel}){var o=new Decks(ShipDesign.Of(n));Console.WriteLine($"  {o.ship.name}: "+string.Join(" / ",o.decks.Select(q=>$"{q.number} {q.name}: "+string.Join(", ",q.places.Select(p=>$"{p.number} {p.name}")))));}
 }
 if(part=="3"){Ground_();return;}if(part.StartsWith("plan")){Plan_(part=="planjewel"?Decks.Jewel:0);return;}
 // ---- from a pad
 var s=Rich();s.chapter=3;s.station.joined=s.station.fled=true;s.station.company.Add("nico");s.residents=Homely(8);s.space.system="sol";s.space.docked=true;s.space.port="sol";Begin(s);Secs(2);Calm_();
 bad=0;string to;if(part!="2"){var ramp=Get<ShipModel>("ship").transform.TransformPoint(SpaceStation.RampOf(ShipDesign.Of(0)));Set("feet",new Vector3(ramp.x+1,Ft.y,ramp.z-1));Secs(.4f);Must(Pr=="Go aboard the "+ShipDesign.Of(0).name,"at the ramp: "+Pr);Hit(k.eKey);Secs(4,null,()=>Doing=="Walks"&&Dk!=null);Secs(.5f);
 Must(Dk!=null&&On_==Dk.Find("ramp").deck&&H!=null,"aboard, on deck "+On_);Must(s.space.aboard==On_,"and the save knows it");Must(Get<ShipModel>("ship")==null,"nothing of the hall is left");
 Must(Hands_.Count==2,"the crew: "+Crewed());Must(Ui.plan!=null&&Ui.plan.crew.Count==2&&Ui.plan.crew.All(f=>f.number>0),"on the map: "+string.Join(", ",Ui.plan?.crew.Select(f=>$"{f.name} {f.where}")??new string[0]));
 Hit(k.mKey);Must(Ui.PlanOpen,"M opens the map of the ship");Hit(k.mKey);Must(!Ui.PlanOpen&&Ui.MapOpen,"and once more the galaxy");Hit(k.escapeKey);Must(!Ui.MapOpen,"closed");
 Must(At_("lift"),$"on foot to the lift, {Flat3(Ft-new Vector3(Dk.landing.x,0,Dk.landing.y)):0.0} m from it");Must(Pr=="Take the lift","there: "+Pr);Hit(k.eKey);Must(Ui.page!=null&&Ui.page.rows.Count==Dk.Count,"the decks: "+string.Join(" | ",Ui.page?.rows.Select(r=>r.label+(r.side==""?"":" ("+r.side+")"))??new string[0]));
 Ui.page.rows[1].chosen();Secs(3,null,()=>Doing=="Walks"&&On_==2);Secs(.5f);Must(On_==2&&Doing=="Walks","up to deck 2");
 // ---- somebody of the crew comes and goes
 var orion=Hand_("orion");Lay_(orion,2,Dk[2].places.First(q=>q.spots.Count>0&&q.use!="lift").name);Secs(.3f);var om=Pt.Mate("orion");Must(om.Shown&&Flat3(om.who.at-new Vector3(((Vector2)Of_(orion,"at")).x,0,((Vector2)Of_(orion,"at")).y))<.5f,"Orion is on this deck: "+om.Doing);
 orion.GetType().GetField("left").SetValue(orion,0f);string was=om.Doing;float t0=Time.time;var from=om.who.at;Secs(2);to=om.Doing;Must(to!=was,$"sets out: {to}");Secs(60,()=>{var p=om.who.at;var q=Dk.Inside(On_,p,.2f);if(om.Shown&&Flat3(p-q)>.15f)bad++;},()=>Of_(orion,"does").ToString()=="Stays");Must(bad==0,"never through a wall");Must(Of_(orion,"does").ToString()=="Stays",$"and is there after {Time.time-t0:0} s: {om.Doing}");
 // told to come along
 Lay_(orion,2,Dk[2].places.First(q=>q.spots.Count>0&&q.use!="lift").name);Secs(.5f);Pt.Give(om,Order.Follow);Secs(.3f);Must((bool)Of_(orion,"along"),"Orion comes along: "+om.Doing);foreach(var p in Dk[2].places.Where(q=>q.use!="lift").Take(4)){Go_(p.at);Secs(1.5f);Must(Flat3(om.who.at-Ft)<4.5f,$"with the player at {p.name}: {Flat3(om.who.at-Ft):0.0} m");}
 Call("Rides",1);d.StartCoroutine((IEnumerator)Call("Rides",1));Secs(3,null,()=>Doing=="Walks"&&On_==1);Secs(.5f);om=Pt.Mate("orion");Must(On_==1&&om.Shown&&Flat3(om.who.at-Ft)<4,"and in the lift too");Pt.Give(om,Order.Wander);Secs(.5f);Must(!(bool)Of_(orion,"along"),"and gets on with things: "+om.Doing);
 // ---- every place does something
 foreach(var dk in Dk.decks){d.StartCoroutine((IEnumerator)Call("Rides",dk.number));Secs(3,null,()=>Doing=="Walks"&&On_==dk.number);Secs(.4f);foreach(var h in Hands_.Cast<object>())Lay_(h,dk.number==1?2:1,Dk[dk.number==1?2:1].places.First(q=>q.spots.Count>0&&q.use!="lift").name);
  foreach(var p in dk.places){Set("feet",new Vector3(p.at.x,0,p.at.y));Set("facing",p.face);Secs(.3f);if(p.use==""){Console.WriteLine($"  {dk.number}.{p.number} {p.name}: nothing to do");continue;}Must(!string.IsNullOrEmpty(Pr),$"{dk.number}.{p.number} {p.name}: {Pr}");if(p.use is "ramp" or "helm" or "lift")continue;Hit(k.eKey,.1f);if(p.use=="craft"){Must(Fk.Sheet.Open&&Fk.Sheet.page.tab==1&&!Fk.Sheet.page.rows.Any(r=>(r.note??"").Contains("table")),"crafts at the bench: "+Fk.Sheet.page?.rows.Count);}Secs(p.use=="rest"?6:.2f);if(Ui.SheetOpen){Must(Ui.page.rows.Count>0,"  "+Ui.page.title+", "+Ui.page.rows.Count+" lines");Ui.CloseSheet();}if(Ui.MapOpen){Hit(k.escapeKey);}if(Fk.Sheet.Open){Call("Stow");}Secs(.3f);Must(Doing=="Walks"&&Dk!=null,"  still aboard");}}
 d.StartCoroutine((IEnumerator)Call("Unboards",false,null));Secs(4,null,()=>Doing=="Walks"&&Dk==null);Secs(4);Calm_();Must(Dk==null&&Get<ShipModel>("ship")!=null&&s.space.aboard==0&&Pt!=null&&Pt.Imported.All(c=>c.Shown),"down the ramp, into the hall, with both of them");return;}
 // ---- a resident stays
 Secs(4);
 var L=Get<ResidentLives>("lives");ResidentAgent ag=null;foreach(var a in Cw.Around.Where(a=>!(a.who is Stranger)))ag??=a;Must(ag!=null,"a resident is in the hall");var r0=ag.who;Call("StartTalking",ag);Must(Fk.options.Any(o=>o.text=="Stay on the ship for now."),"asked: "+string.Join(" / ",Fk.options.Select(o=>o.text)));Pick_("Stay on the ship");Secs(.5f);
 Must(s.works.aboard.Contains(r0.id)&&L.Words(r0,DateTime.UtcNow)=="Aboard your ship","says yes: "+L.Words(r0,DateTime.UtcNow));Secs(14);Must(!Cw.Around.Any(a=>a.who==r0),"and leaves the hall");Must(!L.Based(H.station,DateTime.UtcNow).Any(q=>q.who==r0&&q.there),"their cabin is empty");
 // another one, who follows
 var r1=s.residents.First(q=>q!=r0);s.guild.name="Test";s.guild.Join(r1.id);s.guild.Of(r1.id).follows=true;Secs(3);
 // ---- a night's sleep: they wake up aboard
 d.StartCoroutine((IEnumerator)Call("Boards",99,"ramp"));Secs(4,null,()=>Doing=="Walks"&&Dk!=null);Secs(2);Must(Hands_.Count==3,"the crew: "+Crewed());var bn=Get<ResidentCrowd>("band");Must(bn.Around.Any(a=>a.who==r1),"and the one who follows came along");
 var hr=Hand_(r0.id);Lay_(hr,On_,Dk[On_].places.First(q=>q.spots.Count>0&&q.use!="lift"&&q.use!="ramp").name);Secs(3);var body=Cw.Around.FirstOrDefault(a=>a.who==r0);Must(body!=null&&(body.at-(Vector2)Of_(hr,"at")).magnitude<1,"the resident is there: "+Call("Whereto",hr));
 var th=hr.GetType();th.GetField("left").SetValue(hr,0f);Secs(1);to=(string)Call("Whereto",hr);Secs(60,()=>{var a=Cw.Around.FirstOrDefault(q=>q.who==r0);if(a!=null){var v=new Vector3(a.at.x,0,a.at.y);if(Flat3(Dk.Inside(On_,v,.2f)-v)>.15f)bad++;}},()=>Of_(hr,"does").ToString()=="Stays");Must(bad==0&&Of_(hr,"does").ToString()=="Stays",$"walks: {to}, now {Call("Whereto",hr)}");
 int off=On_==1?2:1;Lay_(hr,off,Dk[off].places.First(q=>q.spots.Count>0&&q.use!="lift").name);Secs(3);Must(!Cw.Around.Any(a=>a.who==r0),"on another deck nobody sees them");
 foreach(var p in Dk[On_].places.Where(q=>q.use!="lift").Take(3)){Go_(p.at);Secs(2);var a=bn.Around.FirstOrDefault(q=>q.who==r1);Must(a!=null&&(a.at-new Vector2(Ft.x,Ft.z)).magnitude<6,$"the follower keeps up at {p.name}");}
 {var a=bn.Around.First(q=>q.who==r1);Call("StartTalking",a);Pick_("Stay on the ship");Secs(2);Must(s.works.aboard.Count==2&&!s.guild.Of(r1.id).follows&&Hands_.Count==4,"told aboard, stays aboard: "+Call("Whereto",Hand_(r1.id)));Secs(4);Must(!bn.Around.Any(q=>q.who==r1),"and follows no more");}
 s.guild.Of(r1.id).follows=true;Secs(5);Must(Hands_.Count==3&&bn.Around.Any(q=>q.who==r1)&&!Cw.Around.Any(q=>q.who==r1),"told to follow: comes along, once");s.guild.Of(r1.id).follows=false;Secs(5);Must(Hands_.Count==4&&!bn.Around.Any(q=>q.who==r1),"and told not to, stays aboard again: "+Call("Whereto",Hand_(r1.id)));
 int slept=On_;var copy=s;Begin(copy);Secs(8,null,()=>Dk!=null&&Doing=="Walks");Secs(1);Must(Dk!=null&&On_==slept&&Hands_.Count==4&&Doing=="Walks","loaded again, aboard: "+Crewed());
 // ---- take off from the seat
 d.StartCoroutine((IEnumerator)Call("Unboards",true,null));Secs(20,null,()=>Doing=="Flies");Must(Doing=="Flies"&&Dk==null&&!s.space.docked,"from the seat straight out of the hall");
 // ---- in flight
 Set("raidIn",9999f);Here=new double3(200000,9000,60000);Heading=Quaternion.Euler(10,70,0);Set("push",.6f);Secs(1);Must(string.IsNullOrEmpty(Pr),"nothing is said while she flies");Set("push",0f);Secs(1);Must(Pr!=null&&Pr.StartsWith("Walk about in the"),"in flight: "+Pr);var at0=Here;Hit(k.eKey);Secs(4,null,()=>Doing=="Walks"&&Dk!=null);Secs(1);var held=Here;Secs(5);Must(Dk!=null&&On_==1&&math.length(Here-held)<1,"aboard out there, and she keeps her place");Must(Hands_.Count==4,"with everybody: "+Crewed());
 var facing=Get<Quaternion>("heading");Must(Quaternion.Angle(d.transform.rotation,Quaternion.Inverse(facing))<.1f,"the windows look where she looks");
 Set("feet",new Vector3(Dk.Find("helm").at.x,0,Dk.Find("helm").at.y));foreach(var h in Hands_.Cast<object>())Lay_(h,2,Dk[2].places.First(q=>q.spots.Count>0&&q.use!="lift").name);Secs(.5f);Must(Pr=="Take the helm","the seat: "+Pr);Hit(k.eKey);Secs(3,null,()=>Doing=="Flies");Must(Doing=="Flies"&&Dk==null&&Quaternion.Angle(Heading,facing)<1&&math.length(Here-held)<200&&Quaternion.Angle(d.transform.rotation,Quaternion.identity)<.01f,"back at the helm, where she was");
 // a jump from the galaxy map aboard
 Set("push",0f);Secs(1);d.StartCoroutine((IEnumerator)Call("Boards",1,"helm"));Secs(4,null,()=>Doing=="Walks"&&Dk!=null);Call("OpenMap");var star=Galaxy.Near(Galaxy.Sol,1).First();Call("Points",star);Call("Set");Secs(25,null,()=>Doing=="Flies"&&s.space.system==star.id);Must(s.space.system==star.id&&Dk==null,"from the holo-table to "+star.name);
 // ---- home again
 {Begin(copy);Secs(3);var who=copy.residents.First(q=>q.id==r0.id);Quarters.Leave(copy,who);Must(!Get<ResidentLives>("lives").Aboard(who)&&Get<ResidentLives>("lives").Words(who,DateTime.UtcNow)!="Aboard your ship","who is sent home goes home: "+Get<ResidentLives>("lives").Words(who,DateTime.UtcNow));}
}
/// The decks as numbers, for a drawing of the map.
static void Plan_(int n){var o=new Decks(ShipDesign.Of(n));string F(float v)=>v.ToString("0.00");string R(Decks.Box b)=>$"[{F(b.x0)},{F(b.z0)},{F(b.x1)},{F(b.z1)}]";Console.WriteLine($"{{\"name\":\"{o.ship.name}\",\"lift\":[{F(o.lift.x)},{F(o.lift.y)}],\"decks\":["+string.Join(",",o.decks.Select(q=>$"{{\"name\":\"{q.name}\",\"rooms\":["+string.Join(",",q.rooms.Select(r=>R(r.box)))+"],\"doors\":["+string.Join(",",q.doors.Select(w=>$"[{F(w.at.x)},{F(w.at.y)},{F(w.wide)},{(w.across?1:0)}]"))+"],\"places\":["+string.Join(",",q.places.Select(p=>$"[{F(p.at.x)},{F(p.at.y)},{p.number},\"{p.name}\",\"{p.use}\"]"))+"]}"))+"]}");}
static void Ground_(){var k=Keyboard.current;
 // ---- on the ground, in Chapters IV and V as well, in a bought ship and in the Jewel
 foreach(int ch in new[]{4,5}){var g=Rich();g.chapter=ch;g.station.joined=g.station.fled=true;g.station.company.Add("nico");g.residents=Settlers(3);foreach(var q in g.residents)Quarters.Take(g,q);g.space.system="sol";int num=ch==4?Decks.Jewel:SpaceStation.Of(Galaxy.Sol).Sold.First();g.space.ships.Add(new OwnedShip{number=num});g.space.flying=1;Begin(g);Land("sol",W("mars"),7);Calm_();
  var up=Get<Quaternion>("shipTurn");var foot=(Vector3)(float3)(Get<double3>("shipAt")-Here)+up*SpaceStation.RampOf(ShipDesign.Of(num));Set("feet",d.transform.rotation*foot);Secs(1);Must(Pr=="Go aboard the "+ShipDesign.Of(num).name,$"Chapter {ch}, on Mars: {Pr}");Hit(k.eKey);Secs(5,null,()=>Doing=="Walks"&&Dk!=null);Secs(1);Must(Dk!=null&&Hands_.Count==5&&Dk.ship.number==num,$"aboard the {Dk?.ship.name}, {Dk?.Count} decks: {Crewed()}");
  if(ch==4){for(int n=1;n<=Dk.Count;n++){d.StartCoroutine((IEnumerator)Call("Rides",n));Secs(3,null,()=>Doing=="Walks"&&On_==n);Secs(1);Must(On_==n,$"deck {n}, {Dk[n].name}: "+string.Join(", ",Ui.plan.crew.Where(f=>f.deck==n).Select(f=>f.name)));}}
  if(ch==5){int now=On_;Begin(g);Secs(25,null,()=>Dk!=null&&Doing=="Walks");Must(Dk!=null&&On_==now,"loaded on the ground, aboard");}
  d.StartCoroutine((IEnumerator)Call("Unboards",ch==5,null));Secs(30,null,()=>Doing==(ch==5?"Flies":"Ashore")&&Dk==null);Must(Doing==(ch==5?"Flies":"Ashore")&&Dk==null,ch==5?"and off into space from the seat":"down the ramp, onto Mars");}
}}}
