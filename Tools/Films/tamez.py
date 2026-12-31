# Tyrotaronus calls from the rim, and the night in his house (NightmareTamez.cs). Words and recordings are the browser game's. Run with python3.
import os
src=open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'war.py')).read().split("HAW=dict(")[0];exec(src)
W='tamezprime';t=lambda n,s,pause=.5,**k:L('taro',s,f'Tamez/Call_{n}',pause,**k)
T=['Wanderer. Forgive the intrusion. I am told you have been busy.','Five new peoples, lifted into the light in a single season. Even where I come from, that would be remarked upon.',
'You know I take no sides. I have not taken yours, and I will not take one now. But I would be a poor guest in this galaxy if I let you walk blind towards Carax.',
'There are things about Zark that you should hear, and they are not things I will say across the stars.','Come to Tamez, out on the rim. I will be waiting for you on Tamez Prime.']
H=lambda yaw=0,**k:P('taro',0,0,yaw,**k)
call=[
 S(W,[-5.4,1.7,15.0],[-3.4,1.8,9.6],[-.6,4.4,-8],52,[H(6)],[t(1,T[0],.8)],small='TAMEZ PRIME',big='THE RIM OF THE GALAXY'),
 S(W,[2.6,1.5,5.0],[1.7,1.7,4.3],[-.35,2.25,0],40,[H(12)],[t(2,T[1],.6)]),
 S(W,[-1.5,2.55,2.5],[-1.1,2.6,2.15],[.05,2.55,0],33,[H(-14)],[t(3,T[2],.6)]),
 S(W,[.35,2.62,2.0],[.25,2.64,1.65],[0,2.62,0],29,[H(0,pitch=3)],[t(4,T[3],.7)]),
 # Past him to the house in which he will be waiting
 S(W,[1.0,2.2,5.4],[.7,2.7,8.4],[-3.6,2.3,-9],50,[H(16)],[t(5,T[4],1.4)]),
]
save('Tamez',dict(plain=True,gentle=True,ink='#C9D2FF',flare='#C9D2FF',tint='#F2F4FF',faded=-6,pulse=0,haze=.22,song='',cast=[dict(id='taro',who='TYROTARONUS',file='tyrotaronus')],shots=call))

N='tameznight';I='tamezhouse';J=lambda x,z,yaw=0,**k:P('hood',x,z,yaw,**k)
you=dict(P('you',-3.45,-3.55,0,pose='asleep'),y=.60);him=dict(P('taro',3.35,-3.60,0,pose='asleep'),y=.66)
over=P('you',0,0,0,pose='slung',versus='hood')
night=[
 S(N,[-1.5,2.2,-8.5],[-3.6,2.4,-12.5],[-6,4.4,-27],50,[],seconds=6.2,look=[-8,2.6,-24],small='TAMEZ PRIME',big='THE MIDDLE OF THE NIGHT'),
 # Everybody sleeps
 S(I,[4.1,3.35,3.0],[3.7,3.2,2.6],[-1.6,.6,-2.4],54,[you,him],seconds=5.4),
 # The door opens, from beside the bed
 S(I,[-2.3,1.15,-2.9],[-2.1,1.2,-2.5],[.1,1.7,3.8],50,[you,him,J(.1,7.6,180,toX=.05,toZ=3.1,speed=.8)],seconds=6.6,acts=[A(0,.9,'swing',x=1.0,seconds=2.2),A(0,1.0,'heart',seconds=.8)]),
 # Across the room, past the one who does not wake up
 S(I,[4.3,1.55,-1.0],[4.3,1.6,-.6],[-1.6,1.15,-1.6],52,[you,him,J(.05,2.9,180,toX=-1.75,toZ=-1.5,speed=.95)],seconds=5.0,acts=[A(0,0,'swing',x=1.0)]),
 # What the wanderer would have seen
 S(I,[-3.9,.98,-3.25],[-3.8,1.0,-3.2],[-2.35,1.72,-2.0],56,[him,J(-2.2,-1.85,232,pose='looms')],seconds=4.6,acts=[A(0,.1,'heart',seconds=.55),A(0,3.5,'dark',seconds=1.0)]),
 S(I,[3.6,.95,2.9],[3.0,1.05,3.0],[-.6,1.5,-.6],50,[him,J(-1.9,-1.2,40,pose='bears',toX=.02,toZ=3.3,speed=.95),over],seconds=5.4,acts=[A(0,0,'swing',x=1.0),A(0,.05,'dawn',seconds=1.0)]),
 # And away with them, into the wind
 S(N,[-7.2,1.5,-17.4],[-5.4,1.9,-12.4],[-9,1.7,-23.6],46,[J(-9,-23.2,12,pose='bears',toX=-7.6,toZ=-16.0,speed=.95),over],seconds=7.4,look=[-7.6,1.6,-15.6],acts=[A(0,0,'swing',x=1.0),A(0,5.6,'dark',seconds=1.6)]),
 S('void',[0,1,5],[0,1,5],[0,1,0],40,[],seconds=5.0,small='CHAPTER IV',big='TO BE CONTINUED'),
]
save('Taken',dict(plain=True,gentle=True,ink='#AEBBE8',flare='#AEBBE8',tint='#DDE4FF',faded=-38,pulse=0,haze=.42,song='',cast=[dict(id='you',self=True),dict(id='taro',file='tyrotaronus'),dict(id='hood',file='javek',shade=True)],shots=night))
