# The way to Carax, as in the browser game: Lord Zark's flight, Orion Mascar on the road to the bad ending, and a word from everybody who travels along. Run with python3.
import os,re
src=open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'war.py')).read().split("HAW=dict(")[0]
exec(src)
html=open('/home/claude/ycpdzn/nostravector-remastered/index.html',encoding='utf-8',errors='replace').read()
def lines(name):
    body=html[html.index(f'const {name} = ['):];body=body[:body.index('];')]
    return [x.replace("\\'","’") for x in re.findall(r"'((?:[^'\\]|\\.)*)'",body)]
Z_,H_,O_=lines('ZARK_POV'),lines('HAW_POV'),lines('ORI_POV')
order=['Z0','Z1','H0','Z2','O0','Z3','H1','Z4','O1','Z5','H2','Z6','O2','Z7','H3','O3','Z8','Z9']
F='coreflight';T='zarkthrone'
fly=dict(pose='soars',pitch=-46)
z=lambda **k:P('zark',0,-1.4,0,y=.9,**{**fly,**k})
h=lambda **k:P('haw',-3.6,-.6,0,y=.7,**{**fly,**k})
o=lambda **k:P('orion',3.6,-.6,0,y=.7,only='orion.taken',**{**fly,**k})
all_=lambda:[z(),h(),o()]
who=dict(Z='zark',H='haw',O='orion')
text=dict(Z=Z_,H=H_,O=O_)
def line(i,pause=.5,**k):
    c=order[i]; return L(who[c[0]],text[c[0]][int(c[1])],f'Carax/Flight_{i+1}',pause,**k)
# Out of the dark, and then past them, before them, beside them, and through his own eyes
eyes=([0,2.75,2.6],[0,2.7,2.9],[0,1.2,60],64)
cams=[
 ([0,3.4,-13],[0,3.0,-9],[0,4.2,40],58),
 ([2.3,1.5,5.2],[1.5,1.6,4.5],[0,2.0,1.1],40),
 ([-5.9,1.6,4.2],[-5.2,1.6,3.6],[-3.5,1.7,1.2],38),
 eyes,
 ([5.8,1.7,4.0],[5.2,1.7,3.5],[3.6,1.8,1.4],38),
 ([-1.5,1.1,5.0],[-1.0,1.2,4.3],[0,2.1,1.1],36),
 ([-6.6,2.6,-3.4],[-5.8,2.5,-2.6],[-2.4,1.7,8],52),
 ([0,1.2,6.4],[0,1.5,4.6],[0,2.15,1.0],38),
 ([6.6,2.6,-3.4],[5.8,2.5,-2.6],[2.4,1.7,8],52),
 eyes,
 ([-2.3,2.5,3.9],[-2.6,2.4,3.5],[-3.6,1.8,1.3],36),
 ([1.1,2.5,4.6],[.8,2.45,4.0],[0,2.2,1.1],34),
 ([2.2,2.5,3.9],[2.5,2.4,3.5],[3.6,1.9,1.5],36),
 ([0,5.4,-9],[0,4.2,-6.5],[0,-1.5,60],46),
 ([-5.6,1.2,4.4],[-5.0,1.3,3.8],[-3.5,1.75,1.2],36),
 ([5.6,1.2,4.6],[5.0,1.3,4.0],[3.6,1.85,1.4],36),
]
shots=[S(F,[0,2.6,-24],[0,3.2,-15],[0,10,-150],60,all_(),seconds=5.2,small='THROUGH THE EYES OF THE PRIME EVIL',big='SAGITTARIUS A*',acts=[A(0,0,'song',whom='Carax/Final'),A(0,.1,'heart',seconds=.9)])]
for i in range(16):
    fr,to,at,an=cams[i]
    k=dict(only='orion.taken') if order[i][0]=='O' else {}
    pl=[h(),o()] if cams[i] is eyes else all_()
    shots.append(S(F,fr,to,at,an,pl,[line(i,loud=i in(8,13,15))],**k))
