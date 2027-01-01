"""How Arixal Chompjak got his bones: the user's model (arixal_chompjak.glb, 1.8 million faces, no skeleton), brought down to 50,000 first. Needs bpy, numpy and scipy."""
import bpy,numpy as np
from mathutils import Vector
from scipy.sparse import coo_matrix,diags
import sys
OUT='/tmp/cx/ari/Arixal.fbx'; SC=2.02; SH=np.array([.022,.085,0.])
bpy.ops.wm.open_mainfile(filepath='/tmp/cx/ari/dec.blend')
o=[o for o in bpy.data.objects if o.type=='MESH'][0]; me=o.data; o.name='Body'; me.name='Body'
P=np.array([v.co for v in me.vertices])+SH; E=np.array([e.vertices[:] for e in me.edges]); F=np.array([p.vertices[:] for p in me.polygons])
x,y,z=P.T; sm=lambda q:np.clip(q,0,1)**2*(3-2*np.clip(q,0,1))
J={'Hips':[(0,.005,.49),(0,.005,.585)],'Chest':[(0,.0,.60),(0,.01,.835)],'Head':[(0,.0,.845),(0,-.01,.98)]}
for k,s in(('L',1),('R',-1)):
    J['Arm_'+k]=[(s*.148,.015,.79),(s*.184,.02,.645),(s*.186,-.04,.50),(s*.166,-.045,.43)]
    J['Thigh_'+k]=[(s*.072,-.005,.47),(s*.095,-.02,.285),(s*.105,.03,.09),(s*.118,-.07,.02)]
def seg(a,b):
    a=np.array(a);b=np.array(b);d=b-a;t=np.clip(((P-a)@d)/(d@d),0,1);return np.linalg.norm(P-a-t[:,None]*d,axis=1),t
leg=np.minimum(np.min([seg(a,b)[0] for k in'LR' for a,b in zip(J['Thigh_'+k],J['Thigh_'+k][1:])],0),9)
cape=(y>.066)&(z<.845)&(z>.11)&~((leg<.066)&(z<.46)&(y<.088))&~((z<.60)&(z>.40)&(abs(x)<.11)&(y<.075))
cape|=(z<.44)&(z>.11)&(abs(x)>.185)&(y>.04)
names=['Hips','Chest','Head']+[n+k for k in'LR' for n in('Arm_','Forearm_','Hand_')]+[n+k for k in'LR' for n in('Thigh_','Shin_','Foot_')]; I={n:i for i,n in enumerate(names)}
W=np.zeros((len(P),len(names))); rest=~cape
S=[('Hips',*J['Hips'],.115),('Chest',*J['Chest'],.14),('Head',*J['Head'],.085)]
for k in'LR':
    A=J['Arm_'+k];T=J['Thigh_'+k]
    S+=[('Chest',(0,.0,.79),(A[0][0]*.72,A[0][1],A[0][2]),.06),('Arm_'+k,A[0],A[1],.055),('Forearm_'+k,A[1],A[2],.045),('Hand_'+k,A[2],A[3],.038),('Thigh_'+k,T[0],T[1],.065),('Shin_'+k,T[1],T[2],.05),('Foot_'+k,T[2],T[3],.05)]
D=np.full_like(W,1e9)
for n,a,b,r in S: D[:,I[n]]=np.minimum(D[:,I[n]],seg(a,b)[0]/r)
for k,s in(('L',1),('R',-1)):
    for n in('Arm_','Forearm_','Hand_','Thigh_','Shin_','Foot_'): D[x*s<-.004,I[n+k]]=1e9
    out=(x*s>.135)&(z>.40)&(z<.66); D[out,I['Hips']]=D[out,I['Thigh_'+k]]=D[out,I['Chest']]=1e9
    for n in('Arm_','Forearm_','Hand_'): D[(x*s<.108)|(z<.40)|(x*s<.132)&(z<.60),I[n+k]]=1e9
    D[z>.53,I['Thigh_'+k]]=1e9
