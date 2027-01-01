# The good ending of Chapter IV as a villain lives it: the film in the dark, the one in which the last of them gets back up, and everything they say in both fights.
# Words and voices are the browser game's (crown.js reads them). Writes EndingDark.json, EndingRises.json and Scripts/Space/Crown.cs. Run with python3.
import os,subprocess,json,math
here=os.path.dirname(os.path.abspath(__file__)); HTML='/home/claude/ycpdzn/nostravector-remastered/index.html'
exec(open(os.path.join(here,'ending.py')).read().split("save('EndingGood'")[0])      # the ring around him, and the helpers
D_=json.loads(subprocess.run(['node',os.path.join(here,'crown.js'),HTML],capture_output=True,text=True,check=True).stdout)
ORDER=['hak','dar','arch','tim','vis','amg']; PREY=['vis','amg','tim','hak','dar','arch']      # the order in which they are found, Archamus last
NAME=dict(hak='HAK CHOMPJAK V',dar='DARIUS ANCIN',arch='ARCHAMUS',tim='TIMPUR IV',vis='VISHARA ERISCONOS',amg='AM-GREK')
PACK=dict(dar='Ancin',arch='Archamus',tim='Timpur',vis='Vishara',amg='AmGrek',hp='Prince')
TALL=dict(hak=1.79,dar=1.67,arch=2.75,tim=1.75,vis=1.74,amg=1.92)
def clip(v): return f'Crown/Dark_{v+1}' if isinstance(v,int) else f'Crown/{PACK[v[0]]}_{v[1]+1}'
last=lambda k:f'last.{k}'; prey=lambda k:f'prey.{k}'

