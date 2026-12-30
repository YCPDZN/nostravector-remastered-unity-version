import sys
src=open(__import__('os').path.join(__import__('os').path.dirname(__import__('os').path.abspath(__file__)),'war.py')).read().split("HAW=dict(")[0];exec(src)
B='blackbridge';d=lambda n,t,pause=.45,**k:L('darius',t,f'Betrayal_{n}',pause,**k)
T=['Just as I planned.','For long enough, I have dealt with loud people such as Hawthorne, and now this wanderer comes strolling in.',
'Thomas Hawthorne was a liability from the day he took office under me. A war hero who never noticed the war was over.',
'He snarled at every xeno who landed on Earth and called it patriotism. He was an animal, and animals do not know when they are being kept.',
'For years I kept him on a chain. An animal on a chain is useful: it frightens the neighbours, and it eats whatever you throw it.',
'But an animal that slips its chain must be put down. Now he lies dead on Mercury, and no one will ever ask who held the leash.',
'Do you know how long I have waited to watch this happen? A very long time.','If Eris can be broken, who is to say the Grek cannot be? Or the Chompy, for that matter.',
'After all, the Grek capital sits in the middle of a supermassive black hole. Carax, it is called.','Lead me there, Am-Grek. I long to see that world fall under a human’s hands.',
'It is a Crown Jewel.','Well, guess what, wanderer: do you know who put you in Antarctica to begin with?','Me.']
D=lambda x=0,z=0,yaw=0,**k:P('darius',x,z,yaw,**k)
G=P('grek',-3.4,-1.4,52)
st=dict(pose='steeple')
be=[
 # from the window to the man in front of it, who looks out
 S(B,[2.7,1.55,4.3],[1.9,1.6,3.5],[-3.4,2.1,-6],40,[D(0,-1.6,180)],seconds=5.6,look=[0,1.5,-1.6],small='MEANWHILE',big='ABOARD A BLACK SHIP',acts=[A(0,.1,'heart',seconds=.55)]),
 S(B,[.9,1.62,.9],[.62,1.64,.55],[0,1.56,-1.6],34,[D(0,-1.6,180)],[d(1,T[0],.9)],acts=[A(0,.2,'turn','darius','')] if False else None),
 S(B,[.8,1.58,3.0],[.55,1.6,2.55],[0,1.46,0],31,[D(0,0,4,**st)],[d(2,T[1])]),
 S(B,[.34,1.68,1.5],[.26,1.68,1.34],[0,1.63,0],27,[D(0,0,8,pitch=2,**st)],[d(3,T[2])]),
 S(B,[-2.6,1.35,2.2],[-2.1,1.4,1.9],[.1,1.42,-.1],36,[D(1.3,.5,-90,toX=-.7,toZ=.1,speed=.42)],[d(4,T[3])]),
 S(B,[1.5,1.2,2.4],[1.15,1.25,2.1],[-.1,1.5,-.2],33,[D(-.2,-.2,28,**st)],[d(5,T[4])]),
 S(B,[-.36,1.66,1.42],[-.26,1.68,1.2],[0,1.62,0],25,[D(0,0,-10,pitch=4,**st)],[d(6,T[5],.7)]),
 S(B,[-1.2,1.74,-2.9],[-.95,1.72,-2.75],[.2,1.6,-1.9],38,[D(.2,-1.9,192)],[d(7,T[6])]),
 S(B,[1.35,1.75,.7],[1.05,1.74,.3],[-.3,1.75,-6],38,[D(.1,-1.9,180)],[d(8,T[7])]),
 S(B,[.3,1.7,-.55],[.22,1.7,-.7],[.1,1.62,-1.9],27,[D(.1,-1.9,24,turn=-8)],[d(9,T[8])]),
 S(B,[1.7,1.5,.9],[1.4,1.55,.6],[-1.6,1.75,-1.6],38,[D(.1,-1.7,-88),G],[d(10,T[9],.6)]),
 S(B,[.17,1.7,.92],[.13,1.7,.8],[0,1.64,0],24,[D(0,0,6,**st)],[d(11,T[10],1.0)]),
 # and now to whoever is watching
 S(B,[.05,1.66,1.65],[.03,1.68,1.15],[0,1.63,0],26,[D(0,0,0,pitch=3,**st)],[d(12,T[11],.8)],acts=[A(0,.3,'heart',seconds=.8)]),
 S(B,[.02,1.68,.92],[.01,1.69,.70],[0,1.64,0],22,[D(0,0,0,pitch=5,**st)],[d(13,T[12],1.5)],acts=[A(0,.05,'sting'),A(0,1.2,'stops')]),
 S('void',[0,1,5],[0,1,5],[0,1,0],40,[],seconds=5.6,small='THE NOSTRA IS GONE',big='CHAPTER IV'),
]
save('Betrayal',dict(plain=True,gentle=True,ink='#D6DCE6',flare='#B01A12',tint='#FFE8DE',faded=-14,pulse=.55,haze=.34,song='',cast=[dict(id='darius',who='DARIUS ANCIN',file='darius'),dict(id='grek',file='am-grek',shade=True)],shots=be))

