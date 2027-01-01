# The three endings of Chapter IV, in the throne room of Carax. The words are the browser game's (C4E_STEPS in its index.html). Run with python3.
# What only a wanderer has (their own companions) is put in by NightmareEnding.cs: "@crew" where they stand, "@dead" where they lie, and a picture in the place "@slain" for how they die.
import os,re
exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'war.py')).read().split("HAW=dict(")[0])
html=open('/home/claude/ycpdzn/nostravector-remastered/index.html',encoding='utf-8',errors='replace').read()
body=html[html.index('const C4E_STEPS = {'):];body=body[:body.index('const C4E_MOLTEN')]
def words(kind,to):
    b=body[body.index(f'  {kind}: ['):];b=b[:b.index(f'  {to}: [')] if to else b
    return re.findall(r"\{ who: '([^']+)', text: '([^']*)'",b)
good,neutral,bad=words('good',None),words('neutral','tared'),words('bad','neutral')
v=html[html.index('const C4E_NEUTRAL_V = {'):];v=v[:v.index('\n')]
evil=dict(re.findall(r"'([^']*)': '([^']*)'",v))
assert (len(good),len(neutral),len(bad),len(evil))==(11,8,15,8)
T='zarkthrone'
ZARK=dict(id='zark',who='LORD ZARK',file='zark',size=1.35)
YOU=dict(id='you',self=True,arms='weapon.sword.metal')
lead=[dict(id='hak',who='HAK CHOMPJAK V',file='hak'),dict(id='vis',who='VISHARA ERISCONOS',file='vishara'),dict(id='dar',who='DARIUS ANCIN',file='darius'),
      dict(id='amg',who='AM-GREK',file='am-grek'),dict(id='tim',who='TIMPUR IV',file='timpur'),dict(id='ari',companion='arixal',who='ARIXAL')]
sons=[dict(id=i,companion=i,spare=True) for i in('kiv','zhar','ulma')]
import math
def face(x,z,tx=0,tz=0): return round(math.degrees(math.atan2(tx-x,tz-z)),1)
def at(id,x,z,tx=0,tz=0,**k): return P(id,x,z,face(x,z,tx,tz),**k)
open_=lambda small:[
 S(T,[0,7.6,15.5],[0,4.6,11.5],[0,1.9,-2],50,[P('zark',0,0,0,pose='kneel',hunch=6),P('you',0,6,180),P('@crew',0,0)],seconds=4.8,small=small,big='THE THRONE ROOM',acts=[A(0,0,'song',whom='Carax/Final'),A(0,.1,'heart',seconds=.8)]),
 S(T,[4.4,1.1,5.2],[3.0,1.5,4.2],[0,1.9,.3],44,[P('zark',0,0,0,pose='kneel',hunch=8,pitch=8)],seconds=3.4,acts=[A(0,.3,'gasp','',seconds=.6),A(0,.1,'heart',seconds=.8)]),
]
def file(**k): return dict(plain=True,gentle=True,ink='#E0281C',flare='#FF2A12',tint='#FFE0CE',faded=6,pulse=0,haze=.3,song='',lit='#FFD27A',dim='#FF3A22',**k)

# ------------------------------------------------------------ good: they stand around him, and he will answer in chains
Rim=3.15
def rim(a,r=Rim): return round(r*math.sin(math.radians(a)),2),round(r*math.cos(math.radians(a)),2)
spots=dict(arch=rim(0),hak=rim(33),you=rim(-33),dar=rim(59),vis=rim(-59),amg=rim(84,3.5),tim=rim(-84,3.5))
ring=[at(i,*p) for i,p in spots.items()]+[at('ari',*rim(44,4.7)),at('kiv',*rim(62,4.9)),at('zhar',*rim(76,5.3)),at('ulma',*rim(57,6.0))]
fallen=P('zark',0,-.2,0,pose='knees',hunch=12,pitch=12)
def G(i,fr,to,a,ang,pause=.5,**k): return S(T,fr,to,a,ang,[fallen]+ring+([P('@crew',0,0)] if k.pop('wide',0) else []),[L(W[good[i][0]],good[i][1],f'Carax/EndGood_{i+1}',pause)],**k)
W={'LORD ZARK':'zark','ARCHAMUS':'arch','VISHARA ERISCONOS':'vis','DARIUS ANCIN':'dar','AM-GREK':'amg','TIMPUR IV':'tim','HAK CHOMPJAK V':'hak','ORION MASCAR':'ori'}
def near(who,tall,d=1.75,side=.45,low=.25):
    # from inside the ring, a little to one side and a little below, as he sees them
    x,z=spots[who]; n=math.hypot(x,z); ux,uz=x/n,z/n
    c=[round(x-ux*d+uz*side,2),round(tall-low,2),round(z-uz*d-ux*side,2)]
    e=[round(x-ux*(d-.28)+uz*side*.7,2),round(tall-low+.05,2),round(z-uz*(d-.28)-ux*side*.7,2)]
    return c,e,[x,round(tall-.03,2),z]