D[z<.825,I['Head']]=1e9
# the cloth round the neck stays on the shoulders
D[(z<.865)&(y>.02)&(abs(x)>.06),I['Head']]=1e9
w=1/(D**5+1e-6); w/=w.sum(1,keepdims=True); W[rest]=w[rest]
skull=(z>.865)&(abs(x)<.09); W[skull]=0; W[skull,I['Head']]=1
beard=(z>.825)&(y<-.035)&(abs(x)<.05); W[beard]=0; W[beard,I['Head']]=1
k=sm((z-.42)/.28); g=(1-sm((z-.16)/.34))*.42; l=sm((x+.12)/.24)
C=np.zeros_like(W); C[:,I['Chest']]=k*(1-g)+(1-k)*(1-g)*.45; C[:,I['Hips']]=(1-k)*(1-g)*.55; C[:,I['Thigh_L']]=g*l; C[:,I['Thigh_R']]=g*(1-l); W[cape]=C[cape]
n=len(P); A=coo_matrix((np.ones(len(E)*2),(np.r_[E[:,0],E[:,1]],np.r_[E[:,1],E[:,0]])),shape=(n,n)).tocsr(); A=diags(1/np.asarray(A.sum(1)).ravel())@A
# a loose end of the cape among the legs, or of a leg in the cape, goes with what it hangs on
c=cape.astype(float)
for _ in range(14): c=.4*c+.6*(A@c)
fix=(c>.5)!=cape; W[fix&(c>.5)]=C[fix&(c>.5)]; W[fix&(c<=.5)]=w[fix&(c<=.5)]; cape=c>.5
for _ in range(6): W=.5*W+.5*(A@W)
W[skull]=0; W[skull,I['Head']]=1
fa=[I[q] for q in names if q[:3] in('For','Han')]; tr=[I[q] for q in('Hips','Chest','Thigh_L','Thigh_R','Shin_L','Shin_R')]
H=W[:,fa].sum(1); T_=W[:,tr].sum(1); mix=(H>.02)&(T_>.02)&(z<.66); up=mix&(H>=.5); dn=mix&(H<.5)
W[np.ix_(up,tr)]=0; ar=[I['Arm_L'],I['Arm_R']]; W[np.ix_(dn,fa)]=0; W[np.ix_(dn&(z<.60),ar)]=0
ca_=cape&(z<.78); W[np.ix_(ca_,fa+ar)]=0; W/=W.sum(1,keepdims=True)+1e-9
od=np.argsort(-W,1); kp=np.zeros_like(W,bool); np.put_along_axis(kp,od[:,:4],True,1); W=np.where(kp,W,0); W/=W.sum(1,keepdims=True)
print({n_:int((W.argmax(1)==i).sum()) for i,n_ in enumerate(names)},'cape',cape.sum())
f=lambda p:np.array(p)*SC
Q=f(P); me.vertices.foreach_set('co',Q.astype(np.float32).reshape(-1))
for g_ in list(o.vertex_groups): o.vertex_groups.remove(g_)
for i,nm in enumerate(names):
    g_=o.vertex_groups.new(name=nm); q=np.round(W[:,i],3)
    for val in np.unique(q[q>0]): g_.add(np.where(q==val)[0].tolist(),float(val),'REPLACE')
ad=bpy.data.armatures.new('Rig'); rg=bpy.data.objects.new('Rig',ad); bpy.context.scene.collection.objects.link(rg)
bpy.ops.object.select_all(action='DESELECT'); bpy.context.view_layer.objects.active=rg; rg.select_set(True); bpy.ops.object.mode_set(mode='EDIT'); eb=ad.edit_bones
def bone(n_,a,b,par): e=eb.new(n_); e.head=Vector(f(a)); e.tail=Vector(f(b)); e.use_connect=False; e.roll=0; e.parent=eb[par] if par else None
bone('Hips',*J['Hips'],None); bone('Chest',*J['Chest'],'Hips'); bone('Head',*J['Head'],'Chest')
for k in'LR':
    p='Chest'
    for i,n_ in enumerate(('Arm_','Forearm_','Hand_')): bone(n_+k,J['Arm_'+k][i],J['Arm_'+k][i+1],p); p=n_+k
    p='Hips'
    for i,n_ in enumerate(('Thigh_','Shin_','Foot_')): bone(n_+k,J['Thigh_'+k][i],J['Thigh_'+k][i+1],p); p=n_+k
bpy.ops.object.mode_set(mode='OBJECT')
o.parent=rg; m=o.modifiers.new('Rig','ARMATURE'); m.object=rg
hand=W[:,[I[q] for q in names if q[:3] in('For','Han')]].sum(1)>.5; arm=W[:,[I[q] for q in names if q[:3] in('Arm','For','Han')]].sum(1)>.5; trunk=W[:,[I[q] for q in('Hips','Chest','Head','Thigh_L','Thigh_R')]].sum(1)>.6
weld=np.array([hand[t].any() and (~hand[t]).any() and P[t,2].mean()<.60 or hand[t].any() and trunk[t].any() or arm[t].any() and cape[t].any() and P[t,2].mean()<.77 for t in F])
wind=np.where(cape,(1-sm((z-.15)/.5))*.75,0.); wind=.5*wind+.5*(A@wind)
for a in list(me.color_attributes): me.color_attributes.remove(a)
ca=me.color_attributes.new('Wind','BYTE_COLOR','CORNER'); li=np.empty(len(me.loops),np.int32); me.loops.foreach_get('vertex_index',li)
cc=np.zeros((len(li),4),np.float32); cc[:,0]=wind[li]; cc[:,1]=np.repeat(weld,3); cc[:,3]=1; ca.data.foreach_set('color_srgb',cc.reshape(-1))
print('welds',weld.sum(),'of',len(F))
bpy.ops.wm.save_as_mainfile(filepath='/tmp/cx/ari/rig.blend')
import colorsys
pal=np.array([colorsys.hsv_to_rgb((i*.618)%1,.85,.5+.5*((i*3)%5)/4) for i in range(len(names))]); col=W@pal; col[cape]=col[cape]*.5+.5
np.save('/tmp/cx/ari/col.npy',col)
bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); rg.select_set(True); me.materials.clear(); me.polygons.foreach_set('use_smooth',np.ones(len(me.polygons),bool))
bpy.ops.export_scene.fbx(filepath=OUT,use_selection=True,add_leaf_bones=False,bake_anim=False,object_types={'ARMATURE','MESH'},colors_type='SRGB',path_mode='STRIP',mesh_smooth_type='OFF',apply_scale_options='FBX_SCALE_ALL')