W='landfall';a=lambda n,t,pause=.5,**k:L('arch',t,f'Landfall_{n}',pause,**k)
V=['Another light falls out of the dark, and the dark calls it chance.','It was never chance. Not the ship. Not the thing that came aboard. Not you.',
'They told you that the end of a tyrant is the end of a war. It is the end of a page.','Your heart has stopped. That is a small thing. I have watched stars stop.',
'Something older than your wars has seen your face now. It will not forget it. Neither will I.','Sleep, wanderer. When you open your eyes, the years will have gone on without you.','And you will owe me a light.']
you=P('you',-.55,2.45,0,pose='down')
K=lambda **k:P('arch',-.3,5.7,180,pitch=24,hunch=11,**k)
la=[
 S(W,[4.7,1.5,6.9],[3.3,1.0,5.5],[-.7,1.0,.6],50,[P('you',-1.0,-1.9,8,toX=-.62,toZ=1.35,speed=.62,hunch=15,pitch=10)],seconds=9.4,look=[-.5,.5,1.7],small='',big='',
   acts=[A(0,0,'heart',seconds=1.25),A(0,.9,'gasp',seconds=.5),A(0,1.6,'drain',seconds=7.5,x=72.0),A(0,2.6,'heart',seconds=1.0),A(0,3.2,'gasp',seconds=.45),A(0,5.0,'trip','you'),A(0,5.3,'heart',seconds=.72),A(0,6.6,'fall','you'),A(0,7.0,'heart',seconds=.45),A(0,8.0,'stops'),A(0,8.3,'dark',seconds=1.0)]),
 S('void',[0,1,5],[0,1,5],[0,1,0],40,[],seconds=2.6,acts=[A(0,0,'dark',seconds=.01),A(0,1.2,'heart',seconds=.0001),A(0,1.3,'song',whom='PrimeGood')]),
 S(W,[1.35,.42,1.0],[1.22,.42,1.2],[-.1,1.75,30],46,[you,P('arch',.7,25,180,toX=-.05,toZ=11.0,speed=1.02)],[a(1,V[0],1.6),a(2,V[1],1.0)],acts=[A(0,0,'drain',seconds=.1,x=44.0)]),
 S(W,[.75,.2,3.35],[.62,.2,3.5],[-.25,1.35,6.6],52,[P('arch',-.1,8.2,180,toX=-.3,toZ=5.7,speed=.9,pitch=12)],[a(3,V[2],.8)]),
 S(W,[.90,.25,1.95],[.74,.26,2.15],[-.25,1.75,5.7],48,[K()],[a(4,V[3],.8)]),
 S(W,[4.9,1.2,4.3],[4.3,1.1,4.6],[-.35,1.45,4.5],50,[you,K()],[a(5,V[4],.9)]),
 S(W,[-3.6,.5,1.6],[-3.1,.5,2.0],[-.3,1.45,5.2],50,[you,K()],[a(6,V[5],1.0)]),
 S(W,[.70,.30,2.35],[.50,.34,2.65],[-.25,1.95,5.7],46,[K()],[a(7,V[6],2.2)],acts=[A(0,2.9,'gold',seconds=2.4)]),
]
save('Landfall',dict(plain=True,gentle=True,ink='#FFDF9A',flare='#FFB45A',tint='#FFEFE0',faded=2,pulse=1.2,haze=.36,song='',cast=[dict(id='you',self=True),dict(id='arch',who='ARCHAMUS',file='archamus',shade=True)],shots=la))

