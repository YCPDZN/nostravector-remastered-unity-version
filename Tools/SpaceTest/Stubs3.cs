using System;using System.Collections.Generic;using System.Linq;using UnityEngine;using UnityEngine.UIElements;
namespace UnityEngine{public enum CursorLockMode{None,Locked}public static class Cursor{public static CursorLockMode lockState;public static bool visible;}
public static class More{public static void Rotate(this Transform t,float x,float y,float z,Space s)=>t.localRotation=t.localRotation*Quaternion.Euler(x,y,z);}}
namespace UnityEngine.InputSystem{namespace Controls{public class KeyControl{public bool isPressed,wasPressedThisFrame;}public class V2{public Vector2 v;public Vector2 ReadValue()=>v;}public class F1:KeyControl{public float ReadValue()=>0;}public class Pad{public KeyControl right=new(),up=new(),down=new();}}
public class Keyboard{public static Keyboard current=new Keyboard();public Controls.KeyControl wKey=new(),aKey=new(),qKey=new(),sKey=new(),dKey=new(),fKey=new(),xKey=new(),eKey=new(),mKey=new(),rKey=new(),tKey=new(),tabKey=new(),spaceKey=new(),escapeKey=new(),leftShiftKey=new(),rightShiftKey=new(),upArrowKey=new(),downArrowKey=new(),leftArrowKey=new(),rightArrowKey=new(),enterKey=new(),numpadEnterKey=new();}
public class Mouse{public static Mouse current=new Mouse();public Controls.V2 delta=new();public Controls.KeyControl leftButton=new(),rightButton=new(),middleButton=new();}
public class Gamepad{public static Gamepad current;public Controls.V2 leftStick,rightStick;public Controls.F1 rightTrigger,leftTrigger;public Controls.KeyControl leftShoulder,rightShoulder,buttonSouth,buttonWest,buttonNorth,buttonEast,leftStickButton,rightStickButton,selectButton,startButton;public Controls.Pad dpad;}}
namespace Nostravector{
public class Place{public string scene;public bool roaming;public double latitude,longitude;}

public class ExpeditionSave{public List<Resident> residents=new();public Growth growth=new();public Standing standing=new();public Handset phone=new();public Works works=new();public Guild guild=new();public List<string> sworn=new();public List<string> roster=new();public WandererLook look=new();public int chapter;public StationProgress station=new StationProgress{nightmare=true,tried=true,fled=true};public SpaceSave space;public Belongings belongings=new();public Place place;public string location="";}
public static class SaveSystem{public static ExpeditionSave save;public static int writes;public static ExpeditionSave Load()=>save;public static void Write(ExpeditionSave s){writes++;}}
public static class GameSettings{public static bool ReducedMotion=false;public static float Master=1,Music=1,Effects=1;}
public static class PhoneGraphics{public static bool Sparing=false;}public static class Mobile{public static bool On=false;public static void Fit(UIDocument d,bool b){}}
public enum Cue{Back}public class AudioDirector{public static AudioDirector Instance;public void FadeMusic(float a,float b){}public void Play(Cue c){}}
public static class Sounds{static AudioClip C()=>new AudioClip();public static AudioClip Engine()=>C();public static AudioClip Swing()=>C();public static AudioClip Parry()=>C();public static AudioClip Clash()=>C();public static AudioClip Flash()=>C();public static AudioClip Smash()=>C();public static AudioClip Thud()=>C();public static AudioClip Warp()=>C();public static AudioClip Beep()=>C();public static AudioClip Motor()=>C();public static AudioClip Blast()=>C();public static AudioClip Zap()=>C();public static AudioClip Ping()=>C();}
public static class Palette{public static Color Signal=new Color(.5f,.7f,1f),Rival=Color.red;public static Color Silver=new Color(.8f,.82f,.86f);}





public class Jetpack{public static int ticks,jumps;public static float burnt;PrologueActor who;public static Jetpack Wear(PrologueActor a,WandererLook l)=>new Jetpack{who=a};public void Tick(float dt){ticks++;burnt+=who.thrust*dt;}public void Jumped()=>jumps++;}
public static class Armoury{public static void Dress(PrologueActor a,WandererLook l,SpeciesCatalog c,Belongings b){}public static void Dress(PrologueActor a,WandererLook l,SpeciesCatalog c,List<string> b){}}

public static class VillainMenu{public static Light Lamp(string n,LightType t,Color c,bool s,Transform p)=>new GameObject(n).AddComponent<Light>();}public class NightmareDirector{public const string Here="Nightmare";public static bool Due(ExpeditionSave s)=>!s.station.nightmare;}
public class Escape{public const double LondonLatitude=51,LondonLongitude=0;}
public class PauseMenu{public bool Loading,Open,JustChanged;public PauseMenu(VisualElement r,Func<ExpeditionSave> a,Action b,Action c){}public void Show(){}public void Tick(){}}
public class TouchPad{public class Button{public string Text;public bool Held,Pressed;}public TouchPad(VisualElement r,string s){}public Button Add(string a,string b,bool c=false)=>new Button();public Vector2 Move,Turn;public bool Sprint;public Button Use=new(),Menu=new();public void Tick(bool b){}}
public class SheetRow{public string label="",side="",title="",about="";public bool heading,dim;public (string name,float much,string value)[] stats=Array.Empty<(string,float,string)>();public Action chosen;}
public class SheetPage{public string title="",sub="",foot="";public readonly List<SheetRow> rows=new();public Action<SheetRow> looks;public Action back;}
public class SpaceGlass{public int foes,things;public bool aim;public void Clear_(){foes=things=0;aim=false;}public void Nose(Camera v,Vector3 a,bool p){}public void Aim(Camera v,Vector3 a)=>aim=true;public void Foe(Camera v,Vector3 at,Color c,bool aimed,float s,float h,string t)=>foes++;public void Thing(Camera v,Vector3 a,Color c)=>things++;public void Show_(){}}
public class SpaceView{public static bool Loud=true;public SpaceGlass Glass=new();public string prompt,mode,place;public float whole,guard;public SheetPage page;public int row;static void L(string s){if(Loud)Console.WriteLine($"  [{Time.time:0.0}] {s}");}
 public SpaceView(VisualElement r){}public Action<StarSystem> Picked;public Action Shut;public float Black;public void Letterbox(bool b){}public void Flying(bool b){}public void Place(string a,string b,string c)=>place=a+" | "+b+" | "+c;public void Ship(ShipDesign d,int c,int k){}public void Dash(float m,string how,float p,float w,float g,int r,string h){mode=how+" "+h;whole=w;guard=g;}public void Mode(string s)=>mode=s;public void Prompt(string s){if(s!=prompt&&s!=null)L("E: "+s);prompt=s;}
 public void Notice(string a,string b,float s,string c="")=>L($"## {a} / {b} / {c.Replace("\n"," // ")}");public void Speak(string w,string t)=>L($"{w}: {t}");public void Gain(string s)=>L(s);public void Tick(float dt){}public void Struck(){}public void Hurt(float f){}public void MarksBegin(){}public void Mark(Camera v,Vector3 a,string n,string f,Color c){}public void MarksEnd(){}
 public bool SheetOpen=>page!=null;public void Open(SheetPage p,int s=0){page=p;row=s;}public void CloseSheet()=>page=null;public void Back(){if(page?.back!=null)page.back();else page=null;}public void Step(int i){}public int Row=>row;public void Choose(){}public bool MapOpen;public void Map(bool b,StarSystem h=null)=>MapOpen=b;public void Choose(StarSystem s){}public void Info(string a,string b,string c)=>L($"MAP {a}: {b.Replace("\n"," // ")} -- {c}");}
}
