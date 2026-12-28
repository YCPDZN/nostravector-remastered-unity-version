using System;using System.IO;using System.Collections;using UnityEngine.InputSystem;using System.Linq;using System.Collections.Generic;using System.Globalization;using System.Text;using System.Text.RegularExpressions;using Unity.Mathematics;using UnityEngine;
namespace Nostravector{
// Stages a scene with the real code of the game and writes down everything that would be drawn. look.py turns that into a picture.
//   sim3.dll look <folder> <scene> [<scene> ...]
public static class Look3{public static void Go(string[] a)=>Run3.Look(a);}
public static partial class Run3{
 static string F(float f)=>float.IsFinite(f)?f.ToString("R",CultureInfo.InvariantCulture):"0";
 static string V(params float[] f)=>"["+string.Join(",",f.Select(F))+"]";
 static string V(Vector3 v)=>V(v.x,v.y,v.z);static string L(Color c){var l=c.linear;return V(l.r,l.g,l.b);}
 static readonly HashSet<string> Painted=new(){"_ArmourTint","_TrimTint","_HairTint","_SkinTint"};

 /// <summary>What a material file says, with what the game has set over it.</summary>
 static Dictionary<string,string> Props(Material m){
  var d=new Dictionary<string,string>();string f=G+(m.from??m.name)+".mat";
  if(File.Exists(f)){var s=File.ReadAllText(f);
   foreach(Match q in Regex.Matches(s,@"- (_\w+): \{r: ([^,]+), g: ([^,]+), b: ([^,]+), a: ([^}]+)\}")){var c=new Color(float.Parse(q.Groups[2].Value),float.Parse(q.Groups[3].Value),float.Parse(q.Groups[4].Value),float.Parse(q.Groups[5].Value));if(Painted.Contains(q.Groups[1].Value)){float al=c.a;c=c.linear;c.a=al;}d[q.Groups[1].Value]=V(c.r,c.g,c.b,c.a);}
   foreach(Match q in Regex.Matches(s,@"- (_\w+): (-?[\d.e+-]+)\r?\n"))d[q.Groups[1].Value]=V(float.Parse(q.Groups[2].Value));
   foreach(Match q in Regex.Matches(s,@"- (_\w+):\s+m_Texture: \{fileID: \d+, guid: (\w+)"))d[q.Groups[1].Value]="\"guid:"+q.Groups[2].Value+"\"";}
  foreach(var k in m.p)d[k.Key]=k.Value switch{float x=>V(x),Vector4 v=>V(v.x,v.y,v.z,v.w),Color c=>Painted.Contains(k.Key)?V(c.linear.r,c.linear.g,c.linear.b,c.a):V(c.r,c.g,c.b,c.a),Texture2D t=>"\""+Tex(t)+"\"",_=>"null"};
  return d;}
 static BinaryWriter bin;static Dictionary<object,string> texs;static List<string> texRows;
 static string Tex(Texture2D t){if(texs.TryGetValue(t,out var n))return n;
  if(t.halves!=null){n="t"+texs.Count;texRows.Add($"\"{n}\":{{\"kind\":\"half\",\"w\":{t.width},\"h\":{t.height},\"at\":{bin.BaseStream.Position}}}");foreach(var h in t.halves)bin.Write(h);}
  else if(t.px!=null){n="t"+texs.Count;texRows.Add($"\"{n}\":{{\"kind\":\"byte\",\"w\":{t.width},\"h\":{t.height},\"at\":{bin.BaseStream.Position}}}");foreach(var c in t.px){Color32 q=c;bin.Write(q.r);bin.Write(q.g);bin.Write(q.b);bin.Write(q.a);}}
  else n=t.name.StartsWith("@")?t.name:"file:"+t.name;
  return texs[t]=n;}