# ------------------------------------------------------------ Lord Zark, once the ship is theirs again (NightmareZark.cs). Words and recordings are the browser game's
T='zarkthrone';z=lambda n,t,pause=.5,**k:L('zark',t,f'Zark_{n}',pause,**k)
Z=['So. The little wanderer dreams of me at last.','You crawled out of the ice with nothing. No name, no home, no one. And you still have nothing.',
'You slaughtered my brood with a stolen rifle, aboard a stolen ship. Is that what passes for courage where you come from?',
'Every world you land on, you leave a little more broken. You and I are not so different, wanderer.','You call them your crew. I call them the ones who will die first.',
'Hawthorne hunted you. The Federation chained you. And you thought they were the monsters.','I have watched you since your first night on the ice. Every step you have taken, you took towards me.',
'You are no hero. You are a stray who wandered too far from home, and found my door.','Come to Carax. Climb my steps. Look me in the eye, if you have the stomach for it.','I am Zark. I am the Prime Evil. And I invite you to challenge me.']
lord=lambda **k:dict(P('zark',0,-8.1,0,pose='throne',**k),y=.9)
up=dict(P('zark',0,-6.75,0),y=.9)
me=lambda z=.8,**k:P('you',0,z,180,**k)
# What the Catharsis made of Thomas Hawthorne; and of Orion Mascar, if they killed him. Neither says a word. And the brood along the carpet, who look at nobody but him
side=[P('haw',-3.5,-6.1,18),P('orion',3.5,-6.1,-18)]+[P(f'b{i}',s*(3.3+.35*(i%2)),q,180-s*24,hunch=8) for i,(s,q) in enumerate([(-1,-1.6),(1,-1.4),(-1,1.9),(1,2.1),(-1,5.4),(1,5.6)])]
za=[
 S(T,[0,4.9,10.0],[0,3.2,4.0],[0,3.6,-8.4],50,[lord(),me()]+side,[z(1,Z[0],1.0)],small='A NIGHTMARE',big='CARAX',acts=[A(0,0,'song',whom='Laniakea'),A(0,.1,'heart',seconds=1.0)]),
 S(T,[.95,1.45,-1.2],[.7,1.5,-.8],[0,1.42,.8],36,[lord(),me()]+side,[z(2,Z[1],.6)],acts=[A(0,.4,'gasp',seconds=.5)]),
 S(T,[-3.1,1.7,-3.4],[-2.3,2.1,-4.3],[0,3.15,-8.1],42,[lord(),me()]+side,[z(3,Z[2],.7)]),
 S(T,[.75,3.35,-5.1],[.55,3.45,-5.5],[0,3.55,-8.0],32,[lord()],[z(4,Z[3],.6)]),
 # Past Orion, if he is there, on the ones who will die first; and past Hawthorne when he is spoken of
 S(T,[3.35,1.55,-2.0],[3.15,1.6,-2.6],[1.75,2.35,-7.4],50,[lord()]+side,[z(5,Z[4],.8)],acts=[A(0,.2,'heart',seconds=1.35)]),
 S(T,[-3.35,1.7,-2.5],[-3.2,1.75,-3.1],[-1.9,2.35,-7.4],46,[lord()]+side[:1],[z(6,Z[5],.6)]),
 S(T,[.42,1.62,-.75],[.3,1.62,-.45],[0,1.58,.8],30,[lord(),me()],[z(7,Z[6],.6)],acts=[A(0,3.6,'heart',seconds=1.6)]),
 S(T,[1.5,4.3,-6.2],[1.2,4.0,-5.3],[0,.9,.8],40,[lord(),me()]+side,[z(8,Z[7],.8)],acts=[A(0,1.9,'trip','you')]),
 S(T,[.5,1.5,-.6],[.35,1.9,-2.0],[0,3.7,-7.4],50,[lord(),me(pose='knees')]+side,[z(9,Z[8],.7)],acts=[A(0,.25,'stands','zark',x=0,z=-6.75),A(0,.3,'heart',seconds=1.7)]),
 S(T,[-.7,1.0,-2.2],[-.4,1.35,-3.4],[0,4.0,-6.9],50,[dict(up,pose='risen')]+side,[z(10,Z[9],1.1)],acts=[A(0,.2,'arms','zark'),A(0,2.2,'heart',seconds=2.0),A(0,.05,'sting',after=True)]),
]
save('Zark',dict(plain=True,gentle=True,ink='#E0281C',flare='#FF2A12',tint='#FFDACB',faded=8,pulse=1.0,haze=.62,song='',cast=[dict(id='zark',who='LORD ZARK',file='zark',size=1.35),dict(id='you',self=True),
 dict(id='haw',file='hawthorne-catharsis',size=1.0),dict(id='orion',file='orion-catharsis',only='orion.taken',size=1.0)]+[dict(id=f'b{i}',model='CatharsisSpawn',**({'spare':True} if i>1 else {})) for i in range(6)],shots=za))
