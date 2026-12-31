"""How what is left of Croxian Mascar got his bones: the user's model (croxian_mascar_catharsis.glb, 1.7 million faces, no skeleton), brought down to 50,000 in /tmp/cx/dec.blend, and here every
point is given to a bone. Needs bpy, numpy and scipy."""
import bpy,numpy as np,json
from mathutils import Vector
from scipy.sparse import coo_matrix,diags
OUT='/tmp/cx/CatharsisCroxian.fbx'; TALL=2.5; SC=TALL/.905; SH=np.array([0,.105,0.])
bpy.ops.wm.open_mainfile(filepath='/tmp/cx/dec.blend')
o=[o for o in bpy.data.objects if o.type=='MESH'][0]; me=o.data; o.name='Body'; me.name='Body'
P=np.array([v.co for v in me.vertices]); E=np.array([e.vertices[:] for e in me.edges]); F=np.array([p.vertices[:] for p in me.polygons])
x,y,z=P.T; sm=lambda q:np.clip(q,0,1)**2*(3-2*np.clip(q,0,1))
J={'Hips':[(0,-.115,.43),(0,-.11,.52)],'Chest':[(0,-.11,.53),(0,-.095,.745)],'Head':[(0,-.13,.745),(0,-.165,.90)]}
for k,s in(('L',1),('R',-1)):
    J['Arm_'+k]=[(s*.155,-.078,.715),(s*.245,-.05,.645),(s*.293,-.105,.50),(s*.287,-.14,.44)]
J['Thigh_L']=[(.078,-.115,.42),(.135,-.195,.285),(.143,-.10,.14),(.205,-.215,.02)]
J['Thigh_R']=[(-.078,-.10,.42),(-.15,-.14,.275),(-.146,-.015,.14),(-.208,-.09,.02)]
J['Tail']=[(0,-.03,.37),(.03,.075,.27),(.10,.21,.155),(.255,.315,.115)]
tailpath=[(0,-.05,.40),(0,-.02,.35),(.02,.06,.28),(.06,.15,.19),(.13,.24,.145),(.21,.30,.125),(.28,.31,.11),(.31,.25,.085),(.29,.17,.05),(.25,.11,.012)]
def seg(a,b):
    a=np.array(a);b=np.array(b);d=b-a;t=np.clip(((P-a)@d)/(d@d),0,1);return np.linalg.norm(P-a-t[:,None]*d,axis=1),t
# the scythes: along their shafts, and the blades at the top
scy={}
for k,s,a,b in(('L',1,(.178,-.144,.99),(.385,-.151,.02)),('R',-1,(-.154,-.113,.99),(-.381,-.222,.02))):
    a=np.array(a);b=np.array(b); side=x*s>.10
    for r in(.03,.022,.016,.014,.012):       # the shaft itself, nearer with every look
        d,t=seg(a,b); q=side&(d<r)&((t<.46)|(t>.60)); C0=P[q].mean(0); u=np.linalg.svd(P[q]-C0,full_matrices=False)[2][0]; u*=-np.sign(u[2]); a=C0+u*((.995-C0[2])/u[2]); b=C0+u*((.012-C0[2])/u[2])
    print(k,a.round(3),b.round(3),q.sum())
    d,t=seg(a,b); sx=a[0]+(b[0]-a[0])*(a[2]-z)/(a[2]-b[2]); sy=a[1]+(b[1]-a[1])*(a[2]-z)/(a[2]-b[2])
    shaft=(d<.021)&~((z>.425)&(z<.505)); blade=((x-sx)*s>-.004)&(y<sy+.03)&((z>.66)|(z>.55)&(y<sy-.05)); collar=(d<.05)&(z>.765)&(x*s>.105); low=(d<.04)&(z<.40)&(x*s>.25)
    scy[k]=side&(shaft|blade|collar|low)