# ------------------------------------------------------------ the ring closes, and the lights fail
spots=dict(arch=rim(0),hak=rim(33),you=rim(-33),dar=rim(59),vis=rim(-59),amg=rim(84,3.5),tim=rim(-84,3.5))
ring=[at(i,*p) for i,p in spots.items()]
low=P('zark',0,-.2,0,pose='knees',hunch=10,pitch=6)
CREW=P('@crew',0,0)
def V(n,who,text,fr,to,a,ang,place,pause=.45,**k): return S(T,fr,to,a,ang,place,[L(who,text,f'Crown/Dark_{n}',pause)],**k)
shots=open_('CARAX')+[
 S(T,[2.2,1.0,3.3],[1.8,1.0,2.8],[0,1.75,.1],42,[P('zark',0,-.2,0,pose='kneel',hunch=10,pitch=14)],seconds=2.2,acts=[A(0,.5,'trip','zark')]),
 S(T,[0,8.2,10.5],[0,5.6,7.8],[0,.9,.6],50,[low]+[p for p in ring if p['id']!='arch']+[P('arch',0,3.15,180,pose='sky'),CREW],seconds=4.4,acts=[A(0,.55,'land','arch')]),
 V(1,'arch','Wanderer. Stand down. He is beaten. He answers to the worlds he burned, not to your blade.',*near('arch',2.75,2.2,.6,.7),44,[low]+ring),
 V(2,'zark','Look at its eyes, Archamus. You did not bring a champion into my hall. You brought my replacement.',[1.0,1.35,2.35],[.75,1.45,1.95],[0,1.95,.1],36,[low]+ring),
 V(3,'dar','Guards! Seal the doors! Wanderer, drop the sword. That is an order!',*near('dar',1.67),38,[low]+ring+[CREW],loud=None),
 dict(set='@brawl'),
 V(4,'zark','Go on, then. Do what I would have done. The dark will remember you kindly.',[-1.5,2.2,3.5],[-1.1,2.1,2.9],[0,1.75,.2],40,[low,P('you',.1,1.75,180)]+[p for p in ring if p['id']!='you'],acts=[A(0,2.6,'raise','you')]),
 V(5,'zark','Heir\u2026 at last\u2026',[2.0,1.2,1.7],[1.6,1.15,1.4],[0,1.65,.3],44,[low,P('you',0,1.45,180)]+[p for p in ring if p['id']!='you'],.9,acts=[A(0,.1,'strike','you','zark',then='knees'),A(0,.28,'slow',seconds=.7),A(0,.2,'boom'),A(0,.3,'fall','zark',after=True)]),
 S(T,[0,9.4,8.2],[0,8.0,6.4],[0,.2,1.0],54,[P('zark',0,-.2,0,pose='down'),P('you',0,1.45,180)]+[p for p in ring if p['id']!='you'],seconds=3.0,acts=[A(0,.05,'hush'),A(0,1.1,'boom'),A(0,1.15,'night',seconds=1),A(0,1.2,'heart',seconds=1.25)]),
]
night=[A(0,0,'night',seconds=1),A(0,.05,'heart',seconds=1.25)]
def unit(k): x,z=spots[k]; n=math.hypot(x,z); return x/n,z/n
def dead(k): return [dict(at(q,*spots[q]),pose='down',yaw=(37*i+20)%360,only=prey(q)) for i,q in enumerate(PREY) if PREY.index(q)<PREY.index(k)]
Z=P('zark',0,-.2,0,pose='down')
for k in PREY:
    x,z=spots[k]; ux,uz=unit(k); h=TALL[k]
    fear=D_[k]['fear']
    if k!='arch':
        text,v=fear
        fr,to,a=near(k,h,1.7,.45,.05)
        shots.append(S(T,fr,to,a,38,[at(k,x,z)]+dead(k),[L(k,text,clip(v),.1)],acts=night+[A(0,1.0,'turn',k,'you'),A(0,.3,'gasp',seconds=.5)],only=prey(k)))
        # from the side: somebody is standing behind them
        px,pz=uz,-ux; b=1.05
        shots.append(S(T,[round(x+px*3.1-ux*.5,2),round(h+.1,2),round(z+pz*3.1-uz*.5,2)],[round(x+px*2.6-ux*.4,2),round(h-.1,2),round(z+pz*2.6-uz*.4,2)],[round(x+ux*.4,2),round(h*.6,2),round(z+uz*.4,2)],44,
            [at(k,x,z),P('you',round(x+ux*b,2),round(z+uz*b,2),face(x+ux*b,z+uz*b))]+dead(k),seconds=2.0,acts=night+[A(0,.45,'strike','you',k)],only=prey(k)))
    else:
        mine=[P('you',.9,.75,face(.9,.75,x,z))]
        shots.append(S(T,[-1.9,2.2,.5],[-1.5,2.3,.9],[x,2.72,z],46,[at('arch',x,z,.9,.75)]+mine+dead(k),[L('arch','I pulled you out of the ice. I set you on this road. Is this\u2026 what I made?','Crown/Dark_10',.3)],light='arch',acts=night,only=prey(k)))
        shots.append(S(T,[3.7,1.1,1.6],[3.1,1.2,1.7],[.2,1.7,2.3],52,[at('arch',x,z,.3,.9),P('you',.4,1.3,face(.4,1.3,x,z))]+dead(k),seconds=2.2,acts=night+[A(0,.35,'strike','you','arch',then='knees'),A(0,.5,'slow',seconds=.5)],only=prey(k)))
        shots.append(S(T,[.85,1.35,1.2],[.65,1.45,1.5],[x,1.95,z],40,[dict(at('arch',x,z,.3,.9),pose='knees',hunch=8,pitch=6)]+dead(k),[L('arch','The light\u2026 does not\u2026 go out\u2026','Crown/Dark_11',1.0)],light='arch',acts=night+[A(0,.2,'fall','arch',after=True)],only=prey(k)))
for k in ORDER:
    x,z=spots[k]; ux,uz=unit(k); h=TALL[k]; o=last(k); d=D_[k]
    yx,yz=round(ux*1.15+(.0 if k=='arch' else 0),2),round(uz*1.15,2); px,pz=uz,-ux; sc=h/1.85
    them=[at(q,*spots[q],**dict(pose='down')) for q in PREY if q!=k]
    for i,q in enumerate(them): q['yaw']=(37*i+20)%360
    scene=[at(k,x,z),P('you',yx,yz,face(yx,yz,x,z)),Z]+them
    wide=S(T,[0,6.6,10.2],[0,5.0,8.2],[.2,.6,1.2],50,scene+[CREW],seconds=3.4,acts=[A(0,0,'night',seconds=0),A(0,.1,'heart',seconds=.7)],only=o); shots.append(wide)
    f2=lambda *v:[round(q,2) for q in v]; gap=math.hypot(x-yx,z-yz)
    r1,r2=min(2.0*sc,gap*.72),min(1.7*sc,gap*.62)
    him=(f2(x-ux*r1+px*.5,h*.95,z-uz*r1+pz*.5),f2(x-ux*r2+px*.45,h*.95,z-uz*r2+pz*.45),f2(x,h*.97,z))
    over=(f2(yx-ux*1.3-px*1.35,2.0,yz-uz*1.3-pz*1.35),f2(yx-ux*1.0-px*1.25,1.95,yz-uz*1.0-pz*1.25),f2(x,h*.94,z))
    mine=(f2(x-ux*.5*sc+px*.75,min(h*.95,2.1),z-uz*.5*sc+pz*.75),f2(x-ux*.75*sc+px*.65,min(h*.93,2.0),z-uz*.75*sc+pz*.65),f2(yx,1.55,yz))
    for i,(text,v) in enumerate(d['last']): shots.append(S(T,*[him,over,him,mine,over,him][i%6],38,scene,[L(k,text,clip(v),.5)],acts=[A(0,.02,'heart',seconds=.7)]+([A(0,.3,'ready',k,after=True)] if i==len(d['last'])-1 else []),only=o))