zk=([1.0,1.35,2.35],[.75,1.45,1.95],[0,1.95,.1])
shots=open_('CARAX')+[
 S(T,[2.2,1.0,3.3],[1.8,1.0,2.8],[0,1.75,.1],42,[P('zark',0,-.2,0,pose='kneel',hunch=10,pitch=14)],[L('zark',good[0][1],'Carax/EndGood_1',1.3)],acts=[A(0,.3,'trip','zark',after=True)]),
 S(T,[0,8.2,10.5],[0,5.6,7.8],[0,.9,.6],50,[fallen]+[p for p in ring if p['id']!='arch']+[P('arch',0,3.15,180,pose='sky'),P('@crew',0,0)],seconds=4.6,acts=[A(0,.55,'land','arch')]),
 S(T,[.35,.75,-.75],[.15,.85,-.45],[0,2.15,3.2],62,[P('zark',0,-1.9,0,pose='knees')]+ring,seconds=3.6),
 G(1,*zk,36),
 G(2,*near('arch',2.75,2.3,.6,.75),44),
 G(3,*near('vis',1.74),38),
 G(4,*near('dar',1.67),38),
 G(5,*near('amg',1.92),38),
 G(6,*near('tim',1.75),38),
 G(7,*near('hak',1.79,1.6),36,.8),
 G(8,[.55,1.5,1.9],[.35,1.6,1.55],[0,2.0,.1],34,.8),
 G(9,*near('arch',2.75,1.9,-.5,.55),40,.7,light='arch'),
 S(T,[.75,2.5,.3],[.35,2.3,.9],[spots['you'][0],1.62,spots['you'][1]],38,[P('zark',0,-1.9,0,pose='knees',hunch=16,pitch=18)]+ring+[P('@crew',0,0)],[L('arch',good[10][1],'Carax/EndGood_11',.9)],light='arch',acts=[A(0,0,'song',whom='LightEgg'),A(0,.1,'heart',seconds=.5)]),
 S(T,[-2.8,2.4,6.4],[-5.2,7.6,11.5],[0,1.0,.8],50,[fallen]+ring+[P('@crew',0,0)],seconds=5.2,light='arch'),
 S('void',[0,1,5],[0,1,5],[0,1,0],40,[],seconds=5.6,small='THE END OF CHAPTER IV',big='THE CATHARSIS FALLS',ink='#FFD88A'),
]
save('EndingGood',file(cast=[ZARK,YOU,dict(id='arch',who='ARCHAMUS',file='archamus')]+lead+sons,shots=shots))

# ------------------------------------------------------------ neutral: Archamus and Zark, and he gets away
arch=dict(id='arch',who='ARCHAMUS',file='archamus',arms='weapon.sword.gold',edge='#FFD27A')
zark=dict(ZARK,arms='weapon.sword.obsidian',edge='#FF3A22',dark=True)
watch=[at('hak',3.5,6.2),at('vis',-3.5,6.2),at('dar',4.75,5.5),at('amg',-4.75,5.5),at('ari',2.3,7.0),at('tim',-2.3,7.0),at('kiv',5.9,6.4),at('zhar',-5.9,6.4),at('ulma',6.9,5.4),P('you',0,7.0,180)]
far=watch+[P('@crew',0,0)]
def N(i,fr,to,a,ang,place,pause=.5,**k):
    who,t=neutral[i]; w=W[who]
    return [S(T,fr,to,a,ang,place,[L(w,t,f'Carax/EndNeutral_{i+1}',pause)],only='fair',**k),S(T,fr,to,a,ang,place,[L(w,evil[t],f'Carax/EndNeutralEvil_{i+1}',pause)],only='evil',**k)]