scythe=scy['L']|scy['R']
td=np.min([seg(a,b)[0] for a,b in zip(tailpath,tailpath[1:])],0)
cape=(y>-.036+(.66-z)*.19)&(z<.69)&(z>.235)&(abs(x)<.30)&~scythe
tail=(td<.065)&(y>-.045)&(z<.40)&~((z>.24)&(y>-.036+(.66-z)*.19)&(td>.05))
tail|=(y>.06)&(z<.23); cape&=~tail
names=['Hips','Chest','Head']+[n+k for k in'LR' for n in('Arm_','Forearm_','Hand_')]+[n+k for k in'LR' for n in('Thigh_','Shin_','Foot_')]+['Tail_1','Tail_2','Tail_3']; I={n:i for i,n in enumerate(names)}
W=np.zeros((len(P),len(names)))
rest=~(scythe|cape|tail)
R={'Hips':.105,'Chest':.14,'Head':.085}
S=[('Hips',*J['Hips'],.105),('Chest',*J['Chest'],.135),('Head',*J['Head'],.085)]
for k in'LR':
    A=J['Arm_'+k];T=J['Thigh_'+k]
    S+=[('Chest',(0,-.09,.70),A[0],.055),('Arm_'+k,A[0],A[1],.050),('Forearm_'+k,A[1],A[2],.042),('Hand_'+k,A[2],A[3],.036),('Thigh_'+k,T[0],T[1],.062),('Shin_'+k,T[1],T[2],.045),('Foot_'+k,T[2],T[3],.045)]
D=np.full_like(W,1e9)
for n,a,b,r in S: D[:,I[n]]=np.minimum(D[:,I[n]],seg(a,b)[0]/r)
for k,s in(('L',1),('R',-1)):
    for n in('Arm_','Forearm_','Hand_','Thigh_','Shin_','Foot_'): D[x*s<-.005,I[n+k]]=1e9
    # hands do not reach for the hips, and thighs not for the hands
    out=(x*s>.19)&(z>.40)&(z<.56); D[out,I['Hips']]=D[out,I['Thigh_'+k]]=D[out,I['Chest']]=1e9
    for n in('Arm_','Forearm_','Hand_'): D[(x*s<.13)|(z<.40),I[n+k]]=1e9
    D[z>.50,I['Thigh_'+k]]=1e9
D[z<.66,I['Head']]=1e9
w=1/(D**5+1e-6); w/=w.sum(1,keepdims=True); W[rest]=w[rest]
skull=rest&((y<-.135)&(z>.715)&(abs(x)<.066)|(z>.825)&(abs(x)<.105)|(z>.78)&(abs(x)<.07)&(y<-.06)); W[skull]=0; W[skull,I['Head']]=1
for k in'LR': W[scy[k]]=0; W[scy[k],I['Hand_'+k]]=1
k=sm((z-.42)/.22); g=(1-sm((z-.26)/.26))*.45; l=sm((x+.12)/.24)
C=np.zeros_like(W); C[:,I['Chest']]=k*(1-g)+(1-k)*(1-g)*.45; C[:,I['Hips']]=(1-k)*(1-g)*.55; C[:,I['Thigh_L']]=g*l; C[:,I['Thigh_R']]=g*(1-l); W[cape]=C[cape]
Tj=J['Tail']; T=np.zeros_like(W)
arc=np.zeros(len(P)); best=np.full(len(P),9.); acc=0
for a,b in zip(tailpath,tailpath[1:]):
    d,t=seg(a,b); L=np.linalg.norm(np.subtract(b,a)); u=d<best; arc[u]=(acc+t*L)[u]; best[u]=d[u]; acc+=L
c1,c2,c3=.05,.19,.36
a0=sm((arc-c1+.03)/.06);a1=sm((arc-c2+.03)/.06);a2=sm((arc-c3+.03)/.06)
T[:,I['Hips']]=1-a0;T[:,I['Tail_1']]=a0*(1-a1);T[:,I['Tail_2']]=a0*a1*(1-a2);T[:,I['Tail_3']]=a0*a1*a2; W[tail]=T[tail]
# soft over the skin, but a scythe stays one piece
n=len(P); A=coo_matrix((np.ones(len(E)*2),(np.r_[E[:,0],E[:,1]],np.r_[E[:,1],E[:,0]])),shape=(n,n)).tocsr(); A=diags(1/np.asarray(A.sum(1)).ravel())@A
hold=scythe.copy(); lab=np.where(scythe,1,np.where(cape,2,np.where(tail,3,0)))
W0=W.copy()
for _ in range(7): W=.5*W+.5*(A@W); W[hold]=W0[hold]
od=np.argsort(-W,1); kp=np.zeros_like(W,bool); np.put_along_axis(kp,od[:,:4],True,1); W=np.where(kp,W,0); W/=W.sum(1,keepdims=True)
print({n_:int((W.argmax(1)==i).sum()) for i,n_ in enumerate(names)}, 'scythe',scythe.sum(),'cape',cape.sum(),'tail',tail.sum())
# into metres
f=lambda p:(np.array(p)+SH)*SC
Q=f(P); me.vertices.foreach_set('co',Q.astype(np.float32).reshape(-1))
for g_ in list(o.vertex_groups): o.vertex_groups.remove(g_)
for i,nm in enumerate(names):
    g_=o.vertex_groups.new(name=nm); w=np.round(W[:,i],3)
    for val in np.unique(w[w>0]): g_.add(np.where(w==val)[0].tolist(),float(val),'REPLACE')
