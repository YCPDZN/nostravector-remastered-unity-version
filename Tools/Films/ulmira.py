# Before the siege of Ulmira I: Draven and his prince in 1792, Darius Ancin before the House, and who comes to Hak Chompjak in Alphinos. The plot is the user's. Run with python3.
import os
src=open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'war.py')).read().split("HAW=dict(")[0]
R_='/home/claude/nostravector-remastered-unity-version/Assets/Nostravector/Resources/'
exec(src)
def dur(c):
    p=R_+(c if '/' in c else 'Nightmare/'+c)+'.mp3'
    return float(subprocess.run(['ffprobe','-v','error','-show_entries','format=duration','-of','csv=p=0',p],capture_output=True,text=True).stdout) if os.path.exists(p) else 0
LINES=[] # everything that has to be recorded, in order
NAMES=dict(draven='DRAVEN',dra2='DRAVEN',sev='LORD SEVIRRUS',darius='DARIUS ANCIN',hak='HAK CHOMPJAK V',hood='A VOICE IN THE DARK',ari='ARIXAL CHOMPJAK',kiv='KIV CHOMPJAK',zhar='ZHAR CHOMPJAK',ulma='ULMA CHOMPJAK')
def l(who,text,pause=.5,**k):
    LINES.append((NAMES[who],text)); return L(who,text.replace("'","’"),f'Ulmira/Film_{len(LINES)}',pause,**k)
H='alphinos';N='needle';C='commons'

