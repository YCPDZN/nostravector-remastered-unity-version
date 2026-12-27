import json,re,subprocess
R='/home/claude/nostravector-remastered-unity-version/Assets/Nostravector/Resources/'
def dur(c):
    p=R+(c if '/' in c else 'Nightmare/'+c)+'.mp3'
    return float(subprocess.run(['ffprobe','-v','error','-show_entries','format=duration','-of','csv=p=0',p],capture_output=True,text=True).stdout)
def P(id,x,z,yaw=0,**k): return dict(id=id,x=x,z=z,yaw=yaw,**k)
def L(who,text,clip,pause=.4,**k): return dict(who=who,text=text,clip=clip,pause=pause,**k)
def A(line,at,act,who='',whom='',**k): return {q:v for q,v in dict(line=line,at=at,act=act,who=who,whom=whom,**k).items() if v!=''}
def S(set,fr,to,at,angle,place,lines=None,seconds=None,acts=None,**k):
    d=dict(set=set,**{'from':fr},to=to,at=at,angle=angle,place=place)
    if lines: d['lines']=lines
    if seconds: d['seconds']=round(seconds,2)
    if acts: d['acts']=acts
    d.update(k); return d
def save(name,d):
    open(R+f'Nightmare/{name}.json','w',encoding='utf-8').write(json.dumps(d,ensure_ascii=False,indent=1)+'\n')
    import os,uuid
    m=R+f'Nightmare/{name}.json.meta'
    if not os.path.exists(m): open(m,'w').write(re.sub(r'guid: \w+','guid: '+uuid.uuid4().hex,open(R+'Nightmare/Vision.json.meta').read()))
    n=sum(dur(l['clip']) if l['clip'] else len(l['text'])*.058+1.1 for s in d['shots'] for l in s.get('lines',[]))+sum(l['pause'] for s in d['shots'] for l in s.get('lines',[]))+sum(s.get('seconds',0) for s in d['shots'])
    print(name,len(d['shots']),'shots',round(n),'s')
HAW=dict(id='hawthorne',who='THOMAS HAWTHORNE',species='Human',outfit='Hawthorne',face='Hawthorne',style='Buzzed',beard=True,cape='#15161B')
TI=dict(species='Human',army='Terra Imperia')
src=open('/home/claude/nostravector-remastered-unity-version/STORY.md',encoding='utf-8').read()
rage=[re.search(r'\| `Rage_%d` \| (.*?) \|'%i,src).group(1).replace("'", '’') for i in range(1,11)]

# ------------------------------------------------------------ The fracture
h=lambda n,pause=.35,**k: L('hawthorne',rage[n-1],f'Hawthorne/Rage_{n}',pause,loud=True,**k)
def room(o1=(-2.0,1.0,180),o2=(2.0,1.2,180),**k):
    r=[P('o1',*o1,**k.get('a',{})),P('o2',*o2,**k.get('b',{})),P('t1',-4.4,-7.0,20),P('t2',4.4,-7.0,-20),P('t3',-4.2,6.4,90),P('t4',4.2,6.4,-90)]
    return r
