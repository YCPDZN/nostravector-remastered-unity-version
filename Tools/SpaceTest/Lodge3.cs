using System;using System.Linq;using System.Collections.Generic;using UnityEngine;using UnityEngine.InputSystem;using Unity.Mathematics;
// sim3.dll lodge: residents who help to build, roommates, tenants, a rented room and the houses of the guild, on other worlds.
namespace Nostravector{
public static partial class Run3{
static ResidentCrowd Hd=>Get<ResidentCrowd>("hands");static ResidentCrowd Cw=>Get<ResidentCrowd>("crowd");
static bool Pick_(string what){var o=Fk.options.FirstOrDefault(q=>q.text.StartsWith(what));if(o.chosen==null){Must(false,$"no choice '{what}' among: {string.Join(" / ",Fk.options.Select(q=>q.text))}");return false;}o.chosen();return true;}
static void Bye(){if(Get<ResidentAgent>("talkingTo")!=null)Fk.options.Last().chosen();Secs(.4f);}
static void Into(Heavens.Body b,Hamlet h){Call("Unmeet");Call("Fall");Set("here",b.at+(double3)(float3)h.way*(double)(b.radius+h.high));Call("Upright",h.way);Set("feet",new Vector3(6,0,6));Call("Towns");Call("Homes",.01f);Call("Meet");Secs(9);Calm_();}
static float Inner(ResidentAgent a){var v=Tn.Sites.Where(q=>q.site.owner=="").OrderBy(q=>(q.at-a.actor.ground).magnitude).First();return (v.AnyShelter().Value-a.actor.ground).magnitude;}
static void Lodge_(){Fair=true;SpaceView.Loud=FrontierView.Loud=Environment.GetEnvironmentVariable("LOUD")!=null;var k=Keyboard.current;string key="sol/mars";
 var s=Rich();s.residents=Settlers(8);foreach(var r in s.residents)r.alignment=Alignment.Hero;s.station.joined=true;s.space.system="sol";Begin(s);var b=W("mars");
 // ---- a house, by the hands of others
 Must((((string,string))Call("Worksite")).Item1!=null,"nobody builds in space");
 bool on=false;for(int i=1;i<9&&!on;i++){s.space.ground=new Grounded();Begin(s);b=W("mars");Land("sol",b,40+i);Calm_();Out_(45);on=(((string,string))Call("Worksite")).Item1==null;}Must(on,"there is ground for a house on Mars");
 Hit(k.cKey);Secs(.1f);var row=Fk.Sheet.page?.rows.FirstOrDefault(r=>r.label=="Call residents to help");if(row==null){Hit(k.cKey);Hit(k.bKey);row=new CraftRow();Call("CallAll");}else row.chosen();
 Must(Get<System.Collections.ICollection>("crew").Count==3,"three are on the way: "+Fk.gains.LastOrDefault());int most=0;float t0=Time.time;Secs(260,()=>most=Math.Max(most,Hd.Around.Count),()=>s.outlands.Any(o=>o.works.sites.Any(q=>q.pieces.Exists(p=>p.kind=="roof")))&&Hd.Around.Count==0);
 var site=s.outlands.SelectMany(o=>o.works.sites).FirstOrDefault();Must(site!=null&&most==3,$"{most} beamed down and put up {site?.pieces.Count} pieces in {Time.time-t0:0} s: "+string.Join(" ",site?.pieces.GroupBy(p=>p.kind).Select(g=>g.Count()+" "+g.Key)??new string[0]));
 var v=Tn.Sites.First(q=>q.site==site);Must(v.AnyShelter()!=null&&Finish.Missing(site,"wood",Vector2.zero,new List<Placed>()).Count==0,"a closed house with a door");Must(Math.Abs(v.at.y-Fw.Height(v.at.x,v.at.z))<1.3f,"on the ground");Must(Hd.Around.Count==0,"and they are gone home");
 Must((((string,string))Call("Worksite")).Item1.StartsWith("Your house is finished"),"nothing is left to do");
 // ---- a roommate
 Must(Get<Lodging>("lodging").Room()==null,"no bed, no roommate");int at=0;foreach(var f in site.pieces.Where(p=>p.kind=="floor").ToList())for(int i=0;i<2;i++)site.pieces.Add(new Placed{kind="bed",x=f.x-.7f+i*1.4f,z=f.z+.3f});Tn.Redraw(v);site.pieces.Add(new Placed{kind="chest",x=.1f,z=1.1f});var lg=Get<Lodging>("lodging");int beds=site.pieces.Count(p=>p.kind=="bed");Must(lg.Room()==v&&lg.Free==beds-1,$"{lg.Free} beds to spare");
 var mate=s.residents.First(Housekeeping.Willing);((System.Collections.IDictionary)Get<object>("settled")).Clear();Call("Summon",mate,Get<ResidentLives>("lives").Mind(mate),Get<Speech>("own"),.1f);
 // Nothing is left to build, so they are asked where they are met: on the ground here, one by one
 Set("noticed",0);var ag=Cw.Around.FirstOrDefault(a=>a.who==mate);if(ag==null){((dynamic)Get<object>("locals")).GetType();var dt=typeof(SpaceDirector).GetNestedType("Dweller",B);var dw=Activator.CreateInstance(dt);dt.GetField("who").SetValue(dw,mate);dt.GetField("at").SetValue(dw,new Vector2(Ft.x+2,Ft.z));dt.GetField("roam").SetValue(dw,3f);dt.GetField("town").SetValue(dw,null);Cw.Present=_=>new List<(Resident,Vector2,float)>{(mate,new Vector2(Ft.x+2,Ft.z),2f)};Secs(2);ag=Cw.Around.First(a=>a.who==mate);}
 Call("StartTalking",ag);Pick_("Where do you live");Must(Fk.options.Any(o=>o.text.StartsWith("Can you help me")),"home: "+string.Join(" / ",Fk.options.Select(o=>o.text)));Pick_("Do you want to be my roommate");Must(s.works.roommates.Count==1&&s.works.roommates[0].world==key,$"{mate.look.callsign} moves in, on {s.works.roommates.FirstOrDefault()?.world}");Bye();
 var L=Get<ResidentLives>("lives");Must(L.Words(mate,DateTime.UtcNow)=="At your place on Mars","where they are: "+L.Words(mate,DateTime.UtcNow));Must(L.Now(mate,DateTime.UtcNow).Away&&!L.Based(SpaceStation.Of(Galaxy.Sol),DateTime.UtcNow).Any(q=>q.who==mate&&q.there),"and nowhere else");
 var earth=new Lodging(s.works,()=>new (string,SiteView)[0],()=>"");Must(earth.Homeless(s.residents).Count==0&&s.works.roommates.Count==1&&!earth.Waits(s.works.roommates[0]),"Earth does not put them out");
 var spot=Ft;Begin(s);Secs(14,null,()=>Doing=="Ashore");Secs(4);Calm_();Must(Doing=="Ashore","loaded again");{var w=Tn.Sites.First(q=>q.site==site);Set("feet",w.at+new Vector3(0,0,-9));Secs(6);Calm_();}
 ag=Cw.Around.FirstOrDefault(a=>a.who==mate);Must(ag!=null&&Inner(ag)<5.5f,$"at home in the house, {(ag==null?-1:Inner(ag)):0.0} m from the middle");
 k.wKey.isPressed=true;Set("orbit",0f);Secs(6);k.wKey.isPressed=false;Secs(20);Must(ag!=null&&Cw.Around.Contains(ag)&&Inner(ag)<6.5f,"and stays there while the player walks about");
 s.works.roommates[0].paid=DateTime.UtcNow.AddMinutes(-70).Ticks;var chest=site.pieces.First(p=>p.kind=="chest");Secs(11);Must(chest.holds.Count>0,"puts something in the chest: "+string.Join(", ",chest.holds.Select(h=>h.count+" "+h.id)));
 // ---- somebody without a home, who never says no
 {var poor=s.residents.First(r=>r!=mate);poor.personality="Homeless. Loves tea.";Get<ResidentLives>("lives").Changed(poor);var was=Cw.Present;Cw.Present=_=>new List<(Resident,Vector2,float)>{(poor,new Vector2(Ft.x+2,Ft.z),2f)};Secs(3);var pa=Cw.Around.First(a=>a.who==poor);Call("StartTalking",pa);Pick_("Come and live with me");
  Must(s.works.roommates.Count==2&&!Nature.Has(poor,"homeless")&&(Nature.Has(poor,"loyal")||Nature.Has(poor,"kind")),$"the homeless move in, and are \u201c{poor.personality}\u201d: {Fk.line}");Bye();Get<Lodging>("lodging").Leave(poor);Cw.Present=was;Secs(2);}
 // ---- a tenant and a landlord from a town
 var h=Hamlet.Near("sol",b.world,b.relief,((Vector3)(float3)Fw.DirectionAt(Ft)),2600f).First();{b=W("mars");Into(b,h);}
 Must(Cw.Around.Count(a=>a.who is Stranger)>4,$"{Cw.Around.Count} people in {h.name}");Must((bool)typeof(SpaceDirector).GetProperty("InCity",B).GetValue(d),"which counts as a town");
 Resident lodger=null,lord=null;foreach(var a in Cw.Around.Where(a=>a.who is Stranger).ToList()){if(!Cw.Around.Contains(a))continue;Call("StartTalking",a);if(!Fk.options.Any(o=>o.text.StartsWith("About a room"))){Bye();continue;}Pick_("About a room");
  if(lodger==null){Pick_("Do you want to rent");var o=Fk.options.FirstOrDefault(q=>q.text.StartsWith("Low"));if(o.chosen!=null){o.chosen();if(s.works.roommates.Count==2)lodger=a.who;}}
  else if(lord==null){Pick_("Do you have a room");var o=Fk.options.FirstOrDefault(q=>q.text.StartsWith("It\u2019s a deal"));if(o.chosen!=null){o.chosen();if(s.works.lease.Runs)lord=a.who;}}
  Bye();if(lodger!=null&&lord!=null)break;}
 Must(lodger!=null&&s.works.roommates[1].town&&s.works.roommates[1].world==key,$"{lodger?.look.callsign} takes a room");Must(lord!=null&&s.works.lease.who==lord.id&&s.works.townsfolk.Count==2&&s.works.townsfolk.All(t=>t.world==key),$"{lord?.look.callsign} lets one, for {s.works.lease.count} {s.works.lease.item}");
 Secs(6);Must(Cw.Around.Count(a=>a.who.id==lord.id)==1&&Cw.Around.Where(a=>a.who.id==lodger.id).All(a=>(a.centre-new Vector2(Tn.Sites.First(q=>q.site.owner=="").at.x,Tn.Sites.First(q=>q.site.owner=="").at.z)).magnitude<6),"the landlord stays in town, and the tenant goes to the house: "+string.Join(", ",Cw.Around.Select(a=>Speech.Name(a.who.look.callsign)+" "+a.task?.doing)));
 Hit(k.hKey);Must(Fk.Sheet.page.title=="HOME AND RENT"&&Fk.Sheet.page.rows.Any(r=>r.label.StartsWith("YOUR ROOM IN")),"the page: "+string.Join(" | ",Fk.Sheet.page.rows.Select(r=>r.label+(r.note==""?"":" ("+r.note+")"))));Hit(k.hKey);Secs(.2f);
 s.works.lease.ran=1799;Secs(6);Must(s.works.lease.owed==1,"the rent is due: "+Fk.gains.Last());
 {var a=Cw.Around.First(q=>q.who.id==lord.id);Call("StartTalking",a);Pick_("About my room");Must(Fk.options.Any(o=>o.text.StartsWith("Can I work it off")),"or worked off");Pick_("Here is the rent");Must(s.works.lease.owed==0,"paid");Pick_("I\u2019m going up");Secs(7);Must(!Get<bool>("dozes"),"slept there: "+s.belongings.heat);}
 s.works.roommates[1].paid=DateTime.UtcNow.AddMinutes(-40).Ticks;{var p=Get<PhoneView>("mobile").People().First(c=>c.id==lodger.id);int bag=chest.holds.Sum(x=>x.count);Call("Answer",p,"Where is my rent?");Must(chest.holds.Sum(x=>x.count)>bag||s.phone.With(p.id).texts.Count>0,"the tenant answers a text: "+s.phone.With(p.id).texts.Last().words);
  var hp=Get<PhoneView>("mobile").People().First(c=>c.kind==Contact.Kind.Resident&&c.who!=mate);((System.Collections.IDictionary)Get<object>("settled")).Clear();Call("Answer",hp,"Can you help me build my house?");Console.WriteLine("   by text: "+s.phone.With(hp.id).texts.Last().words);}
 // The same people after loading
 s.space.ground=new Grounded();Begin(s);b=W("mars");Set("here",Get<double3>("here"));Land("sol",b,41);Calm_();{Into(b,h);}
 Must(Cw.Around.Count(a=>a.who.id==lord.id)==1,"after loading the landlord is there, once");Hit(k.mKey);Secs(.2f);Must(Fk.spots.Any(q=>q.name=="Your room")&&Fk.spots.Any(q=>q.name=="Your building"),"both are on the map");Hit(k.escapeKey);Secs(.4f);
 // ---- in a station
 s.space.docked=true;s.space.port="sol";s.space.ground=new Grounded();Begin(s);Secs(6);Calm_();bool asked=false;foreach(var a in Cw.Around.Where(a=>a.who is Stranger).ToList()){Call("StartTalking",a);if(Fk.options.Any(o=>o.text.StartsWith("About a room"))){asked=true;Pick_("About a room");Pick_("Do you want to rent");var o=Fk.options.FirstOrDefault(q=>q.text.StartsWith("Low"));if(o.chosen!=null)o.chosen();}Bye();if(s.works.roommates.Count>2)break;}
 Must(asked,"people in a station can be asked too");Must(s.works.roommates.Count<3||s.works.roommates[2].world==key,$"{s.works.roommates.Count} live on Mars now: "+Fk.gains.LastOrDefault());Hit(k.hKey);Must(Fk.Sheet.page.rows.Any(r=>(r.about??"").Contains("Their bed is on Mars")),"and the page says where");Hit(k.hKey);
 // ---- helping with a house of the guild
 var g=Rich();g.belongings.Take("table",4);g.residents=Settlers(4);foreach(var r in g.residents){r.sentAtUtcTicks=DateTime.UtcNow.AddMinutes(-31).Ticks;r.level=1;}g.station.joined=true;g.space.system="sol";g.guild.name="Reds";foreach(var r in g.residents)g.guild.Join(r.id);bool ok=false;for(int i=1;i<12&&!ok;i++){g.space.ground=new Grounded();Begin(g);Land("sol",W("mars"),20+i);Calm_();Call("SettleHere");ok=g.guild.Abroad;}Must(ok,"a base on Mars");g.guild.movedAt=DateTime.UtcNow.AddHours(-1).Ticks;Call("Rearranged");Secs(2);
 var one=g.residents.FirstOrDefault(r=>Housekeeping.NextPiece(r,DateTime.UtcNow)!=null||Housekeeping.JobAt(r,DateTime.UtcNow)!=null);var co=Get<Colony>("colony");var hs=co.House(one).Value;Cw.Present=_=>new List<(Resident,Vector2,float)>();Secs(8);Set("feet",new Vector3(co.Porch(one).Value.x,hs.y,co.Porch(one).Value.z));Secs(.6f);Calm_();Must(Pr.StartsWith("Help with"),"at the door: "+Pr);Hit(k.eKey);Must(Fk.Sheet.Open,"the page: "+string.Join(" | ",Fk.Sheet.page?.rows.Select(r=>r.label+" ("+r.note+")")??new string[0]));int had=one.helped+one.jobs;Fk.Sheet.page.rows.First(r=>r.chosen!=null).chosen();Must(one.helped+one.jobs>had,"done: "+Fk.gains.Last());
 // They stand before their own door themselves, so E talks to them. It can be begun from there
 Fk.CloseSheet();var two=g.residents.FirstOrDefault(r=>r!=one&&co.House(r)!=null&&(Housekeeping.NextPiece(r,DateTime.UtcNow)!=null||Housekeeping.JobAt(r,DateTime.UtcNow)!=null));var po=co.Porch(two).Value;var ho=co.House(two).Value;var outw=new Vector3(po.x-ho.x,0,po.z-ho.z).normalized;Cw.Present=_=>new List<(Resident,Vector2,float)>{(two,new Vector2(po.x,po.z),.5f)};Secs(3);var ag2=Cw.Around.First(a=>a.who==two);var by=ag2.actor.ground+outw*1.6f;Set("feet",new Vector3(by.x,Fw.Height(by.x,by.z),by.z));Secs(.4f);Calm_();string was_=Pr;
 Call("StartTalking",ag2);Must(Fk.options.Any(o=>o.text.Contains("work on your house")),$"'{was_}' at the door, {(co.House(two).Value-Ft).magnitude:0.0} m from the middle: "+string.Join(" / ",Fk.options.Select(o=>o.text)));Pick_("Let\u2019s work on your house");Secs(.3f);Must(Fk.Sheet.Open&&Fk.Sheet.page.rows.Any(r=>r.chosen!=null)&&two.promised,"and it can be built on: "+Fk.Sheet.page?.title);Fk.CloseSheet();
}
// sim3.dll lodge storm: residents build on Carax, through a storm that begins while they do, and in one that blows already
static void LodgeStorm_(){SpaceView.Loud=FrontierView.Loud=Environment.GetEnvironmentVariable("LOUD")!=null;Fair=true;foreach(bool early in new[]{false,true}){
 var s=Rich();s.residents=Settlers(8);foreach(var r in s.residents)r.alignment=Alignment.Hero;s.station.joined=true;s.space.system="sgra";bool on=false;for(int i=1;i<12&&!on;i++){s.space.ground=new Grounded();Begin(s);if(!Land("sgra",W("carax"),40+i))continue;Calm_();Out_(45);on=(((string,string))Call("Worksite")).Item1==null;}Must(on,"there is ground for a house on Carax");St.phase=Storm.Phase.Calm;St.left=900;
 var here_=Ft;void Stay(){s.belongings.heat=100;Set("burnt",0f);if((Ft-here_).magnitude>12)here_=Ft;}if(early)Blow(900);if(early)Secs(6,Stay);Call("CallAll");int called=Get<System.Collections.ICollection>("crew").Count;Must(called==3,(early?"called in the middle of a storm: ":"called before it: ")+called);Site Of()=>s.outlands.SelectMany(o=>o.works.sites).FirstOrDefault();
 Secs(15,Stay);if(!early)Blow(900);Secs(6,Stay);int then=Of()?.pieces.Count??0;Must((St.Dangerous&&St.Strength>.3f)&&Hd.Around.Count>0&&Get<System.Collections.ICollection>("crew").Count>0&&then>0,$"it blows, and {Hd.Around.Count} is at it (the others found nothing to do, as in calm weather), {then} pieces up");float t=0;Secs(240,()=>{Stay();t+=Dt;},()=>Hd.Around.Count==0);
 int up=Of()?.pieces.Count??0;Must(up>then&&Tn.Sites.Any(v=>v.site.owner==""&&v.AnyShelter()!=null)&&(St.Dangerous&&St.Strength>.3f),$"the house stands after {t:0} s of it: {up} pieces");}
}
// sim3.dll lodge promise: somebody who says no to living together until they have been helped
static void LodgePromise_(){SpaceView.Loud=FrontierView.Loud=Environment.GetEnvironmentVariable("LOUD")!=null;foreach(bool talks in new[]{false,true}){
 Resident no=null;for(int i=0;no==null;i++){var r=Soul("miner",id:"no"+i);if(!Housekeeping.Willing(r))no=r;}no.look.callsign="VEGA";var (s,v,_)=Crib_(no);v.site.pieces.Add(new Placed{kind="bed",x=0,z=3});v.site.pieces.Add(new Placed{kind="bed",x=3,z=3});Tn.Redraw(v);
 Cw.Present=_=>new List<(Resident,Vector2,float)>{(no,new Vector2(Ft.x+2,Ft.z),2f)};Secs(3);var a=Cw.Around.First(x=>x.who==no);Call("StartTalking",a);Pick_("Where do you live");
 if(talks){Pick_("Can I help with your house");Must(no.promised,"offers to help: "+Fk.line);Pick_("Do you want to be my roommate");}
 else{Pick_("Do you want to be my roommate");Must(s.works.roommates.Count==0&&Fk.options.Count()==2,$"{Fk.line} -> "+string.Join(" / ",Fk.options.Select(o=>o.text)));Pick_("Never mind");Must(s.works.roommates.Count==0&&!no.promised&&Fk.options.Any(o=>o.text.Contains("roommate")),"the player changes their mind: "+Fk.line);Pick_("Do you want to be my roommate");Pick_("I\u2019ll help you");}
 Must(s.works.roommates.Count==1&&no.helped+no.jobs==0,"they change their mind and move in: "+Fk.line);Pick_("I\u2019ve changed my mind");Must(s.works.roommates.Count==0,"and out again: "+Fk.line);Pick_("Do you want to be my roommate");Must(s.works.roommates.Count==1,"and in once more: "+Fk.line);Bye();
 var back=JsonUtility.FromJson<ExpeditionSave>(JsonUtility.ToJson(s));Must(back.residents.First(r=>r.id==no.id).promised,"the promise is in the save");}
}
// A roommate who was told to stay on the ship before: SAVE is a save with one (sim3.dll lodged)
static Vector3 Fl3(Vector2 p,SiteView v){p+=Cw.Origin;return new Vector3(p.x,v.at.y,p.y);}
static void Lodged_(){SpaceView.Loud=FrontierView.Loud=false;Fair=true;
 ExpeditionSave Read(){var q=JsonUtility.FromJson<ExpeditionSave>(System.IO.File.ReadAllText(Environment.GetEnvironmentVariable("SAVE")));return q;}
 foreach(bool old in new[]{true,false}){var s=Read();var m=s.works.roommates.First();var r=s.residents.First(q=>q.id==m.who);string n=r.look.callsign;Must(s.works.aboard.Contains(r.id),"in the save "+n+" is a roommate and on the ship");
  if(!old)s.works.roommates.Clear();
  Begin(s);Secs(25,null,()=>Doing=="Ashore");Secs(4);Calm_();Must(Doing=="Ashore","ashore on "+typeof(SpaceDirector).GetProperty("Whereat",B).GetValue(d));var L=Get<ResidentLives>("lives");var lg=Get<Lodging>("lodging");
  if(old)Must(!L.Aboard(r)&&s.works.aboard.Count==5,"an older save: they have left the ship, the others stay on it");
  else{Must(L.Aboard(r),"on the ship");var room=lg.Room();Must(room!=null,"there is room, with "+lg.Free+" beds to spare");lg.Take(r,room,DateTime.UtcNow);Must(!L.Aboard(r)&&L.Lodge(r)==null&&L.Afar(r)!=null,"asked in: off the ship");}
  Must(L.Words(r,DateTime.UtcNow).StartsWith("At your place on"),L.Words(r,DateTime.UtcNow));
  var v=lg.House(lg.Of(r));Set("feet",v.at+new Vector3(0,0,-14));Call("Meet");Secs(10);Calm_();var ag=Cw.Around.FirstOrDefault(a=>a.who.id==r.id);Must(ag!=null,n+" is at the house, among "+Cw.Around.Count);
  if(ag!=null){int inside=0,fire=0,all=0,stuck=0;var was=ag.at;float since=0;Secs(200,()=>{all++;if(v.Shelters(ag.actor.ground+Vector3.up*.1f))inside++;if(ag.sat>.5f||ag.task?.doing==ResidentAgent.Doing.Sit&&ag.task.waited>0)fire++;
    if(ag.task?.to==null||(ag.task.to.Value-ag.at).magnitude<1.2f||(ag.at-was).magnitude>.8f){was=ag.at;since=Time.time;}else if(Time.time-since>4f)stuck++;});
   Console.WriteLine($"   in the room {100f*inside/all:0} %, by a fire {100f*fire/all:0} %");Must(stuck<all*.01f,$"never stuck at a wall: {100f*stuck/all:0.0} % of the time");Must(inside>0&&fire>0||inside>all*.9f,"gets from the one to the other");
   Call("StartTalking",ag);Must(Fk.options.Any(o=>o.text.StartsWith("Stay on the ship")),"can be told to stay on the ship again");Pick_("Where do you live");Console.WriteLine("   "+string.Join(" / ",Fk.options.Select(o=>o.text)));Pick_("How do you like");Bye();
   Call("StartTalking",ag);Pick_("Stay on the ship");Secs(1);Must(L.Aboard(r)&&s.works.roommates.Count==1,"back on the ship, with the bed kept");Call("OpenHome");Must(Fk.Sheet.page.rows.Any(q=>q.note=="on your ship now"),"and the page says so");
   var again=JsonUtility.FromJson<ExpeditionSave>(JsonUtility.ToJson(s));new Lodging(again.works,()=>new (string,SiteView)[0],()=>"");Must(again.works.aboard.Contains(r.id),"which holds after loading");}
 }
}
// Somebody is changed from the pause menu while they stand there. SAVE as for lodged
static void Altered_(){SpaceView.Loud=FrontierView.Loud=false;Fair=true;
 var s=JsonUtility.FromJson<ExpeditionSave>(System.IO.File.ReadAllText(Environment.GetEnvironmentVariable("SAVE")));Begin(s);var r=s.residents.First(q=>q.id==s.works.roommates[0].who);Call("Altered",r,true);Must(true,"in flight, with nobody about");
 Secs(25,null,()=>Doing=="Ashore");Secs(4);Calm_();var L=Get<ResidentLives>("lives");var lg=Get<Lodging>("lodging");Set("feet",lg.House(lg.Of(r)).at+new Vector3(0,0,-14));Call("Meet");Secs(10);Calm_();
 var a=Cw.Around.First(q=>q.who.id==r.id);var before=L.Mind(r).Summary;(r.alignment,r.personality)=(Alignment.Villain,"UK roadman, drunk, grumpy");Call("Altered",r,false);
 Must(a.mind.Is("roadman")&&a.mind.Is("drunk")&&L.Mind(r).Is("roadman"),before+" -> "+L.Mind(r).Summary);
 var old=a.actor;var at=a.actor.ground;var look=r.look.Clone();look.callsign="BIG HAK";look.gender=r.look.gender;r.look=look;Call("Altered",r,true);
 Must(a.actor!=old&&(a.actor.ground-at).magnitude<.01f&&r.look.callsign=="BIG HAK","a new body in the same spot");Secs(20);Must(Cw.Around.Count(q=>q.who.id==r.id)==1,"and goes on: "+a.task?.doing);
 Call("StartTalking",a);Must(Fk.options.Count()>2,"can be talked to");Bye();
}
}}