for s in shots: s.pop('loud',None)
ARM=dict(hak='weapon.sword.ruby',dar='weapon.sword.service',arch='weapon.sword.gold',tim='weapon.spear.lunar',vis='weapon.spear.eris',amg='weapon.spear.gold')
FILE=dict(hak='hak',dar='darius',arch='archamus',tim='timpur',vis='vishara',amg='am-grek')
people=[dict(id=k,who=NAME[k],file=FILE[k],arms=ARM[k]) for k in ORDER]
guards=[dict(id=f'g{i}',species='Human',army='Federation',female=i%2==1,goggles=i>1,arms='weapon.sword.service',spare=i>1) for i in range(4)]
you=dict(YOU,stare='#FF2412',brow=.11)
save('EndingDark',file(cast=[ZARK,you]+people+guards,shots=shots))

# ------------------------------------------------------------ they get back up
SIZE=dict(hak=1.25,dar=1.18,arch=1.16,tim=1.17,vis=1.18,amg=1.22)
HZ=-2.6
def hexa(n): return '#%06X'%n
shots=[]
for k in ORDER:
    o=last(k); t=D_[k]['two']; h=TALL[k]; h2=h*SIZE[k]; tall=h/1.8; s2=h2/2.25; w=1+(tall-1)*.7
    base=lambda **q:P(k,0,HZ,0,**q); two=lambda **q:P(k+'2',0,HZ,0,possessed=bool(t['evil']),**q); me=P('you',0,5.6,180)
    zg=P('zghost',-5.2,-7.6,35,y=1.1); ag=P('aghost',5.2,-7.6,-35,y=1.1)
    sh=dict(kneel=([2.4,.7,2.2],[1.7,.8,1.6],[0,1.05,0]),pov=([1.1,2.1,8],[.8,1.95,7],[0,1.2,0]),face=([.35,1.35,1.7],[.2,1.35,1.3],[0,1.4,0]),wideLow=([-5.4,.8,6],[-4.3,1.2,4.5],[0,2.2,-2]),
        upZark=([-1.8,1.2,2.5],[-1.6,1.4,1.5],[-5.2,3.9,-5]),wideHigh=([5.4,4,6],[4.3,3.4,4.8],[0,1.8,-2]),upArch=([1.8,1.2,2.5],[1.6,1.4,1.5],[5.2,3.7,-5]),ghosts=([0,1.6,8],[0,2.2,6.2],[0,3.2,-4.5]),
        orbit=([-4.1,1.6,3.2],[3.9,2.4,3.4],[0,1.7,0]),reveal=([0,.35,3.4],[0,.6,2.6],[0,2.1,0]),princeClose=([.6,2.3,2.3],[.35,2.25,1.75],[0,2.2,0]))
    def cam(n,after):
        fr,to,a=sh[n]; y=(s2 if after else tall); q=(1+(s2-1)*.7) if after else w
        g=lambda v:[round(v[0]*q,2),round(v[1]*(y if n not in('upZark','upArch','ghosts') else 1),2),round(v[2]*q+HZ,2)]
        return g(fr),g(to),g(a)
    pose='kneel'; seen=set(); changed=False; hush=[A(0,0,'song',whom=''),A(0,.02,'heart',seconds=.8)]
    shots.append(S(T,[1.2,1.9,7.4],[.9,1.8,6.0],[0,1.1,HZ],44,[base(pose='kneel',hunch=12,pitch=16),me],seconds=3.4,small='THE THRONE ROOM OF CARAX',big=t['up'].upper(),acts=[A(0,.05,'heart',seconds=.8),A(0,.6,'gasp',seconds=.6)],only=o))
    for l in t['lines']:
        if l is None:
            changed=True
            shots.append(S(T,[0,1.2,HZ+4.6],[0,1.5,HZ+3.4],[0,1.6,HZ],46,[base(pose='limp',bare=True)]+([zg] if 'zark' in t['ghosts'] else [])+([ag] if 'arch' in t['ghosts'] else []),seconds=2.6,light=k,acts=[A(0,.1,'heart',seconds=2.2),A(0,.5,'boom'),A(0,1.2,'light',k),A(0,1.6,'boom'),A(0,1.9,'fire',k),A(0,1.9,'boom')],only=o))
            shots.append(S(T,*cam('reveal',True),44,[two()],seconds=5.0,small=t['title'][2]+'  \u00b7  '+t['title'][0],big=t['title'][3],ink=hexa(t['c1']) if k in('tim','vis','dar') else '#FF2A1A',light=k+'2',acts=[A(0,0,'song',whom='Carax/Final'),A(0,.05,'heart',seconds=1.0),A(0,.05,'land',k+'2')],only=o))
            continue
        who,text,v,shot,fx,pause=l
        if fx in('zark','arch'): seen.add('z' if fx=='zark' else 'a')
        if fx=='zarkGhost': seen.add('z')
        if fx=='archGhost': seen.add('a')
        gs=([zg] if 'z' in seen and 'zark' in t['ghosts'] else [])+([ag] if 'a' in seen and 'arch' in t['ghosts'] else [])
        who_=k+'2' if changed else k
        place=[two() if changed else base(pose=pose,hunch=8 if pose=='kneel' else 0)]+gs+([me] if shot in('pov','wideHigh') else [])
        acts=[A(0,.02,'heart',seconds=1.1 if changed else .8)]
        frame=cam(shot,changed)
        if shot=='face' and not changed and pose!='kneel': lift=round(h*.93-frame[2][1],2); frame=tuple([v[0],round(v[1]+lift,2),v[2]] for v in frame)
        if fx in('zark','rings','gather'): acts.append(A(0,.15,'boom'))
        if fx=='arch': acts.append(A(0,.2,'light',k))
        if fx in('zarkGhost','archGhost'): acts.append(A(0,.3,'boom'))
        if fx=='rise': acts.append(A(0,.3,'rise',k)); pose=''
        if fx=='gather': place[0]=base(pose='spread'); pose='spread'
        if fx=='pour': place[0]=base(pose='limp',bare=True); acts+=[A(0,.3,'light',k),A(0,1.4,'boom')]; pose='limp'
        if fx=='roar': acts.append(A(0,.2,'rage',who_))
        if k=='dar' and not changed and text.startswith('Ha.'): acts.append(A(0,.05,'laugh','dar',seconds=2.2))
        if not text: shots.append(S(T,*frame,42,place,seconds=pause,acts=acts,only=o)); continue
        shots.append(S(T,*frame,40 if shot!='orbit' else 46,place,[L(who_,text,clip(v),pause or .5)],acts=acts,only=o))