z0=lambda **k:P('zark',0,-1.8,0,**k); a0=lambda **k:P('arch',0,3.2,180,**k)
shots=open_('CARAX')
shots+=N(0,[1.5,1.2,3.3],[1.1,1.35,2.7],[0,2.0,.2],38,[P('zark',0,0,0,pose='kneel',hunch=4)],.5,acts=[A(0,.1,'laugh','zark',seconds=1.2,after=True)])
shots+=[S(T,[4.6,.9,10.6],[3.6,1.3,9.2],[0,2.5,3.0],54,[z0(pose='kneel'),P('arch',0,3.2,180,pose='sky')]+far,seconds=4.2,acts=[A(0,.6,'land','arch'),A(0,1.0,'light','arch')])]
shots+=N(1,[1.3,2.3,.7],[1.05,2.35,1.0],[0,2.72,3.2],40,[z0(pose='kneel'),a0(pitch=10)]+far,light='arch')
shots+=[S(T,[-3.4,.55,2.6],[-2.5,.8,1.9],[0,2.3,-1.8],50,[z0(pose='kneel'),a0()],seconds=3.0,acts=[A(0,.35,'rise','zark'),A(0,1.5,'boom'),A(0,1.55,'ready','zark')])]
shots+=N(2,[1.25,2.4,1.5],[.95,2.5,1.1],[0,2.95,-1.6],38,[z0(),a0()])
shots+=N(3,[-1.25,2.35,1.0],[-1.0,2.4,1.25],[0,2.72,3.2],38,[z0(),a0()]+far)
shots+=N(4,[2.3,1.6,2.0],[1.8,1.9,1.4],[0,2.75,-1.7],44,[z0(pose='point'),a0()],.3,acts=[A(0,.05,'heart',seconds=1.2)])
beat=[A(0,0,'heart',seconds=1.4)]
shots+=[
 S(T,[7.0,1.2,6.2],[5.8,1.3,4.6],[0,1.9,1.4],54,[P('zark',0,-3.2,0),P('arch',0,6.2,180)],seconds=3.2,acts=beat+[A(0,.7,'leap','arch','zark',then='guard'),A(0,1.1,'slow',seconds=.55)]),
 S(T,[-4.3,1.3,1.6],[-3.6,1.4,1.2],[0,2.35,.1],46,[P('zark',0,-1.35,0),P('arch',0,1.35,180)]+far,seconds=4.4,acts=beat+[A(0,.1,'lock','arch','zark',seconds=3.0),A(0,3.3,'strike','zark','arch',then='reel')]),
 S(T,[4.9,1.6,1.9],[4.7,1.4,-.6],[0,2.1,0],50,[P('zark',-.1,-1.55,4),P('arch',.1,1.45,184)],seconds=3.6,acts=beat+[A(0,.15,'strike','arch','zark',then='guard'),A(0,.75,'strike','zark','arch',then='guard'),A(0,1.3,'strike','zark','arch',then='guard'),A(0,1.85,'strike','arch','zark',then='guard'),A(0,2.4,'strike','zark','arch',then='guard'),A(0,2.95,'strike','arch','zark',then='parry')]),
 S(T,[-3.0,.7,4.6],[-2.5,.8,4.2],[.3,2.3,0],58,[P('zark',0,-1.9,0),P('arch',.2,1.3,182)],seconds=3.7,acts=beat+[A(0,.25,'slam','zark','arch',then='back'),A(0,1.0,'slow',seconds=.7)]),
 S(T,[2.5,.8,1.7],[2.1,.9,2.0],[0,1.3,5.0],58,[P('arch',0,5.0,180,pose='back')]+far,seconds=2.8,light='arch',acts=beat+[A(0,.5,'rise','arch')]),
 S(T,[6.4,1.3,2.0],[5.6,1.5,1.6],[0,2.1,1.0],58,[P('zark',0,-2.9,0),P('arch',0,4.2,180)]+far,seconds=6.6,acts=beat+[A(0,.35,'beam','arch','zark',then='back')]),
 S(T,[4.5,1.2,.9],[3.9,1.3,.2],[0,2.0,-1.7],52,[P('zark',0,-3.0,0),P('arch',0,-.1,180)],seconds=2.8,acts=beat+[A(0,.35,'strike','arch','zark',then='knees'),A(0,.55,'slow',seconds=.5)]),
]
low=[P('zark',0,-3.4,0,pose='knees',hunch=4),P('arch',0,0,180,pitch=12)]
shots+=N(5,[1.2,1.3,-.9],[.9,1.45,-1.35],[0,1.95,-3.3],38,low,.3,acts=[A(0,.05,'laugh','zark',seconds=1.0,after=True)])
shots+=[S(T,[3.6,1.5,2.0],[2.9,1.7,.7],[0,1.9,-3.4],50,low+far,seconds=3.6,acts=[A(0,.5,'boom'),A(0,.9,'fire','zark'),A(0,1.9,'bow','arch'),A(0,.1,'hush')])]
shots+=N(6,[-1.5,2.35,2.6],[-1.2,2.4,2.25],[0,2.7,.4],40,[P('arch',0,.4,0,pitch=8)]+[dict(p) for p in far],.7,light='arch')
shots+=N(7,[1.5,2.3,3.4],[3.6,6.6,10.6],[0,2.2,.8],46,[P('arch',0,.4,0)]+far,1.4,light='arch',acts=[A(0,.1,'heart',seconds=.6),A(0,.1,'song',whom='Carax/Final')])
shots+=[S('void',[0,1,5],[0,1,5],[0,1,0],40,[],seconds=5.6,small='THE END OF CHAPTER IV',big='THE WAR GOES ON',ink='#FF8A4A')]
save('EndingNeutral',file(cast=[zark,YOU,arch]+lead+sons,shots=shots))