C='command'
fr=[
 S(C,[0.4,2.6,17],[0.2,1.9,8.6],[0,2.6,-13],52,[P('hawthorne',0,-9.0,180)]+room(),seconds=6.0,small='MEANWHILE',big='IMPERIAL COMMAND, MERCURY',acts=[A(0,0,'song',whom='War/Siege_of_Mercury'),A(0,.1,'heart',seconds=1.1)]),
 S(C,[1.5,1.5,-6.0],[1.1,1.55,-6.6],[0,1.62,-9.0],38,[P('hawthorne',0,-9.0,170)]+room(),[h(1)],acts=[A(0,.35,'turn','hawthorne','o1'),A(0,5.2,'rage','hawthorne')]),
 S(C,[3.3,1.15,-1.6],[2.7,1.25,-2.2],[-.2,1.35,-4.4],46,[P('hawthorne',0,-7.6,0,toX=0,toZ=-1.9,speed=1.15)]+room(b=dict(pitch=14)),[h(2)],acts=[A(0,6.0,'turn','hawthorne','o1')]),
 S(C,[.75,1.62,-.15],[.5,1.64,-.45],[-.1,1.66,-1.9],32,[P('hawthorne',0,-1.9,20,pitch=-2)]+room(),[h(3)]),
 S(C,[-2.6,1.75,2.2],[-2.35,1.72,2.0],[.1,1.55,-1.7],38,[P('hawthorne',0,-1.9,-28,pose='rage')]+room(a=dict(pitch=16,hunch=6)),[h(4)]),
 S(C,[.12,1.62,-.35],[.05,1.66,-.86],[0,1.7,-1.9],36,[P('hawthorne',0,-1.9,4,pose='point',pitch=2)]+room(),[h(5)]),
 S(C,[3.6,1.35,1.9],[3.1,1.3,1.6],[.7,1.2,.1],44,[P('hawthorne',1.0,-.3,38,pose='point')]+room(b=dict(pitch=22,hunch=10)),[h(6)],acts=[A(0,2.6,'trip','o2'),A(0,8.2,'turn','o1','t3')]),
 S(C,[-2.9,1.7,-2.6],[-2.5,1.66,-2.2],[.2,1.45,.6],42,[P('hawthorne',-.7,-.5,-32)]+room(b=dict(pose='knees')),[h(7)],acts=[A(0,4.0,'rage','hawthorne')]),
 S('nox',[0.5,2.2,10.5],[.2,1.5,5.2],[0,2.6,-6],52,[P('silas',0,-2.4,0),P('n1',-1.9,-3.1,8),P('n2',1.9,-3.1,-8),P('n3',-3.6,-1.6,60),P('n4',3.6,-1.6,-60),P('n5',-2.6,2.2,140),P('n6',2.8,2.4,-140)],[h(8,.2,)],small='VENUS',big='NOX IMPERIA',acts=[A(0,.05,'heart',seconds=1.3),A(0,7.2,'fists','','n')]),
 S('nox',[1.35,1.5,-.4],[1.0,1.6,-.7],[0,1.78,-2.4],36,[P('silas',0,-2.4,14),P('n1',-1.6,-3.6,8),P('n2',1.6,-3.6,-8)],seconds=3.4),
 S(C,[-1.9,1.05,-.3],[-1.6,1.1,-.6],[.1,1.5,-3.4],42,[P('hawthorne',-1.6,-3.3,70,toX=0,toZ=-4.4,speed=.5)]+room(b=dict(pose='knees')),[h(9)],acts=[A(0,1.0,'heart',seconds=1.25),A(0,6.4,'rage','hawthorne')]),
 S(C,[0,1.1,-5.6],[0,1.35,-6.6],[0,2.3,-10.6],50,[P('hawthorne',0,-9.0,0,pose='spread',pitch=-4)]+room(b=dict(pose='knees')),[h(10,1.4)]),
]
save('Fracture',dict(plain=True,gentle=True,ink='#D0343A',flare='#FF3A16',tint='#FFE2D0',faded=2,pulse=1.1,haze=.36,song="",cast=[HAW,
 dict(id='o1',species='Human',army='Terra Imperia'),dict(id='o2',species='Human',army='Terra Imperia',female=True)]
 +[dict(id=f't{i}',rifle='Terra Imperia',goggles=i%2==1,**TI,**({'spare':True} if i>2 else {})) for i in(1,2,3,4)]
 +[dict(id='silas',who='SILAS BRENNAN',brennan=True)]
 +[dict(id=f'n{i}',rifle='Terra Imperia',goggles=i%2==1,female=i in(2,5),armour='#0A0B10',trim='#1FB2F2',**TI,**({'spare':True} if i>4 else {})) for i in range(1,7)],shots=fr))

