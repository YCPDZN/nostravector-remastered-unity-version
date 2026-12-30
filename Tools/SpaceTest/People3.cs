using System;using System.Collections.Generic;using System.Linq;using UnityEngine;using Unity.Mathematics;using UnityEngine.UIElements;
// Stand-ins for what the people of the game lean on: a body with bones and nothing on them, the catalogue, the view that shows conversations and bouts.
namespace Nostravector{
public class WandererIdle:MonoBehaviour{}
public class WandererBody:MonoBehaviour{public Renderer skin_;float high_=0;public void Made(Renderer r,float h){skin_=r;high_=h;}public float SpeaksUntil;public int EyeCount=>0;public Vector3 Eye(int i)=>Vector3.zero;public void Possess(float g,bool s){}public void DyeCape(Color c){}public void Dye(Color a,Color b){}public void Bareheaded(){}
 public float Height=1.85f;public bool Painted,cape,Packed,TakesHead=true,HasBeard,IsWhole=true;public float dusk;public string said;
 public WandererBody(){}
 public void WearCape(bool b){cape=b;}public void Speak(AudioSource a,string s,float f){said=s;}public void Hush(){}public void Apply(WandererLook l,SpeciesEntry e){}public void EmptyHands(){}public void LetLimbsPart(){}public void Darken(float f){dusk=f;}public void Drift(float f){}public void Drift(Vector3 f){}
 public void Skeleton(){Transform B(string n,Transform p,float x,float y,float z){var t=new GameObject(n).transform;t.SetParent(p,false);t.localPosition=new Vector3(x,y,z);return t;}
  var h=B("Hips",transform,0,.95f,0);var c=B("Chest",h,0,.3f,0);B("Head",c,0,.35f,0);foreach(var(s,x)in new[]{("L",-1f),("R",1f)}){var a=B("Arm_"+s,c,x*.2f,.25f,0);var f=B("Forearm_"+s,a,0,-.28f,0);B("Hand_"+s,f,0,-.26f,0);var t=B("Thigh_"+s,h,x*.1f,-.05f,0);var k=B("Shin_"+s,t,0,-.44f,0);B("Foot_"+s,k,0,-.42f,.05f);}}}
public enum Blow{Plain,Heavy,Blocked,Opening,Flash}
public class Local{public string name,role;public string[] lines;public bool Needed=>false;}
public static class Dolls{
 public static bool Seen;
 static Color C(uint h)=>new Color((h>>16&255)/255f,(h>>8&255)/255f,(h&255)/255f);
 // Every people in a colour of its own, so that a picture shows who is in the majority
 public static SpeciesCatalog Catalog(){var c=ScriptableObject.CreateInstance<SpeciesCatalog>();var skins=new Dictionary<Species,uint>{[Species.Human]=0xC79A7A,[Species.Chompy]=0xE8C04A,[Species.Grek]=0x5AA84A,[Species.Erisian]=0x8A7AD8,[Species.Taredesiban]=0xD8584A};
  var shelf=new GameObject("Dolls").transform;shelf.gameObject.SetActive(false);var l=new List<SpeciesEntry>();foreach(Species s in Enum.GetValues(typeof(Species))){var skin=C(skins.TryGetValue(s,out var h)?h:0x808080);var g=new GameObject("Doll "+s);g.transform.SetParent(shelf,false);var b=g.AddComponent<WandererBody>();b.Skeleton();if(Seen)Flesh(b,skin);
   var coats=new[]{C(0x4A5A78),C(0x6E4A3A),C(0x3A6A5A),C(0x8A8A92)};var w=new Wardrobe{outfits=new[]{new Outfit{name="a",body=b},new Outfit{name="Terra Imperia",body=b,uniform=true}},faces=new[]{new Face{name="f"}},hair=new[]{new HairStyle{name="h"}}};
   l.Add(new SpeciesEntry{species=s,homeLabel="",home="",lore=new[]{""},skin=new[]{skin},hair=coats,armour=coats,trim=coats,visor=coats,male=b,female=b,maleWardrobe=w,femaleWardrobe=w});}
  c.entries=l.ToArray();var nico=new GameObject("Nico");nico.transform.SetParent(shelf,false);var nb=nico.AddComponent<WandererBody>();nb.Skeleton();if(Seen)Flesh(nb,C(0xC79A7A));var khaz=new GameObject("Khazglar");khaz.transform.SetParent(shelf,false);var kb=khaz.AddComponent<WandererBody>();kb.Skeleton();if(Seen)Flesh(kb,C(0x6E8A5A));var all=new List<WandererBody>{nb,kb};foreach(var (n,rgb) in new[]{("DariusAncin",0x8A9098),("JosiahWilliams",0x5A6A84),("LordZark",0x5A1810),("CatharsisHawthorne",0x2A2E38),("Draven",0xC04A52),("Taravesh",0x1C1A1C),("TajiriJuko",0x3A3E4A),("CatharsisOrion",0x5A2A20),("Charon",0x6A7480),("Irie",0x7A4A32),("Kizna",0xC8CDD6),("Nyrexia",0x9FB0E0),("Vishara",0xB9A8E8),("Alexia",0x8C6AB0),("JamesPontifex",0x4A4F5C),("HakChompjak",0x5E8A4C),("ThomasHawthorne",0x2E2A33),("Tigris",0x8A5A2A),("PontifexMaximus",0xC9A24A),("SisterOfHawthorne",0x9A2A3A)}){var o=new GameObject(n);o.transform.SetParent(shelf,false);var w=o.AddComponent<WandererBody>();w.Skeleton();if(Seen)Flesh(w,C((uint)rgb));all.Add(w);}c.story=all.ToArray();return c;}
 static void Flesh(WandererBody b,Color skin){foreach(var t in b.GetComponentsInChildren<Transform>(true)){var p=new Pen();var coat=C(0x3E4656);switch(t.name.Split('_')[0]){
  case "Head":p.Paint(skin).Dome(new Vector3(0,.06f,0),new Vector3(.12f,.15f,.13f),-1,1,10,6);break;case "Chest":p.Paint(coat).Box(0,.08f,0,.38f,.48f,.24f,.9f);break;case "Hips":p.Paint(coat).Box(0,.02f,0,.32f,.24f,.22f);break;
  case "Arm":case "Forearm":p.Paint(t.name[0]=='A'?coat:skin).Tube(new Vector3(0,-.27f,0),Vector3.zero,.045f,.055f,8);break;case "Thigh":case "Shin":p.Paint(coat).Tube(new Vector3(0,-.44f,0),Vector3.zero,.06f,.08f,8);break;case "Hand":p.Paint(skin).Box(0,-.05f,0,.08f,.12f,.08f);break;case "Foot":p.Paint(coat).Box(0,-.03f,.06f,.1f,.08f,.24f);break;default:continue;}
  Shown.Under(t,p,"Limb",false);}}}
public class MapSpot{public string name,style="";public double latitude,longitude;public string where;}

public class FrontierView{public bool SkipTapped=>false;public void Skip(bool on){}public void Letterbox(bool on){}public string phase="";public void Phase(string s)=>phase=s;
 public static bool Loud=true;public ResidentAgent who;public string line;public (string text,Action chosen)[] options=Array.Empty<(string,Action)>();public readonly List<string> log=new(),words=new(),gains=new(),notes=new();public bool dueling,locked,hint;public int ticks,rest,most,blows;public string foe="";public float theirs,mine;public int health;
 static void L(string s){if(Loud)Console.WriteLine($"  [{Time.time:0.0}] {s}");}
 public event Action Cancelled;public FrontierView(VisualElement r,int n){}public void Guest(VisualElement r){}public string place,where,hour,goal,purse,suitSays,mapNote,prompt;public float suit,fuel;public bool covered,flies,MapOpen,MapNear;public float? toShip;public int grown;public List<MapSpot> spots;public event Action MapChanged;public bool MapTapped=>false;public void Guests(bool c,bool f){covered=c;flies=f;}public void Purse(string s)=>purse=s;public void Hour(string s)=>hour=s;public void Hour(double h)=>hour=h.ToString("0.0");public void Sign(string a,string b){place=a;where=b;}public void Goal(string s)=>goal=s;public void Compass(float a,float n,float? g,string d){toShip=g;}public void Fuel(float a,bool u)=>fuel=a;public void Grown(int e,int g)=>grown=g;public void Suit(float l,string s,bool c){suit=l;suitSays=s;}public void Globe(string n,Texture2D t){}public void Map(bool o,string n){MapOpen=o;mapNote=n;}public void Toggle(int i){MapNear=!MapNear;MapChanged?.Invoke();}public void Spots(List<MapSpot> s,Texture2D t,Func<double,double,Vector2?> p){spots=s;foreach(var q in s)p(q.latitude,q.longitude);}public void Drift(string s){}public void Refocus(){}public CraftSheet Sheet=new();public void CloseSheet()=>Sheet.Close();
 public void Cancel()=>Cancelled?.Invoke();
 public void Talk(ResidentAgent w,string l,params (string text,Action chosen)[] o){who=w;line=l;options=o;L($"{w.who.look.callsign} ({(w.who as Stranger)?.trade??"resident"}, {w.who.look.species}): {l}");}
 public void Ask(string name,Color colour,string about,string l,params (string text,Action chosen)[] o){line=l;options=o;L($"{name} [{about}]: {l}");}
 public void StopTalking(){who=null;options=Array.Empty<(string,Action)>();}
 public void Log(ResidentAgent w,string t){log.Add(t);L($"~ {w.who.look.callsign}: {t}");}
 public void Gain(string t,bool good=true){gains.Add(t);L((good?"+ ":"- ")+t);}public void Notice(string a,string b,float s){notes.Add(a+" / "+b);L($"## {a} / {b}");}
 public void Notice(string a,string b,float s,string c)=>Notice(a,b,s);public void Word(string t,float s,Color? c=null){words.Add(t);}public void Hurt(Vector3 a,int n,Blow b){blows++;}public void Pain(float f){}public void Hold(string w,int h,int m){health=h;most=m;}
 public void Duel(string n,float a,float b,float c,float d,Vector3 at,bool l,bool now,bool open,Camera v,int x=0,int y=0){dueling=true;foe=n;theirs=a;mine=c;locked=l;}
 public string said="",speaker;public Builder plan;public string why;public void Plan(Builder b)=>plan=b;public void PlanSays(string w){why=w;L("plan: "+w);}public void Speak(string n,bool o=false)=>speaker=n;public Action<string,string> typed;public void Type(string t,int n){said=t;typed?.Invoke(speaker,t);}public void Hush()=>speaker=null;public void Seated(bool b){}
 public void Rest(int n){rest=n;most=Math.Max(most,n+1);}public void EndDuel()=>dueling=false;public void Flare(){}public void Streak(int a,int b){}
 public void Tick(float dt,float fade,List<ResidentAgent> around,int ours,ResidentAgent t,Camera v,bool home){ticks++;}
}
}