# ------------------------------------------------------------ 1792
d=lambda **k:P('draven',0,-9.6,180,**k); s=lambda x=0,z=-12.0,yaw=0,**k:P('sev',x,z,yaw,**k)
K=dict(pose='kneel',hunch=10,pitch=16)
one=[
 S(H,[0,2.7,6.5],[0,2.1,-1.5],[0,1.7,-15],46,[d(**K)],seconds=7.4,small='ALPHINOS, ON ARIDAXX',big='1792 AD',acts=[A(0,0,'song',whom='Laniakea')]),
 S(H,[1.5,.95,-11.3],[1.15,1.0,-11.1],[0,1.12,-9.6],36,[d(**K)],[l('draven','My prince. I have no gods left to pray to. So I pray to you.',.9)]),
 # Out of the dark beside the throne
 S(H,[-2.9,1.1,-6.9],[-2.3,1.15,-7.5],[.1,1.45,-11.8],44,[d(**K),s(1.6,-14.0,-20,toX=0,toZ=-11.5,speed=.9)],[l('sev','Get up, Draven. Gods get people killed. I prefer to do it myself.',.6)]),
 S(H,[.95,1.5,-11.7],[.8,1.5,-11.5],[0,1.15,-9.6],36,[d(pose='kneel',hunch=4,pitch=-10),s(0,-11.5)],[l('draven','They whisper in the barracks. That Arixal is gathering the south again. That you are afraid of him.',.5)]),
 S(H,[-.75,1.25,-9.2],[-.6,1.3,-9.5],[0,1.72,-11.5],34,[d(pose='kneel'),s(0,-11.5,6,pitch=8)],[l('sev','Afraid? I cut down my own father in this palace. What would you like me to be afraid of?',.7)]),
 S(H,[3.4,1.5,-9.9],[2.9,1.5,-10.2],[0,1.35,-10.6],42,[d(pose='kneel',pitch=-10),s(0,-11.5,0,pitch=10)],[l('sev','Everyone else kneels because they fear me. You knelt before I asked. Why?',.5),l('draven','Because you are the only one who never lied to us about what we are.',.8)]),
 S(H,[.5,1.35,-9.5],[.36,1.42,-9.9],[0,1.74,-11.5],31,[d(pose='kneel'),s(0,-11.5,4,pitch=12)],[l('sev','Then hear me, and remember it. One day they will tell you that I have changed. That I am sorry. That I wept.',.6)]),
 S(H,[-.95,1.45,-11.9],[-.8,1.42,-11.6],[0,1.2,-9.6],33,[d(pose='kneel',pitch=-12),s(0,-11.5)],[l('draven','And if it is you who tells me, my prince?',.9)]),
 S(H,[.16,1.66,-10.2],[.1,1.7,-10.45],[0,1.76,-11.5],28,[d(pose='kneel'),s(0,-11.5,2,pitch=10)],[l('sev','Then kill whoever is wearing my face.',1.2)],acts=[A(0,.1,'heart',seconds=.9)]),
 S(H,[1.15,.95,-11.35],[.95,.98,-11.2],[0,1.10,-9.6],34,[d(**K)],[l('draven','I swear it.',.9)]),
 # The same knee, the same prayer
 S(N,[.95,.98,-11.2],[1.5,1.05,-11.7],[0,1.10,-9.6],36,[P('dra2',0,-9.6,180,**K)],[l('dra2','Three hundred and thirty-five years, my prince. I have kept every word.',.7)],small='ULMIRA I',big='2127 AD',ink='#FF4A34',flare='#FF2A16',acts=[A(0,0,'heart',seconds=.9)]),
 S(N,[-3.3,1.2,-3.6],[-2.4,1.5,-4.9],[.1,1.75,-11.5],46,[P('dra2',0,-9.6,180,**K)],[l('dra2','The one who wears your face is coming here tonight. And I am going to take it off him.',1.3)],acts=[A(0,3.2,'rise','dra2')],look=[0,1.5,-9.6]),
]
# ------------------------------------------------------------ the House of Commons
SPOT=[('m0',-3.27,0,-10.4,90),('m1',4.43,.46,-9.2,-90),('m2',-5.59,.92,-7.4,90),('m3',4.43,.46,-6.0,-90),('m4',-4.43,.46,-4.6,90),('m5',5.59,.92,-3.3,-90),('m6',-5.59,.92,-1.8,90),('m7',5.59,.92,-.6,-90),('m8',-4.43,.46,1.0,90),('m9',4.43,.46,2.2,-90)]
def house(**k): return [dict(P('darius',0,-13.1,0,**k),y=.6)]+[dict(P(a,x,z,yaw),y=y) for a,x,y,z,yaw in SPOT]
two=[
 S(C,[0,3.6,9.5],[0,2.9,3.0],[0,2.1,-13],46,house(),seconds=5.6,small='THE HOUSE OF COMMONS, LONDON',big='EARTH',ink='#DCE8F4',flare='#FFFFFF',acts=[A(0,0,'song',whom='War/Siege_of_Mercury')]),
 S(C,[1.2,2.0,-9.6],[.9,2.1,-10.2],[0,2.25,-13.1],32,house(pitch=2),[l('darius','People of Earth! Look at me. Look at this face, because you have seen it lie to you.',.5,loud=True)]),
 S(C,[-3.1,2.3,-9.2],[-2.6,2.3,-9.8],[0,2.1,-13.1],38,house(pose='point'),[l('darius','For two years something else stood in this chamber. It wore my face. It signed my name. And every word it told you was a LIE!',.5,loud=True)]),
 S(C,[.35,2.1,-10.9],[.25,2.18,-11.4],[0,2.3,-13.1],30,house(pose='rage'),[l('darius','You were lied to by an IMPOSTOR! A puppet of the Catharsis, who tried to tear down our democracy from the inside, and called it order!',.5,loud=True)]),
 S(C,[3.5,2.6,-15.6],[3.0,2.5,-15.2],[-1.4,1.5,-5],50,house(pose='offer'),[l('darius','It told you to be quiet. It told you to be afraid of each other. I sat in a cell for two years and I was quiet. I WILL NOT BE QUIET TONIGHT!',.5,loud=True)]),
 S(C,[-1.1,1.9,-10.3],[-.8,2.0,-10.9],[0,2.28,-13.1],31,house(pitch=-2),[l('darius','They are not afraid of our ships. They are not afraid of our guns. They are afraid of a people that can still say NO!',.5,loud=True)]),
 S(C,[2.3,1.7,-5.5],[1.6,1.8,-7.4],[0,2.1,-13.1],40,house(pose='spread'),[l('darius','So say it! In London! In Lagos! In Nairobi! On Mars! Say it so loud that they can hear you on Ulmira!',.5,loud=True)]),
 S(C,[0,1.3,-4.0],[0,1.9,-8.6],[0,2.5,-13.1],44,house(pose='rage',pitch=-4),[l('darius','Tonight this Federation hides behind nobody! Tonight humanity stands up! FOR EARTH!',1.9,loud=True)],acts=[A(0,-.4,'fists',whom='m',after=True),A(0,-.4,'fists',whom='darius',after=True)]),
]
# ------------------------------------------------------------ he comes back
h=lambda x=0,z=-9.4,yaw=180,**k:P('hak',x,z,yaw,**k); g=lambda x=0,z=2.0,yaw=180,**k:P('hood',x,z,yaw,**k); a=lambda x=0,z=-6.7,yaw=180,**k:P('ari',x,z,yaw,**k)
sons=lambda w=1.7,**k:[P('kiv',-w,-4.9,176,**k),P('zhar',w,-4.9,184,**k),P('ulma',0,-3.7,180,**k)]
three=[
 S(H,[2.2,2.4,3.5],[1.3,2.0,-3.0],[0,1.6,-15],46,[h()],[l('hak','Go ahead to the ships. I will follow. I only came to say goodbye to this room.',.8)],small='ALPHINOS, ON ARIDAXX',big='2127 AD',ink='#E9C27A',flare='#FFE2B0',acts=[A(0,.3,'hush')]),
 # Somebody has been standing there all the time
 S(H,[-.9,1.62,-11.0],[-.8,1.62,-10.9],[.5,1.6,-4.0],40,[h(pitch=6),g(.9,1.2,180,toX=.5,toZ=-3.4,speed=.62)],[l('hood','You always did talk to this room more than to your family.',1.1)],acts=[A(0,.1,'heart',seconds=.8)]),
 S(H,[.55,1.62,-11.1],[.42,1.62,-10.8],[0,1.71,-9.4],32,[h(pitch=4)],[l('hak','…I know that voice. No. That voice is dead.',.7)],acts=[A(0,2.4,'turn','hak','hood')]),
 S(H,[1.3,1.6,-10.9],[1.05,1.6,-10.6],[.1,1.6,-5.2],40,[h(yaw=0),g(0,-5.6,180)],[l('hak','My cousin walked into the dark under Carax in 1826, and he never walked out. I buried an empty coffin. I wept over it for a hundred years.',.6)]),
 S(H,[-.5,1.5,-8.5],[-.34,1.55,-8.0],[0,1.72,-6.2],34,[h(yaw=0),g(0,-6.5,180,toX=0,toZ=-6.7,speed=.3)],[l('hood','Then you wept well, Hak. I needed the whole galaxy to believe it.',1.0)]),
 # He takes a step into the light
 S(H,[.34,1.6,-8.35],[.16,1.68,-8.0],[0,1.80,-6.7],31,[h(yaw=0),a(0,-6.7,180,pitch=3)],seconds=5.2,small='LOST SINCE 1826 AD',big='ARIXAL CHOMPJAK',acts=[A(0,0,'thunder',whom='white'),A(0,.1,'song',whom='LightEgg')]),
 S(H,[.5,1.62,-7.9],[.36,1.62,-8.1],[0,1.70,-9.4],33,[h(yaw=0),a()],[l('hak','ARIXAL?!',1.0,loud=True)],acts=[A(0,.9,'fall','hak')]),
 S(H,[2.9,1.1,-8.6],[2.4,1.2,-8.5],[0,1.25,-8.0],44,[h(yaw=0,pose='knees',pitch=-12),a(pitch=14)],[l('hak','Three hundred years! Three hundred years, Arixal! Where WERE you?!',.7,loud=True)]),
 S(H,[-.5,1.15,-9.0],[-.4,1.25,-8.7],[0,1.80,-6.7],32,[h(yaw=0,pose='knees'),a(pitch=12)],[l('ari','You broke the Cult, and you went home to be forgiven. I stayed. Somebody had to go down there and see whether the thing they prayed to was dead.',.7)]),
 S(H,[.3,1.3,-8.6],[.2,1.4,-8.3],[0,1.82,-6.7],28,[h(yaw=0,pose='knees'),a(pitch=8)],[l('ari','It was not. So I followed it. Three centuries in the dark, one step behind Lord Zark. I know every door he has, cousin. Ulmira is the first.',.7)]),
 S(H,[.9,1.25,-7.6],[.7,1.3,-7.8],[0,1.56,-9.4],34,[h(yaw=0,hunch=6,pitch=-6),a()],[l('hak','You had sons! Three boys, and you left them at my gate! I told them that their father was a hero, and that he was gone!',.6,loud=True)]),
 S(H,[1.9,1.7,-9.9],[1.4,1.7,-9.5],[-.2,1.6,-5.2],44,[h(-.9,-9.3,10),a(.9,-7.0,200),P('kiv',-1.7,1.5,180,toX=-1.7,toZ=-4.9,speed=1.25),P('zhar',1.7,2.0,180,toX=1.7,toZ=-4.9,speed=1.3),P('ulma',0,3.2,180,toX=0,toZ=-3.9,speed=1.35)],[l('ari','They knew, Hak. I made them swear. Be angry with me, and not with them.',2.2)]),
 S(H,[-.9,1.55,-6.9],[-1.0,1.58,-6.7],[-1.7,1.72,-4.9],31,[h(-.9,-9.3,10)]+sons(),[l('kiv','Three centuries we have guarded your door, Majesty. Every single day, we wanted to tell you.',.5)]),
 S(H,[2.4,1.55,-6.8],[2.3,1.58,-6.6],[1.7,1.72,-4.9],31,[h(-.9,-9.3,10)]+sons(),[l('zhar','Kiv wanted to tell you. I had to sit on him. Twice.',.5)]),
 S(H,[.5,1.5,-5.9],[.4,1.55,-5.6],[0,1.74,-3.7],30,[h(-.9,-9.3,10)]+sons(),[l('ulma','Tonight we are not your guards. Tonight we are Chompjaks.',.8)]),
 S(H,[-1.8,1.6,-7.5],[-1.5,1.6,-7.8],[-.9,1.62,-9.3],32,[h(-.9,-9.3,20),a(.9,-7.0,200)],[l('hak','…Kiv. Zhar. Ulma. All this time, I had a family standing outside my door.',.7)]),
 S(H,[1.1,1.5,-8.9],[.95,1.55,-8.6],[.9,1.80,-7.0],31,[h(-.9,-9.3,20),a(.9,-7.0,200,pitch=3)],[l('ari','I took this city from you once, cousin. Tonight I would rather take one with you.',.6)]),
 S(H,[0,1.25,-13.6],[0,1.5,-12.6],[0,1.6,-5],46,[h(-.95,-8.3,8),a(.95,-7.6,176)]+sons(2.9),[l('hak','Then draw your sword, Arixal. We have kept Lord Zark waiting long enough.',1.0)],acts=[A(0,-.9,'ready','ari',after=True),A(0,-.7,'ready','kiv',after=True),A(0,-.6,'ready','zhar',after=True),A(0,-.5,'ready','ulma',after=True)]),
 S('void',[0,1,5],[0,1,5],[0,1,0],40,[],seconds=4.6,small='THE PATH OF NO RETURN',big='THE SIEGE OF ULMIRA I',ink='#FF4A34',acts=[A(0,.1,'heart',seconds=.7)]),
]
trial=json.load(open(R+'Nightmare/Trial.json',encoding='utf-8'))
mps=[dict(c) for c in trial['cast'] if c['id'] in [q[0] for q in SPOT]]
son=lambda id,trim,hair,beard:dict(id=id,who=NAMES[id],species='Chompy',armour='#0C0B0E',trim=trim,cape=trim2[id],hair=hair,beard=beard,arms='weapon.spear.iron')
trim2=dict(kiv='#5A0C12',zhar='#0C4A22',ulma='#3A1260')
cast=[dict(id='draven',who='DRAVEN',file='draven'),dict(id='dra2',who='DRAVEN',file='draven'),dict(id='sev',who='LORD SEVIRRUS',file='sevirrus',arms='weapon.sword.usurper'),dict(id='darius',who='DARIUS ANCIN',file='darius'),dict(id='hak',who='HAK CHOMPJAK V',file='hak'),
 dict(id='hood',who='A VOICE IN THE DARK',file='arixal',shade=True),dict(id='ari',who='ARIXAL CHOMPJAK',file='arixal',arms='weapon.sword.obsidian'),son('kiv','#D0202C',1,True),son('zhar','#1FA24A',4,False),son('ulma','#8A3AD8',6,True)]+mps
save('Ulmira',dict(plain=True,gentle=True,ink='#D9B27A',flare='#FFD9A0',tint='#FFEEDC',faded=-4,pulse=0,haze=.26,song='',cast=cast,shots=one+two+three))
if __name__=='__main__':
    for i,(w,t) in enumerate(LINES,1): print(i,w,'|',t)