# ------------------------------------------------------------ No sister of mine
T=['NO! DO NOT LOOK AT ME LIKE THAT, VISHARA! NOT YOU! NOT AFTER EVERYTHING I DID TO ESCAPE THAT LOOK!',
'I HAD THE THRONE! I HAD THE FLEETS! FOR ONCE, THEY SPOKE MY NAME WITHOUT ASKING WHERE MY SISTER WAS! AND NOW YOU HAVE COME TO TAKE EVEN THAT FROM ME!',
'HAWTHORNE PROMISED ME I WOULD NEVER HAVE TO STAND IN YOUR SHADOW AGAIN! I GAVE HIM OUR WORLDS! I GAVE HIM EVERYTHING, AND HE LEFT ME HERE TO LOSE IT ALONE!',
'SAY SOMETHING! SCREAM AT ME! TELL ME YOU HATE ME! I CANNOT BEAR YOU STANDING THERE AS THOUGH I AM ALREADY NOTHING TO YOU!',
'I AM YOUR SISTER! YOU CANNOT JUST CUT ME OUT OF YOUR LIFE! PLEASE, VISHARA! PLEASE! DO NOT LET THIS BE ALL THAT IS LEFT OF ME!',
'YOU SOLD OUR PEOPLE TO HAWTHORNE, YOU SELFISH BITCH! YOU TURNED OUR HOME INTO HIS PRISON AND EXPECT ME TO COMFORT YOU BECAUSE YOU LOST YOUR THRONE?| I DISOWN YOU, ALEXIA! YOU ARE NO SISTER OF MINE! GUARDS, TAKE HER AWAY! GET OUT OF MY SIGHT!',
'DO NOT DARE ASK ME TO REMEMBER THAT WE ARE FAMILY! OUR PEOPLE HAD FAMILIES TOO! THE GUARDS WHO REFUSED YOUR ORDERS! THE PRISONERS WHO NEVER CAME HOME!| DID YOU REMEMBER THEM WHEN YOU HANDED HAWTHORNE THE KEYS?',
'I WOULD HAVE LISTENED TO YOUR ANGER! I WOULD HAVE FACED WHAT I DID WRONG! BUT YOU DID NOT COME TO ME AS A SISTER! YOU CAME WITH A BEAM AT MY BACK AND AN EMPIRE READY TO PUT CHAINS AROUND OUR WORLD!',
'YOU WILL LIVE, ALEXIA! YOU WILL SIT IN YOUR CELL WHILE THE PEOPLE YOU BETRAYED REBUILD WHAT YOU HELPED DESTROY! THERE WILL BE NO THRONE, NO PARDON, AND NO HAWTHORNE COMING TO SAVE YOU!',
'TAKE HER OUT OF THIS COURT! I WILL NOT HEAR ANOTHER EXCUSE!| WANDERER, ERIS WILL STAND WITH YOU AGAIN. NOW GO TO MERCURY, AND MAKE SURE HAWTHORNE NEVER DOES THIS TO ANOTHER WORLD!']
T=[t.replace('| ','|') for t in T]
a=lambda n,p=.35,**k:L('alexia',T[n-1],f'Sister_{n}',p,**k)
v=lambda n,p=.35,**k:L('vishara',T[n-1],f'Sister_{n}',p,**k)
Z='citadel'
g=[P('g1',-2.4,-11.6,28),P('g2',2.4,-11.6,-28)]
me=[P('you',1.5,-1.6,180),P('tom',2.9,-1.2,192,only='orion-thomas')]
al=lambda z,**k:P('alexia',0,z,0,pose='knees',bare=True,**k)
sis=[
 S(Z,[2.8,2.7,3.6],[2.0,2.0,1.2],[0,1.5,-9.4],52,[al(-9.4),P('vishara',0,4.6,180,toX=0,toZ=-1.2,speed=1.1,bare=True),P('you',1.9,6.2,180,toX=1.9,toZ=1.2,speed=1.0),P('tom',3.2,6.8,180,toX=3.2,toZ=1.8,speed=1.0,only='orion-thomas')]+g,seconds=5.4,small='ERIS  ·  THE CITADEL EL ERISCONOS',big='VISHARA COMES FOR HER SISTER',acts=[A(0,0,'song',whom='ChildOfEris')]),
 S(Z,[1.55,1.0,-7.5],[1.15,1.05,-7.8],[0,1.05,-9.4],38,[al(-9.4,pitch=-10),P('vishara',0,-3.2,180,toX=0,toZ=-6.6,speed=.9,bare=True)]+g,[a(1,loud=True)]),
 S(Z,[2.6,1.3,-12.4],[1.9,1.25,-11.8],[0,1.1,-8.4],44,[al(-9.4),P('vishara',0,-6.6,180,bare=True)]+me,[a(2,loud=True)]),
 S(Z,[-1.4,1.75,-4.4],[-1.1,1.7,-5.0],[0,.95,-9.2],42,[al(-9.4,pitch=-12),P('vishara',0,-6.6,180,bare=True)]+g,[a(3,loud=True)]),
 S(Z,[.75,.95,-7.95],[.55,.98,-8.15],[0,1.0,-9.4],36,[al(-9.4,pitch=-14),P('vishara',0,-6.6,180,bare=True)],[a(4,loud=True)]),
 S(Z,[1.1,1.25,-5.7],[.85,1.15,-6.1],[0,.85,-7.8],40,[al(-7.8,pitch=-16,),P('vishara',0,-6.6,180,bare=True)]+g,[a(5,.8,loud=True)]),
 S(Z,[-1.3,1.5,-9.4],[-.95,1.55,-8.7],[0,1.62,-6.4],36,[al(-7.6),P('vishara',0,-6.4,180,bare=True,pose='rage')]+me,[v(6,loud=True)],acts=[A(0,11.4,'pose','vishara','point')]),
 S(Z,[2.5,1.5,-9.2],[2.1,1.5,-8.7],[0,1.35,-6.9],42,[al(-7.6),P('vishara',0,-6.4,180,bare=True,pose='rage'),P('g1',-2.4,-11.6,28,toX=-1.0,toZ=-8.5,speed=1.3),P('g2',2.4,-11.6,-28,toX=1.0,toZ=-8.5,speed=1.3)],[v(7,loud=True)]),
 S(Z,[3.2,1.6,-5.2],[2.7,1.6,-5.6],[0,1.3,-7.0],42,[al(-7.6,pitch=8,hunch=8),P('vishara',0,-6.4,180,bare=True),P('g1',-.95,-8.4,22),P('g2',.95,-8.4,-22)],[v(8,loud=True)]),
 S(Z,[-.85,1.62,-7.9],[-.65,1.64,-7.65],[0,1.66,-6.4],32,[P('vishara',0,-6.4,180,bare=True,pose='point'),al(-7.6)]+me,[v(9,.6,loud=True)]),
 S(Z,[.7,1.75,-2.7],[.45,1.72,-3.7],[-.7,1.45,-7.6],44,[P('alexia',-.6,-8.2,-90,bare=True,hunch=12,pitch=18,toX=-8.6,toZ=-9.4,speed=1.0),P('vishara',0,-6.4,180,bare=True),P('g1',-1.7,-7.6,-90,toX=-9.6,toZ=-8.6,speed=1.0),P('g2',.5,-9.0,-90,toX=-7.6,toZ=-10.4,speed=1.0)]+me,[v(10,1.2)],acts=[A(0,3.7,'turn','vishara','you')]),
 S(Z,[-.35,1.7,-5.1],[-.2,1.7,-4.6],[1.7,1.45,-1.5],40,[P('vishara',0,-6.4,14,bare=True)]+me,seconds=2.6),
]
ER=dict(armour='#E8E4F2',trim='#F08CC8')
save('Sister',dict(plain=True,gentle=True,ink='#EDA8D4',flare='#C79BFF',tint='#F0E8FF',lit='#C27DFF',dim='#6FDCFF',faded=2,pulse=.95,haze=.24,song='ChildOfEris',cast=[
 dict(id='alexia',who='ALEXIA ERISCONOS',file='nyrexia',wears='alexia'),dict(id='vishara',who='VISHARA ERISCONOS',file='nyrexia',wears='vishara'),
 dict(id='g1',species='Erisian',female=False,arms='weapon.spear.eris',**ER),dict(id='g2',species='Erisian',female=True,arms='weapon.spear.eris',**ER),
 dict(id='you',self=True),dict(id='tom',species='Human',outfit='Thomas',face='Thomas',style='Swept',only='orion-thomas')],shots=sis))