people=[dict(id=k,who=NAME[k],file=FILE[k],arms=ARM[k]) for k in ORDER]
people+=[dict(id=k+'2',who=D_[k]['two']['who2'],file=FILE[k],arms=ARM[k],size=SIZE[k],**(dict(stare='#FF2412',brow=.1) if D_[k]['two']['evil'] else {}),aura=hexa(D_[k]['two']['c1']),edge=hexa(D_[k]['two']['c1'])) for k in ORDER]
save('EndingRises',file(cast=[dict(id='you',self=True,arms='weapon.sword.metal'),dict(id='zghost',file='zark',size=1.7,shade=True,aura='#FF2010'),dict(id='aghost',file='archamus',size=1.35,shade=True,aura='#FFD27A')]+people,shots=shots))

# ------------------------------------------------------------ and what the fights need
def cs(s): return '"'+s.replace('\\','\\\\').replace('"','\\"').encode('ascii','backslashreplace').decode()+'"'
def ln(text,c): return f'L({cs(c)}, {cs(text)})'
ID=dict(hak='hak',dar='darius',arch='archamus',tim='timpur',vis='vishara',amg='am-grek'); PERSON=dict(hak='HakChompjak',dar='DariusAncin',arch='Archamus',tim='TimpurIV',vis='Vishara',amg='AmGrek')
SP=dict(hak='Chompy',dar='Human',arch='Grek',tim='Taredesiban',vis='Erisian',amg='Grek'); OWN=dict(hak='Chompy',dar='Human',arch='Oilkoumene',tim='Taredesiban',vis='Erisian',amg='Grek')
NICE=dict(hak='Hak Chompjak V',dar='Darius Ancin',arch='Archamus',tim='Timpur IV',vis='Vishara Erisconos',amg='Am-Grek')
out=[]
for k in ORDER:
    d=D_[k]; t=d['two']; n=len(d['last'])
    if k=='hak': c1=dict(intro='Crown/Hak_4',p2='Crown/Hak_1',p3='Crown/Hak_2'); ta=[f'Crown/Hak_{5+i}' for i in range(len(d['taunts']))]
    else: c1={q:f'Crown/{PACK[k]}_{n+1+i}' for i,q in enumerate(('intro','p2','p3'))}; ta=[f'Crown/{PACK[k]}_{n+4+i}' for i in range(len(d['taunts']))]
    fl=lambda q:ln(t['fight'][q][0],clip(t['fight'][q][1:])) if q in t['fight'] else 'default'
    he='her' if k=='vis' else 'his'
    out.append(f'''            new Leader
            {{
                key = "{k}", id = "{ID[k]}", person = "{PERSON[k]}", species = Species.{SP[k]}, own = Species.{OWN[k]}, name = {cs(NICE[k])}, her = "{he}", arms = "{ARM[k]}", size = {SIZE[k]}f,
                light = C(0x{t['c1']:06X}), glow = C(0x{t['c2']:06X}),
                last = {ln(d['last'][-1][0],clip(d['last'][-1][1]))},
                reply = {cs(d['reply'])},
                begins = {ln(d['lines']['intro'],c1['intro'])},
                second = {ln(d['lines']['p2'],c1['p2'])}, third = {ln(d['lines']['p3'],c1['p3'])},
                taunts = new[] {{ {", ".join(ln(x,c) for x,c in zip(d['taunts'],ta))} }},
                became = {cs(t['full'])}, title = {cs(t['title'][3])}, two = {cs(t['names']['s2'])}, three = {cs(t['names']['s3'])}, primes = {cs(t['names']['ult'])}, cracks = {cs(t['names']['crack'].upper())},
                stage2 = {fl('stage2')}, stage3 = {fl('stage3')}, enrage = {fl('enrage')}, ult = {fl('ult')}, exposed = {fl('exposed')}, down = {fl('down')}, falls = {fl('win')},
                taunts2 = new[] {{ {", ".join(ln(x[0],clip(x[1:])) for x in t['taunts'])} }}
            }}''')
