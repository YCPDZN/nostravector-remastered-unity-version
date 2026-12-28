import os
src=open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'war.py')).read().split("HAW=dict(")[0];exec(src)
# The two years while the wanderer slept. What the map does with each line is in SleptMap.cs, by the same number.
T=['An alien species known as the Catharsis, once a small puppet of the Grek Empire, now threatens the entire galaxy.',
'In the chaos after your death, they turned on their masters, and sacked Carax.','Am-Grek’s capital burned, and the worlds around the core fell one after another.',
'For the next two years, they clashed with the other empires.','And clashed.','And clashed.','World by world, they chipped away at the Grek Empire, until only Malana was left.',
'The Chompy Empire threw them back from its borders, lost the ground, and took it back again.',
'The Republic of Timpur watched from the edge of the galaxy. The Human Federation of Sol held its home, and waited.','And through all of it, wanderer, you slept.']
M=['Before you fell, you killed Croxian Mascar. His father did not forget.',
'Orion Mascar took Terra Imperia from Hawthorne’s corpse. Then he took the worlds around Sol, one by one, and gave them to the Catharsis.','Orion Mascar waited too. On Earth, for you.']
LEAST={0:5,1:5,2:5,3:4.6,4:4.4,5:4.2,6:6.4,7:7.2,8:8.4,9:4.6,10:5,11:8,12:4.6}
def V(**k): return S('void',[0,1,5],[0,1,5],[0,1,0],40,[],**k)
def line(n):
    clip,text=(f'Slept_{n+1}',T[n]) if n<10 else (f'SleptMascar_{n-9}',M[n-10])
    k={} if n<10 else dict(unless='mascar.quiet')
    return V(lines=[L('narrator',text,clip,round(max(LEAST[n]-dur(clip),.8)+.45,2))],acts=[A(0,0,'map',x=float(n))],**k)
shots=[V(seconds=4.4,small='WHILE YOU SLEPT',big='2125 AD',ink='#E6E9F0',acts=[A(0,.05,'song',whom='Menu/Theme_Villain')])]
shots+=[line(n) for n in (0,1,2,10,11,3,4,5,6,7,8,12,9)]
shots+=[V(seconds=2.0,acts=[A(0,.2,'map',x=-1.0)]),V(seconds=6.0,small='CHAPTER IV',big='TO BE CONTINUED',ink='#FF3A30')]
save('Slept',dict(plain=True,gentle=True,ink='#E6E9F0',flare='#FF2B2B',tint='#FFFFFF',faded=0,pulse=.0001,haze=0,song='',cast=[dict(id='narrator',who='',voice=True)],shots=shots))