thr=lambda **k:P('zark',0,-8.1,0,**k)
side=[P('haw',-3.5,-6.1,18),P('orion',3.5,-6.1,-18,only='orion.taken')]
shots+=[
 S(T,[0,1.1,2.6],[0,1.3,.4],[0,2.6,-5.0],50,[P('zark',0,-4.6,0)]+side,[line(16)],acts=[A(0,.05,'land','zark')]),
 S(T,[-1.7,1.9,-4.0],[-1.2,2.3,-4.9],[0,3.15,-8.1],36,[thr(pose='throne',y=.9)]+side,[line(17,1.6)]),
]
# ------------------------------------------------------------ Orion Mascar, who was never stopped
OS=lines('ORI_SEALED');C='command'
om=lambda yaw=0,**k:P('omas',0,-2.2,yaw,**k)
g=[P('og1',-2.6,-3.6,20),P('og2',2.6,-3.6,-20)]
seal=lambda i,p=.5,**k:L('omas',OS[i],f'Carax/Sealed_{i+1}',p,**k)
only=dict(only='sealed')
shots+=[
 S(C,[0,2.1,6.4],[0,1.7,3.4],[0,1.9,-4],50,[om()]+g,[seal(0)],small='SOMEBODY IS CALLING',big='ORION MASCAR',**only),
 S(C,[.95,1.55,-.4],[.7,1.6,-.7],[0,1.64,-2.2],34,[om(12)]+g,[seal(1)],**only),
 S(C,[-1.9,1.2,-.2],[-1.5,1.3,-.6],[0,1.55,-2.2],42,[om(-20,pose='spread')]+g,[seal(2)],**only),
 S(C,[.3,1.6,-.7],[.2,1.64,-1.0],[0,1.68,-2.2],30,[om(4,pitch=4)]+g,[seal(3)],**only),
 S(C,[0,1.5,-.2],[0,1.62,-1.05],[0,1.68,-2.2],28,[om(0,pitch=6)],[seal(4,1.8)],acts=[A(0,.1,'heart',seconds=.7)],**only),
]
# ------------------------------------------------------------ and everybody aboard
J='jewelbridge'
body=html[html.index('const CREW_CX = {'):];body=body[:body.index('\n};')]
CREW=[]
for l in body.split('\n')[1:]:
    m=re.match(r"\s*'?([\w:]+)'?: \{ name: '([^']+)'",l)
    if m: CREW.append((m[1],m[2],{q:t for q,t in re.findall(r"(good|neutral|bad): '([^']*)'",l)}))
ids=dict(james='james-ti',croxian='croxian',malia='malia');ids.update({'fin:hak':'hak','fin:darius':'darius','fin:vishara':'vishara'})
file=dict(james='james-left',croxian='croxian-left',malia='malia-left',**{'fin:hak':'hak','fin:darius':'darius','fin:vishara':'vishara'})
tall=dict(nico=1.56,malia=1.60,james=1.80,orion=1.70,khazglar=1.98,charon=2.08,kizna=1.94,nyrexia=1.80,croxian=1.70,josiah2=1.74,javek=1.76,tyrotaronus=2.62,**{'fin:hak':1.78,'fin:darius':1.70,'fin:vishara':1.80})
key=lambda c:ids.get(c,c)
names=[c[0] for c in CREW]
spot=lambda i:(round(-4.2+(i%5)*2.1,2),round(-2.9+(i//5)*1.5,2))
for mood in('good','neutral','bad'):
    bent=dict(good={},neutral=dict(pitch=6),bad=dict(pitch=17,hunch=10))[mood]
    row=[P('c_'+c,*spot(i),0,only=f'{mood}:{key(c)}',**bent) for i,(c,_,t) in enumerate(CREW) if mood in t]
    shots.append(S(J,[0,2.3,4.7],[0,1.9,3.4],[0,1.7,-3],56,row,seconds=4.6,small='ABOARD THE JEWEL OF ARCHAMUS',big='CARAX',only=f'{mood}:hak'))
    n=0
    for i,(c,_,t) in enumerate(CREW):
        if mood not in t: continue
        n+=1; e=tall[c]; s=1 if i%2 else -1
        def near(j,x): d=CREW[j%len(CREW)]; return [P('c_'+d[0],x,-3.5,-x*6,only=f'{mood}:{key(d[0])}',**bent)] if mood in d[2] and d[0]!=c else []
        shots.append(S(J,[s*.95,e+.02,.35],[s*.72,e+.03,.05],[0,e-.04,-1.7],33,[P('c_'+c,0,-1.7,s*12,**bent)]+near(i+3,-1.9)+near(i+7,1.9),[L('c_'+c,t[mood].replace("'",'’'),f'Carax/{mood.capitalize()}_{n}',.45)],only=f'{mood}:{key(c)}'))
shots.append(S('void',[0,1,5],[0,1,5],[0,1,0],40,[],seconds=4.4,small='THERE IS NO WAY BACK',big='THE SIEGE OF CARAX',ink='#FF4A34',acts=[A(0,.1,'heart',seconds=.7)]))
cast=[dict(id='zark',who='LORD ZARK',file='zark',size=1.35),dict(id='haw',who='THOMAS HAWTHORNE',file='hawthorne-catharsis'),dict(id='orion',who='ORION MASCAR',file='orion-catharsis',only='orion.taken'),
 dict(id='omas',who='ORION MASCAR',file='orion-vengeful',armour='#14151A',trim='#B8142A',only='sealed'),
 dict(id='og1',species='Human',army='Terra Imperia',only='sealed'),dict(id='og2',species='Human',army='Terra Imperia',female=True,only='sealed')]
cast+=[dict(id='c_'+c,who=n.replace('CROXIAN','CROXIAN MASCAR').replace('MALIA','MALIA DE TORO'),file=file.get(c,c)) for c,n,_ in CREW]
save('Carax',dict(plain=True,gentle=True,ink='#E0281C',flare='#FF2A12',tint='#FFE0CE',faded=6,pulse=0,haze=.3,song='',cast=cast,shots=shots))
if __name__=='__main__':
    print(len(CREW),[ (c[0],list(c[2])) for c in CREW][:3]); print(Z_[0],H_[0],O_[0],OS[4],sep='\n')