 static void Dump(string to){
  Directory.CreateDirectory(Path.GetDirectoryName(to));texs=new();texRows=new();var meshes=new Dictionary<Mesh,int>();var rows=new List<string>();var draws=new List<string>();
  using var file=File.Create(to+".bin");bin=new BinaryWriter(file);
  int Put(Mesh m){if(meshes.TryGetValue(m,out int k))return k;var q=new List<string>();int n=m.vertices.Length;
   void At(string name){while(file.Position%4!=0)bin.Write((byte)0);q.Add($"\"{name}\":{file.Position}");}
   At("pos");foreach(var v in m.vertices){bin.Write(v.x);bin.Write(v.y);bin.Write(v.z);}
   if(m.normals.Length==n){At("n");foreach(var v in m.normals){bin.Write(v.x);bin.Write(v.y);bin.Write(v.z);}}
   if(m.colors32.Length==n){At("c");foreach(var c in m.colors32){bin.Write(c.r);bin.Write(c.g);bin.Write(c.b);bin.Write(c.a);}}
   if(m.tangents?.Length==n){At("t");foreach(var v in m.tangents){bin.Write(v.x);bin.Write(v.y);bin.Write(v.z);bin.Write(v.w);}}
   if(m.uv?.Length==n){At("uv");foreach(var v in m.uv){bin.Write(v.x);bin.Write(v.y);bin.Write(0f);bin.Write(0f);}}
   if(m.u0?.Length==n){At("u0");foreach(var v in m.u0){bin.Write(v.x);bin.Write(v.y);bin.Write(v.z);bin.Write(v.w);}}
   if(m.u1?.Length==n){At("u1");foreach(var v in m.u1){bin.Write(v.x);bin.Write(v.y);bin.Write(v.z);bin.Write(v.w);}}
   At("i");foreach(int t in m.triangles)bin.Write(t);
   rows.Add($"{{\"n\":{n},\"count\":{m.triangles.Length},{string.Join(",",q).Replace("\"n\":","\"nrm\":")}}}");return meshes[m]=rows.Count-1;}
  foreach(var g in World.all.ToArray()){if(g.dead||!g.activeInHierarchy)continue;var r=g.comps.OfType<MeshRenderer>().FirstOrDefault();var f=g.comps.OfType<MeshFilter>().FirstOrDefault();
   if(r==null||f==null||!r.enabled||f.sharedMesh==null||f.sharedMesh.triangles.Length==0||r.sharedMaterial==null)continue;
   var x=g.transform.localToWorldMatrix;var m=r.sharedMaterial;
   draws.Add($"{{\"name\":\"{g.name.Replace("\"","")}\",\"mesh\":{Put(f.sharedMesh)},\"m\":{V(x.c0.x,x.c0.y,x.c0.z,0,x.c1.x,x.c1.y,x.c1.z,0,x.c2.x,x.c2.y,x.c2.z,0,x.c3.x,x.c3.y,x.c3.z,1)},\"mat\":\"{m.from??m.name}\",\"props\":{{{string.Join(",",Props(m).Select(k=>$"\"{k.Key}\":{k.Value}"))}}}}}");}
  var lamps=World.all.Where(g=>!g.dead&&g.activeInHierarchy).SelectMany(g=>g.comps.OfType<Light>()).Where(l=>l.enabled&&l!=key&&l.intensity>0).Select(l=>$"{{\"point\":{(l.type==LightType.Point?"true":"false")},\"at\":{V(l.type==LightType.Point?l.transform.position:-(l.transform.rotation*Vector3.forward))},\"c\":{V(l.color.linear.r*l.intensity,l.color.linear.g*l.intensity,l.color.linear.b*l.intensity)},\"range\":{F(l.range)}}}");
  var t=cam.transform;var k=key.color.linear;var mirror=RenderSettings.customReflectionTexture as Cubemap;
  string cube="null";if(mirror!=null){while(file.Position%4!=0)bin.Write((byte)0);cube=$"{{\"size\":{mirror.width},\"at\":{file.Position}}}";foreach(var side in mirror.f)foreach(var c in side){bin.Write(c.r);bin.Write(c.g);bin.Write(c.b);bin.Write(1f);}}
  File.WriteAllText(to+".json",$"{{\"time\":{F(Time.time)},\"fov\":{F(cam.fieldOfView)},\"near\":{F(cam.nearClipPlane)},\"far\":{F(cam.farClipPlane)},\"eye\":{V(t.position)},\"right\":{V(t.rotation*Vector3.right)},\"up\":{V(t.rotation*Vector3.up)},\"ahead\":{V(t.rotation*Vector3.forward)},\"key\":{{\"to\":{V(-(key.transform.rotation*Vector3.forward))},\"c\":{V(k.r*key.intensity,k.g*key.intensity,k.b*key.intensity)}}},\"ambient\":[{L(RenderSettings.ambientSkyColor)},{L(RenderSettings.ambientEquatorColor)},{L(RenderSettings.ambientGroundColor)}],\"lights\":[{string.Join(",",lamps)}],\"globals\":{{{string.Join(",",Shader.g.Select(q=>$"\"{q.Key}\":{V(q.Value.x,q.Value.y,q.Value.z,q.Value.w)}"))}}},\"cube\":{cube},\"sky\":{{{string.Join(",",Props(RenderSettings.skybox).Select(q=>$"\"{q.Key}\":{q.Value}"))}}},\"meshes\":[{string.Join(",",rows)}],\"textures\":{{{string.Join(",",texRows)}}},\"draws\":[{string.Join(",",draws)}]}}");
  bin.Flush();Console.WriteLine($"{to}: {draws.Count} things, {file.Length/1048576} MB, {Doing}, {Ui.place}");}

 /// <summary>Waits until the ground and the pictures of the worlds are ready, as they are after a few seconds in the game.</summary>
 static void Quiet(float most=14){var watch=System.Diagnostics.Stopwatch.StartNew();int still=0;while(watch.Elapsed.TotalSeconds<most&&still<25){Frame();System.Threading.Thread.Sleep(4);bool busy=H.bodies.Any(b=>b.painting!=null);foreach(var b in H.bodies)if(b.land!=null&&(int)typeof(WorldLand).GetField("working",B).GetValue(b.land)>0)busy=true;still=busy?0:still+1;}}
 static void In(string system,bool docked=false,string port=""){var s=new ExpeditionSave();s.space=new SpaceSave{credits=60000,cells=9,rockets=6,taught=true,system=system,docked=docked,port=port};SpaceView.Loud=false;Begin(s);cam.nearClipPlane=.25f;cam.farClipPlane=90000;if(!docked)typeof(SpaceDirector).GetField("raidIn",B).SetValue(d,9999f);}
 static StarSystem Has(string sort,out string world,int skip=0){foreach(var y in Galaxy.Systems)foreach(var w in y.worlds){if(w.kind=="station"||w.minor||y.id=="sol")continue;bool ok=sort=="gas"?w.kind=="gas":w.kind!="gas"&&new WorldRelief(w,Mathf.Max(w.radius,45)*3).sort==sort;if(ok&&skip--==0){world=w.id;return y;}}throw new Exception("no "+sort);}
 /// <summary>In front of a world, with so much of it lit.</summary>
 static void Before(Heavens.Body b,float far,float turn){var way=Day(b,turn);Here=b.at+(double3)(float3)way*(double)(b.radius*far);Heading=Quaternion.LookRotation(-way,Vector3.up);Still();}
 static void Still(){Set("speed",0f);Set("push",0f);Set("rate",Vector2.zero);d.Call("Settle");}
 static void Ashore(Heavens.Body b,float turn,float look){var way=Day(b,turn);Vector3? spot=null;for(int i=0;i<60&&spot==null;i++){Here=b.at+(double3)(float3)(Quaternion.AngleAxis(i*1.7f,Vector3.up)*way)*(double)(b.radius+200);spot=(Vector3?)typeof(SpaceDirector).GetMethod("Spot",B).Invoke(d,new object[]{b});}
  if(spot==null){Console.WriteLine("nowhere to land");return;}save.space.ground=new Grounded{world=b.world.id,x=spot.Value.x,y=spot.Value.y,z=spot.Value.z};Set("shipAt",(double3)typeof(SpaceDirector).GetMethod("Ground",B).Invoke(d,new object[]{b,spot.Value})+(double3)(float3)spot.Value*(double)SpaceStation.Stand);
  var turn_=(Quaternion)typeof(SpaceDirector).GetMethod("Facing",B).Invoke(null,new object[]{spot.Value,40f});Set("shipTurn",turn_);var ship=Get<ShipModel>("ship");SpaceStation.Legs(ship.transform,ship.design);
  typeof(SpaceDirector).GetMethod("Ashore",B).Invoke(d,new object[]{b,true,null});Frame();Set("feet",new Vector3(16,0,-14));Set("orbit",Get<float>("orbit")+look);Set("tilt",4f);Quiet();
  // Somebody to measure it by: the stand-in has no bodies
  var pen=new Pen();pen.Paint(new Color(.75f,.78f,.82f)).Tube(new Vector3(0,0,0),new Vector3(0,1.45f,0),.17f,.23f,10).Paint(new Color(.2f,.45f,.9f)).Dome(new Vector3(0,1.66f,0),Vector3.one*.14f,-1,1,10,6);Shown.Under(Get<PrologueActor>("walker").transform,pen,"Somebody",false);Frame();}

 static float N_(string s)=>s[0]==(char)109?-float.Parse(s.Substring(1)):float.Parse(s);
 public static void Look(string[] a){string dir=a[1]+"/";foreach(var what in a.Skip(2)){var q=what.Split('-');World.all.Clear();
  if(q[0]=="earth"){SpaceDirector.FromEarth=true;In("sol");Quiet();Still();Quiet(3);}
  else if(q[0]=="orbit"){var y=Has(q[1],out var w,q.Length>2?int.Parse(q[2]):0);In(y.id);Before(W(w),2.5f,.9f);Quiet();}
  else if(q[0]=="low"){var y=Has(q[1],out var w,q.Length>2?int.Parse(q[2]):0);In(y.id);var b=W(w);var way=Day(b,.75f);Over(b,way,140,Vector3.Cross(way,Vector3.up));Heading=Heading*Quaternion.Euler(6,0,0);Still();Quiet();Here=Here;Still();Frame();}
  else if(q[0]=="foot"){var y=Has(q[1],out var w,q.Length>2?int.Parse(q[2]):0);In(y.id);Ashore(W(w),.7f,150);}
  else if(q[0]=="dusk"){var y=Has(q[1],out var w,q.Length>2?int.Parse(q[2]):0);In(y.id);Ashore(W(w),1.42f,150);}
  else if(q[0]=="night"){var y=Has(q[1],out var w,q.Length>2?int.Parse(q[2]):0);In(y.id);Ashore(W(w),2.6f,150);}
  else if(q[0]=="mars"){In("sol");Ashore(W("mars"),.7f,150);}
  else if(q[0]=="port"){In("sol");var p=q[1]=="den"?H.den:q[1]=="small"?H.ports.First(z=>z.station.id=="mars"):H.ports[0];Here=p.at+(double3)(float3)(p.turn*new Vector3(520,190,1050));Heading=Quaternion.LookRotation((Vector3)(float3)(p.at+(double3)(float3)(p.turn*new Vector3(0,0,60))-Here));Set("lair",Enum.Parse(typeof(SpaceDirector).GetNestedType("Lair",B),"Beaten"));Still();Quiet(25);Console.WriteLine($"tiles {W("mars").land.Tiles} ready {W("mars").land.Ready} feet {Ft}");}
  else if(q[0]=="flower"){In("malana");var p=H.ports[0];int v=q.Length>1?int.Parse(q[1]):0;if(q.Length>2&&q[2]=="shut"){Archiostal.Alarm();Archiostal.Tick(false,false,8);}var eye=v==0?new Vector3(900,420,3300):v==1?new Vector3(260,-330,620):v==2?new Vector3(-1500,500,-1500):v==3?new Vector3(120,60,900):new Vector3(-500,-900,1500);var on=v==1?new Vector3(0,-430,40):v==3?new Vector3(-200,200,0):Vector3.zero;Here=p.at+(double3)(float3)(p.turn*eye);Heading=Quaternion.LookRotation(p.turn*(on-eye),p.turn*Vector3.up);Still();Quiet(25);}
  else if(q[0]=="hall"){In("sol",true);if(q[1]=="den"){string den=H.den.station.id;World.all.Clear();In("sol",true,den);}Secs(1.5f);if(q.Length>2){Set("orbit",Get<float>("orbit")+float.Parse(q[2]));Secs(.5f);}Quiet(3);}
  else if(q[0]=="fight"){In("sol");Here=new double3(200000,9000,60000);Set("push",.7f);save.space.kills=9;typeof(SpaceDirector).GetMethod("Raid",B).Invoke(d,null);var foes=Get<System.Collections.IList>("foes");
   Guns(2.2f,()=>false);var f=foes[0];var at=(double3)f.GetType().GetField("at").GetValue(f);Here=at-(double3)(float3)(Heading*new Vector3(10,-14,230));if(foes.Count>1){var g=foes[1];g.GetType().GetField("at").SetValue(g,Here+(double3)(float3)(Heading*new Vector3(-75,35,190)));}UnityEngine.InputSystem.Mouse.current.leftButton.isPressed=true;Secs(.12f);
   var bl=Get<Blasts>("blasts");bl.Boom(Here+(double3)(float3)(Heading*new Vector3(70,25,260)),24,Vector3.zero,Color.gray,8);Get<ShipModel>("ship").Struck(Get<ShipModel>("ship").transform.position+Heading*new Vector3(20,20,40));Secs(.3f);UnityEngine.InputSystem.Mouse.current.leftButton.isPressed=false;}
  else if(q[0]=="cave"){Dolls.Seen=true;FrontierView.Loud=SpaceView.Loud=false;int f=int.Parse(q[1]);var s=Told();s.station.climbed=f-1;SpaceView.Loud=false;In_(f,s);cam.nearClipPlane=.25f;float on=q.Length>2?float.Parse(q[2]):0;var at=Ft;float gone=0;
   while(gone<on){var t=Cave.Toward(at,Cave.throne?Cavern.Seat-new Vector3(0,0,4):Cave.up+Cave.upWay*1.5f);var st=(t-at).normalized*.2f;if((t-at).magnitude<.3f)break;at=Cave.Inside(at+st,.4f);gone+=.2f;}
   if(Cave.throne)Cave.shut=on<20;Set("feet",at);var ahead=Cave.Toward(at,Cave.throne?Cavern.Seat:Cave.up);Set("orbit",Ang(ahead-at)+(q.Length>3?float.Parse(q[3]):0));Set("facing",Get<float>("orbit"));foreach(var mate in (System.Collections.IEnumerable)Get<object>("allies")){var c=(Companion)mate.GetType().GetField("who").GetValue(mate);c.who.Put(Cave.Inside(at+Quaternion.Euler(0,Ang(ahead-at),0)*new Vector3(c.side,0,1.2f),.4f),Get<float>("orbit"));}Set("placed",false);Secs(q.Length>4?float.Parse(q[4]):.5f);}
  else if(q[0]=="deck"){Dolls.Seen=true;FrontierView.Loud=SpaceView.Loud=false;int num=q[1]=="nostra"?0:q[1]=="jewel"?Decks.Jewel:int.Parse(q[1]);var s=Rich();s.station.joined=s.station.fled=true;s.station.company.Add("nico");s.residents=Settlers(6);foreach(var r in s.residents)Quarters.Take(s,r);if(num!=0){s.space.ships.Add(new OwnedShip{number=num});s.space.flying=1;}s.space.system="sol";Begin(s);SpaceView.Loud=false;cam.nearClipPlane=.25f;cam.farClipPlane=90000;Set("raidIn",9999f);Before(W("earth"),3f,.9f);if(q.Length>5)Heading=Heading*Quaternion.Euler(0,float.Parse(q[5]),0);Quiet();
   d.StartCoroutine((System.Collections.IEnumerator)Call("Boards",int.Parse(q[2]),"lift"));Secs(4,null,()=>Doing=="Walks"&&Dk!=null);
   if(q.Length>3){var pl=Dk[On_].places[Math.Min(Dk[On_].places.Count,int.Parse(q[3]))-1];Set("feet",Dk.Inside(On_,new Vector3(pl.at.x,0,pl.at.y),.4f));Set("facing",pl.face);Set("orbit",pl.face);}if(q.Length>4)Set("orbit",Get<float>("orbit")+N_(q[4]));Set("placed",false);Secs(1.2f);Quiet(4);
   Console.WriteLine($"{Dk.ship.name} deck {On_}: {string.Join(", ",Dk[On_].places.Select(z=>z.number+" "+z.name))}");}
  else if(q[0]=="kar"||q[0]=="karsay"){Dolls.Seen=true;FrontierView.Loud=SpaceView.Loud=false;var s=Risen_();s.station.jamesBeaten=s.station.erisFallen=s.station.erisTold=s.station.charonBack=s.station.hakCalled=true;s.space.system="janira";var g=Karribassa.At(Karribassa.Pad);s.space.ground=new Grounded{world="janira",x=g.x,y=g.y,z=g.z,yaw=180};Begin(s);SpaceView.Loud=false;cam.nearClipPlane=.25f;cam.farClipPlane=90000;Secs(20,null,()=>Doing=="Ashore");Secs(3);var root=Get<Transform>("city");float F_(int i,float or)=>q.Length>i?N_(q[i]):or;
   if(q[0]=="karsay"){Set("feet",FigOf("hak").ground+root.TransformDirection(new Vector3(.4f,0,3)));Secs(.3f);Quiet(20);d.StartCoroutine((IEnumerator)Call("Emperor"));int line=(int)F_(1,0);for(int i=0;i<line;i++){Secs(.6f);Press(Keyboard.current.enterKey);Secs(.2f);Press(Keyboard.current.enterKey);}Secs(1.2f);}
   else{Set("feet",(((Vector3 at,Vector3 way,float high))Call("Onto",root.TransformPoint(new Vector3(F_(2,0),0,F_(1,60))))).at);Secs(.4f);var look=root.TransformPoint(new Vector3(F_(4,0),0,F_(3,-30)));Set("orbit",Ang(look-Ft));Set("facing",Ang(look-Ft));Set("tilt",F_(5,2));Set("placed",false);Quiet(22);}}
  else if(q[0]=="jam"){Dolls.Seen=true;FrontierView.Loud=SpaceView.Loud=false;Below_(Risen_());SpaceView.Loud=false;cam.nearClipPlane=.1f;if(q.Length>2&&q[2]=="fight"){Walk_(()=>new Vector3(0,0,42),16);Secs(40,()=>{if(fr%20==0)Press(Keyboard.current.escapeKey);},()=>Doing=="Walks");var p=Pont_;int ph=q.Length>4?int.Parse(q[4]):1;p.GetType().GetField("phase").SetValue(p,ph);Call("Starts",Enum.Parse(p.GetType().GetNestedType("Does"),q[3]));float wait=q.Length>5?float.Parse(q[5])/100f:.5f;Secs(wait);Set("orbit",Ang(Of__<Vector3>(p,"at")-Ft));Set("placed",false);Frame();}
   else{Set("feet",new Vector3(0,0,float.Parse(q[1])));Set("orbit",q.Length>2?N_(q[2]):0f);Set("placed",false);foreach(var mate in (System.Collections.IEnumerable)Get<object>("allies")){var c=(Companion)mate.GetType().GetField("who").GetValue(mate);c.who.Put(Ft+new Vector3(c.side,0,1.4f),0);}Secs(.4f);}}
  else if(q[0]=="court"||q[0]=="moon"){Dolls.Seen=true;FrontierView.Loud=SpaceView.Loud=false;bool far=q[0]=="moon";var s=Warned_();var g=far?Erisconos.Landing:Erisconos.At(Erisconos.Pad);string id=far?"charon":"eris";s.space.ground=new Grounded{world=id,x=g.x,y=g.y,z=g.z,yaw=180};Begin(s);SpaceView.Loud=false;cam.nearClipPlane=.25f;cam.farClipPlane=90000;Secs(14,null,()=>Doing=="Ashore");Secs(3);
   float F_(int i,float or)=>q.Length>i?N_(q[i]):or;var root=Get<Transform>(far?"reactor":"court");
   if(q.Length>1&&q[1]=="say"){Set("feet",FigOf(far?"charon":"nyrexia").ground+root.TransformDirection(new Vector3(.4f,0,3)));Secs(.3f);Set("orbit",Ang(root.position-Ft));Quiet(25);var f=FindFig(far?"charon":"nyrexia");d.StartCoroutine((IEnumerator)Call(far?"Robots":"Princess"));int line=(int)F_(2,0);for(int i=0;i<line;i++){Secs(.6f);Press(Keyboard.current.enterKey);Secs(.2f);Press(Keyboard.current.enterKey);}Secs(1.2f);Console.WriteLine("angle "+Get<int>("angleOf"));}
   else{Set("feet",(((Vector3 at,Vector3 way,float high))Call("Onto",root.TransformPoint(new Vector3(F_(2,0),0,F_(1,far?9:60))))).at);var look=root.TransformPoint(new Vector3(F_(4,0),0,F_(3,far?0:-30)));Set("orbit",Ang(look-Ft));Set("facing",Ang(look-Ft));Set("tilt",F_(5,2));Set("placed",false);Quiet(25);}}
  else if(q[0]=="hermit"){Dolls.Seen=true;FrontierView.Loud=SpaceView.Loud=false;var s=Told();s.space.ground=new Grounded{world="mars",x=Olympus.At(25).x,y=Olympus.At(25).y,z=Olympus.At(25).z,yaw=180};SpaceView.Loud=false;Begin(s);SpaceView.Loud=false;cam.nearClipPlane=.25f;cam.farClipPlane=90000;Secs(14,null,()=>Doing=="Ashore");
   if(Environment.GetEnvironmentVariable("SPIN") is string spin){}
   var hut=Get<Transform>("hermit");Set("feet",(((Vector3 at,Vector3 way,float high))Call("Onto",hut.TransformPoint(new Vector3(q.Length>2?N_(q[2]):2,0,q.Length>1?N_(q[1]):6)))).at);var look=hut.TransformPoint(new Vector3(0,0,q.Length>3?N_(q[3]):Olympus.Hut));Set("orbit",Ang(look-Ft));Set("tilt",6f);Set("placed",false);Quiet(25);Console.WriteLine($"tiles {W("mars").land.Tiles} ready {W("mars").land.Ready} feet {Ft}");}
  else if(q[0]=="jump"){In("sol");Quiet(2);d.StartCoroutine((System.Collections.IEnumerator)typeof(SpaceDirector).GetMethod("Jump",B).Invoke(d,new object[]{Galaxy.Near(Galaxy.Sol,1).First()}));Secs(1.7f);}
  else if(q[0]=="town"){Dolls.Seen=true;FrontierView.Loud=false;var word=q[1].Replace('_',' ');int skip=q.Length>4?int.Parse(q[4]):0;foreach(var y in Galaxy.Systems)foreach(var w in y.worlds){if(w.kind is "gas" or "station"||w.minor||w.id=="earth"||!Populace.Realm(w).Contains(word)||skip-->0)continue;Begin(Life(null,y.id,"",false));SpaceView.Loud=false;cam.nearClipPlane=.25f;cam.farClipPlane=90000;Set("raidIn",9999f);if(!Town(W(w.id)))continue;Feet=new Vector3(0,0,q.Length>3?-float.Parse(q[3]):-20);Set("orbit",q.Length>2?float.Parse(q[2]):0f);Set("tilt",8f);Quiet(6);Secs(1);goto done;}done:;}
  else if(q[0]=="cabins"){Dolls.Seen=true;FrontierView.Loud=SpaceView.Loud=false;Begin(Life(Settlers(30)));SpaceView.Loud=false;cam.nearClipPlane=.25f;Secs(2);Feet=new Vector3(q.Length>1?float.Parse(q[1]):-22,0,-2);Set("orbit",q.Length>2?float.Parse(q[2]):190f);Set("tilt",8f);Secs(1.5f);}
  else if(q[0]=="gang"){Dolls.Seen=true;FrontierView.Loud=SpaceView.Loud=false;Begin(Life(Settlers(30,true)));SpaceView.Loud=false;cam.nearClipPlane=.25f;Secs(3);Feet=new Vector3(0,0,10);Set("metAt",-99f);for(int go=0;go<9&&Bt.Many<2;go++){Bt.Stop(null);Am.Leave();Secs(1);Am.Now();Secs(20,null,()=>Bt.On);if(Bt.On)Fights(q.Length>1?float.Parse(q[1]):26);}}
  else if(q[0]=="chat"){Dolls.Seen=true;FrontierView.Loud=SpaceView.Loud=false;Begin(Life(Settlers(30)));SpaceView.Loud=false;cam.nearClipPlane=.25f;Secs(3);Meets(Cr.Around.First(a=>a.who is Stranger s&&s.id.Contains(q.Length>1?q[1]:"dock.sol")&&(q.Length>1||!s.id.Contains("desk"))));Secs(2);}
  else {Console.WriteLine("no scene "+what);continue;}
  Dump(dir+what);}}
}}