# ------------------------------------------------------------ The end of the Grand Imperarch
E=['','No… no, no, no…','Stay back! I am the Grand Imperarch of Terra Imperia!','What ARE you?!','Lock it. Lock it. It can’t get in. It can’t…','Hello, Thomas.',
'Run all you like. That thing out there is not why you came in here. You came in here because it wanted you to.','Hak. Hak, listen to me. Whatever you want, I can give it to you. Worlds. Fleets. Anything you want.',
'You gave Sol to your soldiers, Eris to a traitor, and Karribassa to the fire. There is nothing left in your hands, Thomas. Only blood.','This is for Janira Prime.','For Eris.','For Darius. For every vote you spat on.','For every world you put in chains.',
'Shh. Don’t talk. Listen.','That sound is your empire ending. Every last breath of it.','Do you know what they called me, Thomas? Before the crown. Before I was Hak.','Sevirrus.','He never left. He was only waiting for someone like you.','Look at me.','Goodnight, Grand Imperarch.',
'He is yours to remember, wanderer. Mine to forget. Go home. Sol is free.','Carax burned for three days, Thomas. I remember the smell. I remember that I liked it.','My father begged too. Right at the end, with my hand where yours is now. They all sound the same.',
'No. Keep your eyes open. I want to be the last thing your empire ever sees.','Twenty-six years in a cell, learning to be good. You undid all of it in one war. Feel that? That is every one of those years, coming back to you.','Shh. Shh. It is almost over. It was always going to end like this. With my hand on you.']
D=lambda n:dur(f'End_{n}')
w=lambda n,p=.4,**k:L('hawthorne',E[n],f'End_{n}',p,**k)
k_=lambda n,p=.45,**k:L('sevirrus-hak' if n in(16,17,18,19,21,22,23,24,25) else 'hak',E[n],f'End_{n}',p,**k)
M,B='mercury','bunker'
run=4.6; W=1.05
clock=0.; shots=[]
def wz(): return 34-W*clock
def you(z=None,far=60,still=False):
    z=wz() if z is None else z
    m={} if still else dict(speed=W)
    return [P('you',0,z,180,**({} if still else dict(toX=0,toZ=z-far,**m))),P('tom',1.3,z+.6,180,only='orion-thomas',**({} if still else dict(toX=1.3,toZ=z+.6-far,**m)))]