open(os.path.join(here,'../../Assets/Nostravector/Scripts/Space/Crown.cs'),'w',encoding='utf-8').write('''using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The good ending as a villain lives it, as in the browser game: whoever wants the throne of Carax kills the leaders of the galaxy in the dark, and the last one standing is the one of
    /// their own people, who has to be beaten twice. Who that is, and everything they say in both fights. Written by Tools/Films/crown.py; the films are EndingDark and EndingRises.
    /// </summary>
    public static class Crown
    {
        public class Leader
        {
            public string key, id, person, name, her, arms, reply, became, title, two, three, primes, cracks;
            public Species species, own;
            public float size;
            public Color light, glow;
            public Crypt.Line last, begins, second, third, stage2, stage3, enrage, ult, exposed, down, falls;
            public Crypt.Line[] taunts, taunts2;
        }

        /// <summary>The one of their own people. Whoever has none among them faces Hak Chompjak.</summary>
        public static Leader Of(Species species) => System.Array.Find(All, l => l.own == species) ?? All[0];
        public static Leader Get(string key) => System.Array.Find(All, l => l.key == key) ?? All[0];

        static Crypt.Line L(string at, string text) => new Crypt.Line { at = at, text = text };
        static Color C(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);

        public static readonly Leader[] All =
        {
'''+',\n'.join(out)+'''
        };
    }
}
''')