# ------------------------------------------------------------ bad: everybody, and then the wanderer
ORI=dict(id='ori',who='ORION MASCAR',file='orion-vengeful',armour='#14151A',trim='#B8142A',arms='weapon.sword.thermal')
K=lambda **k:P('you',0,6,180,pose='kneel',hunch=9,**k)
D=P('@dead',0,0)
def O(i,fr,to,a,ang,place,pause=.45,**k): return S(T,fr,to,a,ang,place,[L(W[bad[i][0]],bad[i][1],f'Carax/EndBad_{i+1}',pause)],**k)
say=lambda **k:P('ori',0,2.9,0,bare=True,**k)
by=lambda **k:P('ori',0,4.7,0,bare=True,pitch=14,hunch=5,**k)
has=[P('ori',0,5.36,0,pose='grip',bare=True),P('you',0,6,180,pose='held',bare=True)]
H=lambda s:A(0,.02,'heart',seconds=s)
Dm=lambda v:A(0,.1,'dims',seconds=v)
shots=open_('CARAX')+[
 O(0,[1.5,1.2,3.3],[1.0,1.4,2.6],[0,2.0,.2],38,[P('zark',0,0,0,pose='kneel',hunch=4)]),
 S(T,[-6.2,1.2,4.9],[-5.5,1.2,3.6],[0,1.6,3.6],58,[P('zark',0,0,0,pose='kneel'),P('you',0,7.4,180,toX=0,toZ=3.6,speed=4.6)],seconds=1.2,acts=[H(1.5)]),
 S(T,[5.3,.7,3.7],[4.4,.9,3.0],[0,2.1,1.6],56,[P('zark',0,0,0,pose='kneel'),P('you',0,4.4,180)],seconds=3.0,acts=[A(0,.1,'leap','you','zark',then='knees'),A(0,.5,'slow',seconds=.9)]),
 S(T,[.5,1.1,6.6],[.3,1.4,5.2],[0,2.0,.2],44,[P('zark',0,0,0,pose='knees',hunch=-6,pitch=-14),P('you',0,2.2,180)],seconds=4.4,light='zark',acts=[A(0,.6,'boom'),A(0,1.5,'light','zark'),A(0,2.1,'boom'),A(0,3.0,'fire','zark'),A(0,3.0,'boom'),A(0,3.1,'hush')]),
 S(T,[2.4,1.3,9.4],[1.7,1.35,8.2],[0,1.1,6],42,[P('you',0,6,180),P('@crew',0,0)],seconds=4.2,acts=[A(0,.5,'bow','you'),A(0,1.2,'gasp',seconds=.7)]),
 S(T,[1.5,1.55,10.2],[1.1,1.5,9.0],[0,1.6,-4],44,[K(),P('@crew',0,0),P('ori',0,-7.0,0,toX=0,toZ=-.4,speed=1.25)],seconds=5.2,acts=[H(.8)]),
 S(T,[.9,1.3,1.9],[.6,1.5,1.3],[0,1.66,-.6],36,[P('ori',0,-1.8,0,toX=0,toZ=-.6,speed=.8)],seconds=2.4,acts=[H(.9),A(0,1.5,'ready','ori')]),
 dict(set='@slain'),
 S(T,[0,9.2,10.5],[0,6.6,9.4],[0,.4,3.9],56,[K(),D,P('ori',0,0,0,bare=True,toX=0,toZ=2.9,speed=.9)],seconds=5.4,acts=[H(.7)]),
 O(1,[-1.2,1.4,5.0],[-.9,1.5,4.6],[0,1.62,2.9],36,[say(),D]),
 O(2,[.6,1.55,4.4],[.4,1.58,4.0],[0,1.64,2.9],30,[say(pitch=6)]),
 O(3,[2.9,1.35,5.6],[2.4,1.4,5.4],[0,1.45,5.2],44,[by(),K(),D]),
 O(4,[-.95,1.3,6.5],[-.7,1.35,6.2],[0,1.62,4.7],38,[by(),D],acts=[A(0,.1,'laugh','ori',seconds=2.6)],loud=None),
 O(5,[.9,1.2,6.5],[.65,1.3,6.1],[0,1.62,4.7],34,[by()]),
 O(6,[-2.9,1.3,5.5],[-2.3,1.45,5.4],[0,1.7,5.65],42,has+[D],acts=[H(1.5),A(0,.1,'gasp',seconds=.9)]),
 O(7,[1.7,1.95,4.5],[1.4,2.0,4.65],[0,2.0,5.9],36,has,acts=[H(1.5),Dm(.14)]),
 O(8,[-1.65,1.66,5.95],[-1.4,1.68,5.88],[0,1.68,5.45],38,has,acts=[H(1.35),Dm(.24),A(0,.1,'laugh','ori',seconds=2.4)]),
 O(9,[-2.5,.7,5.8],[-2.1,.8,5.65],[0,1.55,5.65],50,has+[D],acts=[H(1.2),Dm(.34)]),
 O(10,[-1.5,1.34,5.98],[-1.28,1.42,5.9],[0,1.66,5.45],36,has,acts=[H(1.05),Dm(.44),A(0,3.0,'laugh','ori',seconds=1.4)]),
 O(11,[-1.45,1.88,5.72],[-1.2,1.84,5.7],[0,1.68,5.42],34,has,acts=[H(.9),Dm(.54),A(0,.1,'laugh','ori',seconds=2.0),A(0,-2.4,'laugh','ori',seconds=2.2,after=True)]),
 O(12,[2.4,1.7,5.7],[2.1,1.75,5.65],[0,1.75,5.65],40,has+[D],acts=[H(.72),Dm(.64),A(0,3.4,'pose','you','limp')]),
 O(13,[.5,1.95,4.6],[.4,1.95,4.8],[0,2.05,5.9],34,[has[0],P('you',0,6,180,pose='limp',bare=True)],acts=[H(.55),Dm(.76)]),
 O(14,[-1.3,1.6,5.86],[-1.0,1.64,5.78],[0,1.68,5.42],32,[has[0],P('you',0,6,180,pose='limp',bare=True)],.6,acts=[H(.38),Dm(.84)]),
 S(T,[3.5,1.3,6.5],[3.9,1.9,7.7],[0,1.2,5.7],48,[has[0],P('you',0,6,180,pose='limp',bare=True),D],seconds=3.8,acts=[A(0,.05,'stops'),A(0,.7,'pose','you'),A(0,.7,'pose','ori'),A(0,.75,'fall','you'),A(0,1.4,'dims',seconds=1)]),
 S('void',[0,1,5],[0,1,5],[0,1,0],40,[],seconds=6.0,small='NO ONE WILL REMEMBER YOU WERE EVER HERE',big='GAME OVER',ink='#C8141C',acts=[A(0,0,'dims',seconds=0)]),
 S('void',[0,1,5],[0,1,5],[0,1,0],40,[],seconds=4.6,small='THERE IS NO COMING BACK FROM THIS',big='YOUR SAVE HAS BEEN ERASED',ink='#C8141C',only='erased'),
]
for s in shots: s.pop('loud',None)
save('EndingBad',file(cast=[ZARK,YOU,ORI],shots=shots))