AG=P('grek',16.4,-24.6,-78,y=3.5)
def add(s,only=False):
    global clock
    shots.append(s)
    if not only: clock+=s.get('seconds',0)+sum(dur(l['clip'])+l['pause'] for l in s.get('lines',[]))
def hz(z,to=None,speed=0,yaw=180,**k): return P('hawthorne',0,z,yaw,**(dict(toX=0,toZ=to,speed=speed) if speed else {}),**k)
d1=D(1)+1.7
add(S(M,[.95,1.5,10.6],[.75,1.42,10.9],[-.1,1.5,15],44,[hz(14,-60,run)]+you(),[w(1,1.7)],acts=[A(0,.05,'heart',seconds=1.9),A(0,1.2,'gasp',seconds=.7),A(0,2.6,'gasp',seconds=.8),A(0,3.7,'gasp',seconds=.7)],follow='hawthorne',rides=True,small='THE SIEGE OF MERCURY',big='THE END OF THE GRAND IMPERARCH'))
z2=14-run*d1
add(S(M,[.8,1.95,z2-1.75],[.74,1.9,z2-1.95],[-.15,1.6,z2+9],40,[hz(z2,yaw=0,pose='plead')]+you(),[w(2,.5)]))
add(S(M,[-1.1,.55,wz()-3.8],[-1.0,.6,wz()-3.9],[.15,1.5,wz()],42,you(),seconds=3.0,acts=[A(0,.2,'heart',seconds=1.4)],follow='you',rides=True))
z=wz()
add(S(M,[1.45,1.66,z-.95],[1.42,1.64,z-.9],[1.3,1.6,z+.6],36,you(),seconds=2.3,follow='tom',rides=True,only='orion-thomas'),only=True)
add(S(M,[.32,1.68,z2+1.05],[.24,1.68,z2+.9],[0,1.62,z2],36,[hz(z2,z2-.6,.4,yaw=0,pose='cower')],seconds=2.1,acts=[A(0,.15,'gasp',seconds=.9),A(0,1.2,'gasp',seconds=.7)],only='orion-thomas'),only=True)
# he runs, goes down hard, gets up, and runs on
add(S(M,[4.4,1.05,z2+1.2],[4.1,1.0,z2+.8],[0,.95,z2-.6],44,[hz(z2,z2-60,run)]+[AG],seconds=4.6,acts=[A(0,1.5,'trip','hawthorne'),A(0,1.55,'heart',seconds=2.1),A(0,2.6,'rise','hawthorne'),A(0,2.7,'gasp',seconds=.8)],follow='hawthorne',rides=True))
z5=z2-12
add(S(M,[.02,1.68,z5+.12],[-.02,1.7,z5],[0,1.62,z5+2.5],52,you(z5+2.7),seconds=1.15,acts=[A(0,0,'sting')]))
add(S(M,[.34,1.7,z5+1.0],[.24,1.7,z5+.85],[0,1.64,z5],36,[hz(z5,yaw=0,pose='cower')],[w(3,.4)]))
dd=(z5+29.0)/run+1.6
add(S(M,[-6.2,1.05,-15.0],[-5.8,1.1,-16.4],[2.4,1.9,-27.5],50,[hz(z5,-29.0,run),AG]+you(z5+2.6),seconds=dd,acts=[A(0,(z5+29.0)/run,'vanish','hawthorne'),A(0,(z5+29.0)/run+.05,'bang'),A(0,.4,'gasp',seconds=.6)]))
add(S(M,[14.0,4.35,-22.4],[14.3,4.4,-22.8],[16.4,4.8,-24.6],38,[AG],seconds=2.2))
# the bunker
H=1.55;K0=-4.6;Ks=.55
def ha(z=H,**k): return P('hawthorne',0,z,180,**k)
def hk(z=Ks,**k): return P('hak',0,z,0,**k)
SEV=P('sev',0,-9,0)
add(S(B,[.5,1.3,H-1.2],[.42,1.32,H-1.1],[0,1.6,H],38,[ha(pose='cower')],[w(4,1.0)],acts=[A(0,.02,'lights',whom='off'),A(0,.25,'bang'),A(0,1.3,'bang'),A(0,3.0,'bang'),A(0,.1,'heart',seconds=1.8),A(0,2.0,'gasp',seconds=.7)]))
add(S(B,[.62,1.82,2.02],[.52,1.8,1.98],[0,1.7,K0],44,[ha(1.35),hk(K0,bare=True)],seconds=2.9,acts=[A(0,0,'lights',whom='off'),A(0,1.25,'lights',whom='on')]))
add(S(B,[.46,1.80,K0+1.55],[.36,1.82,K0+1.35],[0,1.84,K0],36,[hk(K0,bare=True),ha()],[k_(5,1.2)],acts=[A(0,0,'lights',whom='on'),A(0,D(5)+.35,'snap','hak')]))
d7=D(6)+.4
add(S(B,[.85,1.7,K0+2.5],[.62,1.74,Ks+.9],[0,1.75,K0],40,[hk(K0,bare=True,toX=0,toZ=Ks,speed=round((Ks-K0)/(d7-.4),3)),ha(pose='cower')],[k_(6,.4)],look=[0,1.8,Ks],acts=[A(0,0,'lights',whom='on')]))
ON=[A(0,0,'lights',whom='on')]
add(S(B,[-.85,1.95,Ks-1.55],[-.8,1.92,Ks-1.4],[.1,1.6,H],38,[ha(1.75,pose='plead'),hk(bare=True)],[w(7,.35)],acts=ON))
add(S(B,[.82,1.75,2.0],[.78,1.74,1.96],[-.05,1.8,Ks],40,[ha(1.6),hk(bare=True)],[k_(8,.5)],acts=ON))
def beat(n,fr,to,at,ang,hits,pause,extra=()): add(S(B,fr,to,at,ang,[ha(1.6,pose='cower'),hk(.62,bare=True)],[k_(n,pause)],acts=ON+[A(0,t,'beat','hak','hawthorne') for t in hits]+list(extra)))
beat(9,[3.1,1.35,1.05],[2.9,1.35,1.05],[0,1.45,1.05],42,[.1,.95],.5,[A(0,0,'heart',seconds=2.0)])
beat(10,[.85,1.75,2.02],[.8,1.75,2.0],[-.1,1.72,Ks],42,[.05,.75],.35)
beat(11,[-1.15,1.5,.35],[-1.05,1.52,.45],[0,1.5,1.6],38,[.1,.95,1.8],.35,[A(0,1.4,'gasp',seconds=.8)])
beat(12,[-2.9,.95,.95],[-2.7,.9,.95],[0,1.1,1.2],42,[.1,.9,1.7],1.5,[A(0,D(12)+.2,'pose','hawthorne',''),A(0,D(12)+.2,'trip','hawthorne')])
TH=[ha(1.72,pose='held'),hk(1.05,bare=True,pose='grip')]
def th(n,fr,to,at,ang,pause=.45,acts=(),poss=False):
    pl=[dict(TH[0]),dict(TH[1],**({'possessed':True} if poss else {}))]
    add(S(B,fr,to,at,ang,pl,[k_(n,pause)],acts=ON+list(acts)))