ad=bpy.data.armatures.new('Rig'); rg=bpy.data.objects.new('Rig',ad); bpy.context.scene.collection.objects.link(rg)
bpy.ops.object.select_all(action='DESELECT'); bpy.context.view_layer.objects.active=rg; rg.select_set(True); bpy.ops.object.mode_set(mode='EDIT'); eb=ad.edit_bones
def bone(n_,a,b,par): e=eb.new(n_); e.head=Vector(f(a)); e.tail=Vector(f(b)); e.use_connect=False; e.roll=0; e.parent=eb[par] if par else None
bone('Hips',*J['Hips'],None); bone('Chest',*J['Chest'],'Hips'); bone('Head',*J['Head'],'Chest')
for k in'LR':
    p='Chest'
    for i,n_ in enumerate(('Arm_','Forearm_','Hand_')): bone(n_+k,J['Arm_'+k][i],J['Arm_'+k][i+1],p); p=n_+k
    p='Hips'
    for i,n_ in enumerate(('Thigh_','Shin_','Foot_')): bone(n_+k,J['Thigh_'+k][i],J['Thigh_'+k][i+1],p); p=n_+k
bone('Tail_1',Tj[0],Tj[1],'Hips'); bone('Tail_2',Tj[1],Tj[2],'Tail_1'); bone('Tail_3',Tj[2],Tj[3],'Tail_2')
bpy.ops.object.mode_set(mode='OBJECT')
o.parent=rg; m=o.modifiers.new('Rig','ARMATURE'); m.object=rg
# faces that weld a limb or a blade to the body, and what the wind may have of the cape
hand=W[:,[I[q] for q in names if q[:3] in('For','Han')]].sum(1)>.5; trunk=W[:,[I[q] for q in('Hips','Chest','Head','Thigh_L','Thigh_R')]].sum(1)>.6
weld=np.array([hand[t].any() and trunk[t].any() for t in F])
wind=np.where(cape,(1-sm((z-.27)/.33))*.75,0.); wind=.5*wind+.5*(A@wind)
for a in list(me.color_attributes): me.color_attributes.remove(a)
ca=me.color_attributes.new('Wind','BYTE_COLOR','CORNER'); li=np.empty(len(me.loops),np.int32); me.loops.foreach_get('vertex_index',li)
cc=np.zeros((len(li),4),np.float32); cc[:,0]=wind[li]; cc[:,1]=np.repeat(weld,3); cc[:,3]=1; ca.data.foreach_set('color_srgb',cc.reshape(-1))
print('welds',weld.sum(),'of',len(F)); me.materials.clear() if False else None
np.savez('/tmp/cx/w.npz',P=Q,W=W,F=F,lab=lab,names=names)
bpy.ops.wm.save_as_mainfile(filepath='/tmp/cx/rig.blend')

bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); rg.select_set(True)
mats=[m for m in me.materials]; me.materials.clear(); me.polygons.foreach_set('use_smooth',np.ones(len(me.polygons),bool))
bpy.ops.export_scene.fbx(filepath=OUT,use_selection=True,add_leaf_bones=False,bake_anim=False,object_types={'ARMATURE','MESH'},colors_type='SRGB',path_mode='STRIP',mesh_smooth_type='OFF',apply_scale_options='FBX_SCALE_ALL')