th(13,[2.5,.75,1.3],[2.35,.8,1.3],[0,1.75,1.4],42,acts=[A(0,0,'gasp',seconds=.9),A(0,0,'heart',seconds=1.6)])
th(14,[-1.45,1.8,-.75],[-1.35,1.85,-.65],[.05,1.9,1.5],40)
th(15,[1.2,1.95,.35],[1.1,1.98,.45],[0,2.08,1.72],36,acts=[A(0,3,'gasp',seconds=.6)])
th(16,[1.15,1.75,2.0],[.95,1.78,1.95],[0,1.8,1.05],36,1.4,[A(0,.15,'song',whom='LightEgg'),A(0,.2,'possess','hak'),A(0,1.0,'snap','hak'),A(0,.2,'heart',seconds=1.1)])
th(17,[3.1,.85,.75],[2.9,.8,.8],[0,1.6,1.25],44,poss=True)
th(21,[-1.25,1.8,2.0],[-1.05,1.82,1.95],[0,1.82,1.05],34,.6,poss=True)
th(22,[-1.2,1.95,.35],[-1.1,1.98,.45],[0,2.08,1.72],36,.6,[A(0,.4,'gasp',seconds=.8),A(0,5.4,'gasp',seconds=.6)],poss=True)
KN=[ha(1.1,pose='knees',pitch=-16),hk(.05,possessed=True)]
add(S(B,[-1.2,1.15,.0],[-1.05,1.15,.1],[0,1.0,1.1],38,[dict(p) for p in KN],[k_(18,.5)],acts=ON))
add(S(B,[.72,.85,1.32],[.66,.88,1.28],[0,1.85,.05],44,[dict(p) for p in KN],[k_(23,.5)],acts=ON))
add(S(B,[2.5,1.25,1.25],[2.2,1.3,1.2],[0,1.2,.62],42,[ha(1.05,pose='knees',pitch=-14),hk(.12,possessed=True)],seconds=2.8,acts=ON+[A(0,.35,'impale','hak','hawthorne'),A(0,.5,'slow',seconds=.6),A(0,1.7,'gasp',seconds=.7)]))
IM=[ha(1.05,pose='impaled'),hk(.12,pose='stab',bare=True,possessed=True)]
add(S(B,[1.95,1.4,.62],[1.75,1.42,.62],[0,1.4,.6],40,[dict(p) for p in IM],[k_(24,.6)],acts=ON+[A(0,1.2,'gasp',seconds=.6),A(0,8.0,'gasp',seconds=.4),A(0,.1,'heart',seconds=.8)]))
add(S(B,[-1.3,1.5,.4],[-1.1,1.52,.5],[0,1.5,.7],36,[dict(p) for p in IM],[k_(25,.7)],acts=ON+[A(0,.1,'heart',seconds=.55)]))
add(S(B,[-1.7,1.25,1.25],[-1.75,1.0,1.3],[0,1.25,.75],44,[dict(p) for p in IM],[k_(19,3.0)],acts=ON+[A(0,D(19)+.35,'draw','hak','hawthorne'),A(0,D(19)+1.1,'heart',seconds=.01),A(0,D(19)+1.8,'release','hak'),A(0,D(19)+1.8,'hush')]))
# the door opens on the wanderer
DE=[P('hawthorne',-.55,1.25,258,pose='down'),P('hak',-1.15,-.5,28,bare=True)]
IN=[P('you',.35,3.3,186),P('tom',1.25,3.6,196,only='orion-thomas')]
add(S(B,[1.9,1.55,-3.6],[1.75,1.55,-3.4],[-.1,1.45,2.7],46,DE+IN,seconds=3.0,acts=ON+[A(0,.1,'gate'),A(0,0,'heart',seconds=.01)]))
add(S(B,[.5,1.7,1.3],[.4,1.7,1.15],[-1.15,1.78,-.5],38,DE,[k_(20,1.3)],acts=ON+[A(0,0,'gate'),A(0,0,'heart',seconds=.01)]))
# and Sol is free: outside, with everybody who made it so
OUT=[P('hak',-1.0,-27.6,0,bare=True,toX=-1.0,toZ=-22.4,speed=.95),P('me',.6,-27.0,0,toX=.6,toZ=-21.8,speed=.95),P('tom',1.9,-27.4,0,toX=1.9,toZ=-22.2,speed=.95,only='orion-thomas')]
WA=[P('silas',-3.4,-17.4,160),P('vishara',3.6,-17.2,205),P('darius',5.0,-18.6,222),P('n1',-4.8,-16.4,158),P('n2',-5.4,-18.2,150)]
add(S(M,[-.6,1.6,-14.6],[-.3,1.9,-13.6],[.2,1.5,-26],44,[dict(p) for p in OUT+WA],seconds=6.4,acts=[A(0,0,'song',whom='War/Siege_of_Mercury'),A(0,0,'heart',seconds=.01)]))
STA=[P('hak',-1.0,-22.4,20,bare=True),P('me',.6,-21.8,-20),P('tom',1.9,-22.2,-24,only='orion-thomas')]
add(S(M,[1.7,1.65,-20.6],[1.5,1.66,-20.8],[-.9,1.78,-22.4],36,[dict(p) for p in STA],[L('hak','The empires stand again, and Terra Imperia is broken. Rest while you can, wanderer.','End_26',1.0)]) if False else S(M,[2.6,1.35,-19.2],[2.2,1.4,-19.5],[-.1,1.5,-22.2],42,[dict(p) for p in STA]+[P('silas',-3.4,-20.2,120),P('vishara',3.2,-24.0,-60)],seconds=3.4,acts=[A(0,0,'heart',seconds=.01)]))
TOG=[P('hak',-1.5,-16.0,0,bare=True),P('me',0,-15.6,0),P('tom',1.3,-15.9,0,only='orion-thomas'),P('silas',-3.0,-16.4,4),P('vishara',2.7,-16.4,-4),P('darius',4.1,-16.8,-8),P('n1',-4.5,-17.0,6)]
add(S(M,[.4,1.5,-20.6],[.2,2.7,-23.4],[-1.0,3.2,20],50,TOG,seconds=7.4,acts=[A(0,0,'heart',seconds=.01)],small='THE WAR OF RESTORATION',big='SOL IS FREE'))
SOLD=dict(rifle='Terra Imperia',armour='#0A0B10',trim='#1FB2F2',**TI)
end=dict(plain=True,ink='#D0343A',flare='#FF2A14',tint='#FFE6D2',faded=-6,pulse=1.6,haze=.4,song='',gentle=True,cast=[HAW,
 dict(id='you',self=True,shade=True,stare='#FF2412'),dict(id='me',self=True),
 dict(id='tom',species='Human',outfit='Thomas',face='Thomas',style='Swept',only='orion-thomas'),
 dict(id='hak',who='HAK CHOMPJAK V',file='hak',arms='weapon.sword.ruby',stare='#FF2412',brow=0.070),
 dict(id='sevirrus-hak',who='SEVIRRUS / HAK CHOMPJAK',voice=True,mouth="hak"),
 dict(id='sev',file='sevirrus',shade=True,stare='#FF2412',haunts='hak'),
 dict(id='grek',file='am-grek',shade=True),
 dict(id='silas',who='SILAS BRENNAN',brennan=True),dict(id='vishara',file='nyrexia',wears='vishara',arms='weapon.spear.eris'),dict(id='darius',file='darius'),
 dict(id='n1',goggles=True,**SOLD),dict(id='n2',female=True,spare=True,**SOLD)],shots=shots)
save('End',end)
